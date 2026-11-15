// PS1 0x8002C454  FUN_8002c454
// Traduzido de: referencia/GAME/8002C454_FUN_8002c454.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002C454)]
    public static void FUN_8002c454(uint param_1)   // param_1: uint*
    {
        ushort uVar1;
        int iVar2;

        if ((S16((uint)(((int)param_1) + 0x1A))) == 0)
        {
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x1A), uVar1);
            uVar1 = (ushort)rand();
            W16((uint)(((int)param_1) + 0x12), uVar1);
            uVar1 = (ushort)rand();
            W16(param_1 + 5 * 4, uVar1);
            W16(param_1 + 6 * 4, (ushort)0x20);
        }
        W32(param_1 + 3 * 4, (uint)(S16(param_1 + 6 * 4) * 0x10000) + U32(param_1 + 3 * 4));
        W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) + 0x460);
        W16(param_1 + 5 * 4, S16(param_1 + 5 * 4) + 0x720);
        iVar2 = (int)(U32(param_1 + 2 * 4) + (uint)(((short)(U16(0x800802D0 + (((uint)((int)(S16((uint)(((int)param_1) + 0x1A)))) & 0x1FFu) * 4u) * 2))) * -0x10));
        W32(param_1 + 2 * 4, iVar2);
        if (0 < iVar2)
        {
            W32(param_1 + 2 * 4, 0u);
        }
        if (0x40000000 < ((int)U32(param_1 + 3 * 4)))
        {
            W32(param_1, 0xFFFFFFFFu);
        }
        W16((uint)(((int)param_1) + 0x1A), (S16((uint)(((int)param_1) + 0x1A))) + 1);
        W16(param_1 + 6 * 4, S16(param_1 + 6 * 4) + 1);
        return;
    }
}
