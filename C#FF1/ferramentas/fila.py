"""
fila.py — Controla a fila de funções a portar (C#FF1/FILA_DE_FUNCOES.tsv).

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\fila.py" status              resumo do progresso
    python -I "C#FF1\\ferramentas\\fila.py" proxima             mostra a próxima função a portar
    python -I "C#FF1\\ferramentas\\fila.py" conferir 80014498   confere o .cs contra o .c (não muda nada)
    python -I "C#FF1\\ferramentas\\fila.py" concluir 80014498   confere e, se passar, marca FEITO
    python -I "C#FF1\\ferramentas\\fila.py" verificado 80014498 marca VERIFICADO (passou no teste diferencial)
    python -I "C#FF1\\ferramentas\\fila.py" bloquear 80014498 "motivo"   marca BLOQUEADO e registra o motivo

Status possíveis: PENDENTE -> FEITO -> VERIFICADO.  BLOQUEADO = precisa de ajuda humana.

Caminho obrigatório do arquivo C# de cada função:
    C#FF1/src/FF1.Game/Funcoes/N<nivel com 2 dígitos>/F_<ENDERECO>_<nome>.cs
    exemplo: C#FF1/src/FF1.Game/Funcoes/N00/F_80014498_reset_game_vars.cs

A conferência (heurística) verifica se no .cs aparecem:
  1. o atributo [Ps1(0x<ENDERECO>)]
  2. toda constante numérica do .c (|valor| >= 2), aceitando também o complemento de 32/16/8 bits
  3. todo endereço de global/rótulo do .c (DAT_800xxxxx, PTR_..., s_..._800xxxxx, LAB_...)
  4. toda função chamada no .c (pelo mesmo nome)
Falso positivo? Escreva no .cs um comentário:  // conferir-ignora: 0x10 FUN_80012345
e explique no comentário ao lado POR QUE aquilo não aparece.
"""
import csv
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FF1 = os.path.join(RAIZ, "C#FF1")
FILA = os.path.join(FF1, "FILA_DE_FUNCOES.tsv")
REF = os.path.join(FF1, "referencia", "GAME")
LOG_BLOQUEIOS = os.path.join(FF1, "BLOQUEIOS.md")

PALAVRAS_C = set("""if else while for do switch case default break continue return goto sizeof
void int uint short ushort char uchar byte sbyte long ulong longlong ulonglong float double bool
undefined undefined1 undefined2 undefined4 undefined8 code dword word true false""".split())


def ler_fila():
    with open(FILA, encoding="utf-8") as f:
        return list(csv.DictReader(f, delimiter="\t"))


def gravar_fila(linhas):
    campos = ["ordem", "endereco", "nome", "tamanho_bytes", "nivel", "ciclo",
              "chama_jogo", "chama_biblioteca", "status", "arquivo_cs"]
    with open(FILA, "w", encoding="utf-8", newline="\n") as f:
        w = csv.DictWriter(f, fieldnames=campos, delimiter="\t", lineterminator="\n")
        w.writeheader()
        w.writerows(linhas)


def caminho_cs(linha):
    return os.path.join(FF1, "src", "FF1.Game", "Funcoes", "N%02d" % int(linha["nivel"]),
                        "F_%s_%s.cs" % (linha["endereco"], linha["nome"]))


def caminho_c(endereco):
    for nome in os.listdir(REF):
        if nome.startswith(endereco + "_") and nome.endswith(".c"):
            return os.path.join(REF, nome)
    return None


def achar(linhas, endereco):
    endereco = endereco.upper().replace("0X", "")
    for l in linhas:
        if l["endereco"] == endereco:
            return l
    print("ERRO: endereço %s não está na fila." % endereco)
    sys.exit(1)


def numeros(texto):
    vals = set()
    for m in re.finditer(r"(?<![\w.])(0x[0-9a-fA-F]+|\d+)(?:[uUlL]{0,3})(?![\w.])", texto):
        tok = m.group(1)
        v = int(tok, 16) if tok.lower().startswith("0x") else int(tok)
        vals.add(v & 0xFFFFFFFF)
    return vals


def conferir(linha, silencioso=False):
    arq_c = caminho_c(linha["endereco"])
    arq_cs = caminho_cs(linha)
    problemas = []
    if not os.path.exists(arq_cs):
        return ["arquivo C# não existe: %s" % arq_cs]
    c = open(arq_c, encoding="utf-8").read()
    corpo_c = "\n".join(l for l in c.splitlines() if not l.startswith("//"))
    corpo_c = re.sub(r"/\*.*?\*/", "", corpo_c, flags=re.S)
    cs = open(arq_cs, encoding="utf-8-sig").read()
    ignora = set()
    for m in re.finditer(r"conferir-ignora:([^\n]*)", cs):
        ignora.update(m.group(1).split())
    ign_vals = set()
    for t in ignora:
        try:
            ign_vals.add(int(t, 16) if t.lower().startswith("0x") else int(t))
        except ValueError:
            pass

    if not re.search(r"\[Ps1\(0x%s\)\]" % linha["endereco"], cs, re.I):
        problemas.append("falta o atributo [Ps1(0x%s)] no método" % linha["endereco"])

    # 2. constantes (ignora a linha de assinatura e nomes com sufixo numérico)
    sem_ids = re.sub(r"\b[A-Za-z_]\w*", " ", corpo_c)
    vals_cs = numeros(re.sub(r"\b[A-Za-z_]\w*", " ", cs))
    for v in sorted(numeros(sem_ids)):
        if v < 2 or v in ign_vals:
            continue
        alternativas = {v, (-v) & 0xFFFFFFFF, (0x10000 - v) & 0xFFFF, (0x100 - v) & 0xFF, (0x100000000 - v) & 0xFFFFFFFF}
        if not (alternativas & vals_cs):
            problemas.append("constante 0x%X (%d) do C não aparece no C#" % (v, v))

    # 3. globais / rótulos com endereço
    texto_cs_upper = cs.upper()
    for m in re.finditer(r"\b(?:_?DAT|PTR|s|u|LAB|switchD|caseD)_\w*?([0-9a-fA-F]{8})\b", corpo_c):
        addr = m.group(1).upper()
        if addr in ignora or m.group(0) in ignora:
            continue
        if addr not in texto_cs_upper:
            problemas.append("global/rótulo %s (0x%s) não aparece no C#" % (m.group(0), addr))

    # 4. chamadas
    for m in re.finditer(r"\b([A-Za-z_]\w*)\s*\(", corpo_c):
        nome = m.group(1)
        if nome in PALAVRAS_C or nome in ignora or nome == linha["nome"]:
            continue
        if not re.search(r"\b%s\b" % re.escape(nome), cs):
            problemas.append("chamada a %s() não aparece no C#" % nome)

    return sorted(set(problemas))


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    cmd = sys.argv[1]
    linhas = ler_fila()

    if cmd == "status":
        cont = {}
        for l in linhas:
            cont[l["status"]] = cont.get(l["status"], 0) + 1
        print("Total: %d funções" % len(linhas))
        for k in ("PENDENTE", "FEITO", "VERIFICADO", "BLOQUEADO"):
            print("  %-10s %d" % (k, cont.get(k, 0)))
        niveis = {}
        for l in linhas:
            n = int(l["nivel"])
            niveis.setdefault(n, [0, 0])
            niveis[n][0] += 1
            if l["status"] in ("FEITO", "VERIFICADO"):
                niveis[n][1] += 1
        print("Por nível (feitas/total):")
        print("  " + "  ".join("N%02d:%d/%d" % (n, v[1], v[0]) for n, v in sorted(niveis.items())))

    elif cmd == "proxima":
        prontas = {l["endereco"] for l in linhas if l["status"] in ("FEITO", "VERIFICADO")}
        for l in linhas:
            if l["status"] != "PENDENTE":
                continue
            faltam = [c for c in l["chama_jogo"].split(",") if c and c not in prontas]
            print("PRÓXIMA FUNÇÃO A PORTAR")
            print("  ordem:          %s" % l["ordem"])
            print("  endereço PS1:   0x%s" % l["endereco"])
            print("  nome:           %s" % l["nome"])
            print("  tamanho:        %s bytes%s" % (l["tamanho_bytes"],
                  "   <-- GRANDE: siga a seção 'Funções grandes' da FASE_9" if int(l["tamanho_bytes"]) > 1500 else ""))
            print("  nível:          %s" % l["nivel"])
            print("  C de referência: %s" % caminho_c(l["endereco"]))
            print("  criar o C# em:  %s" % caminho_cs(l))
            print("  chama (jogo):   %s" % (l["chama_jogo"] or "(nada)"))
            print("  chama (PsyQ):   %s" % (l["chama_biblioteca"] or "(nada)"))
            if faltam:
                print("  ATENÇÃO: chama funções ainda não portadas: %s" % ",".join(faltam))
                print("           Isso não deveria acontecer na ordem da fila. Marque BLOQUEADO e avise.")
            return
        print("Nenhuma função PENDENTE. A fase 9 terminou.")

    elif cmd in ("conferir", "concluir"):
        l = achar(linhas, sys.argv[2])
        probs = conferir(l)
        if probs:
            print("CONFERÊNCIA FALHOU para 0x%s %s:" % (l["endereco"], l["nome"]))
            for p in probs:
                print("  - " + p)
            print("Corrija o C# (ou use '// conferir-ignora:' com justificativa) e rode de novo.")
            sys.exit(1)
        print("CONFERÊNCIA OK para 0x%s %s" % (l["endereco"], l["nome"]))
        if cmd == "concluir":
            l["status"] = "FEITO"
            l["arquivo_cs"] = os.path.relpath(caminho_cs(l), FF1).replace("\\", "/")
            gravar_fila(linhas)
            print("Marcada como FEITO na fila.")

    elif cmd == "verificado":
        l = achar(linhas, sys.argv[2])
        if l["status"] not in ("FEITO", "VERIFICADO"):
            print("ERRO: só pode marcar VERIFICADO uma função que já está FEITO.")
            sys.exit(1)
        l["status"] = "VERIFICADO"
        gravar_fila(linhas)
        print("Marcada como VERIFICADO.")

    elif cmd == "bloquear":
        l = achar(linhas, sys.argv[2])
        motivo = " ".join(sys.argv[3:]) or "(sem motivo informado)"
        l["status"] = "BLOQUEADO"
        gravar_fila(linhas)
        with open(LOG_BLOQUEIOS, "a", encoding="utf-8") as f:
            f.write("- 0x%s %s: %s\n" % (l["endereco"], l["nome"], motivo))
        print("Marcada como BLOQUEADO. Motivo registrado em BLOQUEIOS.md")
    else:
        print("Comando desconhecido: %s" % cmd)
        print(__doc__)
        sys.exit(1)


if __name__ == "__main__":
    main()
