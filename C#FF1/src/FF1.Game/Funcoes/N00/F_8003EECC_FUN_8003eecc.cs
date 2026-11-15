// PS1 0x8003EECC  FUN_8003eecc
// Traduzido de: referencia/GAME/8003EECC_FUN_8003eecc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003EECC)]
    public static uint FUN_8003eecc(uint param_1, int param_2, uint param_3, uint param_4)   // param_1: uint*
    {
        uint uVar1;

        if (param_2 == 0x10C)
        {
            W32(param_1 - 8 * 4, param_3);
            W32(param_1 - 6 * 4, param_4);
            W16((uint)(((int)param_1) + -6), (ushort)0);
            W32(param_1 - 9 * 4, 0x10Cu);
            W32(param_1 + 1 * 4, param_3);
            W32(param_1 + 3 * 4, param_4);
            W16((uint)(((int)param_1) + 0x1E), (ushort)1);
            W32(param_1, 0x10Cu);
            uVar1 = 2u;
            W32(param_1 + 10 * 4, 0xF3800000u);
            W32(param_1 + 12 * 4, param_4);
            W16((uint)(((int)param_1) + 0x42), (ushort)2);
            W32(param_1 + 9 * 4, 0x10Cu);
        }
        else if (param_2 == 0x167)
        {
            uVar1 = 0u;
            W32(param_1 - 8 * 4, 0x1F400000u);
            W32(param_1 - 6 * 4, 0x1C200000u);
        }
        else
        {
            uVar1 = 0u;
            if (param_2 == 0x30D)
            {
                W32(0x800940AC, param_1 - 9 * 4);
                W16(param_1 - 5 * 4, (ushort)0xC000);
            }
        }
        return uVar1;
    }
}
