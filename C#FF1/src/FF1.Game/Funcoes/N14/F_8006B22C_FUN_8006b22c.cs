// PS1 0x8006B22C  FUN_8006b22c
// Traduzido de: referencia/GAME/8006B22C_FUN_8006b22c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b428)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b474)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b4c8)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b514)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b380)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b384)
// Aviso do Ghidra: Removing unreachable block (ram,0x8006b3d0)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B22C)]
    public static uint FUN_8006b22c(byte param_1, uint param_2, uint param_3, uint param_4)   // param_4: uint*
    {
        int iVar1;
        int iVar2;
        uint uVar3;
        uint uVar4;
        uint uVar5;
        uint puVar6;   // uint*
        uint puVar7;   // uint*

        // O C omite os argumentos; o call site preserva param_1 em a0 e param_2 em a1.
        iVar1 = FUN_8006b1c8(param_1, param_2) ? 1 : 0;
        if (iVar1 != 0)
        {
            sprintf(0x80093F60u, 0x80093CD0u, param_1, param_2);
            iVar1 = erase(0x80093F60u);
            if (iVar1 == 0)
            {
                return 0xFFFFFFFEu;
            }
        }
        W8(0x80094AD8, (byte)0x53);
        W8(0x80094AD9, (byte)0x43);
        W8(0x80094ADA, (byte)0x11);
        W8(0x80094ADB, (byte)1);
        FUN_8006bf14(0x80094ADCu, param_3);
        W32(0x80094B38, U32(0x80080224));
        W32(0x80094B3C, U32(0x80080228));
        W32(0x80094B40, U32(0x8008022C));
        W32(0x80094B44, U32(0x80080230));
        W32(0x80094B48, U32(0x80080234));
        W32(0x80094B4C, U32(0x80080238));
        W32(0x80094B50, U32(0x8008023C));
        W32(0x80094B54, U32(0x80080240));
        puVar7 = 0x80094B58u;
        puVar6 = 0x80080250u;
        do
        {
            uVar3 = U32(puVar6 + 1 * 4);
            uVar4 = U32(puVar6 + 2 * 4);
            uVar5 = U32(puVar6 + 3 * 4);
            W32(puVar7, U32(puVar6));
            W32(puVar7 + 1 * 4, uVar3);
            W32(puVar7 + 2 * 4, uVar4);
            W32(puVar7 + 3 * 4, uVar5);
            puVar6 = puVar6 + 4 * 4;
            puVar7 = puVar7 + 4 * 4;
        } while (puVar6 != 0x800802D0u);
        puVar7 = 0x80094BD8u;
        puVar6 = 0x80080250u;
        do
        {
            uVar3 = U32(puVar6 + 1 * 4);
            uVar4 = U32(puVar6 + 2 * 4);
            uVar5 = U32(puVar6 + 3 * 4);
            W32(puVar7, U32(puVar6));
            W32(puVar7 + 1 * 4, uVar3);
            W32(puVar7 + 2 * 4, uVar4);
            W32(puVar7 + 3 * 4, uVar5);
            puVar6 = puVar6 + 4 * 4;
            puVar7 = puVar7 + 4 * 4;
        } while (puVar6 != 0x800802D0u);
        puVar7 = 0x80094C58u;
        puVar6 = 0x80080250u;
        do
        {
            uVar3 = U32(puVar6 + 1 * 4);
            uVar4 = U32(puVar6 + 2 * 4);
            uVar5 = U32(puVar6 + 3 * 4);
            W32(puVar7, U32(puVar6));
            W32(puVar7 + 1 * 4, uVar3);
            W32(puVar7 + 2 * 4, uVar4);
            W32(puVar7 + 3 * 4, uVar5);
            puVar6 = puVar6 + 4 * 4;
            puVar7 = puVar7 + 4 * 4;
        } while (puVar6 != 0x800802D0u);
        puVar7 = 0x80094AD8u;
        puVar6 = param_4;
        if ((param_4 & 3u) == 0u)
        {
            do
            {
                uVar3 = U32(puVar7 + 1 * 4);
                uVar4 = U32(puVar7 + 2 * 4);
                uVar5 = U32(puVar7 + 3 * 4);
                W32(puVar6, U32(puVar7));
                W32(puVar6 + 1 * 4, uVar3);
                W32(puVar6 + 2 * 4, uVar4);
                W32(puVar6 + 3 * 4, uVar5);
                puVar7 = puVar7 + 4 * 4;
                puVar6 = puVar6 + 4 * 4;
            } while (puVar7 != 0x80094CD8u);
        }
        else
        {
            do
            {
                uVar3 = U32(puVar7 + 1 * 4);
                uVar4 = U32(puVar7 + 2 * 4);
                uVar5 = U32(puVar7 + 3 * 4);
                W32(puVar6, U32(puVar7));
                W32(puVar6 + 1 * 4, uVar3);
                W32(puVar6 + 2 * 4, uVar4);
                W32(puVar6 + 3 * 4, uVar5);
                puVar7 = puVar7 + 4 * 4;
                puVar6 = puVar6 + 4 * 4;
            } while (puVar7 != 0x80094CD8u);
        }
        sprintf(0x80093F60u, 0x80093CD0u, param_1, param_2);
        iVar1 = open(0x80093F60u, (((int)S8(0x80094ADB)) << 0x10) | 0x200);
        uVar3 = 0xFFFFFFFFu;
        if (iVar1 != -1)
        {
            close(iVar1);
            iVar1 = open(0x80093F60u, 2);
            uVar3 = 0xFFFFFFFEu;
            if (iVar1 != -1)
            {
                if (S32(0x80092484) != 0)
                {
                    // O descritor permanece em a0 no MIPS, mas FUN_80068788 não recebe parâmetros.
                    FUN_80068788();
                }
                iVar2 = write(iVar1, param_4, 0x2000);
                if (iVar2 == 0x2000)
                {
                    close(iVar1);
                    uVar3 = 1u;
                }
                else
                {
                    close(iVar1);
                    uVar3 = 0xFFFFFFFDu;
                }
            }
        }
        return uVar3;
    }
}
