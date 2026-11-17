// PS1 0x80059394  FUN_80059394
// Traduzido de: referencia/GAME/80059394_FUN_80059394.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80059394)]
    public static void FUN_80059394()
    {
        W32(0x8008D4BC, ((((S32(0x80093DD0) & 1) * -0x10) + 0x40) * 0x10101) + 0x2C000000);
        FUN_80010b18((uint)S32(0x8008257C), 0u, 0x1000);
        return;
    }
}
