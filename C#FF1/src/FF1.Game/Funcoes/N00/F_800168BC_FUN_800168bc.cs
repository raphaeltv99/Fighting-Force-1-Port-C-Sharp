// PS1 0x800168BC  FUN_800168bc
// Traduzido de: referencia/GAME/800168BC_FUN_800168bc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800168BC)]
    public static int FUN_800168bc(int param_1, int param_2, int param_3, int param_4, ushort param_5)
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
                return iVar2;
            }
            iVar2 = iVar2 + 1;
            piVar1 = piVar1 + 9 * 4;
        } while (iVar2 < 0x40);
        return -1;
    }
}
