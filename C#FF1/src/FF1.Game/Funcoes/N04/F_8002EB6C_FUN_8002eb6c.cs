// PS1 0x8002EB6C  FUN_8002eb6c
// Traduzido de: referencia/GAME/8002EB6C_FUN_8002eb6c.c
// Controle de 0x80094338 (contador do fogo/explosao): abaixo de -0x26E encerra (para os sons 0x1E/0x1C,
// zera o contador e poe estado 0x37). Senao, zera 0x80093DD9 quando o contador par vira 0, desliga os
// canais 0x800941DC/0x800941E0 no marco 0xFFFFFF6A e, em 1/4 dos quadros, solta uma 0x243 posicionada
// pelo seno/cosseno. Decrementa de 2 por quadro ate passar de 0x270, mantendo o som 0x9A aceso e, perto
// do fim (< 2), trocando por 0xED nos dois canais. O segundo canal e param_1[7] (+0x1C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002EB6C)]
    public static void FUN_8002eb6c(int param_1)
    {
        int cont = S32(0x80094338u);
        if (cont < -0x26E)
        {
            if (S16((uint)(param_1 + 0x1E)) != 0)
            {
                FUN_800567f8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)));
            }
            if (S16((uint)(param_1 + 0x1C)) != 0)
            {
                FUN_800567f8(unchecked((uint)((int)S16((uint)(param_1 + 0x1C)) + -1)));
            }
            W32(0x80094338u, 0xFFFFFD90u);
            W32((uint)param_1, 0x37u);
        }
        else
        {
            if ((U32(0x80094338u) & 0xFFFFFFFEu) == 0)
            {
                W8(0x80093DD9u, 0);
            }
            else if ((U32(0x80094338u) & 0xFFFFFFFEu) == 0xFFFFFF6Au)
            {
                W16(U32(0x800941DCu) + 0xC, 0);
                W16(U32(0x800941E0u) + 0xC, 0);
            }
            uint uVar2 = (uint)rand();
            if ((uVar2 & 3u) == 0)
            {
                uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                int iVar4 = (int)(uVar3 & 0x7Fu) + ((int)(uVar3 & 0x7Fu) >> 3);
                uint idx = unchecked((uVar2 & 0x7FFu) * 2);
                FUN_80031c50(0x243,
                             unchecked((uint)((int)S16(0x800802D0u + idx) * iVar4 + S32((uint)(param_1 + 4)))),
                             0xFFF00000u,
                             unchecked((uint)((int)S16(0x800806D0u + idx) * iVar4 + S32((uint)(param_1 + 0xC)))));
            }
            int novo = unchecked(cont - 2);
            if (cont < 0x270)
            {
                W32(0x80094338u, (uint)novo);
                if (S16((uint)(param_1 + 0x1E)) == 0)
                {
                    short sVar1 = unchecked((short)FUN_80056670(0x9A, 0x4F, 0x1800));
                    W16((uint)(param_1 + 0x1E), unchecked((short)(sVar1 + 1)));
                }
                // sltiu em 0x8002ED10: comparação sem sinal (só 0 ou 1; negativos não entram).
                if ((uint)novo < 2u)
                {
                    if (S16((uint)(param_1 + 0x1E)) != 0)
                    {
                        FUN_800567f8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)));
                    }
                    short s = unchecked((short)FUN_80056670(0xED, 0x5F, 0x1700));
                    W16((uint)(param_1 + 0x1E), unchecked((short)(s + 1)));
                    s = unchecked((short)FUN_80056670(0xED, 0x6F, 0x1720));
                    W16((uint)(param_1 + 0x1C), unchecked((short)(s + 1)));
                }
            }
        }
    }
}
