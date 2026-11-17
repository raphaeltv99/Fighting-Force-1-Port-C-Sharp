// PS1 0x80027FA4  FUN_80027fa4
// Traduzido de: referencia/GAME/80027FA4_FUN_80027fa4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80027FA4)]
    public static void FUN_80027fa4()
    {
        short sVar1;
        uint uVar2;

        uVar2 = 0x300u;
        if (S32(0x80093D60) == 2)
        {
            uVar2 = 0x100u;
        }
        sVar1 = (short)(FUN_8001614c(0, (int)uVar2, (int)(S16(0x80094004 + 2)), (int)(S16(0x80094008 + 2))));
        W16(0x8009419C, (ushort)(sVar1 + -0x8000));
        FUN_800476e8();
        if (0x2000000 < S32(0x80094660))
        {
            W32(0x80094660, 0x2000000u);
        }
        if (S32(0x80094660) < -0x2000000)
        {
            W32(0x80094660, 0xFE000000u);
        }
        FUN_800474b8();
        return;
    }
}
