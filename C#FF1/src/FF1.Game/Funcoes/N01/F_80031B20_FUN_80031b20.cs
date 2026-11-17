// PS1 0x80031B20  FUN_80031b20
// Traduzido de: referencia/GAME/80031B20_FUN_80031b20.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031B20)]
    public static uint FUN_80031b20(int param_1, int param_2, int param_3, int param_4, short param_5, ushort param_6, ushort param_7)
    {
        ushort uVar1;
        uint piVar2;   // int*

        piVar2 = FUN_80030f44();
        if (piVar2 == 0u)
        {
            piVar2 = 0u;
        }
        else
        {
            memset(piVar2, 0, 0x24);
            W32(piVar2, param_1);
            W32(piVar2 + 1 * 4, param_2);
            W32(piVar2 + 2 * 4, param_3);
            W32(piVar2 + 3 * 4, param_4);
            W16(piVar2 + 4 * 4, param_6);
            W16(piVar2 + 5 * 4, param_7);
            if (((uint)param_1 - 0x367u) < 2u)
            {
                uVar1 = (ushort)rand();
                uVar1 = (ushort)(uVar1 & 7);
            }
            else
            {
                if (param_1 != 0x366)
                {
                    if (param_1 == 0x36F)
                    {
                        W16((uint)(((int)piVar2) + 0x16), param_5);
                        return piVar2;
                    }
                    if (param_1 == 0x370)
                    {
                        W16((uint)(((int)piVar2) + 0x16), (ushort)0);
                        return piVar2;
                    }
                    uVar1 = (ushort)rand();
                    W16((uint)(((int)piVar2) + 0x16), param_5 + (uVar1 & 7));
                    W16((uint)(((int)piVar2) + 0x1A), (ushort)0xD8);
                    return piVar2;
                }
                uVar1 = (ushort)rand();
                uVar1 = (ushort)(uVar1 & 3);
            }
            W16((uint)(((int)piVar2) + 0x16), uVar1 + param_5);
        }
        return piVar2;
    }
}
