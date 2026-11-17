// PS1 0x8002804C  FUN_8002804c
// Traduzido de: referencia/GAME/8002804C_FUN_8002804c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002804C)]
    public static void FUN_8002804c()
    {
        W16(0x8009419C, (ushort)((-S32(0x80094004)) >> 0xC));
        FUN_800476e8();
        if (S32(0x80094668) < -0x3C00000)
        {
            W32(0x80094668, 0xFC400000u);
        }
        FUN_800474b8();
        return;
    }
}
