// PS1 0x80012240  FUN_80012240
// Traduzido de: referencia/GAME/80012240_FUN_80012240.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012240)]
    public static void FUN_80012240(uint param_1, int param_2, int param_3, uint param_4)
    {
        uint uVar1;
        uint puVar2;   // uint*

        uVar1 = (param_1 & 0xFFFFu) | (uint)(param_2 << 0x10);
        W32(U32(0x8008D4B0) + 1 * 4, ((((param_4 & 0x1Fu) << 3) | 0x40000000u) | ((param_4 & 0x3E0u) << 6)) | ((param_4 & 0x7C00u) << 9));
        W32(U32(0x8008D4B0) + 2 * 4, uVar1);
        W32(U32(0x8008D4B0) + 3 * 4, uVar1 + 0x10000u);
        puVar2 = U32(0x8008D4B4) + (uint)(S16(U32(0x8008D4D8) + (uint)((param_3 >> 2) * 2)));
        W32(U32(0x8008D4B0), U32(puVar2) | 0x3000000u);
        W32(puVar2, U32(0x8008D4B0));
        W32(0x8008D4B0, U32(0x8008D4B0) + 4 * 4);
        return;
    }
}
