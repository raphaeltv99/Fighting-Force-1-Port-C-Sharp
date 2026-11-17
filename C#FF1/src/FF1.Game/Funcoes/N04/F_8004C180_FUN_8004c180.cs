// PS1 0x8004C180  FUN_8004c180
// Traduzido de: referencia/GAME/8004C180_FUN_8004c180.c
// Gêmeo de 0x8004C134: se o tratador (0x800B431C) do personagem param_1 ainda nao foi
// definido (-1), chama FUN_8004BFA0 com o mesmo param_1 (a0 chega intacto ao jal).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C180)]
    public static void FUN_8004c180(int param_1)
    {
        if (U32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == 0xFFFFFFFFu)
        {
            // jal sem mexer em a0, logo passa o param_1 do chamador
            FUN_8004bfa0(param_1);
        }
        return;
    }
}
