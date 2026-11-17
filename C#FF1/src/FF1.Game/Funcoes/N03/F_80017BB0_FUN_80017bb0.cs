// PS1 0x80017BB0  FUN_80017bb0
// Traduzido de: referencia/GAME/80017BB0_FUN_80017bb0.c
// Preenche DAT_8009403C entradas de 0x18 bytes em 0x8009EC70 (sprite/draw da fase) a partir
// da tabela de 0x24 bytes em 0x800B89F0: guarda o ponteiro do registro em +0x14 e copia os
// lhu de +6 e +0xE do registro em +0/+4 e +2/+6; depois chama FUN_8003b77c com o registro e o
// primeiro word do registro da tabela. O índice da tabela de destino e DAT_8009479C.
// O C faz `&DAT_8009ec70 + iVar2` com o global tipado undefined2 (avanço de 2 bytes por
// unidade); o assembly soma 0x18*i em bytes (sll a0,3 + sll a0,3 sobre 3*i), que e o adotado.
// conferir-ignora: acesso (falso positivo: o C le DAT_8009479c 2x; o MIPS faz um unico lw em 80017BE0 e reaproveita)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80017BB0)]
    public static void FUN_80017bb0()
    {
        uint puVar5;
        ushort uVar1;
        int iVar2;
        int iVar3;
        int iVar4;

        puVar5 = 0x800B89F0u;
        iVar4 = 0;
        if (0 < S32(0x8009403C))
        {
            do
            {
                iVar3 = S32(0x8009479C);
                iVar2 = iVar3 * 0xc;
                W32(0x8009EC84u + (uint)(iVar3 * 6) * 4, 0x800B89F0u + (uint)(iVar4 * 9) * 4);
                uVar1 = U16(0x800B89F0u + (uint)(iVar4 * 9) * 4 + 6);
                W16(0x8009EC74u + (uint)(iVar3 * 0xC) * 2, uVar1);
                W16(0x8009EC70u + (uint)iVar2 * 2, uVar1);
                uVar1 = U16(0x800B89F0u + (uint)(iVar4 * 9) * 4 + 0xE);
                W16(0x8009EC76u + (uint)(iVar3 * 0xC) * 2, uVar1);
                W16(0x8009EC72u + (uint)(iVar3 * 0xC) * 2, uVar1);
                iVar4 = iVar4 + 1;
                FUN_8003b77c((int)(0x8009EC70u + (uint)iVar2 * 2), (int)U32(puVar5));
                puVar5 = puVar5 + 9 * 4;
            } while (iVar4 < S32(0x8009403C));
        }
        return;
    }
}
