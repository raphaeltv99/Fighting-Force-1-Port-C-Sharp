// PS1 0x8002D5D4  FUN_8002d5d4
// Traduzido de: referencia/GAME/8002D5D4_FUN_8002d5d4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002D5D4)]
    public static void FUN_8002d5d4(uint param_1)   // param_1: int*
    {
        ushort uVar1;

        uVar1 = (ushort)((((int)((short)(U16(0x800802D0 + (uint)((((U16((uint)(((int)param_1) + 0x16))) & 7) * 0x100) * 2))))) * ((int)((short)(U16((uint)(((int)param_1) + 0x16)))))) >> 9);
        if (((uint)S32(param_1) - 0x312u) < 2u)
        {
            W16(param_1 + 5 * 4, uVar1);
        }
        else
        {
            W16((uint)(((int)param_1) + 0x12), uVar1);
        }
        W32(param_1 + 2 * 4, (S16((uint)((unchecked((int)0x800802D0u)) + (((U16((uint)(((int)param_1) + 0x12))) >> 4) & 0x7FE)))) * -0x100);
        if (0 < (S16((uint)(((int)param_1) + 0x16))))
        {
            W16((uint)(((int)param_1) + 0x16), (S16((uint)(((int)param_1) + 0x16))) + -1);
        }
        return;
    }
}
