// PS1 0x80028F30  FUN_80028f30
// Traduzido de: referencia/GAME/80028F30_FUN_80028f30.c
// Camera alternativa: com 0x80093E00 zerado o angulo 0x8009419C e -0x8000 menos 0x80094004 >> 0xD
// (e sai cedo se 0x80094198 > 0 apos FUN_80028c08); senao usa FUN_8001614c com 0x80093DF4/0x80093DF8
// e o alvo 0x80094006/0x8009400A. Depois atualiza a matriz, desloca 0x80094664 pela tabela de seno
// 0x800802D0 e limita 0x80094668 a 0xDC00000 antes de FUN_800474b8.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028F30)]
    public static void FUN_80028f30()
    {
        if (U8(0x80093E00u) == 0)
        {
            W16(0x8009419Cu, unchecked((ushort)(-0x8000 - (short)(S32(0x80094004u) >> 0xD))));
            FUN_80028c08();
            if (0 < S32(0x80094198u))
            {
                // LAB_80029004: pula a atualizacao da matriz
                if (0xDC00000 < S32(0x80094668u))
                {
                    W32(0x80094668u, 0xDC00000);
                }
                FUN_800474b8();
                return;
            }
        }
        else
        {
            W16(0x8009419Cu, unchecked((ushort)(short)FUN_8001614c(S32(0x80093DF4u), S32(0x80093DF8u),
                                                                   S16(0x80094006u), S16(0x8009400Au))));
            // DAT_80094008._2_2_ e o alto do dword em 0x80094008, lido em 0x8009400A
        }
        FUN_800476e8();
        W32(0x80094664u, unchecked((uint)(S16(0x800802D0u + (uint)(S32(0x80093DD0u) & 0xFF) * 8 * 2) * 0x40
                                            + S32(0x80094664u))));
        if (0xDC00000 < S32(0x80094668u))
        {
            W32(0x80094668u, 0xDC00000);
        }
        FUN_800474b8();
    }
}
