"""
conferir_traducao.py — Confere (só leitura) o C# de uma função contra o C do Ghidra e aponta o que é
suspeito (fase 9). Criado em 2026-11-14 a pedido do usuário ("modo sombra": docs/05_TRADUTOR.md, seção 9).

Ele NÃO substitui o verificador nem a comparação de quadros. Serve para pegar, antes deles, os erros
típicos de tradução que o fila.py conferir não pega:
  - quantidade de if/while/do/for/switch/goto/return (tolerância só nos casos documentados:
    operador vírgula e goto para dentro de bloco trocado por bool);
  - comando a comando (o C e o C# são alinhados na ordem): quantidade e LARGURA de cada leitura/escrita
    na memória, sinal das leituras de 1 e 2 bytes, ESCALA da aritmética de ponteiro (deslocamentos
    constantes e "* N" dos índices variáveis), chamadas, comparações (<, >, <=, >=) e deslocamentos
    de bits (<<, >>);
  - largura de toda leitura/escrita em endereço fixo contra o assembly (desmontar.listar) e o cabeçalho;
  - Quadro para todo array local e &local; Despacho.Chamar para todo (code *);
  - divisão (/, %) sempre marcada para leitura (05_TRADUTOR, seção 8);
  - casts que mudam o valor (sinal/largura) que existem no C e somem no C#, ou o contrário.

Níveis: ERRO (quase certamente errado: corrija ou explique), AVISO (leia com atenção),
LER (leitura obrigatória, ex.: divisão), INFO (só com --detalhes).

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\conferir_traducao.py" 80012390            uma ou mais funções
    python -I "C#FF1\\ferramentas\\conferir_traducao.py" --feitas            todas FEITO/VERIFICADO da fila
    python -I "C#FF1\\ferramentas\\conferir_traducao.py" 80012390 --detalhes inclui INFO
    python -I "C#FF1\\ferramentas\\conferir_traducao.py" 80012390 --cs ARQ   confere outro .cs (testes)
Saída 0 = nenhum ERRO; 1 = há ERRO.

Reaproveita o analisador de traduzir.py (pycparser) só para LER o C, os tipos e o cabeçalho; as
regras de conferência são próprias (não repete a lógica de tradução).
"""
import csv
import difflib
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import traduzir as T  # noqa: E402  (mesma pasta)
from pycparser import c_ast  # noqa: E402

LEITURAS = {"U8": (1, False), "S8": (1, True), "U16": (2, False), "S16": (2, True), "U32": (4, False), "S32": (4, True)}
ESCRITAS = {"W8": 1, "W16": 2, "W32": 4}
RE_ACESSO = re.compile(r"\b(U8|S8|U16|S16|U32|S32|W8|W16|W32)\s*\(")
CAST_ESTREITO_CS = ("sbyte", "byte", "short", "ushort")
TIPOS_CS = ("sbyte", "byte", "short", "ushort", "int", "uint", "long", "ulong", "bool", "float")
CONTROLE = ("if", "while", "do", "for", "switch", "goto", "return")
NAO_CHAMADAS_CS = set(TIPOS_CS) | {"if", "while", "for", "switch", "return", "new", "unchecked", "checked",
                                   "sizeof", "typeof", "nameof", "catch", "using", "lock", "foreach"} | set(LEITURAS) | set(ESCRITAS)


class Achado:
    def __init__(self, nivel, regra, msg, linha_c=None, linha_cs=None):
        self.nivel, self.regra, self.msg, self.linha_c, self.linha_cs = nivel, regra, msg, linha_c, linha_cs

    def texto(self):
        onde = []
        if self.linha_c:
            onde.append(f"C:{self.linha_c}")
        if self.linha_cs:
            onde.append(f"C#:{self.linha_cs}")
        return f"  {self.nivel:<5} [{self.regra}] {'/'.join(onde) + ': ' if onde else ''}{self.msg}"


def numero(tok):
    tok = tok.rstrip("uUlL")
    return int(tok, 16) if tok.lower().startswith("0x") else int(tok)


def s32(v):
    return ((v + (1 << 31)) % (1 << 32)) - (1 << 31)


def virgulas(no):
    """Operadores vírgula de verdade (o pycparser também usa ExprList para os argumentos de chamada)."""
    achados = []

    def vai(n):
        if n is None:
            return
        if isinstance(n, c_ast.FuncCall):
            vai(n.name)
            for a in (n.args.exprs if n.args else []):
                vai(a)
            return
        if isinstance(n, c_ast.ExprList):
            achados.append(n)
        for _, f in n.children():
            vai(f)
    vai(no)
    return achados


# ============================================================================ lado C
def reler_ast(tr):
    """Lê de novo o .c como traduzir.ler_c, mas tirando os comentários SEM juntar linhas (para os números
    de linha do relatório baterem com o arquivo)."""
    texto = tr.f.texto
    limpo = re.sub(r"/\*.*?\*/", lambda m: re.sub(r"[^\n]", " ", m.group(0)), texto, flags=re.S)
    limpo = re.sub(r"//[^\n]*", "", limpo)
    limpo = re.sub(r"(\b\w+)\._(\d+)_(\d+)_", r"__PEDACO_\2_\3(\1)", limpo)
    ast = T.c_parser.CParser().parse(T.PRELUDIO + limpo, filename=tr.f.arquivo)
    defs = [n for n in ast.ext if isinstance(n, c_ast.FuncDef)]
    tr.f.ast = defs[0]


class LadoC:
    """Tipos e características de cada expressão do C do Ghidra."""

    def __init__(self, tr):
        self.tr = tr
        reler_ast(tr)
        tr.preparar_locais()
        self.linhas_preludio = T.LINHAS_PRELUDIO
        # locais/params com o sinal "desconhecido" para os tipos undefinedN do Ghidra
        self.tipos = {}
        for item in tr.f.ast.body.block_items or []:
            if isinstance(item, c_ast.Decl) and not isinstance(item.type, c_ast.FuncDecl):
                self.tipos[item.name] = self.tipo_decl(item.type)
        args = tr.f.ast.decl.type.args
        for p in (args.params if args else []):
            if isinstance(p, c_ast.Typename) or p.name is None:
                continue
            self.tipos[p.name] = self.tipo_decl(p.type)

    # ---------------- tipos (como traduzir.tipo_de_no, mas undefinedN tem sinal None = desconhecido)
    def tipo_decl(self, no):
        if isinstance(no, (c_ast.TypeDecl, c_ast.Typename)):
            return self.tipo_decl(no.type)
        if isinstance(no, c_ast.IdentifierType):
            nome = " ".join(no.names)
            t = T.NOMES_BASE.get(nome)
            if t is None:
                return None
            if nome.startswith("undefined") and t[0] == "int":
                return ("int", t[1], None)
            return t
        if isinstance(no, c_ast.PtrDecl):
            alvo = self.tipo_decl(no.type)
            return ("ptr", alvo if alvo is not None else ("void",))
        if isinstance(no, c_ast.ArrayDecl):
            n = int(no.dim.value, 0) if isinstance(no.dim, c_ast.Constant) else 0
            return ("array", self.tipo_decl(no.type), n)
        if isinstance(no, c_ast.FuncDecl):
            return ("code",)
        return None

    def eh_local(self, nome):
        return nome in self.tipos

    def endereco_global(self, nome):
        if self.eh_local(nome):
            return None
        return self.tr.endereco_de_nome(nome)

    def tipo_global(self, nome, end):
        t = self.tr.tipo_global(nome, end)
        info = self.tr.f.globais.get(end, (None, None))[0] or ""
        if t is not None and t[0] == "int" and info.startswith("undefined"):
            t = ("int", t[1], None)
        if t == ("ptr", T.BYTE) and (nome.startswith("PTR_") or info == "pointer"):
            t = ("ptr", ("int", 1, None))   # "undefined *": o sinal do byte apontado é desconhecido
        return t

    def tipo(self, no):
        if no is None:
            return None
        if isinstance(no, c_ast.Constant):
            if no.type == "string":
                return ("ptr", ("int", 1, True))
            if no.type in ("float", "double"):
                return ("float",)
            v = T.valor_constante(no.value)
            return T.UINT if (no.value.lower().endswith("u") or v > 0x7FFFFFFF) else T.INT
        if isinstance(no, c_ast.ID):
            n = no.name
            if n in ("true", "false"):
                return T.BOOL
            if n in self.tipos:
                return self.tipos[n]
            end = self.endereco_global(n)
            if end is not None:
                if n.startswith(("FUN_", "LAB_")) or self.tr.nomes_idx.get(end) == n:
                    return ("ptr", ("code",))
                return self.tipo_global(n, end)
            for e, nm in self.tr.nomes_idx.items():
                if nm == n:
                    return ("ptr", ("code",))
            return None
        if isinstance(no, c_ast.Cast):
            t = self.tipo_decl(no.to_type)
            return ("ptr", ("code",)) if t == ("code",) else t
        if isinstance(no, c_ast.UnaryOp):
            if no.op == "*":
                t = self.tipo(no.expr)
                return t[1] if t is not None and T.eh_ptr(t) else None
            if no.op == "&":
                t = self.tipo(no.expr)
                if t is None and isinstance(no.expr, c_ast.ID):
                    end = self.endereco_global(no.expr.name)
                    if end is not None and end not in self.tr.f.globais:
                        # global fora do cabeçalho: tamanho do elemento desconhecido (lote 5, 8001F004)
                        return ("ptr", None)
                if t is None:
                    t = T.BYTE
                return ("ptr", t)
            if no.op == "sizeof":
                return T.INT
            if no.op == "!":
                return T.INT
            t = self.tipo(no.expr)
            if no.op in ("-", "~", "+"):
                return self.promover(t)
            return t
        if isinstance(no, c_ast.ArrayRef):
            t = self.tipo(no.name)
            return t[1] if t is not None and T.eh_ptr(t) else None
        if isinstance(no, c_ast.BinaryOp):
            a, b = self.tipo(no.left), self.tipo(no.right)
            if no.op in ("<", ">", "<=", ">=", "==", "!=", "&&", "||"):
                return T.INT
            if no.op in ("+", "-") and a is not None and T.eh_ptr(a):
                if b is not None and T.eh_ptr(b):
                    return T.INT
                return ("ptr", a[1])
            if no.op == "+" and b is not None and T.eh_ptr(b):
                return ("ptr", b[1])
            if no.op in ("<<", ">>"):
                return self.promover(a)
            if a is None or b is None:
                return None
            return self.usual(a, b)
        if isinstance(no, c_ast.TernaryOp):
            return self.tipo(no.iftrue)
        if isinstance(no, c_ast.Assignment):
            return self.tipo(no.lvalue)
        if isinstance(no, c_ast.ExprList):
            return self.tipo(no.exprs[-1]) if no.exprs else None
        if isinstance(no, c_ast.FuncCall):
            return T.UINT
        return None

    @staticmethod
    def promover(t):
        if t is None:
            return None
        if t[0] == "bool":
            return T.INT
        if t[0] == "int" and t[1] < 4:
            return T.INT
        if T.eh_ptr(t):
            return T.UINT
        if t[0] == "int" and t[2] is None:
            return ("int", t[1], False)
        return t

    def usual(self, a, b):
        a, b = self.promover(a), self.promover(b)
        if a is None or b is None or a[0] != "int" or b[0] != "int":
            return T.UINT
        if a[1] == b[1]:
            return ("int", a[1], bool(a[2]) and bool(b[2]))
        return a if a[1] > b[1] else b

    @staticmethod
    def largura(t):
        if t is None:
            return None
        if t[0] == "int":
            return t[1]
        if t[0] in ("ptr", "bool", "float"):
            return 4
        if t[0] == "array":
            return None
        return 1   # code/void: o tradutor lê 1 byte

    @staticmethod
    def escala(t):
        """Tamanho do elemento apontado (None = desconhecido)."""
        if t is None or not T.eh_ptr(t):
            return None
        alvo = t[1]
        if alvo is None:
            return None
        if alvo[0] == "int":
            return alvo[1]
        if alvo[0] in ("ptr", "bool", "float"):
            return 4
        if alvo[0] == "array":
            e = LadoC.escala(("ptr", alvo[1]))
            return e * alvo[2] if e else None
        return 1

    # ---------------- base constante? (endereço dobrado pelo tradutor: sem deslocamento visível)
    def base_constante(self, no):
        if isinstance(no, c_ast.Constant):
            return True
        if isinstance(no, c_ast.Cast):
            return self.base_constante(no.expr)
        if isinstance(no, c_ast.UnaryOp) and no.op == "&" and isinstance(no.expr, c_ast.ID):
            return self.endereco_global(no.expr.name) is not None
        if isinstance(no, c_ast.ID):
            t = self.tipo(no)
            if t is not None and t[0] == "array" and self.endereco_global(no.name) is not None:
                return True
        return False

    @staticmethod
    def constante(no):
        if isinstance(no, c_ast.Constant) and no.type not in ("string", "float", "double"):
            return T.valor_constante(no.value)
        if isinstance(no, c_ast.UnaryOp) and no.op == "-":
            v = LadoC.constante(no.expr)
            return -v if v is not None else None
        if isinstance(no, c_ast.Cast):
            return LadoC.constante(no.expr)
        return None

    # ---------------- características de uma expressão
    def caracteristicas(self, nos):
        c = Caracteristicas()
        for no in nos:
            if no is not None:
                self.visitar(no, c, "R")
        return c

    def visitar(self, no, c, modo):
        """modo: 'R' (lido), 'W' (escrito), 'RW' (composto), 'A' (endereço tomado: não acessa)."""
        if isinstance(no, c_ast.ID):
            n = no.name
            if n in self.tr.quadro:
                t = self.tipos.get(n)
                if t is not None and t[0] != "array" and modo != "A":
                    self.acesso(c, modo, t, None, no)
                return
            end = self.endereco_global(n)
            if end is not None and not n.startswith(("FUN_", "LAB_")) and self.tr.nomes_idx.get(end) != n:
                t = self.tipo_global(n, end)
                if modo != "A" and not (t is not None and t[0] == "array"):
                    self.acesso(c, modo, t, end, no)
            return
        if isinstance(no, c_ast.UnaryOp):
            if no.op == "*":
                t = self.tipo(no.expr)
                alvo = t[1] if t is not None and T.eh_ptr(t) else None
                if modo != "A" and not (alvo is not None and alvo[0] == "array"):
                    self.acesso(c, modo, alvo, None, no)
                self.visitar(no.expr, c, "R")
                return
            if no.op == "&":
                self.visitar(no.expr, c, "A")
                return
            if no.op == "sizeof":
                return
            if no.op in ("p++", "p--", "++", "--"):
                t = self.tipo(no.expr)
                if t is not None and T.eh_ptr(t):
                    e = self.escala(t)
                    c.desl.append((1 if "+" in no.op else -1) * (e or 1))
                self.visitar(no.expr, c, "RW")
                return
            self.visitar(no.expr, c, modo if modo == "A" else "R")
            return
        if isinstance(no, c_ast.ArrayRef):
            t = self.tipo(no.name)
            alvo = t[1] if t is not None and T.eh_ptr(t) else None
            if modo != "A" and not (alvo is not None and alvo[0] == "array"):
                self.acesso(c, modo, alvo, None, no)
            self.ponteiro(c, no.name, no.subscript, t, "+")
            self.visitar(no.name, c, "R" if not (isinstance(no.name, c_ast.ID) and no.name.name in self.tr.quadro) else "A")
            self.visitar(no.subscript, c, "R")
            return
        if isinstance(no, c_ast.Cast):
            t = self.tipo_decl(no.to_type)
            de = self.tipo(no.expr)
            alvo_mem = isinstance(no.expr, (c_ast.ArrayRef,)) or (isinstance(no.expr, c_ast.UnaryOp) and no.expr.op == "*") \
                or (isinstance(no.expr, c_ast.ID) and self.endereco_global(no.expr.name) is not None)
            if t is not None and t[0] == "int":
                lw = self.largura(de)
                if alvo_mem and lw is not None and lw >= t[1] and modo == "R":
                    # cast logo depois de uma leitura: decide o sinal (S/U). Se o cast estreita, ler só a parte
                    # baixa (little-endian: mesmo endereço) é equivalente: aceita as duas larguras.
                    n0 = len(c.acessos)
                    self.visitar(no.expr, c, modo)
                    if len(c.acessos) > n0:
                        a = c.acessos[n0]
                        w = a[1] if lw == t[1] else frozenset((lw, t[1]))
                        c.acessos[n0] = (a[0], w, t[2], a[3], a[4])
                    if lw > t[1]:
                        c.casts_estreitos_opc += 1
                    return
                if alvo_mem and lw is not None and lw < t[1] and modo == "R":
                    # leitura curta alargada por cast explícito: o sinal da leitura muda o valor
                    n0 = len(c.acessos)
                    self.visitar(no.expr, c, modo)
                    if len(c.acessos) > n0:
                        c.estendidos.add(c.acessos[n0][3])
                    if de is not None and self.muda_sinal(de, t):
                        c.casts_sinal += 1
                    return
                if t[1] < 4 and (de is None or (de[0] == "int" and de != t)):
                    c.casts_estreitos += 1
                elif de is not None and de[0] == "int" and self.muda_sinal(de, t):
                    c.casts_sinal += 1
            self.visitar(no.expr, c, modo)
            return
        if isinstance(no, c_ast.BinaryOp):
            op = no.op
            if op in ("<", ">", "<=", ">="):
                c.rel = tuple(sorted(c.rel + (op,)))
            if op in ("<<", ">>"):
                c.shift += 1
            if op in ("/", "%"):
                c.divisoes.append(op)
            if op == "*":
                for lado in (no.left, no.right):
                    k = self.constante(lado)
                    if k is not None:
                        c.mult[k & 0xFFFFFFFF] = c.mult.get(k & 0xFFFFFFFF, 0) + 1
            if op in ("+", "-"):
                ta, tb = self.tipo(no.left), self.tipo(no.right)
                if ta is not None and T.eh_ptr(ta) and not (tb is not None and T.eh_ptr(tb)):
                    self.ponteiro(c, no.left, no.right, ta, op)
                elif op == "+" and tb is not None and T.eh_ptr(tb) and not (ta is not None and T.eh_ptr(ta)):
                    self.ponteiro(c, no.right, no.left, tb, op)
                elif op == "-" and ta is not None and tb is not None and T.eh_ptr(ta) and T.eh_ptr(tb) and (self.escala(ta) or 1) > 1:
                    c.divisoes.append("ptr-ptr")
            for lado, outro in ((no.left, no.right), (no.right, no.left)):
                n0 = len(c.acessos)
                self.visitar(lado, c, "R")
                # Lote 5 (800196A4): "(&DAT_x)[i] != -1" com DAT_x undefinedN só faz sentido lido COM sinal
                # (lido sem sinal, a comparação nunca muda): a leitura passa a exigir S8/S16.
                k = self.constante(outro)
                nucleo = lado
                while isinstance(nucleo, c_ast.Cast):
                    nucleo = nucleo.expr
                if (op in ("<", ">", "<=", ">=", "==", "!=") and k is not None and k < 0 and len(c.acessos) > n0
                        and isinstance(nucleo, (c_ast.ArrayRef, c_ast.UnaryOp, c_ast.ID))):
                    a = c.acessos[n0]
                    if a[0] == "R" and a[1] in (1, 2) and a[2] is None:
                        c.acessos[n0] = (a[0], a[1], True, a[3], a[4])
                        if a[3] is not None:
                            c.estendidos.add(a[3])
            return
        if isinstance(no, c_ast.Assignment):
            op = no.op
            if op in ("<<=", ">>="):
                c.shift += 1
            if op in ("/=", "%="):
                c.divisoes.append(op[0])
            if op == "*=":
                k = self.constante(no.rvalue)
                if k is not None:
                    c.mult[k & 0xFFFFFFFF] = c.mult.get(k & 0xFFFFFFFF, 0) + 1
            if op in ("+=", "-="):
                t = self.tipo(no.lvalue)
                if t is not None and T.eh_ptr(t):
                    self.ponteiro(c, no.lvalue, no.rvalue, t, op[0])
            self.visitar(no.lvalue, c, "W" if op == "=" else "RW")
            self.visitar(no.rvalue, c, "R")
            lt = self.tipo(no.lvalue)
            if lt is not None and lt[0] == "int" and lt[1] < 4 and isinstance(no.lvalue, c_ast.ID) and no.lvalue.name in self.tipos:
                c.atrib_estreita = True
            return
        if isinstance(no, c_ast.FuncCall):
            if isinstance(no.name, c_ast.ID):
                nome = no.name.name
                if nome == "longjmp":
                    c.longjmp = True
                elif not nome.startswith("__PEDACO_"):
                    c.chamadas.append(nome)
            else:
                alvo = no.name.expr if isinstance(no.name, c_ast.UnaryOp) and no.name.op == "*" else no.name
                c.indiretas += 1
                self.visitar(alvo, c, "R")
            for a in (no.args.exprs if no.args else []):
                self.visitar(a, c, "R")
            return
        if isinstance(no, c_ast.TernaryOp):
            for x in (no.cond, no.iftrue, no.iffalse):
                self.visitar(x, c, "R")
            return
        if isinstance(no, c_ast.ExprList):
            c.virgula = True
            for x in no.exprs:
                self.visitar(x, c, "R")
            return
        for _, filho in no.children():
            self.visitar(filho, c, "R")

    @staticmethod
    def muda_sinal(de, para):
        """Cast para int/uint de 4 bytes que muda o valor: int<->uint, ou valor curto COM sinal -> uint."""
        if de is None or de[0] != "int" or para[0] != "int" or para[1] != 4 or de[2] is None or para[2] is None:
            return False
        if de[1] == 4:
            return de[2] != para[2]
        return de[2] and not para[2]

    def acesso(self, c, modo, t, end, no):
        w = self.largura(t)
        sinal = t[2] if t is not None and t[0] == "int" else None
        linha = no.coord.line - self.linhas_preludio if no.coord else None
        if "R" in modo:
            c.acessos.append(("R", w, sinal, end, linha))
        if "W" in modo:
            c.acessos.append(("W", w, None, end, linha))

    @staticmethod
    def nome_base(base):
        while isinstance(base, (c_ast.Cast, c_ast.UnaryOp)) and not isinstance(base, c_ast.ID):
            base = base.expr
        return base.name if isinstance(base, c_ast.ID) else "?"

    def ponteiro(self, c, base, indice, tbase, op):
        """Aritmética de ponteiro: guarda o deslocamento constante esperado ou a escala do índice."""
        e = self.escala(tbase)
        if self.base_constante(base):
            if e is None and self.constante(indice) is None:
                c.indice_sem_escala.add(self.nome_base(base))
            return
        k = self.constante(indice)
        sinal = -1 if op == "-" else 1
        if k is not None:
            if k == 0:
                return
            if e is None:
                c.desl_sem_escala.append((sinal * k, base.name if isinstance(base, c_ast.ID) else "?"))
            else:
                c.desl.append(s32(sinal * k * e))
        else:
            if e is None:
                c.indice_sem_escala.add(self.nome_base(base))
            elif e > 1:
                c.escalas[e] = c.escalas.get(e, 0) + 1


class Caracteristicas:
    def __init__(self):
        self.acessos = []          # (R/W, largura|None, sinal|None, endereço_fixo|None, linha_c)
        self.desl = []             # deslocamentos constantes de ponteiro esperados (bytes)
        self.desl_sem_escala = []  # índice constante de global usado como ponteiro sem tipo de elemento
        self.escalas = {}          # escala -> quantidade de índices variáveis
        self.indice_sem_escala = set()   # globais sem tipo de elemento indexados por variável
        self.mult = {}             # constante -> quantidade de "* constante" explícitos
        self.rel = ()   # operadores de comparação de ordem (<, >, <=, >=), ordenados
        self.shift = 0
        self.divisoes = []
        self.chamadas = []
        self.indiretas = 0
        self.longjmp = False
        self.virgula = False
        self.casts_estreitos = 0
        self.estendidos = set()        # endereços fixos lidos com 1/2 bytes e alargados por cast no C
        self.casts_estreitos_opc = 0   # cast estreito logo depois de leitura (o C# pode ler mais estreito)
        self.casts_sinal = 0
        self.atrib_estreita = False


# ============================================================================ lado C#
def tirar_comentarios(texto):
    """Troca comentários por espaços (mantém as quebras de linha para contar linhas)."""
    saida = []
    i, n = 0, len(texto)
    while i < n:
        if texto.startswith("//", i):
            j = texto.find("\n", i)
            j = n if j < 0 else j
            saida.append(" " * (j - i))
            i = j
        elif texto.startswith("/*", i):
            j = texto.find("*/", i + 2)
            j = n if j < 0 else j + 2
            saida.append(re.sub(r"[^\n]", " ", texto[i:j]))
            i = j
        elif texto[i] == '"':
            j = i + 1
            while j < n and texto[j] != '"':
                j += 2 if texto[j] == "\\" else 1
            saida.append(texto[i:j + 1])
            i = j + 1
        else:
            saida.append(texto[i])
            i += 1
    return "".join(saida)


def fechar(texto, i, abre="(", fecha=")"):
    """i aponta para 'abre'; devolve o índice logo depois do 'fecha' correspondente."""
    n = 0
    while i < len(texto):
        if texto[i] == abre:
            n += 1
        elif texto[i] == fecha:
            n -= 1
            if n == 0:
                return i + 1
        i += 1
    return i


def ate_ponto_e_virgula(texto, i):
    n = 0
    while i < len(texto):
        ch = texto[i]
        if ch in "([":
            n += 1
        elif ch in ")]":
            n -= 1
        elif ch == ";" and n == 0:
            return i
        i += 1
    return i


class LadoCS:
    def __init__(self, caminho):
        self.caminho = caminho
        self.original = open(caminho, encoding="utf-8-sig").read()
        self.revisar = [(i + 1, l.strip()) for i, l in enumerate(self.original.splitlines()) if l.lstrip().startswith("#error")]
        sem = "\n".join("" if l.lstrip().startswith("#") else l for l in self.original.splitlines())
        self.texto = tirar_comentarios(sem)
        m = re.search(r"public static \w+ \w+\([^)]*\)\s*\{", self.texto)
        if not m:
            raise SystemExit(f"Não achei o método em {caminho}")
        ini = m.end() - 1
        fim = fechar(self.texto, ini, "{", "}")
        self.ini_corpo = ini
        self.corpo = self.texto[ini + 1:fim - 1]
        self.declarados = {}
        self.comandos = self.segmentar()

    def linha(self, pos):
        return self.texto.count("\n", 0, self.ini_corpo + 1 + pos) + 1

    def segmentar(self):
        t = self.corpo
        cmds = []
        i, n = 0, len(t)
        re_id = re.compile(r"[A-Za-z_]\w*")
        while i < n:
            ch = t[i]
            if ch.isspace() or ch in "{}":
                i += 1
                continue
            m = re_id.match(t, i)
            palavra = m.group(0) if m else ""
            j = m.end() if m else i
            k = j
            while k < n and t[k].isspace():
                k += 1
            if palavra in ("if", "while", "for", "switch") and k < n and t[k] == "(":
                fim = fechar(t, k)
                cond = t[k + 1:fim - 1]
                tipo = palavra
                if palavra == "while":
                    q = fim
                    while q < n and t[q].isspace():
                        q += 1
                    if q < n and t[q] == ";":
                        tipo = "dowhile"
                        fim = q + 1
                cmds.append((tipo, cond, self.linha(i)))
                i = fim
                continue
            if palavra == "else":
                i = j
                continue
            if palavra == "do":
                cmds.append(("do", "", self.linha(i)))
                i = j
                continue
            if palavra in ("case", "default"):
                q = j
                while q < n and t[q] != ":":
                    q += 1
                cmds.append(("case", t[j:q], self.linha(i)))
                i = q + 1
                continue
            if palavra and k < n and t[k] == ":" and not t.startswith("::", k) and palavra not in ("goto", "return"):
                cmds.append(("label", palavra, self.linha(i)))
                i = k + 1
                continue
            fim = ate_ponto_e_virgula(t, i)
            texto = t[i:fim].strip()
            linha = self.linha(i)
            i = fim + 1
            if palavra == "goto":
                resto = texto[4:].strip()
                cmds.append(("goto_case" if resto.startswith(("case", "default")) else "goto", resto, linha))
            elif palavra == "return":
                cmds.append(("return", texto[6:].strip(), linha))
            elif palavra in ("break", "continue"):
                cmds.append((palavra, "", linha))
            elif palavra == "throw":
                cmds.append(("throw", texto, linha))
            elif palavra == "using":
                continue
            else:
                md = re.match(r"^(%s)\s+(\w+)\s*(=\s*(.*))?$" % "|".join(TIPOS_CS + ("var",)), texto, re.S)
                if md:
                    self.declarados[md.group(2)] = md.group(1)
                    if md.group(3):
                        cmds.append(("expr", md.group(2) + " = " + md.group(4), linha))
                    continue
                if texto.startswith("_ ="):
                    texto = texto[3:].strip()
                cmds.append(("expr", texto, linha))
        return cmds

    @staticmethod
    def caracteristicas(texto, enderecos_cs):
        c = Caracteristicas()
        reinterpretados = 0
        for m in RE_ACESSO.finditer(texto):
            nome = m.group(1)
            # "(short)(U16(x))": cast da mesma largura logo antes da leitura = leitura com o sinal do cast
            mc = re.search(r"\((sbyte|byte|short|ushort)\)\s*(\(*)\s*$", texto[:m.start()])
            cast_mesma = None
            if mc:
                # o cast vale só se o operando dele é exatamente a leitura: "(short)((U16(x)))"
                k = len(mc.group(2))
                depois = texto[fechar(texto, m.end() - 1):]
                if not re.match(r"^\s*" + r"\)\s*" * k, depois):
                    mc = None
            if mc and nome in LEITURAS:
                wc = {"sbyte": 1, "byte": 1, "short": 2, "ushort": 2}[mc.group(1)]
                if wc == LEITURAS[nome][0]:
                    cast_mesma = mc.group(1) in ("sbyte", "short")
                    reinterpretados += 1
            abre = m.end() - 1
            fim = fechar(texto, abre)
            dentro = texto[abre + 1:fim - 1]
            # primeiro argumento
            n, q = 0, 0
            while q < len(dentro):
                if dentro[q] in "([":
                    n += 1
                elif dentro[q] in ")]":
                    n -= 1
                elif dentro[q] == "," and n == 0:
                    break
                q += 1
            arg = dentro[:q].strip()
            end = None
            ma = re.fullmatch(r"\(?\s*(0x[0-9A-Fa-f]+)u?\s*\)?", arg)
            if ma:
                end = int(ma.group(1), 16)
            me = re.fullmatch(r"Enderecos\.(\w+)", arg)
            if me and me.group(1) in enderecos_cs:
                end = enderecos_cs[me.group(1)]
            if nome in LEITURAS:
                w, s = LEITURAS[nome]
                c.acessos.append(("R", w, s if cast_mesma is None else cast_mesma, end, None))
            else:
                c.acessos.append(("W", ESCRITAS[nome], None, end, None))
        # deslocamentos constantes: "± a * b" (numéricos) e "± a"
        consumido = texto
        for m in re.finditer(r"([+-])\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\s*\*\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\b", texto):
            v = numero(m.group(2)) * numero(m.group(3))
            c.desl.append(s32(v if m.group(1) == "+" else -v))
        consumido = re.sub(r"([+-])\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\s*\*\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\b", " ", texto)
        for m in re.finditer(r"(?<![+\-*/%&|^<>=!(,?:])\s*([+-])\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\b(?!\s*\*)", consumido):
            v = numero(m.group(2))
            c.desl.append(s32(v if m.group(1) == "+" else -v))
        for m in re.finditer(r"\*\s*(-?)\s*(0x[0-9A-Fa-f]+|\d+)[uUlL]*\b", texto):
            v = (-numero(m.group(2)) if m.group(1) else numero(m.group(2))) & 0xFFFFFFFF
            c.mult[v] = c.mult.get(v, 0) + 1
        sem_shift = texto.replace("<<", " ").replace(">>", " ").replace("=>", " ")
        c.rel = tuple(sorted(re.findall(r"<=|>=|<|>", sem_shift)))
        c.shift = len(re.findall(r"<<|>>", texto))
        c.divisoes = re.findall(r"(?<![/*])[/%](?![/*=])", texto)
        for m in re.finditer(r"(?<![\w.])([A-Za-z_]\w*)\s*\(", texto):
            if m.group(1) not in NAO_CHAMADAS_CS:
                c.chamadas.append(m.group(1))
        c.indiretas = len(re.findall(r"\bDespacho\.Chamar\s*\(", texto))
        c.longjmp = "SaltoLongoException" in texto
        # casts estreitos que não são de literal
        c.casts_estreitos = len(re.findall(r"\((?:%s)\)\s*(?!-?(?:0x[0-9A-Fa-f]+|\d+)\b)" % "|".join(CAST_ESTREITO_CS), texto)) - reinterpretados
        c.casts_sinal = len(re.findall(r"\((?:int|uint)\)", texto))
        return c


# ============================================================================ conferência
class Conferencia:
    def __init__(self, endereco, caminho_cs=None):
        self.endereco = endereco
        self.tr = T.Tradutor(endereco)
        self.c = LadoC(self.tr)
        fila = self.tr.fila
        if caminho_cs is None:
            if not fila or not fila.get("arquivo_cs"):
                raise SystemExit(f"0x{endereco:08X}: sem arquivo_cs na fila")
            caminho_cs = os.path.join(T.FF1, fila["arquivo_cs"].replace("/", os.sep))
        self.cs = LadoCS(caminho_cs)
        self.achados = []
        abs_, self.deslocs_asm = self.tr.acessos_asm
        self.acessos_asm = abs_

    def add(self, nivel, regra, msg, lc=None, lcs=None):
        self.achados.append(Achado(nivel, regra, msg, lc, lcs))

    # ---------------- comandos do C, achatados na ordem do texto
    def achatar_c(self):
        lista = []
        prel = T.LINHAS_PRELUDIO

        def ln(no):
            return no.coord.line - prel if no is not None and no.coord else None

        def vai(no):
            if no is None:
                return
            if isinstance(no, c_ast.Compound):
                for it in no.block_items or []:
                    vai(it)
            elif isinstance(no, c_ast.Decl):
                if no.init is not None:
                    lista.append(("expr", [no.init], ln(no)))
            elif isinstance(no, c_ast.If):
                corpo = no.iftrue.block_items if isinstance(no.iftrue, c_ast.Compound) else [no.iftrue]
                corpo = corpo or []
                if corpo and isinstance(corpo[-1], c_ast.Goto):
                    lista.append(("if", [no.cond], ln(no), "if-goto"))
                elif corpo and isinstance(corpo[0], c_ast.Label):
                    lista.append(("if", [no.cond], ln(no), "if-rotulo"))
                else:
                    lista.append(("if", [no.cond], ln(no)))
                vai(no.iftrue)
                vai(no.iffalse)
            elif isinstance(no, c_ast.While):
                lista.append(("while", [no.cond], ln(no)))
                vai(no.stmt)
            elif isinstance(no, c_ast.DoWhile):
                lista.append(("do", [], ln(no)))
                vai(no.stmt)
                lista.append(("dowhile", [no.cond], ln(no.cond)))
            elif isinstance(no, c_ast.For):
                lista.append(("for", [no.init, no.cond, no.next], ln(no)))
                vai(no.stmt)
            elif isinstance(no, c_ast.Switch):
                lista.append(("switch", [no.cond], ln(no)))
                vai(no.stmt)
            elif isinstance(no, (c_ast.Case, c_ast.Default)):
                lista.append(("case", [], ln(no)))
                for s in no.stmts or []:
                    vai(s)
            elif isinstance(no, c_ast.Return):
                lista.append(("return", [no.expr], ln(no)))
            elif isinstance(no, c_ast.Goto):
                lista.append(("goto", [], ln(no)))
            elif isinstance(no, c_ast.Label):
                lista.append(("label", [], ln(no)))
                vai(no.stmt)
            elif isinstance(no, c_ast.Break):
                lista.append(("break", [], ln(no)))
            elif isinstance(no, c_ast.Continue):
                lista.append(("continue", [], ln(no)))
            elif isinstance(no, c_ast.EmptyStatement):
                pass
            else:
                tem_longjmp = []

                class V(c_ast.NodeVisitor):
                    def visit_FuncCall(s, n):
                        if isinstance(n.name, c_ast.ID) and n.name.name == "longjmp":
                            tem_longjmp.append(1)
                        s.generic_visit(n)
                V().visit(no)
                lista.append(("throw" if tem_longjmp else "expr", [no], ln(no)))
        vai(self.tr.f.ast.body)
        return lista

    # ---------------- regras
    def conferir(self):
        for linha, txt in self.cs.revisar:
            self.add("ERRO", "revisar", f"linha #error pendente: {txt}", None, linha)
        cmds_c = self.achatar_c()
        cmds_cs = self.cs.comandos
        tem_virgula = virgulas(self.tr.f.ast.body)
        # larguras que o próprio C dá a cada endereço fixo (acesso tipado, largura atribuída, cabeçalho):
        # só nelas vale aceitar acessos menores do assembly que cobrem o intervalo (o Ghidra junta dois sh)
        self.tr.inferir_globais()
        self.c_larguras = {}
        self.c_sinais = {}
        self.c_estendidos = set()
        for x in cmds_c:
            car = self.c.caracteristicas(x[1])
            self.c_estendidos |= car.estendidos
            for a in car.acessos:
                if a[3] is not None and a[0] == "R":
                    self.c_sinais.setdefault(a[3], set()).add(a[2])
                if a[3] is not None:
                    ws = self.c_larguras.setdefault(a[3], set())
                    if isinstance(a[1], int):
                        ws.add(a[1])
                    if self.tr.largura_c.get(a[3]):
                        ws.add(self.tr.largura_c[a[3]])
                    if self.tr.f.globais.get(a[3], (None, None))[1]:
                        ws.add(self.tr.f.globais[a[3]][1])
        self.regra_controle(cmds_c, cmds_cs, tem_virgula)
        self.regra_quadro()
        self.regra_despacho()
        self.regra_enderecos_fixos()
        self.regra_alinhado(cmds_c, cmds_cs)
        self.regra_divisao()
        for aviso in self.tr.f.avisos_ghidra:
            self.add("INFO", "ghidra", f"aviso do Ghidra: {aviso.strip()}")
        return self.achados

    def tem(self, classe):
        achou = []

        class V(c_ast.NodeVisitor):
            def generic_visit(s, n):
                if isinstance(n, classe):
                    achou.append(n)
                for _, f in n.children():
                    s.visit(f)
        V().visit(self.tr.f.ast.body)
        return achou

    def contar(self, cmds, tipo):
        return sum(1 for c in cmds if c[0] == tipo)

    def regra_controle(self, cmds_c, cmds_cs, tem_virgula):
        cont_c = {k: self.contar(cmds_c, k) for k in CONTROLE}
        cont_cs = {k: self.contar(cmds_cs, k) for k in CONTROLE}
        cont_c["while"] = self.contar(cmds_c, "while") + self.contar(cmds_c, "dowhile") - self.contar(cmds_c, "do")
        cont_cs["while"] = self.contar(cmds_cs, "while") + self.contar(cmds_cs, "dowhile") - self.contar(cmds_cs, "do")
        bools = [n for n, t in self.cs.declarados.items() if t == "bool" and n not in self.c.tipos]
        goto_trocado = cont_cs["goto"] < cont_c["goto"] and bools
        self.goto_trocado = bool(goto_trocado)
        self.tolerancia = bool(tem_virgula) or bool(goto_trocado)
        for k in CONTROLE:
            a, b = cont_c[k], cont_cs[k]
            if a == b:
                continue
            if k == "if" and (goto_trocado or (tem_virgula and a <= b <= a + len(tem_virgula))):
                motivo = "operador vírgula" if tem_virgula else f"goto para dentro de bloco trocado por bool ({', '.join(bools)})"
                self.add("INFO", "controle", f"'if': C tem {a}, C# tem {b} (tolerado: {motivo}; doc 03)")
                continue
            if k == "goto" and goto_trocado:
                self.add("INFO", "controle", f"'goto': C tem {a}, C# tem {b} (tolerado: trocado por bool {', '.join(bools)})")
                continue
            self.add("ERRO", "controle", f"quantidade de '{k}': C tem {a}, C# tem {b}")
        if self.contar(cmds_c, "throw") != self.contar(cmds_cs, "throw"):
            self.add("ERRO", "controle", f"longjmp: C tem {self.contar(cmds_c, 'throw')}, C# tem "
                                         f"{self.contar(cmds_cs, 'throw')} 'throw new SaltoLongoException'")
        lab_c, lab_cs = self.contar(cmds_c, "label"), self.contar(cmds_cs, "label")
        if lab_c != lab_cs and not goto_trocado:
            self.add("AVISO", "controle", f"rótulos: C tem {lab_c}, C# tem {lab_cs}")

    def regra_quadro(self):
        precisa = sorted(self.tr.quadro)
        codigo = self.cs.corpo
        if precisa:
            if not re.search(r"\bnew\s+Quadro\s*\(", codigo):
                self.add("ERRO", "quadro", f"locais com endereço/array sem Quadro: {', '.join(precisa)}")
            for nome in precisa:
                if re.search(r"\b%s\b" % re.escape(nome), codigo):
                    self.add("ERRO", "quadro", f"{nome} (array ou &{nome} no C) aparece como variável C#: deve ficar no Quadro")
        if re.search(r"(?<![&\w)\]\s])\s*&\s*[A-Za-z_]", codigo) and re.search(r"[=(,]\s*&\s*[A-Za-z_]", codigo):
            self.add("ERRO", "quadro", "operador & (endereço) no C#: use Quadro")
        for nome in self.tr.params:
            if nome[0] in [n.expr.name for n in self.tem(c_ast.UnaryOp) if n.op == "&" and isinstance(n.expr, c_ast.ID)]:
                self.add("AVISO", "quadro", f"&{nome[0]}: endereço de parâmetro (precisa de cópia no Quadro)")

    def regra_despacho(self):
        ind_c = [n for n in self.tem(c_ast.FuncCall) if not isinstance(n.name, c_ast.ID)]
        ind_cs = len(re.findall(r"\bDespacho\.Chamar\s*\(", self.cs.corpo))
        if len(ind_c) != ind_cs:
            self.add("ERRO", "despacho", f"chamadas por ponteiro (code *): C tem {len(ind_c)}, C# tem {ind_cs} Despacho.Chamar")
        # Lote 5 (8001A3F8): registradores aN que o assembly escreve além dos argumentos que o C mostra podem
        # chegar ao jalr (a função chamada lê). Mips.Chamar só preenche os registradores passados.
        escritos = T.registradores_a_escritos(getattr(self.tr, "asm_lista", []))
        args_cs = []
        for m in re.finditer(r"\bDespacho\.Chamar\s*\(", self.cs.corpo):
            dentro = self.cs.corpo[m.end():fechar(self.cs.corpo, m.end() - 1) - 1]
            n, prof = 0, 0
            for ch in dentro:
                prof += ch in "(["
                prof -= ch in ")]"
                n += ch == "," and prof == 0
            args_cs.append(n)   # vírgulas = argumentos depois do endereço
        for i, no in enumerate(ind_c):
            n_c = len(no.args.exprs) if no.args else 0
            faltam = sorted(k for k in escritos if k >= n_c)
            if faltam and i < len(args_cs) and args_cs[i] <= max(faltam):
                self.add("AVISO", "despacho", f"chamada por ponteiro com {n_c} argumento(s) no C, mas o assembly escreve "
                         f"{', '.join('a%d' % k for k in faltam)}: se chega ao jalr, passe como argumento (desmontar.py)",
                         no.coord.line - T.LINHAS_PRELUDIO if no.coord else None)

    def asm_larguras(self, end, direcao):
        s = self.acessos_asm.get(end) or self.acessos_asm.get((end & 0x1FFFFFFF) | 0x80000000) or set()
        return {(x[0], x[1]) for x in s if (x[2] == (direcao == "W"))}

    def asm_cobre(self, end, w, direcao):
        """O assembly acessa [end, end+w) inteiro com acessos menores na mesma direção? (o Ghidra junta)"""
        bytes_ = set()
        for e2 in range(end - 3, end + w):
            for (w2, _) in self.asm_larguras(e2, direcao):
                if e2 >= end and e2 + w2 <= end + w:
                    bytes_.update(range(e2, e2 + w2))
        return bytes_ == set(range(end, end + w))

    def regra_enderecos_fixos(self):
        vistos = set()
        for tipo, txt, linha in self.cs.comandos:
            for a in LadoCS.caracteristicas(txt, self.tr.enderecos_cs).acessos:
                d, w, s, end, _ = a
                if end is None or (d, w, s, end) in vistos:
                    continue
                vistos.add((d, w, s, end))
                asm = self.asm_larguras(end, d)
                info = self.tr.f.globais.get(end, (None, None))
                if asm:
                    larguras = {x[0] for x in asm}
                    if w not in larguras and not (self.asm_cobre(end, w, d) and w in self.c_larguras.get(end, ())):
                        self.add("ERRO", "largura", f"{'escrita' if d == 'W' else 'leitura'} de {w} byte(s) em "
                                 f"0x{end:08X}; o assembly usa {sorted(larguras)}", None, linha)
                    elif d == "R" and w < 4:
                        sinais = {x[1] for x in asm if x[0] == w}
                        if sinais and s not in sinais:
                            # Se o C não diz o sinal (undefinedN), vale o assembly: ERRO. Se o C diz e o C# segue o
                            # C, o compilador pode ter usado lhu/lb porque só os bits baixos importam: AVISO.
                            nivel = "ERRO" if (end in self.c_estendidos and not (self.c_sinais.get(end, set()) - {None})) else "AVISO"
                            self.add(nivel, "sinal", f"leitura {'S' if s else 'U'}{w * 8} em 0x{end:08X}; o assembly "
                                     f"usa {'lh/lb (com sinal)' if True in sinais else 'lhu/lbu (sem sinal)'} (o valor é "
                                     "usado só nos bits baixos?)", None, linha)
                elif info[1] and info[1] != w and not (info[0] or "").startswith("dentro"):
                    outro = self.asm_larguras(end, "R" if d == "W" else "W")
                    if outro and w in {x[0] for x in outro}:
                        continue
                    self.add("AVISO", "largura", f"{'escrita' if d == 'W' else 'leitura'} de {w} byte(s) em 0x{end:08X}; "
                             f"o cabeçalho diz {info[0]} ({info[1]} bytes) e o assembly não acessa esse endereço "
                             f"direto (confira com desmontar.py --acessos)", None, linha)

    def regra_divisao(self):
        divs = [n for n in self.tem(c_ast.BinaryOp) if n.op in ("/", "%")]
        divs += [n for n in self.tem(c_ast.Assignment) if n.op in ("/=", "%=")]
        for n in divs:
            self.add("LER", "divisão", "divisão/resto: confira divisor 0 e int.MinValue / -1 (05_TRADUTOR, seção 8)",
                     n.coord.line - T.LINHAS_PRELUDIO if n.coord else None)
        lista = T.desmontar.listar(self.endereco, self.tr.tam_idx.get(self.endereco, 0) or 0)
        n_asm = sum(1 for x in lista if x[1].split()[0] in ("div", "divu"))
        if n_asm and not divs:
            self.add("AVISO", "divisão", f"o assembly tem {n_asm} div/divu mas o C não mostra '/' ou '%' (o Ghidra "
                                         "trocou por multiplicação? confira)")

    # ---------------- comando a comando
    # chaves de alinhamento: tipo do comando + destino da atribuição / função chamada
    def chave_c(self, cmd):
        tipo, nos = cmd[0], cmd[1]
        for no in nos:
            if no is not None and virgulas(no):
                return "virgula"
        if tipo == "if" and self.goto_trocado and len(cmd) > 3:
            # goto para dentro de bloco trocado por bool: estes if não têm par um a um no C#
            return cmd[3]
        if tipo != "expr" or not nos:
            return tipo
        no = nos[0]
        if isinstance(no, c_ast.Assignment):
            lv = no.lvalue
            if isinstance(lv, c_ast.ID) and lv.name in self.c.tipos and lv.name not in self.tr.quadro:
                return "expr:" + lv.name
            return "expr:mem"
        if isinstance(no, c_ast.UnaryOp) and no.op in ("p++", "p--", "++", "--") and isinstance(no.expr, c_ast.ID):
            return "expr:" + no.expr.name
        if isinstance(no, c_ast.FuncCall):
            if isinstance(no.name, c_ast.ID):
                return "expr:call:" + self.tr.nome_cs_da_chamada(no.name.name)
            return "expr:call:Despacho.Chamar"
        return "expr"

    def chave_cs(self, cmd):
        tipo, txt, _ = cmd
        if tipo != "expr":
            return tipo
        m = re.match(r"^([A-Za-z_]\w*)\s*(?:[+\-*/%&|^]|<<|>>)?=(?!=)", txt) or re.match(r"^([A-Za-z_]\w*)\s*(?:\+\+|--)", txt)
        if m:
            return "expr:" + m.group(1)
        if re.match(r"^W(8|16|32)\s*\(", txt):
            return "expr:mem"
        m = re.match(r"^([A-Za-z_][\w.]*)\s*\(", txt)
        if m:
            return "expr:call:" + m.group(1)
        return "expr"

    @staticmethod
    def tem_em(no, classe):
        if isinstance(no, classe):
            return True
        return any(Conferencia.tem_em(f, classe) for _, f in no.children())

    def regra_alinhado(self, cmds_c, cmds_cs):
        ignorar = ("break", "goto_case")
        cc = [x for x in cmds_c if x[0] not in ignorar]
        cs = [x for x in cmds_cs if x[0] not in ignorar]
        self.sem_escala = []
        self.sem_escala_var = {}
        if self.goto_trocado:
            # goto para dentro de bloco trocado por bool (lote 5, 8001F230): a reescrita pode mudar a ordem
            # dos blocos rotulados; o par um a um não vale. A função inteira é conferida pelos totais.
            self.add("INFO", "alinhamento", "goto trocado por bool: a função inteira é conferida pelos totais")
            self.comparar(cc, cs, True)
        else:
            self.alinhar_e_comparar(cc, cs)
        self.regra_sem_escala()
        if self.sem_escala_var:
            lc, lcs = next(iter(self.sem_escala_var.values()))
            self.add("AVISO", "escala", f"índice variável sobre global sem tipo de elemento ({', '.join(sorted(self.sem_escala_var))}: "
                     "fora do cabeçalho ou usado como ponteiro): a escala do C# não pode ser conferida; confira no "
                     "assembly (desmontar.py)", lc, lcs)

    def alinhar_e_comparar(self, cc, cs):
        sm = difflib.SequenceMatcher(None, [self.chave_c(x) for x in cc], [self.chave_cs(x) for x in cs], autojunk=False)
        for op, i1, i2, j1, j2 in sm.get_opcodes():
            if op == "equal":
                for a, b in zip(cc[i1:i2], cs[j1:j2]):
                    self.comparar([a], [b], False)
            else:
                lc = cc[i1][2] if i1 < len(cc) else None
                lcs = cs[j1][2] if j1 < len(cs) else None
                descr = (", ".join(f"{x[0]}@{x[2]}" for x in cc[i1:i2]) or "nada") + "  x  C#: " + \
                    (", ".join(f"{x[0]}@{x[2]}" for x in cs[j1:j2]) or "nada")
                self.add("INFO", "alinhamento", f"trecho sem par um a um (conferido pelos totais): C: {descr}", lc, lcs)
                tolerado = any(self.chave_c(x) in ("virgula", "if-goto", "if-rotulo") or
                               (self.goto_trocado and x[0] in ("goto", "label")) for x in cc[i1:i2])
                self.comparar(cc[i1:i2], cs[j1:j2], tolerado)

    def regra_sem_escala(self):
        """Global usado como ponteiro sem tipo de elemento: a escala escolhida no C# tem de ser a mesma em
        todos os índices constantes do MESMO global e confirmada por algum deslocamento do assembly."""
        por_base = {}
        for item in self.sem_escala:
            por_base.setdefault(item[4], []).append(item)
        for base, itens in por_base.items():
            possiveis = {1, 2, 4}
            for item in itens:
                possiveis &= item[1]
            if not possiveis:
                ruins = [f"{k}->{sorted(e)}" for k, e, _, _, _ in itens if max(e) != max(max(x[1]) for x in itens)]
                self.add("ERRO", "escala", f"{base} usado como ponteiro: os índices constantes usam escalas diferentes "
                         f"no C# (índice->escalas possíveis: {', '.join(ruins) or '?'}); falta '* N'?", itens[0][2], itens[0][3])
                continue
            if self.deslocs_asm and not any(k * e in self.deslocs_asm for e in possiveis for k, _, _, _, _ in itens):
                self.add("AVISO", "escala", f"{base} usado como ponteiro: escala {sorted(possiveis)} sem nenhum "
                         "deslocamento correspondente no assembly", itens[0][2], itens[0][3])

    def comparar(self, cmds_c, cmds_cs, regiao):
        """Compara um comando do C com um do C# (ou, em 'regiao', os totais de um trecho)."""
        nos = [n for x in cmds_c for n in x[1]]
        txt = "\n".join(t for _, t, _ in cmds_cs)
        lc = cmds_c[0][2] if cmds_c else None
        lcs = cmds_cs[0][2] if cmds_cs else None
        fc = self.c.caracteristicas(nos)
        fs = LadoCS.caracteristicas(txt, self.tr.enderecos_cs)
        n0 = len(self.achados)
        self.comparar_caracteristicas(fc, fs, lc, lcs)
        if regiao:
            # trecho reescrito à mão por causa de um caso documentado (vírgula / goto -> bool): leia
            for a in self.achados[n0:]:
                if a.nivel == "ERRO" and not getattr(a, "firme", False):
                    a.nivel = "AVISO"
                    a.msg += " (trecho reescrito: operador vírgula / goto)"

    def comparar_caracteristicas(self, fc, fs, lc, lcs):
        self.comparar_acessos(fc, fs, lc, lcs)
        # escala de ponteiro: deslocamentos constantes
        sobra = list(fs.desl)
        for d in fc.desl:
            if d in sobra:
                sobra.remove(d)
            else:
                self.add("ERRO", "escala", f"deslocamento de ponteiro {d:+#x} ({d:+d} bytes) do C não aparece no C# "
                         f"(falta a escala '* N'?)", lc, lcs)
        for k, base in fc.desl_sem_escala:
            escalas = {e for e in (1, 2, 4) if s32(k * e) in sobra}
            if not escalas:
                self.add("ERRO", "escala", f"índice constante {k} de global usado como ponteiro: nenhum dos "
                         f"deslocamentos {[k * e for e in (1, 2, 4)]} aparece no C#", lc, lcs)
            else:
                self.sem_escala.append((k, escalas, lc, lcs, base))
                sobra.remove(s32(k * max(escalas)))
        # escala de ponteiro: índices variáveis ("* N" no C# para cada índice e cada "* N" do C)
        for e, n in fc.escalas.items():
            esperado = n + fc.mult.get(e, 0)
            if fs.mult.get(e, 0) < esperado:
                self.add("ERRO", "escala", f"índice variável de ponteiro com elemento de {e} bytes: o C# tem "
                         f"{fs.mult.get(e, 0)} '* {e}', esperado pelo menos {esperado}", lc, lcs)
        for k, n in fc.mult.items():
            if k not in fc.escalas and fs.mult.get(k, 0) < n:
                self.add("ERRO", "aritmética", f"'* {k:#x}' aparece {n}x no C e {fs.mult.get(k, 0)}x no C#", lc, lcs)
        for nome in fc.indice_sem_escala:
            self.sem_escala_var.setdefault(nome, (lc, lcs))
        # chamadas
        for nome in set(fc.chamadas):
            alt = {nome, self.tr.nome_cs_da_chamada(nome)}
            n_cs = sum(1 for x in fs.chamadas if x in alt)
            if n_cs != fc.chamadas.count(nome):
                self.add("ERRO", "chamada", f"{nome}(): C chama {fc.chamadas.count(nome)}x, C# {n_cs}x", lc, lcs)
        if fc.indiretas != fs.indiretas:
            self.add("ERRO", "despacho", f"chamada por ponteiro: C {fc.indiretas}, C# {fs.indiretas} Despacho.Chamar", lc, lcs)
        if fc.longjmp != fs.longjmp:
            self.add("ERRO", "controle", "longjmp do C sem 'throw new SaltoLongoException' no mesmo comando", lc, lcs)
        # operadores
        if fc.rel != fs.rel:
            self.add("ERRO", "operador", f"comparações: C tem {list(fc.rel)}, C# tem {list(fs.rel)}", lc, lcs)
        if fc.shift != fs.shift:
            self.add("ERRO", "operador", f"deslocamentos de bits (<<, >>): C tem {fc.shift}, C# tem {fs.shift}", lc, lcs)
        div_cs = [d for d in fs.divisoes]
        if len(div_cs) > len(fc.divisoes):
            self.add("AVISO", "divisão", f"o C# tem {len(div_cs)} '/' ou '%', o C tem {len(fc.divisoes)}", lc, lcs)
        # casts que mudam o valor
        permitidos = fc.casts_estreitos + fc.casts_estreitos_opc + (1 if fc.atrib_estreita else 0) + sum(
            1 for a in fs.acessos if a[0] == "W" and a[1] in (1, 2))
        if fs.casts_estreitos > permitidos:
            self.add("AVISO", "cast", f"o C# tem {fs.casts_estreitos} cast(s) para byte/short/ushort/sbyte; o C "
                     f"justifica {permitidos}", lc, lcs)
        if fs.casts_estreitos < fc.casts_estreitos:
            self.add("AVISO", "cast", f"o C tem {fc.casts_estreitos} cast(s) que estreitam o valor; o C# só "
                     f"{fs.casts_estreitos}", lc, lcs)
        if fs.casts_sinal < fc.casts_sinal:
            self.add("AVISO", "cast", f"o C tem {fc.casts_sinal} cast(s) int<->uint que mudam o sinal; o C# só "
                     f"{fs.casts_sinal} '(int)'/'(uint)'", lc, lcs)

    def comparar_acessos(self, fc, fs, lc, lcs):
        for d in ("R", "W"):
            ac = [a for a in fc.acessos if a[0] == d]
            acs = [a for a in fs.acessos if a[0] == d]
            # 1) mesma largura e mesmo sinal; 2) mesma largura; 3) largura desconhecida no C
            def casa(aw, bw):
                if isinstance(aw, frozenset):
                    return bw in aw
                return aw is not None and aw == bw
            par = []
            em_ordem = False
            mesma_qtd = len(ac) == len(acs)
            # Mesma quantidade e larguras compatíveis na mesma ordem: pareia pela ordem (o C e o C# avaliam
            # da esquerda para a direita, endereço antes do valor), o que mantém a identidade de cada acesso.
            if len(ac) == len(acs) and all(a[1] is None or casa(a[1], b[1]) for a, b in zip(ac, acs)):
                par = list(zip(ac, acs))
                ac, acs = [], []
                em_ordem = True
            for regra in (1, 2, 3):
                for a in list(ac):
                    for b in acs:
                        if regra == 1 and casa(a[1], b[1]) and (d == "W" or a[2] is None or a[2] == b[2]):
                            break
                        if regra == 2 and casa(a[1], b[1]):
                            break
                        if regra == 3 and a[1] is None:
                            break
                    else:
                        continue
                    ac.remove(a)
                    acs.remove(b)
                    par.append((a, b))
            for a, b in par:
                if d == "R" and a[1] in (1, 2) and a[2] is not None and b[2] != a[2]:
                    if b[3] is not None and self.asm_larguras(b[3], "R"):
                        continue   # endereço fixo: a regra de endereços fixos já conferiu o sinal com o assembly
                    self.add("ERRO", "sinal", f"leitura de {a[1]} byte(s): o C lê {'com' if a[2] else 'sem'} sinal, "
                             f"o C# usa {'S' if b[2] else 'U'}{a[1] * 8}", lc, lcs)
                    # pareado pela ordem: o mesmo acesso nos dois lados; vale mesmo num trecho reescrito
                    self.achados[-1].firme = em_ordem
            # sobras: larguras diferentes. Aceita só se o assembly confirmar a largura do C# (endereço fixo).
            for a in list(ac):
                for b in list(acs):
                    if b[3] is not None and (b[1] in {x[0] for x in self.asm_larguras(b[3], d)}
                                             or (self.asm_cobre(b[3], b[1], d) and b[1] in self.c_larguras.get(b[3], ()))):
                        self.add("INFO", "largura", f"{'escrita' if d == 'W' else 'leitura'} em 0x{b[3]:08X}: o C diz "
                                 f"{a[1]} byte(s), o C# usa {b[1]} (confirmado no assembly)", lc, lcs)
                        ac.remove(a)
                        acs.remove(b)
                        break
            nome = "escrita" if d == "W" else "leitura"
            if ac and acs:
                self.add("ERRO", "largura", f"{nome}: o C tem {sorted(str(a[1]) for a in ac)} byte(s), o C# usa "
                         f"{sorted(str(b[1]) for b in acs)}", lc, lcs)
                # mesma quantidade de acessos e larguras diferentes: não é efeito da reescrita (vírgula/goto)
                self.achados[-1].firme = mesma_qtd
            elif ac:
                self.add("ERRO", "acesso", f"{len(ac)} {nome}(s) de memória do C sem par no C# (larguras "
                         f"{sorted(str(a[1]) for a in ac)})", lc, lcs)
            elif acs:
                self.add("ERRO", "acesso", f"{len(acs)} {nome}(s) de memória do C# sem par no C (larguras "
                         f"{sorted(str(b[1]) for b in acs)})", lc, lcs)


# ============================================================================ principal
def feitas():
    with open(T.FILA, encoding="utf-8") as f:
        return [int(r["endereco"], 16) for r in csv.DictReader(f, delimiter="\t") if r["status"] in ("FEITO", "VERIFICADO")]


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = sys.argv[1:]
    detalhes = "--detalhes" in args
    cs = None
    if "--cs" in args:
        cs = args[args.index("--cs") + 1]
    enderecos = [int(a, 16) for a in args if re.fullmatch(r"(0x)?[0-9A-Fa-f]{8}", a)]
    if "--feitas" in args:
        enderecos += feitas()
    if not enderecos:
        print(__doc__)
        sys.exit(2)
    total = {"ERRO": 0, "AVISO": 0, "LER": 0, "INFO": 0}
    com_erro = []
    for e in enderecos:
        conf = Conferencia(e, cs)
        achados = conf.conferir()
        for a in achados:
            total[a.nivel] += 1
        visiveis = [a for a in achados if detalhes or a.nivel != "INFO"]
        n_erro = sum(1 for a in achados if a.nivel == "ERRO")
        estado = "ERRO" if n_erro else ("ATENÇÃO" if visiveis else "OK")
        print(f"0x{e:08X} {conf.tr.f.ast.decl.name}: {estado}")
        ordem = {"ERRO": 0, "AVISO": 1, "LER": 2, "INFO": 3}
        for a in sorted(visiveis, key=lambda x: (ordem[x.nivel], x.linha_cs or 0)):
            print(a.texto())
        if n_erro:
            com_erro.append(e)
    if len(enderecos) > 1:
        print(f"\n{len(enderecos)} função(ões): {total['ERRO']} ERRO, {total['AVISO']} AVISO, {total['LER']} LER, "
              f"{total['INFO']} INFO; com ERRO: {' '.join(f'{x:08X}' for x in com_erro) or 'nenhuma'}")
    sys.exit(1 if com_erro else 0)


if __name__ == "__main__":
    main()
