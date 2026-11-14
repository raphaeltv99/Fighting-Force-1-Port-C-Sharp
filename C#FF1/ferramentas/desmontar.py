"""
desmontar.py — Desmonta (só leitura) uma função do GAME.EXE em assembly MIPS R3000.

Para que serve: o C do Ghidra às vezes erra a LARGURA de um acesso à memória. Quando aparece o aviso
"Globals starting with '_' overlap smaller symbols", confira cada sw/sh/sb (escrita) e lw/lh/lb (leitura)
aqui antes de escolher W32/W16/W8 no C#. Também serve para conferir operações com/sem sinal.

Uso (a partir da raiz "D:\\Games\\Fighting Force Collection"):
    python -I "C#FF1\\ferramentas\\desmontar.py" 800104A0              função inteira (tamanho do _INDEX.tsv)
    python -I "C#FF1\\ferramentas\\desmontar.py" 800101CC 368          intervalo: endereço e tamanho em bytes
    python -I "C#FF1\\ferramentas\\desmontar.py" 800104A0 --acessos    só loads/stores (com o endereço
                                                                       calculado quando a base veio de lui)

Lê: C#FF1/dados/iso/GAME.EXE (cabeçalho PS-X EXE de 0x800 bytes, carga em 0x80010000).
"""
import csv
import os
import struct
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FF1 = os.path.join(RAIZ, "C#FF1")
EXE = os.path.join(FF1, "dados", "iso", "GAME.EXE")
INDICE = os.path.join(FF1, "referencia", "GAME", "_INDEX.tsv")
CARGA = 0x80010000
CABECALHO = 0x800

R = ["zero", "at", "v0", "v1", "a0", "a1", "a2", "a3", "t0", "t1", "t2", "t3", "t4", "t5", "t6", "t7",
     "s0", "s1", "s2", "s3", "s4", "s5", "s6", "s7", "t8", "t9", "k0", "k1", "gp", "sp", "fp", "ra"]
MEM = {0x20: "lb", 0x21: "lh", 0x22: "lwl", 0x23: "lw", 0x24: "lbu", 0x25: "lhu", 0x26: "lwr",
       0x28: "sb", 0x29: "sh", 0x2A: "swl", 0x2B: "sw", 0x2E: "swr", 0x32: "lwc2", 0x3A: "swc2"}
IMEDIATO = {0x08: "addi", 0x09: "addiu", 0x0A: "slti", 0x0B: "sltiu", 0x0C: "andi", 0x0D: "ori", 0x0E: "xori"}
DESVIO = {0x04: "beq", 0x05: "bne", 0x06: "blez", 0x07: "bgtz"}
ESPECIAL = {0x00: "sll", 0x02: "srl", 0x03: "sra", 0x04: "sllv", 0x06: "srlv", 0x07: "srav", 0x08: "jr",
            0x09: "jalr", 0x0C: "syscall", 0x0D: "break", 0x10: "mfhi", 0x11: "mthi", 0x12: "mflo",
            0x13: "mtlo", 0x18: "mult", 0x19: "multu", 0x1A: "div", 0x1B: "divu", 0x20: "add",
            0x21: "addu", 0x22: "sub", 0x23: "subu", 0x24: "and", 0x25: "or", 0x26: "xor", 0x27: "nor",
            0x2A: "slt", 0x2B: "sltu"}
GP = 0x8008D48C   # valor de gp no GAME.EXE (01_FATOS_VERIFICADOS)


def tamanho_da_funcao(endereco):
    with open(INDICE, encoding="utf-8") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            if int(r["endereco"], 16) == endereco:
                return int(r["tamanho_bytes"]), r.get("nome", "")
    return None, ""


def desmontar(w, a, lui):
    """Devolve (texto, endereço_de_memória_ou_None, é_acesso)."""
    op = w >> 26
    rs, rt, rd, sa = (w >> 21) & 31, (w >> 16) & 31, (w >> 11) & 31, (w >> 6) & 31
    imm = w & 0xFFFF
    simm = imm - 0x10000 if imm & 0x8000 else imm
    if op in MEM:
        alvo = None
        if rs in lui:
            alvo = (lui[rs] + simm) & 0xFFFFFFFF
        elif rs == 28:
            alvo = (GP + simm) & 0xFFFFFFFF
        reg = f"gte{rt}" if op in (0x32, 0x3A) else R[rt]
        return f"{MEM[op]} {reg}, {simm:#x}({R[rs]})", alvo, True
    if op in IMEDIATO:
        valor = hex(imm) if op in (0x0C, 0x0D, 0x0E) else str(simm)
        return f"{IMEDIATO[op]} {R[rt]}, {R[rs]}, {valor}", None, False
    if op == 0x0F:
        return f"lui {R[rt]}, {imm:#x}", None, False
    if op in DESVIO:
        return f"{DESVIO[op]} {R[rs]}, {R[rt]}, {a + 4 + 4 * simm:#010x}", None, False
    if op == 0x01:
        nome = {0: "bltz", 1: "bgez", 16: "bltzal", 17: "bgezal"}.get(rt, f"regimm{rt}")
        return f"{nome} {R[rs]}, {a + 4 + 4 * simm:#010x}", None, False
    if op in (0x02, 0x03):
        return f"{'j' if op == 2 else 'jal'} {(a & 0xF0000000) | ((w & 0x3FFFFFF) << 2):#010x}", None, False
    if op == 0x00:
        f = w & 63
        nome = ESPECIAL.get(f, f"special{f:#x}")
        if w == 0:
            return "nop", None, False
        if f in (0x00, 0x02, 0x03):
            return f"{nome} {R[rd]}, {R[rt]}, {sa}", None, False
        if f in (0x04, 0x06, 0x07):
            return f"{nome} {R[rd]}, {R[rt]}, {R[rs]}", None, False
        if f == 0x08:
            return f"jr {R[rs]}", None, False
        if f == 0x09:
            return f"jalr {R[rd]}, {R[rs]}", None, False
        if f in (0x10, 0x12):
            return f"{nome} {R[rd]}", None, False
        if f in (0x11, 0x13):
            return f"{nome} {R[rs]}", None, False
        if f in (0x18, 0x19, 0x1A, 0x1B):
            return f"{nome} {R[rs]}, {R[rt]}", None, False
        if f in (0x0C, 0x0D):
            return nome, None, False
        return f"{nome} {R[rd]}, {R[rs]}, {R[rt]}", None, False
    if op == 0x12:
        if rs == 0:
            return f"mfc2 {R[rt]}, d{rd}", None, False
        if rs == 2:
            return f"cfc2 {R[rt]}, c{rd}", None, False
        if rs == 4:
            return f"mtc2 {R[rt]}, d{rd}", None, False
        if rs == 6:
            return f"ctc2 {R[rt]}, c{rd}", None, False
        return f"cop2 {w & 0x1FFFFFF:#x}", None, False
    if op == 0x10:
        return f"cop0 {w:#010x}", None, False
    return f".word {w:#010x}", None, False


def listar(inicio, tamanho):
    """Desmonta [inicio, inicio+tamanho). Devolve uma lista de (endereço, texto, endereço_de_memória, é_acesso).
    Usado também pelo traduzir.py para conferir larguras de acesso."""
    dados = open(EXE, "rb").read()
    lui = {}   # registrador -> valor carregado por lui/ori/addiu (para calcular endereços)
    saida = []
    for i in range(tamanho // 4):
        a = inicio + 4 * i
        w = struct.unpack_from("<I", dados, a - CARGA + CABECALHO)[0]
        texto, alvo, acesso = desmontar(w, a, lui)
        op, rs, rt = w >> 26, (w >> 21) & 31, (w >> 16) & 31
        # acompanha só o par lui + ori/addiu no mesmo registrador; qualquer outra escrita o descarta
        if op == 0x0F:
            lui[rt] = (w & 0xFFFF) << 16
        elif op in (0x09, 0x0D) and rs == rt and rt in lui:
            imm = w & 0xFFFF
            lui[rt] = (lui[rt] | imm) if op == 0x0D else (lui[rt] + (imm - 0x10000 if imm & 0x8000 else imm)) & 0xFFFFFFFF
        else:
            destino = rt if (op in IMEDIATO or (op in MEM and MEM[op].startswith("l") and op != 0x32)) else (
                (w >> 11) & 31 if op == 0 else None)
            if destino is not None:
                lui.pop(destino, None)
        saida.append((a, texto, alvo, acesso))
    return saida


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    so_acessos = "--acessos" in sys.argv
    if not args:
        print(__doc__)
        sys.exit(1)
    inicio = int(args[0], 16)
    nome = ""
    if len(args) > 1:
        tamanho = int(args[1], 0)
    else:
        tamanho, nome = tamanho_da_funcao(inicio)
        if tamanho is None:
            print(f"0x{inicio:08X} não é início de função no _INDEX.tsv; informe o tamanho.")
            sys.exit(1)
    print(f"# 0x{inicio:08X} {nome} ({tamanho} bytes)")
    for a, texto, alvo, acesso in listar(inicio, tamanho):
        if so_acessos and not acesso:
            continue
        extra = f"   ; 0x{alvo:08X}" if alvo is not None else ""
        print(f"{a:08X}: {texto}{extra}")


if __name__ == "__main__":
    main()
