// PS1 0x80016654  FUN_80016654
// Traduzido de: referencia/GAME/80016654_FUN_80016654.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016654)]
    public static int FUN_80016654(int param_1, int param_2, int param_3, int param_4)
    {
        ushort uVar1;
        uint piVar2;   // int*
        int iVar3;

        piVar2 = Enderecos.g_weapons;
        iVar3 = 0;
        while (S32(piVar2) != -1)
        {
            iVar3 = iVar3 + 1;
            piVar2 = piVar2 + 9 * 4;
            if (0x3F < iVar3)
            {
                return -1;
            }
        }
        memset(piVar2, 0, 0x24);
        W32(piVar2, param_1);
        W32(piVar2 + 1 * 4, param_2);
        W32(piVar2 + 2 * 4, param_3);
        W32(piVar2 + 3 * 4, param_4);
        W16(piVar2 + 4 * 4, U16(0x8008D490));
        if (param_1 == 0x365)
        {
            uVar1 = (ushort)rand();
            W16((uint)(((int)piVar2) + 0x16), uVar1 & 3);
        }
        if (9u < ((uint)param_1 - 0x24Bu))
        {
            return iVar3;
        }
        W16((uint)(((int)piVar2) + 0x16), (ushort)0x12C);
        return iVar3;
    }
}
