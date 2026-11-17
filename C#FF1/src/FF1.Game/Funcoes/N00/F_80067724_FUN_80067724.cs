// PS1 0x80067724  FUN_80067724
// Traduzido de: referencia/GAME/80067724_FUN_80067724.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067724)]
    public static void FUN_80067724()
    {
        CdControl((byte)9, 0u, 0u);
        W32(Enderecos.current_track, 0xFFFFFFFFu);
        W32(0x80093BB4, 0u);
        return;
    }
}
