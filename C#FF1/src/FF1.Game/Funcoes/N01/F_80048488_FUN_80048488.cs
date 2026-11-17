// PS1 0x80048488  FUN_80048488
// Traduzido de: referencia/GAME/80048488_FUN_80048488.c
// Operador vírgula do C (C:15): "bVar1 = false" antes da segunda comparação é inócuo (bVar1 já é
// false e o curto-circuito do && só avalia quando a primeira comparação passou); ficou só a
// comparação, mantendo a ordem e o curto-circuito.
// As globais são undefined1 lidas com lb (800484AC/800484C4): S8 comparado com -1.
// &g_chars + param_1 * 0x3d: g_chars é undefined4 (0xF4 bytes por personagem); o assembly
// (80048488-800484A8) monta 0x800B4318 + param_1 * 0xF4, o mesmo que * 0x3d * 4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048488)]
    public static bool FUN_80048488(int param_1)
    {
        bool bVar1;
        int iVar2;

        bVar1 = false;
        if ((S8(0x800B4390 + (uint)(param_1 * 0xf4)) == -1) &&
            (S8(0x800B4392 + (uint)(param_1 * 0xf4)) == -1))
        {
            iVar2 = FUN_8002371c((int)(Enderecos.g_chars + (uint)((param_1 * 0x3d) * 4)));
            if (((iVar2 == 0x21) || (((iVar2 == 0x9E) || (iVar2 == 0x27)) || (iVar2 == 0x95))) ||
                (iVar2 == 0x96))
            {
                bVar1 = false;
            }
            else
            {
                bVar1 = iVar2 != 0x97;
            }
        }
        return bVar1;
    }
}
