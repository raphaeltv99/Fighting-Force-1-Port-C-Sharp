// PS1 0x8005EC90  find_player_pads
// Traduzido de: referencia/GAME/8005EC90_find_player_pads.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: njpad (0x8009400c), pad_ids (0x80094288) e DAT_8009428c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EC90)]
    public static void find_player_pads()
    {
        W32(Enderecos.njpad, FUN_800573a8());
        W32(Enderecos.pad_ids, 0u);
        W32(0x8009428C, 1u);
        return;
    }
}
