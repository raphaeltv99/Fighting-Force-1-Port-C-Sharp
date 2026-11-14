"""
extrair_disco.py — Decifra os arquivos de dados da versão Steam do Fighting Force 1 e extrai o CD.

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\extrair_disco.py"

O que faz (tudo verificado em 2026-11-13):
  1. Os arquivos game/ff1_v3/DISC*.cd e scripts/*.els estão cifrados com XOR simples usando os
     16 bytes de data.key. O byte na posição N do arquivo é decifrado com key[N % 16].
  2. DISC.cd decifrado é um arquivo .cue (texto). DISC01.cd decifrado é a trilha de dados
     (MODE2/2352, imagem crua do CD). DISC02..DISC27 decifrados são trilhas de áudio CD-DA
     (PCM 16 bits, estéreo, 44100 Hz, little-endian, sem cabeçalho).
  3. A trilha de dados tem um sistema de arquivos ISO9660. Cada setor tem 2352 bytes; os dados do
     usuário (2048 bytes) começam no byte 24 do setor (MODE2 Form1).

Saída: C#FF1/dados/
    DISC.cue                 cue decifrado
    DISC01.bin               trilha de dados decifrada (imagem crua 2352 bytes/setor)
    audio/TRACK02.raw ...    trilhas de áudio decifradas (PCM cru)
    iso/...                  todos os arquivos do CD (GAME.EXE, FF.EXE, CHAR/HAWK.WAD, ...)
    elf/GAME.elf, elf/FF.elf GAME.EXE e FF.EXE embrulhados em ELF MIPS para o Ghidra
    scripts_decifrados/*.lua scripts .els da Steam decifrados (contêm endereços úteis)
    MANIFESTO.tsv            caminho, lba, tamanho, md5 de cada arquivo do ISO
"""
import hashlib
import os
import struct
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SAIDA = os.path.join(RAIZ, "C#FF1", "dados")
SETOR = 2352
DADOS_NO_SETOR = 24  # MODE2 Form1: 12 sync + 4 header + 8 subheader

# Valores esperados para verificar que a extração deu certo.
MD5_ESPERADO = {
    "GAME.EXE": "710d16162394c279cc45496a09bf8523",
    "FF.EXE": "99ee15a99a5324de28ae6e2ef130110f",
    "SLUS_004.33": "3601e52cb4625a30c7a4588d1e2a89e9",
    "SYSTEM.CNF": "61045607862aed807797518662b7d7de",
}


def ler_chave():
    chave = open(os.path.join(RAIZ, "data.key"), "rb").read()
    assert len(chave) == 16, "data.key deveria ter 16 bytes"
    return chave


def decifrar_arquivo(origem, destino, chave):
    """Decifra um arquivo inteiro em blocos (funciona com arquivos grandes)."""
    os.makedirs(os.path.dirname(destino), exist_ok=True)
    chave_rep = chave * (1024 * 1024 // 16)  # 1 MiB de chave repetida
    with open(origem, "rb") as fi, open(destino, "wb") as fo:
        while True:
            bloco = fi.read(len(chave_rep))  # tamanho múltiplo de 16: a posição da chave se mantém
            if not bloco:
                break
            k = chave_rep[:len(bloco)]
            x = int.from_bytes(bloco, "little") ^ int.from_bytes(k, "little")
            fo.write(x.to_bytes(len(bloco), "little"))


def psxexe_para_elf(exe_bytes):
    """Embrulha um PS-X EXE num ELF32 MIPS little-endian com um segmento, para o Ghidra abrir."""
    assert exe_bytes[:8] == b"PS-X EXE", "não é um PS-X EXE"
    pc0, _gp, t_addr, t_size = struct.unpack("<4I", exe_bytes[0x10:0x20])
    texto = exe_bytes[0x800:0x800 + t_size]
    shstr = b"\0.text\0.shstrtab\0"
    off_texto = 0x1000
    off_shstr = off_texto + len(texto)
    off_sh = (off_shstr + len(shstr) + 3) & ~3
    eh = b"\x7fELF" + bytes([1, 1, 1, 0]) + bytes(8)
    # e_type=EXEC, e_machine=MIPS(8), version, entry, phoff, shoff, flags, ehsize, phentsize, phnum, shentsize, shnum, shstrndx
    eh += struct.pack("<HHIIIIIHHHHHH", 2, 8, 1, pc0, 52, off_sh, 0x1000, 52, 32, 1, 40, 3, 2)
    ph = struct.pack("<8I", 1, off_texto, t_addr, t_addr, len(texto), len(texto), 7, 0x1000)
    sh_nulo = bytes(40)
    sh_texto = struct.pack("<10I", 1, 1, 7, t_addr, off_texto, len(texto), 0, 0, 16, 0)
    sh_str = struct.pack("<10I", 7, 3, 0, 0, off_shstr, len(shstr), 0, 0, 1, 0)
    saida = bytearray(eh + ph)
    saida += bytes(off_texto - len(saida)) + texto + shstr
    saida += bytes(off_sh - len(saida)) + sh_nulo + sh_texto + sh_str
    return bytes(saida), pc0, t_addr, t_size


class ImagemCD:
    def __init__(self, caminho_bin):
        self.f = open(caminho_bin, "rb")

    def setor(self, lba):
        self.f.seek(lba * SETOR + DADOS_NO_SETOR)
        return self.f.read(2048)

    def ler(self, lba, tamanho):
        n = (tamanho + 2047) // 2048
        return b"".join(self.setor(lba + i) for i in range(n))[:tamanho]


def listar_iso(cd):
    """Percorre o ISO9660 e devolve [(caminho, lba, tamanho)]."""
    pvd = cd.setor(16)
    assert pvd[1:6] == b"CD001", "setor 16 não é o Primary Volume Descriptor"
    raiz = pvd[156:156 + 34]
    resultado = []

    def andar(lba, tamanho, prefixo):
        dados = cd.ler(lba, tamanho)
        p = 0
        while p < len(dados):
            comp = dados[p]
            if comp == 0:  # fim dos registros neste setor
                p = (p // 2048 + 1) * 2048
                continue
            reg = dados[p:p + comp]
            p += comp
            e_lba = struct.unpack("<I", reg[2:6])[0]
            e_tam = struct.unpack("<I", reg[10:14])[0]
            flags = reg[25]
            nome = reg[33:33 + reg[32]]
            if nome in (b"\x00", b"\x01"):
                continue
            nome = nome.decode("ascii").split(";")[0]
            if flags & 2:
                andar(e_lba, e_tam, prefixo + nome + "/")
            else:
                resultado.append((prefixo + nome, e_lba, e_tam))

    andar(struct.unpack("<I", raiz[2:6])[0], struct.unpack("<I", raiz[10:14])[0], "")
    return resultado


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    chave = ler_chave()
    pasta_jogo = os.path.join(RAIZ, "game", "ff1_v3")
    os.makedirs(SAIDA, exist_ok=True)

    print("[1/5] Decifrando DISC.cd (cue)...")
    decifrar_arquivo(os.path.join(pasta_jogo, "DISC.cd"), os.path.join(SAIDA, "DISC.cue"), chave)

    print("[2/5] Decifrando DISC01.cd (trilha de dados, ~230 MB)...")
    caminho_bin = os.path.join(SAIDA, "DISC01.bin")
    decifrar_arquivo(os.path.join(pasta_jogo, "DISC01.cd"), caminho_bin, chave)

    print("[3/5] Decifrando trilhas de áudio DISC02..DISC27...")
    for n in range(2, 28):
        decifrar_arquivo(os.path.join(pasta_jogo, "DISC%02d.cd" % n),
                         os.path.join(SAIDA, "audio", "TRACK%02d.raw" % n), chave)

    print("[4/5] Extraindo arquivos do ISO9660...")
    cd = ImagemCD(caminho_bin)
    arquivos = listar_iso(cd)
    with open(os.path.join(SAIDA, "MANIFESTO.tsv"), "w", encoding="utf-8", newline="\n") as man:
        man.write("caminho\tlba\ttamanho\tmd5\n")
        for caminho, lba, tam in arquivos:
            dados = cd.ler(lba, tam)
            destino = os.path.join(SAIDA, "iso", *caminho.split("/"))
            os.makedirs(os.path.dirname(destino), exist_ok=True)
            open(destino, "wb").write(dados)
            man.write("%s\t%d\t%d\t%s\n" % (caminho, lba, tam, hashlib.md5(dados).hexdigest()))
    print("      %d arquivos extraídos" % len(arquivos))

    print("[5/5] Gerando ELF e decifrando scripts .els...")
    for nome in ("GAME.EXE", "FF.EXE"):
        exe = open(os.path.join(SAIDA, "iso", nome), "rb").read()
        elf, pc0, t_addr, t_size = psxexe_para_elf(exe)
        os.makedirs(os.path.join(SAIDA, "elf"), exist_ok=True)
        open(os.path.join(SAIDA, "elf", nome.split(".")[0] + ".elf"), "wb").write(elf)
        print("      %s: entrada=0x%08X carga=0x%08X tamanho=0x%X" % (nome, pc0, t_addr, t_size))
    for nome in os.listdir(os.path.join(RAIZ, "scripts")):
        if nome.endswith(".els"):
            decifrar_arquivo(os.path.join(RAIZ, "scripts", nome),
                             os.path.join(SAIDA, "scripts_decifrados", nome[:-4] + ".lua"), chave)

    print()
    print("VERIFICAÇÃO:")
    tudo_ok = True
    for nome, esperado in MD5_ESPERADO.items():
        real = hashlib.md5(open(os.path.join(SAIDA, "iso", nome), "rb").read()).hexdigest()
        ok = real == esperado
        tudo_ok = tudo_ok and ok
        print("  %-12s %s  %s" % (nome, real, "OK" if ok else "ERRADO (esperado %s)" % esperado))
    print("  total de arquivos no ISO: %d (esperado 217)" % len(arquivos))
    tudo_ok = tudo_ok and len(arquivos) == 217
    print()
    print("RESULTADO: " + ("SUCESSO" if tudo_ok else "FALHOU — não continue, avise o usuário"))
    sys.exit(0 if tudo_ok else 1)


if __name__ == "__main__":
    main()
