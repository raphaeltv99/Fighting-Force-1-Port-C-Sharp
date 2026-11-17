// PS1 0x8004141C  FUN_8004141c
// Traduzido de: referencia/GAME/8004141C_FUN_8004141c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004141C)]
    public static uint FUN_8004141c(int param_1, int param_2, int param_3, int param_4, uint param_5, uint param_6, uint param_7)
    {
        ushort uVar1;
        uint piVar2;   // int*

        piVar2 = FUN_80030f44();
        if (piVar2 != 0u)
        {
            memset(piVar2, 0, 0x24);
            rand();
            if (param_1 == 0x36D)
            {
                uVar1 = (ushort)rand();
                uVar1 = (ushort)(uVar1 & 1);
            }
            else
            {
                uVar1 = (ushort)rand();
                uVar1 = (ushort)(uVar1 & 7);
            }
            W16((uint)(((int)piVar2) + 0x16), uVar1);
            W32(piVar2, param_1);
            W32(piVar2 + 1 * 4, param_2);
            W32(piVar2 + 2 * 4, param_3);
            W32(piVar2 + 3 * 4, param_4);
            W16(piVar2 + 4 * 4, (short)(param_5 >> 0x10));
            W16((uint)(((int)piVar2) + 0x12), (short)(param_6 >> 0x10));
            W16(piVar2 + 5 * 4, (short)(param_7 >> 0x10));
        }
        return piVar2;
    }
}
