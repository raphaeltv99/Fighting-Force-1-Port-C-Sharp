"""
classificar_pureza.py — Gera C#FF1/PUREZA.tsv: quais funções do jogo podem ser verificadas SOZINHAS.

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\classificar_pureza.py"

Uma função é PURA quando tudo que ela faz (incluindo as funções que ela chama, em qualquer
profundidade) só lê/escreve a RAM, o scratchpad e o GTE. Funções puras podem ser rodadas duas vezes
(original e C#) a partir do mesmo estado e comparadas — é o que o verificador da fase 8 faz.

Uma função é IMPURA se, direta ou indiretamente:
  - chama uma função de biblioteca com efeito fora da RAM (vídeo, CD, controle, som, cartão, tempo,
    eventos — lista FUNCOES_COM_EFEITO abaixo), ou
  - faz chamada por ponteiro de função "(*(code *)...)" (não dá para saber o destino), ou
  - usa setjmp/longjmp.
Funções impuras são verificadas pela comparação de quadros inteiros (fase 8, T8.9).
"""
import csv
import os
import re
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
REF = os.path.join(RAIZ, "C#FF1", "referencia", "GAME")
SAIDA = os.path.join(RAIZ, "C#FF1", "PUREZA.tsv")

FUNCOES_COM_EFEITO = set("""
VSync VSyncCallback VSyncCallbacks DrawSync DrawSyncCallback DrawOTag DrawOTagEnv DrawPrim LoadImage
StoreImage MoveImage ClearImage ClearImage2 PutDrawEnv PutDispEnv ResetGraph SetDispMask SetGraphDebug
LoadClut LoadClut2 LoadTPage
CdInit CdControl CdControlB CdControlF CdSync CdReady CdGetToc CdGetToc2 CdMix CdRead CdReadSync
CdSearchFile CdSetDebug CdStatus CdMode CdFlush CdReset CdReadCallback CdSyncCallback CdReadyCallback
CdDataCallback CdGetSector CdDataSync
SpuInit SpuInitMalloc SpuMalloc SpuSetCommonAttr SpuSetVoiceAttr SpuSetKey SpuSetKeyOnWithAttr
SpuSetReverb SpuSetReverbModeParam SpuSetReverbVoice SpuReserveReverbWorkArea SpuSetTransferMode
SpuSetTransferStartAddr SpuWrite SpuIsTransferCompleted SpuStart SpuClearReverbWorkArea
InitPAD StartPAD StopPAD2 ChangeClearPAD PAD_init InitPAD2 StartPAD2 PAD_init2
InitCARD StartCARD StopCARD InitCARD2 StartCARD2 StopCARD2 _bu_init _card_info _card_load _card_clear
_card_write _new_card open read write close erase format firstfile2 nextfile
OpenEvent EnableEvent TestEvent WaitEvent DeliverEvent EnterCriticalSection ExitCriticalSection
ResetCallback InterruptCallback DMACallback SetRCnt GetRCnt StartRCnt StopRCnt ResetRCnt
ChangeClearRCnt PCcreat PCwrite PCclose PCopen setjmp longjmp
""".split())


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    indice = os.path.join(REF, "_INDEX.tsv")
    if not os.path.exists(indice):
        print("ERRO: rode a fase 2 primeiro.")
        sys.exit(1)
    funcs = {}
    with open(indice, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            r["chama"] = [c for c in r["chama"].split(",") if c]
            funcs[r["endereco"]] = r

    motivo = {}
    for a, r in funcs.items():
        if r["biblioteca"] == "1":
            if r["nome"] in FUNCOES_COM_EFEITO:
                motivo[a] = "biblioteca com efeito: " + r["nome"]
            continue
        texto = open(os.path.join(REF, r["arquivo"]), encoding="utf-8").read()
        if re.search(r"\(\*\(code \*\)", texto):
            motivo[a] = "chamada por ponteiro de função"

    mudou = True
    while mudou:
        mudou = False
        for a, r in funcs.items():
            if a in motivo:
                continue
            for c in r["chama"]:
                if c in motivo:
                    motivo[a] = "chama %s (%s)" % (funcs[c]["nome"], c)
                    mudou = True
                    break

    jogo = [a for a in sorted(funcs) if funcs[a]["biblioteca"] == "0"]
    puras = [a for a in jogo if a not in motivo]
    with open(SAIDA, "w", encoding="utf-8", newline="\n") as f:
        w = csv.writer(f, delimiter="\t", lineterminator="\n")
        w.writerow(["endereco", "nome", "pura", "motivo"])
        for a in jogo:
            w.writerow([a, funcs[a]["nome"], "NAO" if a in motivo else "SIM", motivo.get(a, "")])
    print("Gerado: %s" % SAIDA)
    print("Funções do jogo: %d   puras: %d   impuras: %d" % (len(jogo), len(puras), len(jogo) - len(puras)))


if __name__ == "__main__":
    main()
