// PS1 0x80033F7C  FUN_80033f7c
// Traduzido de: referencia/GAME/80033F7C_FUN_80033f7c.c
// Estado 0x11 no objeto em +0x6C e leitura do angulo em +0x68. Sem o bit 0x800 em +0x1C: se o estado
// +0x54 for 0, trava o angulo e reposiciona X/Z conforme FUN_8001b9f4(3) (id 1/2 corrige pela tabela de
// seno/cosseno), zerando +0x14/+0x18; senao FUN_800292f8. Com o bit 0x800: nos estados de golpe
// 0x273/0x297/0x32D avanca o objetivo, toca o som e grava em +0x7E o retorno de FUN_800167c4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033F7C)]
    public static void FUN_80033f7c(int param_1)
    {
        using var quadro = new Quadro(0x28);
        uint l28 = quadro.Endereco + 0x18;
        uint l24 = quadro.Endereco + 0x1C; // C: local_24 (nao usado pelos chamados)
        uint l20 = quadro.Endereco + 0x20;
        uint s = 0x800B4318u + (uint)param_1 * 0xF4;

        int obj = S32(s + 0x6Cu); // C: *(int *)(&DAT_800b4384 + iVar2)
        int piVar6 = S32((uint)(obj + 0x14));
        W16((uint)(obj + 8), 0x11);
        int iVar7 = S16(s + 0x68u); // C: (&DAT_800b4380)[...]
        if ((S32(s + 0x1Cu) & 0x800) == 0) // C: (&DAT_800b4334)[param_1 * 0x3d]
        {
            if (S16(s + 0x54u) == 0) // C: (&DAT_800b436c)[param_1 * 0x7a]
            {
                W16(s + 0x38u, (ushort)iVar7); // C: (&DAT_800b4350)[param_1 * 0x7a]
                FUN_8001b9f4(param_1, 3, l28);
                int iVar5 = unchecked(S32((uint)(piVar6 + 4)) - (S32(l28) - S32(s + 0x28u))); // C: - (&DAT_800b4340)[param_1 * 0x3d]
                int iVar4 = unchecked(S32((uint)(piVar6 + 0xC)) - (S32(l20) - S32(s + 0x30u))); // C: - (&DAT_800b4348)[param_1 * 0x3d]
                if (unchecked((uint)(S16(s + 0x34u) - 1)) < 2u) // C: (ushort)(&DAT_800b434c)[...] - 1 < 2
                {
                    iVar5 = unchecked(iVar5 + S16(0x800802D0u + (uint)(iVar7 << 1)) * -0x10);
                    iVar4 = unchecked(iVar4 + S16(0x800806D0u + (uint)(iVar7 << 1)) * 0x10);
                }
                if (iVar7 == 0x200 || iVar7 == 0x600)
                {
                    W32(s + 0x28u, unchecked((uint)iVar5));
                }
                if (iVar7 == 0 || iVar7 == 0x400)
                {
                    W32(s + 0x30u, unchecked((uint)iVar4));
                }
                W32(s + 0x14u, 0); // C: *(undefined4 *)(&DAT_800b432c + iVar2) = 0
                W32(s + 0x18u, 0); // C: *(undefined4 *)(&DAT_800b4330 + iVar2) = 0
            }
            else
            {
                FUN_800292f8(param_1); // C: FUN_800292f8(param_1,3) - o 3 em a1 nao e usado
            }
        }
        else
        {
            int st = S32((uint)piVar6);
            uint som;
            if (st == 0x273)
            {
                W16(s + 0x8Au, unchecked((ushort)(U16(s + 0x8Au) + 1))); // C: (&DAT_800b43a2)[param_1 * 0x7a] += 1
                W32((uint)piVar6, unchecked((uint)(st + 1)));
                som = 0x1ED;
            }
            else if (st == 0x297)
            {
                W16(s + 0x8Au, unchecked((ushort)(U16(s + 0x8Au) + 1)));
                W32((uint)piVar6, 0x298u);
                som = 0x1EE;
            }
            else
            {
                if (st != 0x32D)
                {
                    return;
                }
                W16(s + 0x8Au, unchecked((ushort)(U16(s + 0x8Au) + 1)));
                W32((uint)piVar6, unchecked((uint)(st + 1)));
                som = 0x1FF;
            }
            byte uVar1 = unchecked((byte)FUN_800167c4((int)som, S32(l28), S32(l24), S32(l20), 0));
            W8(s + 0x7Eu, uVar1); // C: *(undefined1 *)((int)&DAT_800b4394 + iVar2 + 2)
            FUN_80056670(0x20, 0xFF, 0x1800);
        }
    }
}
