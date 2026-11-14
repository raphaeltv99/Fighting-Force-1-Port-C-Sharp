"""
onde.py — Diz em qual função do GAME.EXE fica um endereço (útil para ler avisos do log: "PC=0x8006F123").

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\onde.py" 8006F123 [outro endereço ...]

Mostra: a função que contém o endereço, se é de biblioteca, o arquivo .c de referência e o status na fila.
"""
import csv
import os
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FF1 = os.path.join(RAIZ, "C#FF1")
INDICE = os.path.join(FF1, "referencia", "GAME", "_INDEX.tsv")
FILA = os.path.join(FF1, "FILA_DE_FUNCOES.tsv")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    funcs = []
    with open(INDICE, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            funcs.append((int(r["endereco"], 16), int(r["tamanho_bytes"]), r))
    funcs.sort()
    status = {}
    if os.path.exists(FILA):
        with open(FILA, encoding="utf-8") as f:
            for r in csv.DictReader(f, delimiter="\t"):
                status[r["endereco"]] = r["status"]
    for arg in sys.argv[1:]:
        a = int(arg.replace("0x", "").replace("0X", ""), 16) | 0x80000000
        achou = None
        for inicio, tam, r in funcs:
            if inicio <= a < inicio + tam:
                achou = (inicio, r)
                break
        if not achou:
            print("0x%08X: fora de qualquer função conhecida (dado, BIOS ou hardware)" % a)
            continue
        inicio, r = achou
        tipo = "BIBLIOTECA PsyQ" if r["biblioteca"] == "1" else "JOGO"
        print("0x%08X: dentro de %s (0x%s, +0x%X) [%s]" % (a, r["nome"], r["endereco"], a - inicio, tipo))
        print("    C de referência: referencia/GAME/%s" % r["arquivo"])
        if r["endereco"] in status:
            print("    status na fila: %s" % status[r["endereco"]])


if __name__ == "__main__":
    main()
