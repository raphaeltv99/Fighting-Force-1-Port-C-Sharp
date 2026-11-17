// PS1 0x8002A89C  FUN_8002a89c
// Traduzido de: referencia/GAME/8002A89C_FUN_8002a89c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A89C)]
    public static void FUN_8002a89c()
    {
        FUN_80010b18((uint)S32(0x80082360), 0u, 0);
        FUN_800100c4(0x4E00000, 0xF00000, 0);
        FUN_8001033c(0x4000);
        FUN_80010b18((uint)S32(0x80081F2C), 0u, 0);
        return;
    }
}
