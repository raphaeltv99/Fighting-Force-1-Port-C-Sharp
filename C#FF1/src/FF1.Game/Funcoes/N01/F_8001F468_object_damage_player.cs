// PS1 0x8001F468  object_damage_player
// Traduzido de: referencia/GAME/8001F468_object_damage_player.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F468)]
    public static void object_damage_player(uint param_1, uint param_2, int param_3)
    {
        int iVar1;

        if (((param_3 == 0x23C) || (param_3 == 0x23E)) || (param_3 == 0x25C))
        {
            iVar1 = 0x40;
        }
        else if (((param_3 == 0x2B7) || (((uint)param_3 - 0x2C4u) < 2u)) || ((param_3 == 0x2C6) || (param_3 == 0x198)))
        {
            iVar1 = 0x20;
        }
        else
        {
            if (0x57u < ((uint)param_3 - 0x1DCu))
            {
                return;
            }
            if (8u < param_1)
            {
                return;
            }
            if (8u < param_2)
            {
                return;
            }
            iVar1 = S16(0x800846BA + (uint)(param_3 * 4));
        }
        if (iVar1 < 0)
        {
            iVar1 = 0;
        }
        FUN_8001f230((int)param_1, param_2, iVar1);
        return;
    }
}
