// PS1 0x8003F670  FUN_8003f670
// Traduzido de: referencia/GAME/8003F670_FUN_8003f670.c
// Testa FUN_80019718 na posicao deslocada; se verdadeiro, aplica FUN_8003f4c4 no mesmo alvo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F670)]
    public static bool FUN_8003f670(int param_1, int param_2, int param_3)
    {
        uint iVar1 = FUN_80019718(S32((uint)(param_1 + 4)) + param_2, S32((uint)(param_1 + 0xC)) + param_3);
        if (iVar1 != 0)
        {
            FUN_8003f4c4(param_1, (uint)(S32((uint)(param_1 + 4)) + param_2), U32((uint)(param_1 + 8)), (uint)(S32((uint)(param_1 + 0xC)) + param_3));
        }
        return iVar1 != 0;
    }
}
