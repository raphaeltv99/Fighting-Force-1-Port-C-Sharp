"""
traduzir.py — Gera o RASCUNHO em C# de uma função do jogo a partir do C do Ghidra (fase 9).

O rascunho segue o docs/03_TRADUCAO_C_PARA_CSHARP.md: linha por linha, mesma ordem, mesmos nomes.
Ele NÃO substitui a revisão: tudo o que o tradutor não consegue decidir com certeza vira uma linha
    #error REVISAR: <motivo>
no .cs, e o projeto não compila até alguém resolver e apagar a linha. Depois do rascunho, a receita
da fase 9 continua igual (compilar, fila.py conferir, lista de conferência, verificar).

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\traduzir.py" 80011E28            grava no caminho da fila (não sobrescreve)
    python -I "C#FF1\\ferramentas\\traduzir.py" 80011E28 --mostrar  só mostra na tela
    python -I "C#FF1\\ferramentas\\traduzir.py" 80011E28 --saida PASTA   grava em outra pasta (testes)
    python -I "C#FF1\\ferramentas\\traduzir.py" 80011E28 --forcar   sobrescreve o .cs existente

Precisa do pycparser (pip install pycparser) — instalado com autorização do usuário em 2026-11-14.
Decisão, regras e riscos: docs/05_TRADUTOR.md.
"""
import csv
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import desmontar  # noqa: E402  (mesma pasta)
from pycparser import c_ast, c_parser  # noqa: E402

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FF1 = os.path.join(RAIZ, "C#FF1")
REF = os.path.join(FF1, "referencia", "GAME")
INDICE = os.path.join(REF, "_INDEX.tsv")
FILA = os.path.join(FF1, "FILA_DE_FUNCOES.tsv")
SRC = os.path.join(FF1, "src")
ENDERECOS_CS = os.path.join(SRC, "FF1.Game", "Enderecos.cs")

PRELUDIO = """
typedef unsigned char undefined; typedef unsigned char undefined1; typedef unsigned short undefined2;
typedef unsigned int undefined3; typedef unsigned int undefined4; typedef unsigned long long undefined8;
typedef unsigned int uint; typedef unsigned short ushort; typedef unsigned char uchar; typedef unsigned char byte;
typedef unsigned long long ulonglong; typedef long long longlong; typedef int bool; typedef void code;
"""
LINHAS_PRELUDIO = PRELUDIO.count("\n")

# ---------------------------------------------------------------- tipos
# Um tipo é uma tupla:
#   ("int", tamanho, com_sinal)   ("ptr", alvo)   ("void",)   ("code",)   ("bool",)   ("float",)
#   ("array", elemento, quantidade)
INT = ("int", 4, True)
UINT = ("int", 4, False)
BYTE = ("int", 1, False)
BOOL = ("bool",)

NOMES_BASE = {
    "char": ("int", 1, True), "signed char": ("int", 1, True), "unsigned char": BYTE,
    "uchar": BYTE, "byte": BYTE, "undefined": BYTE, "undefined1": BYTE,
    "short": ("int", 2, True), "unsigned short": ("int", 2, False), "ushort": ("int", 2, False),
    "undefined2": ("int", 2, False),
    "int": INT, "signed int": INT, "long": INT, "unsigned int": UINT, "unsigned": UINT, "uint": UINT,
    "undefined4": UINT, "undefined3": UINT, "unsigned long": UINT,
    "longlong": ("int", 8, True), "long long": ("int", 8, True),
    "ulonglong": ("int", 8, False), "undefined8": ("int", 8, False), "unsigned long long": ("int", 8, False),
    "bool": BOOL, "void": ("void",), "code": ("code",), "float": ("float",), "double": ("float",),
}
NOME_CS = {(1, True): "sbyte", (1, False): "byte", (2, True): "short", (2, False): "ushort",
           (4, True): "int", (4, False): "uint", (8, True): "long", (8, False): "ulong"}
LER = {(1, True): "S8", (1, False): "U8", (2, True): "S16", (2, False): "U16", (4, True): "S32", (4, False): "U32"}
ESCREVER = {1: "W8", 2: "W16", 4: "W32"}


def eh_int(t):
    return t[0] == "int"


def eh_ptr(t):
    return t[0] in ("ptr", "array")


def tam(t):
    """Tamanho em bytes (para escala de ponteiro). code/void contam 1, como no Ghidra."""
    if t[0] == "int":
        return t[1]
    if t[0] in ("ptr", "bool", "float"):
        return 4
    if t[0] == "array":
        return tam(t[1]) * t[2]
    return 1


def cs_tipo(t):
    if t[0] == "int":
        return NOME_CS[(t[1], t[2])]
    if t[0] in ("ptr", "array"):
        return "uint"
    if t[0] == "bool":
        return "bool"
    if t[0] == "float":
        return "float"
    return "void"


def descrever_c(t):
    if t[0] == "ptr":
        return descrever_c(t[1]) + "*"
    if t[0] == "int":
        return {v: k for k, v in NOMES_BASE.items() if k in
                ("char", "byte", "short", "ushort", "int", "uint", "longlong", "ulonglong")}.get(t, "int")
    return t[0]


def promover(t):
    """Promoção inteira do C (tipos menores que int viram int)."""
    if t[0] == "bool":
        return INT
    if t[0] == "int" and t[1] < 4:
        return INT
    if eh_ptr(t):
        return UINT
    return t


def conversao_usual(a, b):
    a, b = promover(a), promover(b)
    if a[0] != "int" or b[0] != "int":
        return UINT
    tamanho = max(a[1], b[1])
    if a[1] == b[1]:
        return ("int", tamanho, a[2] and b[2])
    maior = a if a[1] > b[1] else b
    return maior


def implicito_cs(de, para):
    """Existe conversão implícita em C# de 'de' para 'para'? (só inteiros/uint de ponteiro)."""
    if cs_tipo(de) == cs_tipo(para):
        return True
    if de[0] == "bool" or para[0] == "bool":
        return False
    d = ("int", 4, False) if eh_ptr(de) else de
    p = ("int", 4, False) if eh_ptr(para) else para
    if d[0] != "int" or p[0] != "int":
        return False
    if d[2] == p[2]:
        return p[1] >= d[1]
    if not d[2] and p[2]:          # sem sinal -> com sinal maior
        return p[1] > d[1]
    return False                   # com sinal -> sem sinal: nunca


# ---------------------------------------------------------------- dados do projeto
def ler_indice():
    nomes, tamanhos = {}, {}
    with open(INDICE, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            e = int(r["endereco"], 16)
            nomes[e] = r["nome"]
            tamanhos[e] = int(r["tamanho_bytes"])
    return nomes, tamanhos


def ler_fila(endereco):
    with open(FILA, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            if int(r["endereco"], 16) == endereco:
                return r
    return None


def ler_enderecos_cs():
    nomes = {}
    for m in re.finditer(r"public const uint (\w+)\s*=\s*0x([0-9A-Fa-f]+)", open(ENDERECOS_CS, encoding="utf-8").read()):
        nomes[m.group(1)] = int(m.group(2), 16)
    return nomes


RE_METODO = re.compile(r"(?:\[Ps1\(0x([0-9A-Fa-f]+)\)\]\s*(?:\[[^\]]*\]\s*)*)?public static (\w+) (\w+)\(([^)]*)\)")


def ler_assinaturas():
    """Métodos public static de FF1.Game, FF1.Psx e FF1.Runtime (Ghidra*): nome -> [(retorno, [tipos])]
    e endereço [Ps1] -> nome C#."""
    por_nome, por_endereco = {}, {}
    pastas = [os.path.join(SRC, "FF1.Game"), os.path.join(SRC, "FF1.Psx")]
    arquivos = []
    for p in pastas:
        for raiz, _, nomes in os.walk(p):
            if os.sep + "bin" in raiz or os.sep + "obj" in raiz:
                continue
            arquivos += [os.path.join(raiz, n) for n in nomes if n.endswith(".cs")]
    arquivos += [os.path.join(SRC, "FF1.Runtime", n) for n in ("Ghidra.cs", "GhidraGte.cs")]
    for arq in arquivos:
        texto = open(arq, encoding="utf-8-sig").read()
        for m in RE_METODO.finditer(texto):
            end, ret, nome, params = m.groups()
            tipos = []
            for p in [x.strip() for x in params.split(",") if x.strip()]:
                p = p.split("=")[0].strip()
                tipos.append(p.split()[0])
            por_nome.setdefault(nome, []).append((ret, tipos))
            if end:
                por_endereco[int(end, 16)] = nome
    return por_nome, por_endereco


CS_PARA_TIPO = {"sbyte": ("int", 1, True), "byte": BYTE, "short": ("int", 2, True), "ushort": ("int", 2, False),
                "int": INT, "uint": UINT, "long": ("int", 8, True), "ulong": ("int", 8, False),
                "bool": BOOL, "void": ("void",), "float": ("float",)}


# ---------------------------------------------------------------- leitura do .c
class Funcao:
    pass


def ler_c(endereco):
    arquivos = [n for n in os.listdir(REF) if n.upper().startswith(f"{endereco:08X}_") and n.endswith(".c")]
    if not arquivos:
        raise SystemExit(f"Não achei o .c de 0x{endereco:08X} em {REF}")
    caminho = os.path.join(REF, arquivos[0])
    texto = open(caminho, encoding="utf-8").read()
    f = Funcao()
    f.arquivo = arquivos[0]
    f.texto = texto
    f.globais = {}   # endereço -> (nome_tipo, tamanho)
    for m in re.finditer(r"^//\s+0x([0-9A-Fa-f]{8})\s+(.*?)\s*$", texto, re.M):
        e = int(m.group(1), 16)
        resto = m.group(2)
        t = re.match(r"(\S+) \((\d+) bytes\)", resto)
        f.globais[e] = (t.group(1), int(t.group(2))) if t else (None, None)
    m = re.search(r"^// chama: (.*)$", texto, re.M)
    f.chama = [int(x, 16) for x in re.findall(r"[0-9A-Fa-f]{8}", m.group(1))] if m else []
    f.avisos_ghidra = re.findall(r"WARNING: ([^\n*]*)", texto)
    limpo = re.sub(r"/\*.*?\*/", " ", texto, flags=re.S)
    limpo = re.sub(r"//[^\n]*", "", limpo)
    f.pedacos = re.findall(r"\b\w+\._\d+_\d+_", limpo)
    limpo = re.sub(r"(\b\w+)\._(\d+)_(\d+)_", r"__PEDACO_\2_\3(\1)", limpo)
    ast = c_parser.CParser().parse(PRELUDIO + limpo, filename=caminho)
    defs = [n for n in ast.ext if isinstance(n, c_ast.FuncDef)]
    if len(defs) != 1:
        raise SystemExit(f"Esperava 1 função em {caminho}, achei {len(defs)}")
    f.ast = defs[0]
    return f


DESTINO_ASM = {"addu", "addiu", "add", "addi", "subu", "sub", "or", "ori", "and", "andi", "xor", "xori", "nor",
               "lui", "lw", "lh", "lhu", "lb", "lbu", "sll", "srl", "sra", "sllv", "srlv", "srav", "slt", "sltu",
               "slti", "sltiu", "mfhi", "mflo", "mfc2", "cfc2"}


def registradores_a_escritos(lista):
    """Índices n dos registradores aN (a0..a3) que alguma instrução da função escreve (destino)."""
    escritos = set()
    for item in lista:
        partes = item[1].replace(",", " ").split()
        if len(partes) > 1 and partes[0] in DESTINO_ASM and partes[1] in ("a0", "a1", "a2", "a3"):
            escritos.add(int(partes[1][1]))
    return escritos


def deslocamento_pilha(nome):
    """local_18 / auStack_18 / uStack_14 -> 0x18 / 0x14 (distância do topo do quadro, no nome do Ghidra)."""
    m = re.match(r"^(?:local|[a-z]{1,3}Stack)_([0-9a-f]+)$", nome)
    return int(m.group(1), 16) if m else None


def locais_lidos(corpo):
    """Nomes que aparecem em algum lugar que não seja o lado esquerdo de uma atribuição simples '='."""
    lidos = set()

    def vai(n, escrita=False):
        if n is None:
            return
        if isinstance(n, c_ast.ID):
            if not escrita:
                lidos.add(n.name)
            return
        if isinstance(n, c_ast.Assignment):
            vai(n.lvalue, escrita=(n.op == "="))
            vai(n.rvalue)
            return
        for _, f in n.children():
            vai(f)
    vai(corpo)
    return lidos


def tipo_de_no(no):
    """Converte um nó de tipo do pycparser em tupla de tipo."""
    if isinstance(no, c_ast.TypeDecl):
        return tipo_de_no(no.type)
    if isinstance(no, c_ast.IdentifierType):
        nome = " ".join(no.names)
        if nome not in NOMES_BASE:
            raise ValueError(f"tipo desconhecido: {nome}")
        return NOMES_BASE[nome]
    if isinstance(no, c_ast.PtrDecl):
        return ("ptr", tipo_de_no(no.type))
    if isinstance(no, c_ast.ArrayDecl):
        n = int(no.dim.value, 0) if isinstance(no.dim, c_ast.Constant) else 0
        return ("array", tipo_de_no(no.type), n)
    if isinstance(no, c_ast.Typename):
        return tipo_de_no(no.type)
    if isinstance(no, c_ast.FuncDecl):
        return ("code",)
    raise ValueError(f"nó de tipo não tratado: {type(no).__name__}")


def valor_constante(texto):
    t = texto.rstrip("uUlL")
    if t.startswith("'"):
        corpo = t[1:-1]
        if corpo.startswith("\\x"):
            return int(corpo[2:], 16)
        if corpo.startswith("\\") and len(corpo) > 1:
            return {"0": 0, "n": 10, "t": 9, "r": 13, "\\": 92, "'": 39, "\"": 34}.get(corpo[1], ord(corpo[1]))
        return ord(corpo)
    return int(t, 0)


def literal(valor, t):
    """Escreve a constante 'valor' (já com o tipo C 't') como literal C# desse tipo."""
    if t[0] == "int":
        bits = t[1] * 8
        valor &= (1 << bits) - 1
        if t[2] and valor >= 1 << (bits - 1):
            valor -= 1 << bits
        sufixo = {(4, False): "u", (8, True): "L", (8, False): "UL"}.get((t[1], t[2]), "")
        if valor < 0:
            txt = f"-0x{-valor:X}" if -valor > 9 else str(valor)
        else:
            txt = f"0x{valor:X}" if valor > 9 else str(valor)
        if t[1] < 4:
            return f"({NOME_CS[(t[1], t[2])]}){txt}"
        return txt + sufixo
    return str(valor)


# ---------------------------------------------------------------- tradutor
class Expr:
    """Expressão já traduzida: código C#, tipo C, e (se constante) o valor."""

    def __init__(self, cod, tipo, const=None, cond=False):
        self.cod = cod
        self.tipo = tipo
        self.const = const
        self.cond = cond    # True: o código C# é um bool (comparação/lógica)


class Tradutor:
    def __init__(self, endereco):
        self.endereco = endereco
        self.nomes_idx, self.tam_idx = ler_indice()
        self.fila = ler_fila(endereco)
        self.enderecos_cs = ler_enderecos_cs()
        self.assin_nome, self.assin_end = ler_assinaturas()
        self.f = ler_c(endereco)
        self.revisar = []         # motivos gerais (topo do método)
        self.locais = {}          # nome -> tipo
        self.params = []          # (nome, tipo)
        self.quadro = {}          # nome -> deslocamento no Quadro
        self.tam_quadro = 0
        self.tipos_ptr_global = {}  # endereço -> tipo do elemento quando o global é usado como ponteiro
        self.sinal_c = {}           # endereço -> com sinal? (pelo cast do valor atribuído no C)
        self.largura_c = {}         # endereço -> largura do valor que o C atribui ao global
        self.escritos_c = set()     # endereços de globais atribuídos no C
        self.acessos_asm = self._acessos_asm()
        self.usados = set()

    # ---------------- assembly
    def _acessos_asm(self):
        """endereço absoluto -> conjunto de (largura, com_sinal, escrita); e conjunto de deslocamentos."""
        tamanho = self.tam_idx.get(self.endereco)
        abs_, deslocs = {}, set()
        if not tamanho:
            return abs_, deslocs
        # Funções "de entrada" (poucos bytes) caem dentro da seguinte: lê até o primeiro "jr ra"
        # depois do fim declarado (no máximo 16 KB), incluindo o delay slot.
        lista = desmontar.listar(self.endereco, max(tamanho, 16384))
        fim = self.endereco + tamanho - 8
        cortado = []
        for i, item in enumerate(lista):
            cortado.append(item)
            if item[0] >= fim and item[1] == "jr ra":
                if i + 1 < len(lista):
                    cortado.append(lista[i + 1])
                break
        self.asm_lista = cortado
        for _, texto, alvo, acesso in cortado:
            if not acesso:
                continue
            mnem = texto.split()[0]
            largura = {"b": 1, "h": 2, "w": 4}.get(mnem[1], 4) if mnem[0] in "ls" and mnem not in ("lwc2", "swc2") else 4
            sinal = mnem in ("lb", "lh", "lw")
            escrita = mnem.startswith("s")
            m = re.search(r", (-?0x[0-9a-f]+|-?\d+)\(", texto)
            if m:
                deslocs.add(int(m.group(1), 0))
            if alvo is not None:
                abs_.setdefault(alvo & 0xFFFFFFFF, set()).add((largura, sinal, escrita))
        return abs_, deslocs

    def larguras_asm(self, endereco, escrita=None):
        """Larguras dos acessos a este endereço no assembly (só escritas, só leituras ou todos)."""
        abs_, _ = self.acessos_asm
        s = abs_.get(endereco) or abs_.get((endereco & 0x1FFFFFFF) | 0x80000000) or set()
        return {x[0] for x in s if escrita is None or x[2] == escrita}

    def sinal_asm(self, endereco):
        abs_, _ = self.acessos_asm
        s = abs_.get(endereco) or abs_.get((endereco & 0x1FFFFFFF) | 0x80000000) or set()
        leituras = {x[1] for x in s if not x[2]}
        return leituras.pop() if len(leituras) == 1 else None

    # ---------------- globais
    def endereco_de_nome(self, nome):
        m = re.match(r"^_?(?:DAT|PTR_DAT|PTR_FUN|PTR_LAB|PTR|LAB|FUN|s_.*|u_.*)_([0-9a-fA-F]{8})$", nome)
        if m:
            return int(m.group(1), 16)
        m = re.match(r"^s_.*_([0-9a-fA-F]{8})$", nome)
        if m:
            return int(m.group(1), 16)
        if nome in self.enderecos_cs:
            return self.enderecos_cs[nome]
        return None

    def tipo_global(self, nome, endereco):
        """Tipo do VALOR guardado no global (como o Ghidra o declara no cabeçalho)."""
        if nome.startswith("PTR_"):
            return ("ptr", BYTE)
        if nome.startswith("s_"):
            return ("array", ("int", 1, True), 0)
        info = self.f.globais.get(endereco, (None, None))
        nome_t = info[0]
        if nome_t == "pointer":
            return ("ptr", BYTE)
        if nome_t in NOMES_BASE:
            return NOMES_BASE[nome_t]
        if nome_t in ("string",):
            return ("array", ("int", 1, True), 0)
        return None   # sem tipo definido

    def cod_endereco_global(self, nome, endereco):
        if nome in self.enderecos_cs:
            return f"Enderecos.{nome}"
        if nome.startswith("s_"):
            return f"0x{endereco:08X}"
        return f"0x{endereco:08X}"

    # ---------------- utilidades
    def revisa(self, motivo):
        if motivo not in self.revisar:
            self.revisar.append(motivo)
        return f"/* REVISAR: {motivo} */"

    def converter(self, e, para, contexto=""):
        """Código C# de 'e' convertido para o tipo C 'para' (como numa atribuição do C)."""
        if para[0] == "bool":
            return self.cond(e).cod if e.tipo[0] != "bool" else e.cod
        if e.cond:
            e = self.valor(e)
        if e.const is not None and para[0] == "int":
            return literal(e.const, para)
        if e.const is not None and eh_ptr(para):
            return literal(e.const, UINT)
        if implicito_cs(e.tipo, para):
            return e.cod
        return f"({cs_tipo(para)})({e.cod})" if not self.simples(e.cod) else f"({cs_tipo(para)}){e.cod}"

    @staticmethod
    def simples(cod):
        return re.fullmatch(r"[\w.]+(\([^()]*\))?", cod) is not None

    def valor(self, e):
        """Transforma um bool C# (comparação) em int 0/1, como no C."""
        if e.cond or e.tipo[0] == "bool":
            return Expr(f"({e.cod} ? 1 : 0)", INT)
        return e

    def cond(self, e):
        """Expressão como condição C# (bool)."""
        if e.cond:
            return e
        if e.tipo[0] == "bool":
            return Expr(e.cod, BOOL, cond=True)
        cod = e.cod if self.simples(e.cod) else f"({e.cod})"
        return Expr(f"{cod} != 0", BOOL, cond=True)

    def par(self, e):
        return e.cod if self.simples(e.cod) or (e.cod.startswith("(") and e.cod.endswith(")") and self.balanceado(e.cod[1:-1])) else f"({e.cod})"

    @staticmethod
    def balanceado(s):
        n = 0
        for c in s:
            n += c == "("
            n -= c == ")"
            if n < 0:
                return False
        return n == 0

    def para_tipo_aritmetico(self, e, t):
        """Converte o operando para o tipo C# de t (resultado da conversão usual)."""
        if e.cond:
            e = self.valor(e)
        if e.const is not None:
            return literal(e.const, t)
        if cs_tipo(promover(e.tipo)) == cs_tipo(t):
            return self.par(e)
        if implicito_cs(promover(e.tipo), t) and not (t[1] == 8):
            return self.par(e)
        return f"({cs_tipo(t)}){self.par(e)}"

    # ---------------- memória
    def ler(self, end_cod, t):
        if t[0] == "int" and t[1] <= 4:
            return Expr(f"{LER[(t[1], t[2])]}({end_cod})", t)
        if eh_ptr(t):
            return Expr(f"U32({end_cod})", t)
        if t[0] in ("code", "void"):
            return Expr(f"U8({end_cod})", BYTE)
        if t[0] == "bool":
            return Expr(f"(U32({end_cod}) != 0)", BOOL, cond=True)
        return Expr(self.revisa(f"leitura de {t[0]} em {end_cod}") + f"U32({end_cod})", UINT)

    def escrever(self, end_cod, t, v):
        tamanho = 4 if eh_ptr(t) else (t[1] if t[0] == "int" else 4)
        if tamanho not in ESCREVER:
            return self.revisa(f"escrita de {tamanho} bytes em {end_cod}") + f"W32({end_cod}, 0);"
        alvo = ("int", tamanho, t[2]) if t[0] == "int" else UINT
        if v.cond:
            v = self.valor(v)
        if v.const is not None:
            cod = literal(v.const, ("int", tamanho, False))
        elif v.tipo[0] == "int" and v.tipo[1] == 8:
            cod = f"(uint){self.par(v)}"
        elif v.tipo[0] == "bool":
            cod = f"({v.cod} ? 1u : 0u)"
        else:
            cod = v.cod
        _ = alvo
        return f"{ESCREVER[tamanho]}({end_cod}, {cod});"

    # ---------------- lvalue: devolve ("local", nome, tipo) ou ("mem", end_cod, tipo)
    def lvalue(self, no):
        if isinstance(no, c_ast.ID):
            nome = no.name
            if nome in self.quadro:
                return ("mem", self.end_quadro(nome), self.locais[nome])
            if nome in self.locais or nome in dict(self.params):
                self.usados.add(nome)
                return ("local", nome, self.tipo_var(nome))
            end = self.endereco_de_nome(nome)
            if end is not None:
                t = self.tipo_global_usado(nome, end, escrita=True)
                return ("mem", self.cod_endereco_global(nome, end), t)
            return ("local", nome + self.revisa(f"identificador desconhecido {nome}"), INT)
        if isinstance(no, c_ast.UnaryOp) and no.op == "*":
            p = self.expr(no.expr)
            alvo = p.tipo[1] if eh_ptr(p.tipo) else self.alvo_sem_tipo(no.expr)
            return ("mem", self.cod_end(p), alvo)
        if isinstance(no, c_ast.ArrayRef):
            end, alvo = self.endereco_indexado(no)
            return ("mem", end, alvo)
        return ("local", self.revisa(f"lvalue não tratado: {type(no).__name__}"), INT)

    def tipo_var(self, nome):
        return self.locais.get(nome) or dict(self.params).get(nome)

    def end_quadro(self, nome):
        d = self.quadro[nome]
        return "quadro.Endereco" + (f" + 0x{d:X}" if d else "")

    def cod_end(self, p):
        """Código de um endereço (uint) a partir de uma expressão."""
        if p.const is not None:
            return f"0x{p.const & 0xFFFFFFFF:08X}"
        if cs_tipo(p.tipo) == "uint":
            return p.cod
        return f"(uint){self.par(p)}"

    def alvo_sem_tipo(self, no):
        return UINT if True else None

    def tipo_global_usado(self, nome, end, escrita=False):
        t = self.tipo_global(nome, end)
        if end in self.tipos_ptr_global:
            return ("ptr", self.tipos_ptr_global[end])
        larg = self.larguras_asm(end, escrita) or self.larguras_asm(end)
        if t is None or (nome.startswith("_DAT_") and t[0] == "int"):
            # Largura que o C escreve neste global. O Ghidra junta duas escritas de 2 bytes do assembly
            # numa de 4 ("_DAT_x = v << 16"); por isso a largura do C vale, a não ser que OUTRA
            # atribuição do C caia dentro do intervalo (aí o assembly decide: caso sh em 0x800104EC).
            wc = self.largura_c.get(end)
            if wc:
                sobrepoe = any(end < o < end + wc for o in self.escritos_c)
                if not sobrepoe:
                    sinal = self.sinal_asm(end) if not escrita else None
                    if sinal is None:
                        sinal = self.sinal_c.get(end, False)
                    return ("int", wc, sinal)
            if len(larg) == 1:
                w = next(iter(larg))
                sinal = self.sinal_asm(end)
                if sinal is None:
                    sinal = self.sinal_c.get(end, t[2] if t else False)
                return ("int", w, sinal)
            if t is not None:
                return t
            self.revisa(f"global {nome} sem tipo; larguras no assembly: {sorted(larg) or 'nenhuma'} (confira com desmontar.py)")
            return UINT
        nome_t = self.f.globais.get(end, (None, None))[0] or ""
        if t[0] == "int" and nome_t.startswith("undefined") and not escrita:
            sinal = self.sinal_asm(end)
            if sinal is not None and sinal != t[2]:
                t = ("int", t[1], sinal)
        if t[0] == "int" and larg and t[1] not in larg and not eh_ptr(t):
            self.revisa(f"{nome}: o cabeçalho diz {t[1]} bytes, o assembly acessa {sorted(larg)} (confira com desmontar.py)")
        return t

    def endereco_indexado(self, no):
        """ArrayRef -> (código do endereço, tipo do elemento)."""
        base = self.expr_ponteiro(no.name)
        idx = self.expr(no.subscript)
        alvo = base.tipo[1]
        return self.somar_ponteiro(base, idx, alvo), alvo

    def somar_ponteiro(self, base, idx, alvo, sinal="+"):
        if alvo[0] == "desconhecido" and not (idx.const == 0):
            self.revisa(f"{base.cod} + índice: o global não está no cabeçalho do .c, o tamanho do elemento é "
                        "desconhecido (assumido 1 byte; confira a escala no assembly com desmontar.py)")
        escala = tam(alvo)
        bcod = self.cod_end(base)
        if idx.const is not None:
            n = idx.const * escala
            if sinal == "-":
                n = -n
            # O Ghidra às vezes escreve índices de 64 bits (pbVar1[-0xffffffff00000073]); o endereço
            # do PS1 tem 32 bits, então só vale o resto: reduz a 32 bits com sinal.
            n = ((n + (1 << 31)) % (1 << 32)) - (1 << 31)
            if n == 0:
                return bcod
            if base.const is not None:
                return f"0x{(base.const + n) & 0xFFFFFFFF:08X}"
            if escala == 1:
                return f"{bcod} {'+' if n > 0 else '-'} 0x{abs(n):X}" if abs(n) > 9 else f"{bcod} {'+' if n > 0 else '-'} {abs(n)}"
            k = abs(idx.const)
            op = "+" if n > 0 else "-"
            return f"{bcod} {op} {k} * {escala}"
        i = self.valor(idx)
        if escala == 1:
            icod = i.cod if cs_tipo(promover(i.tipo)) == "uint" else f"(uint){self.par(i)}"
        else:
            icod = f"(uint)({self.par(i)} * {escala})" if cs_tipo(promover(i.tipo)) != "uint" else f"{self.par(i)} * {escala}"
        return f"{bcod} {sinal} {icod}"

    def expr_ponteiro(self, no):
        """Expressão usada como ponteiro (base de [] ou *). Garante tipo ponteiro."""
        e = self.expr(no, como_ponteiro=True)
        if isinstance(no, c_ast.ID) and not eh_ptr(e.tipo) and no.name not in self.locais:
            end = self.endereco_de_nome(no.name)
            if end is not None and end in self.tipos_ptr_global:
                e = Expr(e.cod, ("ptr", self.tipos_ptr_global[end]), e.const)
        if not eh_ptr(e.tipo):
            nome = no.name if isinstance(no, c_ast.ID) else None
            self.revisa(f"{nome or 'expressão'} usada como ponteiro sem tipo de elemento (assumido 4 bytes; confira os deslocamentos no assembly)")
            e = Expr(e.cod, ("ptr", UINT), e.const)
        if e.tipo[0] == "array":
            e = Expr(e.cod, ("ptr", e.tipo[1]), e.const)
        return e

    # ---------------- expressões
    def expr(self, no, como_ponteiro=False):
        m = getattr(self, "e_" + type(no).__name__, None)
        if m is None:
            return Expr(self.revisa(f"expressão não tratada: {type(no).__name__}") + "0", INT)
        return m(no, como_ponteiro) if type(no).__name__ in ("ID",) else m(no)

    def e_Constant(self, no):
        if no.type == "string":
            return Expr(self.revisa("texto literal no C") + no.value, UINT)
        if no.type in ("float", "double"):
            return Expr(self.revisa("constante float") + no.value, ("float",))
        v = valor_constante(no.value)
        t = INT
        suf = no.value.lower()
        if suf.endswith("u") or suf.endswith("ul") or v > 0x7FFFFFFF:
            t = UINT
        return Expr(literal(v, t), t, const=v)

    def e_ID(self, no, como_ponteiro=False):
        nome = no.name
        if nome in ("true", "false"):
            return Expr(nome, BOOL, cond=True)
        if nome == "in_zero":
            return Expr("0", INT, const=0)
        if nome in self.quadro:
            t = self.locais[nome]
            if t[0] == "array":
                return Expr(self.end_quadro(nome), t)
            return self.ler(self.end_quadro(nome), t)
        if nome in self.locais or nome in dict(self.params):
            self.usados.add(nome)
            return Expr(nome, self.tipo_var(nome))
        if re.match(r"^(in|unaff|extraout)_", nome):
            return Expr(self.revisa(f"artefato do Ghidra {nome}: bloquear (fila.py bloquear)") + "0", INT)
        end = self.endereco_de_nome(nome)
        if end is not None:
            if nome.startswith(("FUN_", "LAB_")) or end in self.nomes_idx and nome == self.nomes_idx.get(end):
                return Expr(f"0x{end:08X}", ("ptr", ("code",)), const=end)
            if nome.startswith("s_"):
                return Expr(f"0x{end:08X}", ("ptr", ("int", 1, True)), const=end)
            t = self.tipo_global_usado(nome, end)
            if t[0] == "array":
                return Expr(self.cod_endereco_global(nome, end), t)
            return self.ler(self.cod_endereco_global(nome, end), t)
        # nome de função conhecida usada como valor (ponteiro de função)
        for e, n in self.nomes_idx.items():
            if n == nome:
                return Expr(f"0x{e:08X}", ("ptr", ("code",)), const=e)
        return Expr(nome + self.revisa(f"identificador desconhecido {nome}"), INT)

    def e_UnaryOp(self, no):
        op = no.op
        if op == "&":
            alvo = no.expr
            if isinstance(alvo, c_ast.ID):
                nome = alvo.name
                if nome in self.quadro:
                    return Expr(self.end_quadro(nome), ("ptr", self.locais[nome]))
                end = self.endereco_de_nome(nome)
                if end is not None:
                    t = self.tipo_global(nome, end)
                    if t is None:
                        # Fora do cabeçalho: o tipo do símbolo no Ghidra é desconhecido (lote 5, 8001F004:
                        # "&DAT_8009ec70 + p * 0xc" era de 2 bytes). Com "(sem tipo definido)" é 1 byte.
                        listado = end in self.f.globais   # nomes de Enderecos.cs (g_chars...) também não têm tipo no cabeçalho
                        t = BYTE if listado else ("desconhecido",)
                    if t[0] == "array":
                        t = t[1]
                    return Expr(self.cod_endereco_global(nome, end), ("ptr", t), const=None if nome in self.enderecos_cs else end)
                return Expr(self.revisa(f"&{nome} (local sem Quadro)") + "0", UINT)
            if isinstance(alvo, (c_ast.UnaryOp, c_ast.ArrayRef)):
                tipo_lv, end, t = self.lvalue(alvo)
                if tipo_lv == "mem":
                    return Expr(end, ("ptr", t))
            return Expr(self.revisa("& de expressão não tratada") + "0", UINT)
        if op == "*":
            p = self.expr_ponteiro(no.expr)
            return self.ler(self.cod_end(p), p.tipo[1])
        if op == "sizeof":
            return Expr(self.revisa("sizeof") + "4", INT, const=4)
        e = self.expr(no.expr)
        if op == "!":
            c = self.cond(e)
            return Expr(f"!({c.cod})", BOOL, cond=True)
        if op in ("p++", "p--", "++", "--"):
            lv = self.lvalue(no.expr)
            if lv[0] != "local":
                return Expr(self.revisa("++/-- em memória") + "0", INT)
            nome, t = lv[1], lv[2]
            passo = tam(t[1]) if eh_ptr(t) else 1
            sinal = "+" if "+" in op else "-"
            if passo == 1:
                cod = f"{nome}{op[-2:]}" if op.startswith("p") else f"{op}{nome}"
            else:
                cod = f"{nome} {sinal}= {passo}" if not op.startswith("p") else self.revisa("pós-incremento de ponteiro com escala") + f"{nome}"
            return Expr(cod, t)
        if e.cond:
            e = self.valor(e)
        if op == "-":
            if e.const is not None:
                t = promover(e.tipo)
                return Expr(literal(-e.const, t), t, const=-e.const)
            t = promover(e.tipo)
            if cs_tipo(t) == "uint":
                return Expr(f"0u - {self.par(e)}", t)
            if cs_tipo(t) == "ulong":
                return Expr(f"0UL - {self.par(e)}", t)
            return Expr(f"-{self.par(e)}", t)
        if op == "~":
            t = promover(e.tipo)
            if e.const is not None:
                return Expr(literal(~e.const, t), t, const=~e.const)
            return Expr(f"~{self.par(e)}", t)
        if op == "+":
            return e
        return Expr(self.revisa(f"operador unário {op}") + e.cod, e.tipo)

    def e_BinaryOp(self, no):
        op = no.op
        if op in ("&&", "||"):
            a, b = self.cond(self.expr(no.left)), self.cond(self.expr(no.right))
            return Expr(f"({a.cod}) {op} ({b.cod})", BOOL, cond=True)
        a, b = self.expr(no.left), self.expr(no.right)
        if a.cond:
            a = self.valor(a)
        if b.cond:
            b = self.valor(b)
        # aritmética de ponteiro
        if op in ("+", "-") and eh_ptr(a.tipo) and eh_ptr(b.tipo) and op == "-":
            escala = tam(a.tipo[1])
            cod = f"(int)({self.cod_end(a)} - {self.cod_end(b)})"
            return Expr(cod if escala == 1 else f"({cod} / {escala})", INT)
        if op in ("+", "-") and eh_ptr(a.tipo) and eh_int(b.tipo):
            alvo = a.tipo[1]
            return Expr(self.somar_ponteiro(a, b, alvo, op), ("ptr", alvo))
        if op == "+" and eh_int(a.tipo) and eh_ptr(b.tipo):
            alvo = b.tipo[1]
            return Expr(self.somar_ponteiro(b, a, alvo, "+"), ("ptr", alvo))
        if a.const is not None and b.const is not None and op in ("+", "-", "*", "&", "|", "^", "<<"):
            t = conversao_usual(a.tipo, b.tipo)
            v = {"+": a.const + b.const, "-": a.const - b.const, "*": a.const * b.const, "&": a.const & b.const,
                 "|": a.const | b.const, "^": a.const ^ b.const, "<<": a.const << b.const}[op]
            return Expr(literal(v, t), t, const=v)
        if op in ("<<", ">>"):
            t = promover(a.tipo)
            ac = self.para_tipo_aritmetico(a, t) if cs_tipo(promover(a.tipo)) != cs_tipo(t) else self.par(a)
            if a.const is not None:
                ac = literal(a.const, t)
            bc = b.cod if (b.const is not None or cs_tipo(promover(b.tipo)) == "int") else f"(int){self.par(b)}"
            if b.const is not None:
                bc = literal(b.const, INT)
            return Expr(f"{ac} {op} {bc}", t)
        if op in ("<", ">", "<=", ">=", "==", "!="):
            t = conversao_usual(a.tipo, b.tipo)
            return Expr(f"{self.para_tipo_aritmetico(a, t)} {op} {self.para_tipo_aritmetico(b, t)}", BOOL, cond=True)
        if op in ("+", "-", "*", "/", "%", "&", "|", "^"):
            t = conversao_usual(a.tipo, b.tipo)
            return Expr(f"{self.para_tipo_aritmetico(a, t)} {op} {self.para_tipo_aritmetico(b, t)}", t)
        return Expr(self.revisa(f"operador {op}") + "0", INT)

    def e_Cast(self, no):
        t = tipo_de_no(no.to_type)
        e = self.expr(no.expr)
        if e.cond or (e.tipo[0] == "bool" and t[0] != "bool"):
            e = self.valor(e)
        if eh_ptr(t) or t[0] == "code":
            tp = ("ptr", ("code",)) if t[0] == "code" else t
            if e.const is not None:
                return Expr(f"0x{e.const & 0xFFFFFFFF:08X}", tp, const=e.const & 0xFFFFFFFF)
            return Expr(self.cod_end(e), tp)
        if t[0] == "int":
            if e.const is not None and eh_ptr(e.tipo) and t == INT and e.const & 0xFFFFFFFF >= 0x80000000:
                # (int)&DAT_x: mantém o endereço visível (fila.py conferir procura por ele)
                return Expr(f"unchecked((int)0x{e.const & 0xFFFFFFFF:08X}u)", INT)
            if e.const is not None:
                bits = t[1] * 8
                v = e.const & ((1 << bits) - 1)
                if t[2] and v >= 1 << (bits - 1):
                    v -= 1 << bits
                return Expr(literal(v, t), t, const=v)
            if cs_tipo(e.tipo) == cs_tipo(t):
                return Expr(e.cod, t)
            return Expr(f"({cs_tipo(t)}){self.par(e)}", t)
        if t[0] == "bool":
            return self.cond(e)
        return Expr(self.revisa(f"cast para {t[0]}") + e.cod, e.tipo)

    def e_ArrayRef(self, no):
        end, alvo = self.endereco_indexado(no)
        if alvo[0] == "array":
            return Expr(end, ("ptr", alvo[1]))
        return self.ler(end, alvo)

    def e_TernaryOp(self, no):
        c = self.cond(self.expr(no.cond))
        a, b = self.valor(self.expr(no.iftrue)), self.valor(self.expr(no.iffalse))
        t = conversao_usual(a.tipo, b.tipo) if eh_int(a.tipo) and eh_int(b.tipo) else a.tipo
        return Expr(f"({c.cod}) ? {self.converter(a, t)} : {self.converter(b, t)}", t)

    def e_Assignment(self, no):
        cod = self.atribuicao(no)
        if cod.endswith(";"):
            cod = cod[:-1]
        lv = self.lvalue(no.lvalue)
        if lv[0] != "local":
            return Expr(self.revisa("atribuição em memória dentro de expressão") + cod, INT)
        return Expr(f"({cod})", lv[2])

    def e_ExprList(self, no):
        return Expr(self.revisa("operador vírgula (doc 03, 7.2): reescreva mantendo a ordem e o curto-circuito") + "0", INT)

    def e_FuncCall(self, no):
        args = no.args.exprs if no.args else []
        if isinstance(no.name, c_ast.ID):
            nome = no.name.name
            if nome.startswith("__PEDACO_"):
                return Expr(self.revisa(f"acesso parcial do Ghidra ({self.f.pedacos[0] if self.f.pedacos else nome})") + "0", UINT)
            if nome == "longjmp":
                return Expr("__LONGJMP__", INT)
            return self.chamada(nome, args)
        # ponteiro de função: (*(code *)x)(args)
        alvo = no.name
        if isinstance(alvo, c_ast.UnaryOp) and alvo.op == "*":
            alvo = alvo.expr
        p = self.expr(alvo)
        cods = [self.cod_end(p)] + [self.converter(self.expr(a), UINT) for a in args]
        a_escritos = sorted(n for n in registradores_a_escritos(getattr(self, "asm_lista", [])) if n >= len(args))
        if a_escritos:
            # Lote 5 (8001A3F8): o Ghidra mostrou 3 argumentos, mas o assembly pôs param_2 em a3 e a função
            # chamada lê a3. Mips.Chamar só preenche os registradores passados.
            self.revisa(f"chamada por ponteiro com {len(args)} argumento(s), mas o assembly escreve "
                        f"{', '.join('a%d' % n for n in a_escritos)} na função: se o valor chega ao jalr, passe-o "
                        "como argumento a mais (confira com desmontar.py)")
        return Expr(f"Despacho.Chamar({', '.join(cods)})", UINT)

    def nome_cs_da_chamada(self, nome):
        # prefere o endereço da lista "chama" do cabeçalho (resolve nomes repetidos, ex.: dois memset)
        for e in self.f.chama:
            if self.nomes_idx.get(e) == nome and e in self.assin_end:
                return self.assin_end[e]
        return nome

    def chamada(self, nome, args):
        nome_cs = self.nome_cs_da_chamada(nome)
        assins = self.assin_nome.get(nome_cs)
        es = [self.expr(a) for a in args]
        if not assins:
            cods = [self.valor(e).cod for e in es]
            return Expr(f"{nome_cs}({', '.join(cods)})" + self.revisa(f"assinatura C# de {nome_cs} não encontrada"), UINT)
        ret, tipos = assins[0]
        if len(assins) > 1:
            for r, ts in assins:
                if len(ts) == len(es) and all(
                        e.const is not None or cs_tipo(promover(e.tipo)) == ts[i] or implicito_cs(e.tipo, CS_PARA_TIPO.get(ts[i], UINT))
                        for i, e in enumerate(es)):
                    ret, tipos = r, ts
                    break
        cods = []
        for i, e in enumerate(es):
            if i < len(tipos):
                cods.append(self.converter(e, CS_PARA_TIPO.get(tipos[i], UINT)))
            else:
                cods.append(self.revisa(f"argumento a mais em {nome_cs}") + e.cod)
        tret = CS_PARA_TIPO.get(ret, UINT)
        return Expr(f"{nome_cs}({', '.join(cods)})", tret)

    # ---------------- comandos
    def atribuicao(self, no):
        lv = self.lvalue(no.lvalue)
        tipo_lv = lv[2]
        if no.op == "=":
            v = self.expr(no.rvalue)
        else:
            op = no.op[:-1]
            atual = self.ler(lv[1], tipo_lv) if lv[0] == "mem" else Expr(lv[1], tipo_lv)
            v = self.e_BinaryOp(c_ast.BinaryOp(op, c_ast.ID("__X__"), no.rvalue)) if False else None
            dir_ = self.expr(no.rvalue)
            if eh_ptr(tipo_lv) and op in ("+", "-"):
                v = Expr(self.somar_ponteiro(atual, dir_, tipo_lv[1], op), tipo_lv)
            else:
                t = conversao_usual(atual.tipo, dir_.tipo) if op not in ("<<", ">>") else promover(atual.tipo)
                if op in ("<<", ">>"):
                    v = Expr(f"{self.par(atual)} {op} {dir_.cod if cs_tipo(promover(dir_.tipo)) == 'int' else '(int)' + self.par(dir_)}", t)
                else:
                    v = Expr(f"{self.para_tipo_aritmetico(atual, t)} {op} {self.para_tipo_aritmetico(dir_, t)}", t)
        if lv[0] == "mem":
            return self.escrever(lv[1], tipo_lv, v)
        return f"{lv[1]} = {self.converter(v, tipo_lv)};"

    def comando(self, no, nivel):
        ind = "    " * nivel
        if no is None:
            return []
        nomeno = type(no).__name__
        if isinstance(no, c_ast.Compound):
            linhas = []
            for item in no.block_items or []:
                linhas += self.comando(item, nivel)
            return linhas
        if isinstance(no, c_ast.Decl):
            return []   # locais já declaradas no topo
        if isinstance(no, c_ast.Assignment):
            return [ind + self.atribuicao(no)]
        if isinstance(no, c_ast.FuncCall):
            e = self.e_FuncCall(no)
            if e.cod == "__LONGJMP__":
                a = no.args.exprs
                buf = self.expr(a[0])
                val = self.converter(self.expr(a[1]), INT)
                return [ind + f"throw new SaltoLongoException({self.cod_end(buf)}, {val});   // longjmp"]
            return [ind + e.cod + ";"]
        if isinstance(no, c_ast.UnaryOp) and no.op in ("p++", "p--", "++", "--"):
            return [ind + self.e_UnaryOp(no).cod + ";"]
        if isinstance(no, c_ast.If):
            c = self.cond(self.expr(no.cond))
            linhas = [ind + f"if ({c.cod})", ind + "{"] + self.comando(no.iftrue, nivel + 1) + [ind + "}"]
            if no.iffalse is not None:
                if isinstance(no.iffalse, c_ast.If):
                    resto = self.comando(no.iffalse, nivel)
                    linhas += [ind + "else " + resto[0].lstrip()] + resto[1:]
                else:
                    linhas += [ind + "else", ind + "{"] + self.comando(no.iffalse, nivel + 1) + [ind + "}"]
            return linhas
        if isinstance(no, c_ast.While):
            c = self.cond(self.expr(no.cond))
            return [ind + f"while ({c.cod})", ind + "{"] + self.comando(no.stmt, nivel + 1) + [ind + "}"]
        if isinstance(no, c_ast.DoWhile):
            c = self.cond(self.expr(no.cond))
            return [ind + "do", ind + "{"] + self.comando(no.stmt, nivel + 1) + [ind + f"}} while ({c.cod});"]
        if isinstance(no, c_ast.For):
            ini = self.atribuicao(no.init)[:-1] if isinstance(no.init, c_ast.Assignment) else ""
            c = self.cond(self.expr(no.cond)).cod if no.cond is not None else ""
            prox = ""
            if isinstance(no.next, c_ast.Assignment):
                prox = self.atribuicao(no.next)[:-1]
            elif isinstance(no.next, c_ast.UnaryOp):
                prox = self.e_UnaryOp(no.next).cod
            elif no.next is not None:
                prox = self.revisa("incremento do for não tratado")
            return [ind + f"for ({ini}; {c}; {prox})", ind + "{"] + self.comando(no.stmt, nivel + 1) + [ind + "}"]
        if isinstance(no, c_ast.Return):
            if no.expr is None:
                return [ind + "return;"]
            return [ind + f"return {self.converter(self.expr(no.expr), self.tipo_ret)};"]
        if isinstance(no, c_ast.Goto):
            return [ind + f"goto {no.name};"]
        if isinstance(no, c_ast.Label):
            return ["    " * max(nivel - 1, 0) + f"{no.name}:"] + (self.comando(no.stmt, nivel) or [ind + ";"])
        if isinstance(no, c_ast.Break):
            return [ind + "break;"]
        if isinstance(no, c_ast.Continue):
            return [ind + "continue;"]
        if isinstance(no, c_ast.EmptyStatement):
            return []
        if isinstance(no, c_ast.Switch):
            return self.switch(no, nivel)
        if isinstance(no, (c_ast.BinaryOp, c_ast.ID, c_ast.Constant, c_ast.Cast)):
            e = self.expr(no)
            return [ind + f"_ = {e.cod};   // expressão sem efeito no C"]
        return [ind + self.revisa(f"comando não tratado: {nomeno}")]

    def switch(self, no, nivel):
        ind = "    " * nivel
        e = self.valor(self.expr(no.cond))
        t = promover(e.tipo)
        linhas = [ind + f"switch ({e.cod})", ind + "{"]
        casos = no.stmt.block_items if isinstance(no.stmt, c_ast.Compound) else [no.stmt]
        for i, caso in enumerate(casos):
            if isinstance(caso, c_ast.Case):
                v = self.expr(caso.expr)
                linhas.append(ind + f"    case {literal(v.const, t) if v.const is not None else v.cod}:")
            elif isinstance(caso, c_ast.Default):
                linhas.append(ind + "    default:")
            else:
                linhas.append(ind + "    " + self.revisa("item de switch não tratado"))
                continue
            corpo = []
            for s in caso.stmts or []:
                corpo += self.comando(s, nivel + 2)
            ultimo = corpo[-1].strip() if corpo else ""
            if not re.match(r"^(break|return|goto|continue|throw)\b", ultimo):
                prox = casos[i + 1] if i + 1 < len(casos) else None
                if isinstance(prox, c_ast.Case):
                    pv = self.expr(prox.expr)
                    corpo.append(ind + "        " + f"goto case {literal(pv.const, t)};   // o C cai no próximo case")
                elif isinstance(prox, c_ast.Default):
                    corpo.append(ind + "        goto default;   // o C cai no default")
                else:
                    corpo.append(ind + "        break;")
            linhas += corpo
        linhas.append(ind + "}")
        return linhas

    # ---------------- função inteira
    def preparar_locais(self):
        decl = self.f.ast.decl
        func = decl.type
        self.tipo_ret = tipo_de_no(func.type)
        if func.args:
            for p in func.args.params:
                if isinstance(p, c_ast.Typename) or p.name is None:
                    continue
                self.params.append((p.name, tipo_de_no(p.type)))
        enderecados = set()

        class Visit(c_ast.NodeVisitor):
            def visit_UnaryOp(s, n):
                if n.op == "&" and isinstance(n.expr, c_ast.ID):
                    enderecados.add(n.expr.name)
                s.generic_visit(n)
        Visit().visit(self.f.ast.body)
        self.ordem_locais = []
        for item in self.f.ast.body.block_items or []:
            if isinstance(item, c_ast.Decl) and not isinstance(item.type, c_ast.FuncDecl):
                t = tipo_de_no(item.type)
                self.locais[item.name] = t
                self.ordem_locais.append(item.name)
        # Campos de estrutura na pilha (lote 5, 8001A3F8): o Ghidra divide uma estrutura local em várias
        # variáveis (local_18, local_14, local_10) e só mostra &local_18. As que ficam ACIMA dela na pilha
        # (deslocamento menor no nome), até a próxima variável com endereço, e que o C só escreve (nunca lê)
        # são a continuação da estrutura: moram no Quadro, na mesma distância do assembly.
        self.companheiras = {}   # nome -> (base, distância em bytes)
        bases = [n for n in self.ordem_locais if self.locais[n][0] == "array" or n in enderecados]
        lidos = locais_lidos(self.f.ast.body)
        for b in bases:
            xb = deslocamento_pilha(b)
            if xb is None:
                continue
            limite = max([deslocamento_pilha(o) for o in bases if o != b and (deslocamento_pilha(o) or 0) < xb] + [0])
            for n in self.ordem_locais:
                y = deslocamento_pilha(n)
                if (n not in bases and n not in lidos and y is not None and limite < y < xb
                        and n not in self.companheiras):
                    self.companheiras[n] = (b, xb - y)
        no_quadro = bases + list(self.companheiras)
        if no_quadro and all(deslocamento_pilha(n) is not None for n in no_quadro):
            # todas com nome de pilha: o Quadro copia a disposição da pilha (um índice além do fim de um
            # array cai na mesma variável vizinha que no PS1)
            topo = max(deslocamento_pilha(n) for n in no_quadro)
            for n in no_quadro:
                self.quadro[n] = topo - deslocamento_pilha(n)
                self.tam_quadro = max(self.tam_quadro, self.quadro[n] + max(tam(self.locais[n]), 1))
            self.tam_quadro = (self.tam_quadro + 3) & ~3
            self.quadro = dict(sorted(self.quadro.items(), key=lambda kv: kv[1]))
            bases = []
        for n in self.ordem_locais:
            if n not in bases:
                continue
            t = self.locais[n]
            alinhado = (self.tam_quadro + 3) & ~3
            self.quadro[n] = alinhado
            fim = alinhado + max(tam(t), 1)
            for c, (b, d) in self.companheiras.items():
                if b == n:
                    self.quadro[c] = alinhado + d
                    fim = max(fim, alinhado + d + max(tam(self.locais[c]), 1))
            self.tam_quadro = fim
        for nome in enderecados:
            if nome in dict(self.params):
                self.revisa(f"&{nome}: endereço de parâmetro (copie para o Quadro)")

    def inferir_globais(self):
        """Antes de traduzir: (a) globais usados como ponteiro -> tipo do elemento; (b) sinal de globais
        sem tipo pelo cast do valor atribuído."""
        usados_como_ptr = {}    # endereço -> lista de índices constantes (None = índice variável)
        via_local = {}
        tr = self

        def end_de(no):
            if isinstance(no, c_ast.ID) and no.name not in tr.locais and no.name not in dict(tr.params):
                return tr.endereco_de_nome(no.name)
            return None

        class V(c_ast.NodeVisitor):
            def visit_UnaryOp(s, n):
                if n.op == "*":
                    e = end_de(n.expr)
                    if e is not None:
                        usados_como_ptr.setdefault(e, []).append(0)
                s.generic_visit(n)

            def visit_ArrayRef(s, n):
                e = end_de(n.name)
                if e is not None:
                    i = n.subscript
                    k = None
                    if isinstance(i, c_ast.Constant):
                        k = valor_constante(i.value)
                    elif isinstance(i, c_ast.UnaryOp) and i.op == "-" and isinstance(i.expr, c_ast.Constant):
                        k = -valor_constante(i.expr.value)
                    usados_como_ptr.setdefault(e, []).append(k)
                s.generic_visit(n)

            def visit_Assignment(s, n):
                for a, b in ((n.lvalue, n.rvalue), (n.rvalue, n.lvalue)):
                    if isinstance(a, c_ast.ID) and a.name in tr.locais and eh_ptr(tr.locais[a.name]):
                        e = end_de(b)
                        if e is not None:
                            via_local.setdefault(e, set()).add(tr.locais[a.name][1])
                e = end_de(n.lvalue)
                if e is not None:
                    tr.escritos_c.add(e)
                    largura = 4
                    r = n.rvalue
                    if isinstance(r, c_ast.Cast):
                        try:
                            t = tipo_de_no(r.to_type)
                            if t[0] == "int":
                                tr.sinal_c[e] = t[2]
                                largura = t[1]
                        except ValueError:
                            pass
                    elif isinstance(r, c_ast.ID) and r.name in tr.locais and tr.locais[r.name][0] == "int":
                        largura = tr.locais[r.name][1]
                        tr.sinal_c.setdefault(e, tr.locais[r.name][2])
                    tr.largura_c[e] = max(tr.largura_c.get(e, 0), largura)
                s.generic_visit(n)
        V().visit(self.f.ast.body)
        _, deslocs = self.acessos_asm
        for e, indices in usados_como_ptr.items():
            if self.f.globais.get(e, (None, None))[0] == "pointer":
                continue
            if e in via_local and len(via_local[e]) == 1:
                self.tipos_ptr_global[e] = next(iter(via_local[e]))
                continue
            consts = [k for k in indices if k is not None]
            candidatos = [w for w in (4, 2, 1) if all((k * w) in deslocs for k in consts)]
            if any(k != 0 for k in consts) and candidatos:
                self.tipos_ptr_global[e] = ("int", candidatos[0], False)
                continue
            self.tipos_ptr_global[e] = UINT
            self.revisa(f"global 0x{e:08X} usado como ponteiro: tipo do elemento não deduzido (assumido 4 bytes; "
                        f"confira os deslocamentos com desmontar.py)")

    def gerar(self):
        self.preparar_locais()
        self.inferir_globais()
        corpo = self.comando(self.f.ast.body, 2)
        nome = self.f.ast.decl.name
        e = self.endereco
        params = []
        for n, t in self.params:
            params.append(f"{cs_tipo(t)} {n}")
        coment_params = [f"{n}: {descrever_c(t)}" for n, t in self.params if eh_ptr(t)]
        cab = [f"// PS1 0x{e:08X}  {nome}",
               f"// Traduzido de: referencia/GAME/{self.f.arquivo}",
               "// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md."]
        for aviso in self.f.avisos_ghidra:
            cab.append(f"// Aviso do Ghidra: {aviso.strip()}")
        linhas = cab + ["namespace FF1.Game;", "", "public static partial class Jogo", "{",
                        f"    [Ps1(0x{e:08X})]",
                        f"    public static {cs_tipo(self.tipo_ret)} {nome}({', '.join(params)})"
                        + (f"   // {', '.join(coment_params)}" if coment_params else ""),
                        "    {"]
        if self.tam_quadro:
            linhas.append(f"        using var quadro = new Quadro({self.tam_quadro});   // locais com endereço: "
                          + ", ".join(f"{n} +0x{d:X}" for n, d in self.quadro.items()))
        for n in self.ordem_locais:
            if n in self.quadro:
                continue
            t = self.locais[n]
            coment = f"   // {descrever_c(t)}" if eh_ptr(t) else ""
            linhas.append(f"        {cs_tipo(t)} {n};{coment}")
        if self.ordem_locais:
            linhas.append("")
        for motivo in self.revisar:
            linhas.append(f"#error REVISAR: {motivo}")
        linhas += corpo + ["    }", "}"]
        return "\n".join(linhas) + "\n"


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    if not args:
        print(__doc__)
        sys.exit(1)
    endereco = int(args[0], 16)
    t = Tradutor(endereco)
    codigo = t.gerar()
    if "--mostrar" in sys.argv:
        print(codigo)
        return
    fila = t.fila
    nivel = int(fila["nivel"]) if fila else 0
    nome_arq = f"F_{endereco:08X}_{t.f.ast.decl.name}.cs"
    if "--saida" in sys.argv:
        pasta = sys.argv[sys.argv.index("--saida") + 1]
    else:
        pasta = os.path.join(SRC, "FF1.Game", "Funcoes", f"N{nivel:02d}")
    os.makedirs(pasta, exist_ok=True)
    caminho = os.path.join(pasta, nome_arq)
    if os.path.exists(caminho) and "--forcar" not in sys.argv:
        print(f"Já existe: {caminho} (use --forcar para sobrescrever)")
        sys.exit(1)
    open(caminho, "w", encoding="utf-8", newline="\n").write(codigo)
    print(f"Gravado: {caminho}")
    if t.revisar:
        print(f"{len(t.revisar)} ponto(s) para REVISAR (o projeto não compila até resolver):")
        for m in t.revisar:
            print("  - " + m)


if __name__ == "__main__":
    main()
