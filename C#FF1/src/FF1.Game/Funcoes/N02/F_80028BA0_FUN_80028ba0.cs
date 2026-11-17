// PS1 0x80028BA0  FUN_80028ba0
// Traduzido de: referencia/GAME/80028BA0_FUN_80028ba0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028BA0)]
    public static void FUN_80028ba0()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x8009419C, (ushort)((-0x1000000 - S32(0x80094004)) >> 0xF));
        FUN_800476e8();
        if (S32(0x80094668) < -0x15E00000)
        {
            W32(0x80094668, 0xEA200000u);
        }
        FUN_800474b8();
        return;
    }
}
