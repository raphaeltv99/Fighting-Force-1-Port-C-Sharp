// PS1 0x80068788  FUN_80068788
// Traduzido de: referencia/GAME/80068788_FUN_80068788.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068788)]
    public static void FUN_80068788()
    {
        // Moldura MIPS de 280 bytes; o buffer de 256 bytes começa em sp+16 = sp anterior-264.
        using var quadro = new Quadro(264);
        int iVar1;

        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        iVar1 = 0;
        do
        {
            iVar1 = iVar1 + 1;
            FUN_80067e20();
            FUN_80061800((uint)S32(0x80092484), quadro.Endereco);
            FUN_800619e8(-1);
            FUN_80067358();
        } while (iVar1 < 2);
        return;
    }
}
