// PS1 0x8004C134  FUN_8004c134
// Traduzido de: referencia/GAME/8004C134_FUN_8004c134.c
// Se o tratador (0x800B431C) do personagem param_1 (struct de 0xF4 bytes) ainda nao foi definido
// (-1), recoloca todos no estado inicial chamando FUN_8004BFA0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C134)]
    public static void FUN_8004c134(int param_1)
    {
        if (U32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == 0xFFFFFFFFu)
        {
            // MIPS 0x8004C168: jal sem mexer em a0, logo passa o param_1 do chamador
            FUN_8004bfa0(param_1);
        }
        return;
    }
}
