// PS1 0x800167C4  FUN_800167c4
// Traduzido de: referencia/GAME/800167C4_FUN_800167c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800167C4)]
    public static int FUN_800167c4(int param_1, int param_2, int param_3, int param_4, ushort param_5)
    {
        uint piVar1;   // int*
        int iVar2;

        piVar1 = Enderecos.g_weapons;
        iVar2 = 0;
        do
        {
            if (S32(piVar1) == -1)
            {
                memset(piVar1, 0, 0x24);
                W32(piVar1, param_1);
                W32(piVar1 + 1 * 4, param_2);
                W32(piVar1 + 2 * 4, param_3);
                W32(piVar1 + 3 * 4, param_4);
                W16(piVar1 + 4 * 4, param_5);
                W16((uint)(((int)piVar1) + 0x16), (short)(S8((uint)((unchecked((int)0x8009439Cu)) + param_1))));
                if (9u < ((uint)param_1 - 0x24Bu))
                {
                    return iVar2;
                }
                W16((uint)(((int)piVar1) + 0x16), (ushort)0x12C);
                return iVar2;
            }
            iVar2 = iVar2 + 1;
            piVar1 = piVar1 + 9 * 4;
        } while (iVar2 < 0x40);
        return -1;
    }
}
