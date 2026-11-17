// PS1 0x80054B44  FUN_80054b44
// Traduzido de: referencia/GAME/80054B44_FUN_80054b44.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054B44)]
    public static bool FUN_80054b44(int param_1)
    {
        bool bVar1;

        if (((((param_1 == 0) || (param_1 == 1)) || (param_1 == 2)) || ((((param_1 == 3) || (param_1 == 4)) || ((param_1 == 5) || ((param_1 == 0x1A) || (param_1 == 0x1B)))) || (param_1 == 0x1C))) || ((((param_1 == 0x1D) || (param_1 == 0x1E)) || (param_1 == 0xEA)) || ((param_1 == 0xEB) || (param_1 == 0xED))))
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = param_1 != 0xEC;
        }
        return bVar1;
    }
}
