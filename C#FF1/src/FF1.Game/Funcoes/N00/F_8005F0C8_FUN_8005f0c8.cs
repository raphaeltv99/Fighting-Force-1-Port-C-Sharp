// PS1 0x8005F0C8  FUN_8005f0c8
// Traduzido de: referencia/GAME/8005F0C8_FUN_8005f0c8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F0C8)]
    public static void FUN_8005f0c8()
    {
        W32(Enderecos.g_attract_mode, 0u);
        return;
    }
}
