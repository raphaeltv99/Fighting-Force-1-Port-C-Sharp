// PS1 0x8005F214  FUN_8005f214
// Traduzido de: referencia/GAME/8005F214_FUN_8005f214.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F214)]
    public static void FUN_8005f214()
    {
        W32(Enderecos.g_attract_mode, 0u);
        W32(0x80093D14, 0u);
        W32(0x80093D10, 0u);
        return;
    }
}
