// PS1 0x80067640  FUN_80067640
// Traduzido de: referencia/GAME/80067640_FUN_80067640.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067640)]
    public static void FUN_80067640(byte param_1)
    {
        using var quadro = new Quadro(4);   // locais com endereço: local_10 +0x0, local_f +0x1, local_e +0x2, local_d +0x3

        W8(quadro.Endereco + 0x1, (byte)0);
        W8(quadro.Endereco + 0x3, (byte)0);
        W8(quadro.Endereco, param_1);
        W8(quadro.Endereco + 0x2, param_1);
        CdMix(quadro.Endereco);
        return;
    }
}
