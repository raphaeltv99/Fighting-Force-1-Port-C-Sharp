// PS1 0x800234E8  FUN_800234e8
// Traduzido de: referencia/GAME/800234E8_FUN_800234e8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800234E8)]
    public static void FUN_800234e8(uint param_1, uint param_2, uint param_3)   // param_3: int*
    {
        FUN_80010040();
        FUN_80011f74(param_2);
        FUN_800614f4((uint)S32(param_3), (uint)S32(param_3 + 1 * 4), (uint)S32(param_3 + 2 * 4), param_3);
        FUN_80011d20();
        FUN_8001033c(-((int)S16(0x8008D490)));
        FUN_800101cc(-((int)S16(0x8008D492)));
        FUN_800614f4((uint)S32(param_3), (uint)S32(param_3 + 1 * 4), (uint)S32(param_3 + 2 * 4), param_3);
        FUN_80010028();
        W32(param_3, S32(param_3) + S32(0x8008D4A4));
        W32(param_3 + 1 * 4, S32(param_3 + 1 * 4) + S32(0x8008D4A8));
        W32(param_3 + 2 * 4, S32(param_3 + 2 * 4) + S32(0x8008D4AC));
        return;
    }
}
