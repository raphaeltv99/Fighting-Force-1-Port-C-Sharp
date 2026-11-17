// PS1 0x8004BE28  FUN_8004be28
// Traduzido de: referencia/GAME/8004BE28_FUN_8004be28.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004BE28)]
    public static int FUN_8004be28()
    {
        uint psVar1;   // short*
        int iVar2;
        int iVar3;

        iVar3 = 0;
        iVar2 = 2;
        psVar1 = 0x800B4542u;
        do
        {
            if (((S16(psVar1 - 7 * 2) != 0x33) && (S16(psVar1 - 7 * 2) != -1)) && (0 < S16(psVar1)))
            {
                iVar3 = iVar3 + 1;
            }
            iVar2 = iVar2 + 1;
            psVar1 = psVar1 + 122 * 2;
        } while (iVar2 < 8);
        return iVar3;
    }
}
