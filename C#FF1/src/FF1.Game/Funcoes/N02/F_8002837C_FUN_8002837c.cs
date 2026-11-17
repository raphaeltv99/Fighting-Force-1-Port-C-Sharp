// PS1 0x8002837C  FUN_8002837c
// Traduzido de: referencia/GAME/8002837C_FUN_8002837c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_80094004._2_2_/DAT_80094008._2_2_ sao lh em 0x80094006/0x8009400A (metade alta das palavras 0x80094004/0x80094008).
// conferir-ignora: 0x80094008
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002837C)]
    public static void FUN_8002837c()
    {
        W16(0x8009419C, (ushort)(short)((-0x7000000 - S32(0x80094004)) >> 0xD));
        if (0x3800 < S16(0x8009419C))
        {
            W16(0x8009419C, (ushort)0x3800);
        }
        if (S16(0x8009419C) < -0x3800)
        {
            W16(0x8009419C, (ushort)0xC800);
        }
        if (S32(0x800947C8) != 0)
        {
            W16(0x8009419C, (ushort)FUN_8001614c((int)(S16((uint)(S32(0x800947C8) + 6))), (int)(S16((uint)(S32(0x800947C8) + 0xE))), (int)(S16(0x80094006)), (int)(S16(0x8009400A))));
        }
        FUN_800476e8();
        if (S32(0x80094660) < -0x11800000)
        {
            W32(0x80094660, 0xEE800000u);
        }
        if ((S32(0x80093D60) == 3) && (S8(0x80093DD9) == 1))
        {
            W16(0x800941A6, (ushort)0x400);
        }
        FUN_800474b8();
        return;
    }
}
