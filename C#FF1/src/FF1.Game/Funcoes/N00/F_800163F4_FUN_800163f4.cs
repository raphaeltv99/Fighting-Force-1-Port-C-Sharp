// PS1 0x800163F4  FUN_800163f4
// Traduzido de: referencia/GAME/800163F4_FUN_800163f4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800163F4)]
    public static int FUN_800163f4(int param_1, int param_2, int param_3, int param_4)
    {
        param_4 = param_4 - param_2;
        if (param_4 < 0)
        {
            param_4 = -param_4;
        }
        param_3 = param_3 - param_1;
        if (param_3 < 0)
        {
            param_3 = -param_3;
        }
        if (param_4 < param_3)
        {
            param_4 = (param_4 >> 1) + param_3;
        }
        else
        {
            param_4 = (param_3 >> 1) + param_4;
        }
        return param_4;
    }
}
