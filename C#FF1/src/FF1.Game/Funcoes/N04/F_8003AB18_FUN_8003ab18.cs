// PS1 0x8003AB18  FUN_8003ab18
// Traduzido de: referencia/GAME/8003AB18_FUN_8003ab18.c
// Globais: DAT_8009403c (0x8009403C), DAT_80093dd0 (0x80093DD0), DAT_80094190 (0x80094190),
// DAT_800941a8 (0x800941A8), DAT_800b8a14/18/1c/20/24/26/28/38/5c (0x800B8A14..0x800B8A5C).
// MIPS 0x8003ABA8/0x8003AC54: uVar1 = param_1 - 0x89 e calculado no delay slot do bne e de novo apos
// o laco (com param_1 = 8); o sltiu 0x8003AC58 e o mesmo "uVar1 < 0x106" do C.
// local_28/local_24/local_20 ficam em sp+0x10/sp+0x14/sp+0x18 (a3 = sp+16 no jal 0x8003ABC8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003AB18)]
    public static void FUN_8003ab18(uint param_1)
    {
        using var quadro = new Quadro(56);   // local_28 +0x10, local_24 +0x14, local_20 +0x18
        uint uVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar6;

        W32(0x8009403Cu, 4);
        FUN_80047a40((int)param_1, unchecked((int)0x800B8A14u), 1);
        FUN_80010040();
        FUN_80011d20();
        FUN_800104a0((int)S16(0x800B8A28u));
        FUN_800101cc((int)S16(0x800B8A26u));
        FUN_8001033c(-(int)S16(0x800B8A24u));
        if (param_1 == 0x88 || param_1 == 0xa8)
        {
            uint uVar5 = 0xf80000;
            if (param_1 == 0xa8)
            {
                uVar5 = 0xff080000;
            }
            FUN_800614f4(uVar5, 0, 0xfea80000, quadro.Endereco + 0x10);
            iVar6 = S32(0x800B8A18u) + S32(quadro.Endereco + 0x10);
            iVar4 = S32(0x800B8A1Cu) + S32(quadro.Endereco + 0x14);
            iVar3 = S32(0x800B8A20u) + S32(quadro.Endereco + 0x18);
            FUN_80031c50(0x37d, (uint)iVar6, (uint)iVar4, (uint)iVar3);
            param_1 = 0;
            do
            {
                param_1 = param_1 + 1;
                uVar2 = (uint)rand();
                FUN_80031cd8((uVar2 & 3) + 0x382, (uint)iVar6, (uint)iVar4, (uint)iVar3);
            } while ((int)param_1 < 8);
            W32(0x800941A8u, 8);
            W32(0x80094190u, 8);
        }
        uVar1 = param_1 - 0x89;
        if (uVar1 < 0x106)
        {
            if ((param_1 & 1) == 0)
            {
                iVar3 = 0;
                do
                {
                    iVar3 = iVar3 + 1;
                    uVar1 = (uint)rand();
                    FUN_800614f4((uint)(((int)(uVar1 & 0x3f) - 0x20) * 0x80000), 0xfff00000u, 0xfea80000u, quadro.Endereco + 0x10);
                    FUN_80016654(0x23f, S32(0x800B8A18u) + S32(quadro.Endereco + 0x10), S32(0x800B8A1Cu) + S32(quadro.Endereco + 0x14), S32(0x800B8A20u) + S32(quadro.Endereco + 0x18));
                } while (iVar3 < 5);
            }
            if ((param_1 & 3) == 0)
            {
                FUN_800614f4(0xf80000u, 0xfff00000u, 0xfea80000u, quadro.Endereco + 0x10);
                FUN_80016654(0x240, S32(0x800B8A18u) + S32(quadro.Endereco + 0x10), S32(0x800B8A1Cu) + S32(quadro.Endereco + 0x14), S32(0x800B8A20u) + S32(quadro.Endereco + 0x18));
                if (0xb8 < (int)param_1)
                {
                    FUN_800614f4(0xff080000u, 0xfff00000u, 0xfea80000u, quadro.Endereco + 0x10);
                    FUN_80016654(0x240, S32(0x800B8A18u) + S32(quadro.Endereco + 0x10), S32(0x800B8A1Cu) + S32(quadro.Endereco + 0x14), S32(0x800B8A20u) + S32(quadro.Endereco + 0x18));
                }
            }
        }
        if (param_1 == 0x140 || param_1 == 0x160)
        {
            FUN_80056670(0x13, 0x80, 0x1800);
            FUN_80031c50(0x37c, (uint)S32(0x800B8A18u), (uint)S32(0x800B8A1Cu), (uint)S32(0x800B8A20u));
            param_1 = 0;
            do
            {
                param_1 = param_1 + 1;
                uVar1 = (uint)rand();
                FUN_80031cd8((uVar1 & 3) + 0x382, (uint)S32(0x800B8A18u), (uint)S32(0x800B8A1Cu), (uint)S32(0x800B8A20u));
            } while ((int)param_1 < 8);
            W32(0x80094190u, 4);
        }
        if (param_1 == 399)   // 0x18f
        {
            FUN_80031c50(0x37b, (uint)S32(0x800B8A18u), 0, (uint)S32(0x800B8A20u));
            FUN_80031c50(0x25a, (uint)S32(0x800B8A18u), 0, (uint)S32(0x800B8A20u));
            param_1 = 0;
            do
            {
                param_1 = param_1 + 1;
                uVar1 = (uint)rand();
                FUN_80031cd8((uVar1 & 3) + 0x382, (uint)S32(0x800B8A18u), (uint)S32(0x800B8A1Cu), (uint)S32(0x800B8A20u));
            } while ((int)param_1 < 0x40);
            W32(0x800941A8u, 8);
            W32(0x80094190u, 8);
        }
        FUN_80010028();
        W32(0x800B8A14u, 0x358);
        if ((0x8f < S32(0x80093DD0u)) && ((0xbf < S32(0x80093DD0u)) || (S32(0x80093DD0u) & 8) == 0))
        {
            W32(0x800B8A14u, 0x359);
        }
        W32(0x800B8A38u, 0x35a);
        FUN_80047a40((int)param_1, unchecked((int)0x800B8A38u), 2);
        W32(0x800B8A5Cu, 0x35b);
        FUN_80047a40((int)param_1, unchecked((int)0x800B8A5Cu), 3);
        return;
    }
}
