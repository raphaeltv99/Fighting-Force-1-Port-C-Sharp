// PS1 0x8002E444  FUN_8002e444
// Traduzido de: referencia/GAME/8002E444_FUN_8002e444.c
// Maquina de estados do chefe/fim de fase em +0x1A: 1 espera FUN_800473b0(0xF9000000) e passa a 2;
// 0 nao faz nada; 2/8/0x10/0x18/0x20/0x28 tocam sons e explosoes 0x37D/0x386 nas posicoes fixas
// (0x28 usa param_1[1]/param_1[3] e poe estado 0x10E, solta quatro 0x210 e zera 0x80093DD9).
// Os casos comuns recarregam 0x800941A8=8 e 0x80094190=4; todos, menos 0x28, passam por LAB_8002e79c
// que so soma 1 em +0x1A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E444)]
    public static void FUN_8002e444(int param_1)
    {
        short fase = S16((uint)(param_1 + 0x1A));
        if (fase == 1)
        {
            if (!FUN_800473b0(unchecked((int)0xF9000000u)))
            {
                return;
            }
            W16((uint)(param_1 + 0x1A), 2);
            return;
        }
        if (fase == 0)
        {
            return;
        }

        if (fase == 2)
        {
            FUN_80056670(0x13, 0x80, 0x1800);
            FUN_80031c50(0x37D, 0xFE000000u, 0xFF000000u, 0xFDD80000u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, 0xFE000000u, 0xFF800000u, 0xFF000000u);
            } while (i < 2);
            W32(0x800941A8u, 8u);
            W32(0x80094190u, 4u);
        }
        else if (fase == 8)
        {
            FUN_80056670(0x13, 0x94, 0x1800);
            FUN_80031c50(0x37D, 0xFF000000u, 0xFF000000u, 0xFDD80000u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, 0xFF000000u, 0xFF800000u, 0xFF000000u);
            } while (i < 2);
            W32(0x800941A8u, 8u);
            W32(0x80094190u, 4u);
        }
        else if (fase == 0x10)
        {
            FUN_80056670(0x13, 0xA8, 0x1800);
            FUN_80031c50(0x37D, 0, 0xFF000000u, 0xFDD80000u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, 0, 0xFF800000u, 0xFF000000u);
            } while (i < 2);
            W32(0x800941A8u, 8u);
            W32(0x80094190u, 4u);
        }
        else if (fase == 0x18)
        {
            FUN_80056670(0x13, 0x94, 0x1800);
            FUN_80031c50(0x37D, 0x1000000u, 0xFF000000u, 0xFDD80000u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, 0x1000000u, 0xFF800000u, 0xFF000000u);
            } while (i < 2);
            W32(0x800941A8u, 8u);
            W32(0x80094190u, 4u);
        }
        else if (fase == 0x20)
        {
            FUN_80056670(0x13, 0x80, 0x1800);
            FUN_80031c50(0x37D, 0x2000000u, 0xFF000000u, 0xFDD80000u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, 0x2000000u, 0xFF800000u, 0xFF000000u);
            } while (i < 2);
            W32(0x800941A8u, 8u);
            W32(0x80094190u, 4u);
        }
        else if (fase == 0x28)
        {
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37C, U32((uint)(param_1 + 4)), 0xFF000000u, U32((uint)(param_1 + 0xC)));
            FUN_80031c50(0x25B, U32((uint)(param_1 + 4)), 0, U32((uint)(param_1 + 0xC)));
            W32(0x800941A8u, 0x10u);
            W32(0x80094190u, 8u);
            int i = 0;
            do
            {
                i = i + 1;
                uint uVar3 = (uint)rand();
                FUN_80031cd8((uVar3 & 3u) + 0x386, U32((uint)(param_1 + 4)), U32((uint)(param_1 + 8)),
                             U32((uint)(param_1 + 0xC)));
            } while (i < 0x30);
            FUN_80031eb4(0x210, 0xFE200000u, 0, 0xFE380000u, 0);
            FUN_80031eb4(0x210, 0x2200000u, 0, 0xFE380000u, 0);
            FUN_80031eb4(0x210, 0xFE200000u, 0, 0xFFA80000u, unchecked((short)0x8000));
            FUN_80031eb4(0x210, 0x2200000u, 0, 0xFFA80000u, unchecked((short)0x8000));
            W8(0x80093DD9u, 0);
            W32((uint)param_1, 0x10Eu);
        }
        // LAB_8002e79c
        W16((uint)(param_1 + 0x1A), unchecked((short)(S16((uint)(param_1 + 0x1A)) + 1)));
    }
}
