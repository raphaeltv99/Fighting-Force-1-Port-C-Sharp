// PS1 0x8002C2E4  FUN_8002c2e4
// Traduzido de: referencia/GAME/8002C2E4_FUN_8002c2e4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002C2E4)]
    public static void FUN_8002c2e4(uint param_1)   // param_1: uint*
    {
        ushort uVar1;
        int iVar2;

        if ((S16((uint)(((int)param_1) + 0x1A))) == 0)
        {
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x16), (uVar1 & 0x7FF) + 0x200);
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x1A), (uVar1 & 0x1FF) + 0x80);
            W16(param_1 + 4 * 4, ((ushort)(((int)(0u - U32(param_1 + 1 * 4))) >> 0x13)) & 0x7FF);
            W16(param_1 + 6 * 4, (ushort)0xFF00);
            uVar1 = (ushort)rand();
            W16(param_1 + 8 * 4, uVar1 & 0x3F);
        }
        W32(param_1 + 1 * 4, (uint)((((int)S16(param_1 + 6 * 4)) * ((int)((short)(U16(0x800802D0 + (uint)(S16(param_1 + 4 * 4) * 2)))))) >> 1) + U32(param_1 + 1 * 4));
        W32(param_1 + 3 * 4, U32(param_1 + 3 * 4) - (uint)((((int)S16(param_1 + 6 * 4)) * ((int)((short)(U16(0x800806D0 + (uint)(S16(param_1 + 4 * 4) * 2)))))) >> 1));
        W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) + (S16((uint)(((int)param_1) + 0x16))));
        W16(param_1 + 5 * 4, S16(param_1 + 5 * 4) + (S16((uint)(((int)param_1) + 0x1A))));
        if (-0x100 < S16(param_1 + 8 * 4))
        {
            W16(param_1 + 8 * 4, S16(param_1 + 8 * 4) + -3);
        }
        iVar2 = (int)(U32(param_1 + 2 * 4) + (uint)(S16(param_1 + 8 * 4) * -0x8000));
        W32(param_1 + 2 * 4, iVar2);
        if (0x2000000 < iVar2)
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        return;
    }
}
