// PS1 0x800569DC  FUN_800569dc
// Traduzido de: referencia/GAME/800569DC_FUN_800569dc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800569DC)]
    public static void FUN_800569dc()
    {
        using var quadro = new Quadro(8);   // locais com endereço: local_20 +0x0, local_1c +0x4

        if (S32(0x80093558) != 0)
        {
            W32(quadro.Endereco, 1u);
            W32(quadro.Endereco + 0x4, 0u);
            SpuSetReverbModeParam(quadro.Endereco);
            SpuSetReverb(0);
        }
        return;
    }
}
