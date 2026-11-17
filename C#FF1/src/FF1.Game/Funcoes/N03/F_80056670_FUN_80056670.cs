// PS1 0x80056670  FUN_80056670
// Traduzido de: referencia/GAME/80056670_FUN_80056670.c
// Aloca uma voz livre (pulando as marcadas com 2 em 0x80094708), programa o atributo em
// FUN_80056640() com o passo calculado por (param_2/2)*0x80093D6E e (param_3*0x600), grava o
// volume em 0x80094720/0x800946C0 e dispara SpuSetKeyOnWithAttr. Quando a amostra do personagem
// e -1, apenas libera a voz (FUN_800567f8 com o indice vivo em a0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056670)]
    public static uint FUN_80056670(int param_1, int param_2, int param_3)
    {
        int iVar1;
        ushort uVar2;
        byte uVar3;
        ushort uVar4;
        uint uVar6;
        uint piVar5;

        uVar6 = U8(0x80093D6Cu + 2);   // DAT_80093d6c._2_1_
        piVar5 = (uint)FUN_80056640();
        do
        {
            W32(0x80093554u, U32(0x80093554u) + 1);
            if (0x17 < S32(0x80093554u))
            {
                W32(0x80093554u, 0);
            }
        } while (S8(0x80094708u + U32(0x80093554u)) == 2);
        if (S32(0x800B6AB8u + (uint)(param_1 * 4)) == -1)
        {
            FUN_800567f8(U32(0x80093554u));
        }
        else
        {
            iVar1 = (param_2 >> 1) * (int)uVar6;
            param_3 = param_3 * 0x600;
            if (param_3 < 0)
            {
                param_3 = param_3 + 0x3FF;
            }
            W8(0x80094708u + U32(0x80093554u), U8(0x800B6F68u + (uint)param_1));
            uVar6 = U32(0x80093554u);
            uVar3 = (byte)((uint)iVar1 >> 8);
            W8(0x80094720u + U32(0x80093554u), uVar3);
            W8(0x800946C0u + uVar6, uVar3);
            uVar6 = U32(0x80093554u);
            W32(piVar5 + 1 * 4, 0xE3);
            uVar4 = (ushort)((iVar1 >> 8) << 7);
            W16(piVar5 + 2 * 4, uVar4);
            W16(piVar5 + 10, uVar4);
            uVar2 = (ushort)((short)(param_3 >> 10) - 0x600);
            W16(piVar5 + 6 * 4, 0x5450);
            W16(piVar5 + 0x16, (ushort)((uVar2 * 2 & 0xFF00) + (uVar2 & 0x7F)));
            W32(piVar5, (uint)(1 << (int)(uVar6 & 0x1F)));
            W32(piVar5 + 7 * 4, (uint)(S32(0x8009354Cu) + S32(0x800B6AB8u + (uint)(param_1 * 4))));
            SpuSetKeyOnWithAttr((uint)piVar5);
        }
        return U32(0x80093554u);
    }
}
