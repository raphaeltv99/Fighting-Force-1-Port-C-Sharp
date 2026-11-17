// PS1 0x80028114  FUN_80028114
// Traduzido de: referencia/GAME/80028114_FUN_80028114.c
// Camera do chefe final: calcula o angulo 0x8009419C a partir de 0x80094004, atualiza a matriz
// (FUN_800476e8), toca o som 0xCF em 0x96 e ajusta a posicao 0x80094660..0x80094668 por fases do
// contador 0x80093DD0; no fim, acima de 0x294, interpola com a tabela de seno 0x800802D0 e
// restaura 0x800940B0 salvo na entrada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028114)]
    public static void FUN_80028114()
    {
        W16(0x8009419Cu, unchecked((ushort)(unchecked(-S32(0x80094004u)) >> 0xC)));
        FUN_800476e8();
        if (S32(0x80093DD0u) == 0x96)
        {
            uint uVar2 = (uint)rand();
            FUN_80056670(0xCF, 0xFF, unchecked((int)((uVar2 & 0xFFu) + 0x1600u)));
        }
        uint uVar1 = U32(0x800940B0u);
        if (unchecked((uint)(S32(0x80093DD0u) - 0x3D)) < 0xB3u)
        {
            W32(0x80094660u, 0);
            W32(0x80094664u, 0xFF000000u);
            W32(0x80094668u, 0x9000000);
            W16(0x800941A6u, 0xFC00);
        }
        if (unchecked((uint)(S32(0x80093DD0u) - 0xF0)) < 0x186u)
        {
            if (S32(0x80093DD0u) < 0x169)
            {
                W32(0x80094660u, 0);
                W32(0x80094664u, 0xFE000000u);
                W32(0x80094668u, 0xA000000);
            }
            else
            {
                W32(0x80094660u, unchecked((uint)-0x800000));
                W32(0x80094664u, 0xFEC00000u);
                W32(0x80094668u, 0xC000000);
                W16(0x800941A6u, 0x400);
            }
        }
        if (S32(0x80093DD0u) < 0x294)
        {
            W32(0x800940B0u, 0);
            if (S32(0x80093DD0u) < 0xF0)
            {
                W16(0x8009419Cu, 0);
            }
            else
            {
                W16(0x8009419Cu, 0x800);
            }
        }
        else if (S32(0x80094668u) < 0x9C00001)
        {
            if (S32(0x80094668u) < 0x6800000)
            {
                int sin = S16(0x800802D0u + ((uint)U16(0x8009419Cu) >> 5) * 2);
                W32(0x80094660u, unchecked((uint)(sin * unchecked((S32(0x80094668u) + -0x6800000) >> 0xF)
                                                    + S32(0x80094660u))));
                W32(0x80094668u, 0x6800000);
            }
        }
        else
        {
            int sin = S16(0x800802D0u + ((uint)U16(0x8009419Cu) >> 5) * 2);
            W32(0x80094660u, unchecked((uint)(sin * unchecked((S32(0x80094668u) + -0x9C00000) >> 0xF)
                                                + S32(0x80094660u))));
            W32(0x80094668u, 0x9C00000);
        }
        FUN_800474b8();
        W32(0x800940B0u, uVar1);
    }
}
