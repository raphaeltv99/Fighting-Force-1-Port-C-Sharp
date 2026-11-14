"""
gerar_fila.py — Cria C#FF1/FILA_DE_FUNCOES.tsv, a lista de funções do jogo a portar, em ordem.

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\gerar_fila.py"

Regras:
  - Funções de biblioteca PsyQ (coluna biblioteca=1 no _INDEX.tsv) NÃO entram na fila: elas são
    reimplementadas na fase 5 (camada de plataforma).
  - A ordem é "folhas primeiro": nível 0 = função que não chama nenhuma outra função do jogo;
    nível N = chama funções de nível até N-1. Assim, quando você porta uma função, tudo que ela chama
    já está portado. Ciclos (recursão) recebem o mesmo nível e são marcados na coluna "ciclo".
  - Se a fila já existir, o STATUS de cada função é preservado (não perde o progresso).
"""
import csv
import os
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
INDICE = os.path.join(RAIZ, "C#FF1", "referencia", "GAME", "_INDEX.tsv")
FILA = os.path.join(RAIZ, "C#FF1", "FILA_DE_FUNCOES.tsv")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if not os.path.exists(INDICE):
        print("ERRO: não achei %s. Rode a fase 2 (descompilar.ps1) primeiro." % INDICE)
        sys.exit(1)
    funcs = {}
    with open(INDICE, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            r["chama"] = [c for c in r["chama"].split(",") if c]
            funcs[r["endereco"]] = r
    jogo = {a: r for a, r in funcs.items() if r["biblioteca"] == "0"}

    # nível por iteração (ponto fixo) com limite para ciclos
    nivel = {a: 0 for a in jogo}
    for _ in range(200):
        mudou = False
        for a, r in jogo.items():
            filhos = [c for c in r["chama"] if c in jogo and c != a]
            novo = 1 + max((nivel[c] for c in filhos), default=-1)
            if novo != nivel[a] and novo < 200:
                nivel[a] = novo
                mudou = True
        if not mudou:
            break
    em_ciclo = {a for a in jogo if nivel[a] >= 150}

    status_antigo = {}
    if os.path.exists(FILA):
        with open(FILA, encoding="utf-8") as f:
            for r in csv.DictReader(f, delimiter="\t"):
                status_antigo[r["endereco"]] = (r["status"], r["arquivo_cs"])

    ordem = sorted(jogo, key=lambda a: (nivel[a], a))
    with open(FILA, "w", encoding="utf-8", newline="\n") as f:
        w = csv.writer(f, delimiter="\t", lineterminator="\n")
        w.writerow(["ordem", "endereco", "nome", "tamanho_bytes", "nivel", "ciclo",
                    "chama_jogo", "chama_biblioteca", "status", "arquivo_cs"])
        for i, a in enumerate(ordem, 1):
            r = jogo[a]
            chama_jogo = [c for c in r["chama"] if c in jogo]
            chama_lib = [funcs[c]["nome"] for c in r["chama"] if c in funcs and funcs[c]["biblioteca"] == "1"]
            st, cs = status_antigo.get(a, ("PENDENTE", ""))
            w.writerow([i, a, r["nome"], r["tamanho_bytes"], nivel[a], "SIM" if a in em_ciclo else "",
                        ",".join(chama_jogo), ",".join(chama_lib), st, cs])
    total_bytes = sum(int(jogo[a]["tamanho_bytes"]) for a in jogo)
    print("Fila gerada: %s" % FILA)
    print("Funções do jogo: %d  (biblioteca excluída: %d)" % (len(jogo), len(funcs) - len(jogo)))
    print("Tamanho total do código do jogo: %d bytes" % total_bytes)
    print("Nível máximo: %d   Funções em ciclo: %d" % (max(nivel.values()), len(em_ciclo)))


if __name__ == "__main__":
    main()
