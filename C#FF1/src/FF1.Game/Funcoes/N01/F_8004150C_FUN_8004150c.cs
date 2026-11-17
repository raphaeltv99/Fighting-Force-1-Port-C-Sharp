// PS1 0x8004150C  FUN_8004150c
// Traduzido de: referencia/GAME/8004150C_FUN_8004150c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004150C)]
    public static void FUN_8004150c(ushort param_1, int param_2, int param_3, int param_4, int param_5, int param_6, int param_7, uint param_8, uint param_9)
    {
        uint puVar1;   // uint*

        puVar1 = FUN_80030f44();
        if (puVar1 != 0u)
        {
            memset(puVar1, 0, 0x24);
            W32(puVar1, 0x36Eu);
            W16((uint)(((int)puVar1) + 0x16), param_1);
            W32(puVar1 + 6 * 4, param_8);
            W32(puVar1 + 7 * 4, param_9);
            W32(puVar1 + 1 * 4, param_2);
            W32(puVar1 + 2 * 4, param_3);
            W32(puVar1 + 3 * 4, param_4);
            W16(puVar1 + 4 * 4, (short)(((uint)(param_5 - param_2)) >> 0x10));
            W16((uint)(((int)puVar1) + 0x12), (short)(((uint)(param_6 - param_3)) >> 0x10));
            W16(puVar1 + 5 * 4, (short)(((uint)(param_7 - param_4)) >> 0x10));
        }
        return;
    }
}
