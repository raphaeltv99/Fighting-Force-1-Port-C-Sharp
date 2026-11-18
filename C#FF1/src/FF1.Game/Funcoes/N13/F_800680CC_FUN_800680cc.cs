// PS1 0x800680CC  FUN_800680cc
// Traduzido de: referencia/GAME/800680CC_FUN_800680cc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800680CC)]
    public static void FUN_800680cc()
    {
        int iVar1;

        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        iVar1 = 0;
        do
        {
            iVar1 = iVar1 + 1;
            FUN_80067e20();
            FUN_80067358();
        } while (iVar1 < 2);
        return;
    }
}
