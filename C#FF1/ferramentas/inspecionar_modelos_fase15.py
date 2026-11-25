"""Confere estruturas MOD, ACH e ADT do piloto sem exportar geometria ou texturas."""

from argparse import ArgumentParser
from collections import Counter
from hashlib import sha256
from pathlib import Path
from struct import unpack_from


def exigir(condicao, detalhe):
    if not condicao:
        raise ValueError(detalhe)


def recursos(caminho, nomes):
    dados = caminho.read_bytes()
    quantidade, = unpack_from(">I", dados)
    fim_tabela = 4 + quantidade * 20
    exigir(fim_tabela <= len(dados), f"Diretório WAD truncado: {caminho.name}")
    encontrados = {}
    for i in range(quantidade):
        nome, tamanho, inicio = unpack_from(">12sII", dados, 4 + i * 20)
        nome = nome.rstrip(b"\0").decode("ascii")
        if nome not in nomes:
            continue
        exigir(nome not in encontrados, f"Recurso repetido: {nome}")
        exigir(fim_tabela <= inicio <= inicio + tamanho <= len(dados), f"Limites WAD inválidos: {nome}")
        encontrados[nome] = (inicio, memoryview(dados)[inicio:inicio + tamanho])
    exigir(encontrados.keys() == set(nomes), f"Recursos ausentes: {set(nomes) - encontrados.keys()}")
    return encontrados


def malha(nome, deslocamento, dados):
    _, vertices, n_vertices, faces, n_faces = unpack_from("<5I", dados)
    vertices += 4
    faces += 4
    exigir(vertices + n_vertices * 8 == faces, f"Limite do bloco XYZ inválido: {nome}")
    exigir(faces + n_faces * 12 <= len(dados), f"Limite do bloco de faces inválido: {nome}")
    linhas = 0
    indices = set()
    materiais = set()
    for i in range(n_faces):
        v0, v1, v2, v3, _, material = unpack_from("<6H", dados, faces + 12 * i)
        if v3 & 0x8000:
            linhas += 1
            usados = (v0, v1)
        else:
            usados = (v0, v1, v2, v3)
            exigir(material % 12 == 0, f"Material desalinhado: {nome}, face {i}")
            materiais.add(material // 12)
        for xy in usados:
            exigir(xy % 4 == 0 and xy // 4 < n_vertices, f"Índice fora do buffer: {nome}, face {i}")
            indices.add(xy // 4)
    print(f"{nome}: WAD+0x{deslocamento:X}, {len(dados)} bytes, SHA-256 {sha256(dados).hexdigest()}")
    print(f"  XYZ+0x{vertices:X}, faces+0x{faces:X}, {n_vertices} vértices, "
          f"{n_faces - linhas} quads, {linhas} linhas, {len(indices)} índices distintos, "
          f"{len(materiais)} materiais locais")
    return n_vertices, vertices


def esqueleto(dados, n_vertices, inicio_vertices):
    tamanho, n_juntas, inicio_nos, n_blocos = unpack_from("<4I", dados, 20)
    exigir(tamanho + 4 == len(dados), "Tamanho de ACH diverge do diretório.")
    pos = 4 + inicio_nos
    exigir(pos == 36 + n_blocos * 4, "Tabela de blocos diverge do primeiro nó.")
    blocos = unpack_from(f"<{n_blocos}I", dados, 36)
    exigir(sum(blocos) == n_vertices, "Os blocos não cobrem todos os vértices.")

    pilha = 0
    juntas = [0]
    profundidade = 0
    comandos = Counter()
    while pos < inicio_vertices:
        codigo, = unpack_from("<I", dados, pos)
        comandos[codigo] += 1
        if codigo == 0:
            exigir(not pilha and pos + 4 == inicio_vertices, "Fim inesperado da árvore ACH.")
            break
        if codigo == 1:
            pilha += 1
            profundidade = max(profundidade, pilha)
        elif codigo == 2:
            exigir(pilha, "Restauração sem matriz empilhada.")
            pilha -= 1
        else:
            exigir(codigo == 3 and pos + 48 < inicio_vertices, "Registro de transformação ACH desconhecido.")
            junta, = unpack_from("<I", dados, pos + 32)
            juntas.append(junta)
            pos += 44
        pos += 4
    exigir(pos + 4 == inicio_vertices and comandos[0] == 1, "Fim da árvore ausente.")
    exigir(len(juntas) == n_blocos + 1 == n_juntas and set(juntas) == set(range(n_juntas)),
           "Relação entre blocos e juntas inválida.")
    print(f"  {n_juntas} juntas com raiz, {n_blocos} blocos XYZ, "
          f"{comandos[1]} empilhamentos, profundidade de pilha {profundidade}")
    return n_juntas


def animacoes(deslocamento, dados, n_juntas):
    pos = 0
    clipes = quadros = 0
    while pos < len(dados) and dados[pos] != 0:
        nome, tamanho, n_quadros = unpack_from("<8sII", dados, pos)
        nome = nome.rstrip(b"\0").decode("ascii")
        fim = pos + 8 + tamanho
        tabela_fim = pos + 16 + n_quadros * 4
        exigir(n_quadros > 0 and tabela_fim <= fim <= len(dados), f"Limites ADT inválidos: {nome}")
        for i in range(n_quadros):
            descritor, = unpack_from("<I", dados, pos + 16 + i * 4)
            quadro = pos + 16 + (descritor & 0xFFFF)
            exigir(tabela_fim <= quadro and quadro + 13 <= fim, f"Quadro ADT fora do clipe: {nome}, {i}")
            exigir(quadro + 13 + dados[quadro + 12] <= fim, f"Máscara ADT truncada: {nome}, {i}")
        clipes += 1
        quadros += n_quadros
        pos = fim
    exigir(pos == len(dados) - 1 and dados[pos] == 0, "Terminação ADT inválida.")
    print(f"HAWK.ADT: WAD+0x{deslocamento:X}, {len(dados)} bytes, SHA-256 {sha256(dados).hexdigest()}")
    print(f"  {clipes} clipes, {quadros} quadros, {3 * n_juntas} canais por pose de acordo com FUN_80011a50")


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--dados", type=Path, default=Path(__file__).resolve().parents[1] / "dados" / "iso")
    dados = parser.parse_args().dados
    fixos = recursos(dados / "MODFILES" / "MODELS11.WAD",
                     ("LAMP.MOD", "STG1WALL.MOD", "POLICAR.MOD", "PCARBOD1.MOD"))
    for nome, entrada in fixos.items():
        malha(nome, *entrada)
    hawk = recursos(dados / "CHAR" / "HAWK.WAD", ("HAWK.ACH", "HAWK.ADT"))
    deslocamento, ach = hawk["HAWK.ACH"]
    n_vertices, inicio_vertices = malha("HAWK.ACH", deslocamento, ach)
    n_juntas = esqueleto(ach, n_vertices, inicio_vertices)
    animacoes(*hawk["HAWK.ADT"], n_juntas)


if __name__ == "__main__":
    main()
