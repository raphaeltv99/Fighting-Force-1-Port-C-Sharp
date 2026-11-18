// PS1 0x80068788  FUN_80068788
// Traduzido de: referencia/GAME/80068788_FUN_80068788.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068788)]
    public static void FUN_80068788()
    {
        using var quadro = new Quadro(280);   // moldura MIPS completa
        uint buffer = quadro.Endereco + 16;
        int iVar1;

        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        iVar1 = 0;
        do
        {
            iVar1 = iVar1 + 1;
            FUN_80067e20();
            FUN_80061800((uint)S32(0x80092484), buffer);
            FUN_800619e8(-1);
            FUN_80067358();
        } while (iVar1 < 2);
        return;
    }
}
