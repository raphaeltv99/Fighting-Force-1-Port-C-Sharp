// PS1 0x80031C50  FUN_80031c50
// Traduzido de: referencia/GAME/80031C50_FUN_80031c50.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031C50)]
    public static uint FUN_80031c50(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        uint puVar1;   // uint*

        puVar1 = FUN_80030f44();
        if (puVar1 == 0u)
        {
            puVar1 = 0u;
        }
        else
        {
            memset(puVar1, 0, 0x24);
            W32(puVar1, param_1);
            W32(puVar1 + 1 * 4, param_2);
            W32(puVar1 + 2 * 4, param_3);
            W32(puVar1 + 3 * 4, param_4);
        }
        return puVar1;
    }
}
