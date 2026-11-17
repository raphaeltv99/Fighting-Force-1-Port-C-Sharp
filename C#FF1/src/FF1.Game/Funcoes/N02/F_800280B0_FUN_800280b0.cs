// PS1 0x800280B0  FUN_800280b0
// Traduzido de: referencia/GAME/800280B0_FUN_800280b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800280B0)]
    public static void FUN_800280b0()
    {
        W16(0x8009419C, (ushort)((-S32(0x80094004)) >> 0xC));
        FUN_800476e8();
        if (S32(0x80094668) < -0x5D00000)
        {
            W32(0x80094668, 0xFA300000u);
        }
        FUN_800474b8();
        return;
    }
}
