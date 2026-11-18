// PS1 0x8001CED0  FUN_8001ced0
// Traduzido de: referencia/GAME/8001CED0_FUN_8001ced0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001CED0)]
    public static int FUN_8001ced0(uint param_1, uint param_2)
    {
        using var quadro = new Quadro(16);   // locais com endereço: auStack_18 +0x0

        FUN_8001b9f4((int)param_1, (int)param_2, quadro.Endereco);
        // O epílogo preserva v0 de do_detect_sub; 0x80025E74 testa esse retorno contra 1.
        return do_detect_sub(param_1, quadro.Endereco);
    }
}
