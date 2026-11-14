// PS1 0x8001697C  FUN_8001697c
// Traduzido de: referencia/GAME/8001697C_FUN_8001697c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001697C)]
    public static void FUN_8001697c(int param_1, int param_2, int param_3, int param_4)
    {
        ushort uVar1;
        int iVar2;
        uint piVar3;   // int*

        piVar3 = Enderecos.g_weapons;
        iVar2 = 0;
        do
        {
            iVar2 = iVar2 + 1;
            if (S32(piVar3) == -1)
            {
                memset(piVar3, 0, 0x24);
                uVar1 = U16(0x8008D490);
                W32(piVar3, param_1);
                W32(piVar3 + 1 * 4, param_2);
                W32(piVar3 + 2 * 4, param_3);
                W32(piVar3 + 3 * 4, param_4);
                W16(piVar3 + 4 * 4, uVar1);
                return;
            }
            piVar3 = piVar3 + 9 * 4;
        } while (iVar2 < 0x40);
        return;
    }
}
