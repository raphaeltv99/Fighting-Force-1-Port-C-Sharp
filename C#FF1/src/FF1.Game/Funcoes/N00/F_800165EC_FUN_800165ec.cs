// PS1 0x800165EC  FUN_800165ec
// Traduzido de: referencia/GAME/800165EC_FUN_800165ec.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800165EC)]
    public static uint FUN_800165ec()
    {
        int iVar1;
        uint piVar2;   // int*

        piVar2 = Enderecos.g_weapons;
        iVar1 = 0;
        do
        {
            iVar1 = iVar1 + 1;
            if (S32(piVar2) == -1)
            {
                memset(piVar2, 0, 0x24);
                return piVar2;
            }
            piVar2 = piVar2 + 9 * 4;
        } while (iVar1 < 0x40);
        return 0u;
    }
}
