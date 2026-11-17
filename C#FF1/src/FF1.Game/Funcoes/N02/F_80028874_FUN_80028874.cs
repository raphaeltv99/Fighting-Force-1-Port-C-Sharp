// PS1 0x80028874  FUN_80028874
// Traduzido de: referencia/GAME/80028874_FUN_80028874.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028874)]
    public static void FUN_80028874()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        short sVar1;
        int iVar2;

        sVar1 = (short)((0x13000000 - S32(0x80094004)) >> 0xD);
        W16(0x8009419C, sVar1 - (sVar1 >> 3));
        FUN_800476e8();
        if (S32(0x80094660) < 0x10000000)
        {
            W32(0x80094660, 0x10000000u);
        }
        if (0x18000000 < S32(0x80094660))
        {
            W32(0x80094660, 0x18000000u);
        }
        if (1 < S32(0x80093E04))
        {
            iVar2 = 0x1000;
            if (S8(0x80093DE0) != 0)
            {
                iVar2 = 0x1800;
            }
            // DAT_80094004._2_2_ / DAT_80094008._2_2_ (lh 0x4006 / lh 0x400A)
            sVar1 = (short)(FUN_8001614c(iVar2, 0xE00, (int)S16(0x80094006), (int)S16(0x8009400A)));
            W16(0x8009419C, sVar1 + -0x8000);
            W32(0x80094660, iVar2 << 0x10);
            W32(0x80094668, 0xE000000u);
        }
        FUN_800474b8();
        return;
    }
}
