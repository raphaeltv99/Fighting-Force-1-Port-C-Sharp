// PS1 0x80061448  FUN_80061448
// Traduzido de: referencia/GAME/80061448_FUN_80061448.c
// Carrega o arquivo (&DAT_800b9bf0)[param_1] com FUN_80067554 e tenta ate 5 vezes
// (iVar1 de 1 a 5); a partir de 6 chama FUN_80061120 para sempre (trap de erro do original).
// DAT_80094818 = param_2, e no fim DAT_800947D0 = DAT_80094570 e DAT_80094038 = param_2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061448)]
    public static void FUN_80061448(int param_1, uint param_2)
    {
        int iVar1 = 1;

        W32(0x80094818, param_2);
        do
        {
            if (5 < iVar1)
            {
                do
                {
                    FUN_80061120();
                } while (true);
            }
            FUN_80067554(U32(0x800B9BF0u + (uint)(param_1 * 4)), param_2);
            iVar1 = iVar1 + 1;
        } while (S32(0x80094570) < 1);
        W32(0x800947D0, U32(0x80094570));
        W32(0x80094038, param_2);
        return;
    }
}
