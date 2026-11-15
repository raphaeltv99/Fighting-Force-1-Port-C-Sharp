// PS1 0x80030F44  FUN_80030f44
// Traduzido de: referencia/GAME/80030F44_FUN_80030f44.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030F44)]
    public static uint FUN_80030f44()
    {
        int iVar1;
        uint piVar2;   // int*

        piVar2 = 0x8009D1F4u;
        iVar1 = 1;
        do
        {
            iVar1 = iVar1 + 1;
            if (S32(piVar2) == -1)
            {
                memset(piVar2, 0, 0x24);
                return piVar2;
            }
            piVar2 = piVar2 + 9 * 4;
        } while (iVar1 < 0x70);
        return 0u;
    }
}
