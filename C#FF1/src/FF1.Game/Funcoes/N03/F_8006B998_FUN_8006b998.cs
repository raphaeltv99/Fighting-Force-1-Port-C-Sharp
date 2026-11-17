// PS1 0x8006B998  FUN_8006b998
// Traduzido de: referencia/GAME/8006B998_FUN_8006b998.c
// Loop de leitura dos cartoes de memoria: atualiza e testa ate mc_mode (0x80093CE8) zerar.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B998)]
    public static void FUN_8006b998()
    {
        do
        {
            FUN_80061120();
            test_cards();
        } while (S32(0x80093CE8u) != 0);
        return;
    }
}
