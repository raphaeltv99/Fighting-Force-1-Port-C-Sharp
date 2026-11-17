// PS1 0x8004899C  FUN_8004899c
// Traduzido de: referencia/GAME/8004899C_FUN_8004899c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004899C)]
    public static int FUN_8004899c(int param_1)
    {
        int iVar1;
        uint piVar2;   // int*
        int iVar3;
        int iVar4;

        piVar2 = 0x800BF238 + (uint)(param_1 * 0x108);
        iVar3 = 0;
        iVar4 = -1;
        iVar1 = 0;
        do
        {
            if (iVar3 < S32(piVar2))
            {
                iVar3 = S32(piVar2);
                iVar4 = iVar1;
            }
            iVar1 = iVar1 + 1;
            piVar2 = piVar2 + 1 * 4;
        } while (iVar1 < 0x42);
        return iVar4;
    }
}
