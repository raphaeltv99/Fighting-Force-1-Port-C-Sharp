#!/usr/bin/env python3
"""T14.4 — Compara a RAM gravada pelos dois PCs numa dessincronia do jogo online.

Cada PC grava, em %LOCALAPPDATA%\\FightingForce1\\dessincronias, o arquivo
dessincronia-<SALA>-quadro<N>-jogador<1|2>.ram (a RAM principal, 0x80000000 a 0x801E0000, no quadro
em que os hashes diferiram). Junte os dois arquivos num PC e rode:

    python ferramentas/comparar_ram.py jogador1.ram jogador2.ram

A saída lista as faixas de endereços diferentes (endereço do PS1, tamanho e os primeiros bytes de cada
lado), que dizem qual parte do jogo divergiu.
"""
import sys


def faixas(a: bytes, b: bytes, juntar: int = 16):
    """Faixas [inicio, fim) diferentes, juntando buracos menores que 'juntar' bytes."""
    resultado = []
    i, n = 0, min(len(a), len(b))
    while i < n:
        if a[i] == b[i]:
            i += 1
            continue
        inicio = fim = i
        while i < n and (a[i] != b[i] or i - fim < juntar):
            if a[i] != b[i]:
                fim = i + 1
            i += 1
        resultado.append((inicio, fim))
    return resultado


def main() -> int:
    if len(sys.argv) != 3:
        print(__doc__)
        return 2
    with open(sys.argv[1], "rb") as f:
        a = f.read()
    with open(sys.argv[2], "rb") as f:
        b = f.read()
    if len(a) != len(b):
        print(f"Tamanhos diferentes: {len(a)} e {len(b)} bytes.")
    lista = faixas(a, b)
    total = sum(fim - inicio for inicio, fim in lista)
    print(f"{len(lista)} faixas diferentes, {total} bytes no total.")
    for inicio, fim in lista[:200]:
        tamanho = fim - inicio
        mostrar = min(tamanho, 16)
        print(f"0x{0x80000000 + inicio:08X}  {tamanho:6d} bytes   "
              f"{a[inicio:inicio + mostrar].hex(' ')}  |  {b[inicio:inicio + mostrar].hex(' ')}")
    if len(lista) > 200:
        print(f"... e mais {len(lista) - 200} faixas.")
    return 0 if not lista else 1


if __name__ == "__main__":
    sys.exit(main())
