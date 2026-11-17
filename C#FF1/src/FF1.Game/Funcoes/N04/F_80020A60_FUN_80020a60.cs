// PS1 0x80020A60  FUN_80020a60
// Traduzido de: referencia/GAME/80020A60_FUN_80020a60.c
// Projetil de pancada: ao estourar (contador param_1+0x10 negativo) troca o estado 0x4E..0x54/0x308
// pelo seguinte e, fora do estado 0x155, dispara 0x37C/0x25B + 0x10 estilhacos 0x386..0x389 com o
// parametro vertical derivado do ushort param_2[4] (sll 16 / sra 21). O else mantem o rastro 0x362.
// Offsets de param_2/param_3 escritos como "N * 4" quando o C indexa o int*.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80020A60)]
    public static uint FUN_80020a60(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        int iVar5 = 0;
        if (param_4 != 0)
        {
            iVar5 = S16(param_4 + 0x38);
        }
        int iVar2 = S32(param_2);
        if (S16(param_1 + 0x10) < 0)
        {
            W16(param_1 + 0xC, 3);
            if (iVar2 == 0x4E)
            {
                W32(param_2, 0x55);
            }
            if (iVar2 == 0x4F)
            {
                W32(param_2, 0x56);
            }
            if (iVar2 == 0x50)
            {
                W32(param_2, 0x57);
            }
            if (iVar2 == 0x51)
            {
                W32(param_2, 0x58);
            }
            if (iVar2 == 0x52)
            {
                W32(param_2, 0x58);
            }
            if (iVar2 == 0x53)
            {
                W32(param_2, 0x58);
            }
            if (iVar2 == 0x54)
            {
                W32(param_2, 0x58);
            }
            if (iVar2 == 0x308)
            {
                W32(param_2, 0x56);
            }
            if (iVar2 != 0x155)
            {
                W16(param_2 + 8 * 4, 0xFF80);
                W16(param_2 + 0x16, 1);
                W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                FUN_80056670(0x13, 0xFF, 0x1800);
                FUN_80031c50(0x37C, U32(param_2 + 4), U32(param_3 + 4), U32(param_2 + 0xC));
                iVar5 = 0;
                FUN_80031c50(0x25B, U32(param_2 + 4), 0, U32(param_2 + 0xC));
                do
                {
                    iVar5 = iVar5 + 1;
                    uint uVar1 = (uint)rand();
                    FUN_80031da8((int)unchecked((uVar1 & 3u) + 0x386u), S32(param_2 + 4),
                                 S32(param_2 + 8), S32(param_2 + 0xC),
                                 (short)(unchecked((int)((uint)U16(param_2 + 4 * 4) << 0x10)) >> 0x15));
                } while (iVar5 < 0x10);
                W32(0x800941A8u, 0x10);
                W32(0x80094190u, 8);
            }
        }
        else
        {
            iVar2 = 0;
            FUN_8001697c(0x362, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
            do
            {
                iVar2 = iVar2 + 1;
                FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 8), (short)iVar5);
            } while (iVar2 < 8);
            uint uVar3 = 0x17;
            uint uVar4;
            if (S32(param_3 + 3 * 4) == 0)
            {
                uVar3 = 0x21;
                uVar4 = 0xFF;
            }
            else
            {
                uVar4 = 0xC0;
            }
            FUN_80056670((int)uVar3, (int)uVar4, 0x1800);
        }
        return 2;
    }
}
