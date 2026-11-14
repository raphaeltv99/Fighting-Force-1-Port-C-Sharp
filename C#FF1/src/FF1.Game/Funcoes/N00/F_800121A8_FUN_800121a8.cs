// PS1 0x800121A8  FUN_800121a8
// Traduzido de: referencia/GAME/800121A8_FUN_800121a8.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800121A8)]
    public static void FUN_800121a8(uint param_1, int param_2, int param_3, uint param_4)
    {
        uint uVar1;
        uint puVar2;   // uint*

        uVar1 = param_1 & 0xFFFF | (uint)(param_2 << 0x10);
        W32(U32(0x8008D4B0) + 1 * 4,
            (param_4 & 0x1F) << 3 | 0x40000000 | (param_4 & 0x3E0) << 6 | (param_4 & 0x7C00) << 9);
        W32(U32(0x8008D4B0) + 2 * 4, uVar1);
        W32(U32(0x8008D4B0) + 3 * 4, uVar1);
        // DAT_8008d4b4 + *(short *)(PTR_DAT_8008d4d8 + (param_3 >> 2) * 2): somas em bytes (assembly)
        puVar2 = (uint)((int)U32(0x8008D4B4) + S16((uint)((int)U32(0x8008D4D8) + (param_3 >> 2) * 2)));
        W32(U32(0x8008D4B0), U32(puVar2) | 0x3000000);
        W32(puVar2, U32(0x8008D4B0));
        W32(0x8008D4B0, U32(0x8008D4B0) + 4 * 4);   // DAT_8008d4b0 + 4 (uint*)
        return;
    }
}
