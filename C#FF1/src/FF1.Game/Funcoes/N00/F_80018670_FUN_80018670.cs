// PS1 0x80018670  FUN_80018670
// Traduzido de: referencia/GAME/80018670_FUN_80018670.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80018670)]
    public static int FUN_80018670(int param_1)
    {
        if (((uint)param_1 - 0x61u) < 0x1Au)
        {
            param_1 = param_1 + -0x20;
        }
        if (param_1 == 0x5B)
        {
            param_1 = 0x1A;
        }
        else if (param_1 == 0x5D)
        {
            param_1 = 0x1B;
        }
        else if (param_1 == 0x7B)
        {
            param_1 = 0x1C;
        }
        else if (param_1 == 0x7D)
        {
            param_1 = 0x1D;
        }
        else if (param_1 == 0x3F)
        {
            param_1 = 0x1E;
        }
        else if (param_1 == 0x2E)
        {
            param_1 = 0x1F;
        }
        else if (param_1 == 0x28)
        {
            param_1 = 0x20;
        }
        else if (param_1 == 0x29)
        {
            param_1 = 0x21;
        }
        else if (param_1 == -0x5D)
        {
            param_1 = 0x22;
        }
        else if (param_1 == 0x24)
        {
            param_1 = 0x23;
        }
        else if (param_1 == 0x25)
        {
            param_1 = 0x24;
        }
        else if (param_1 == 0x5E)
        {
            param_1 = 0x25;
        }
        else if (param_1 == -0x3C)
        {
            param_1 = 0x30;
        }
        else if (param_1 == -0x2A)
        {
            param_1 = 0x31;
        }
        else if (param_1 == -0x24)
        {
            param_1 = 0x32;
        }
        else if (param_1 == 0x2D)
        {
            param_1 = 0x33;
        }
        else if (param_1 == 0x2C)
        {
            param_1 = 0x34;
        }
        else if (param_1 == 0x27)
        {
            param_1 = 0x35;
        }
        else if (param_1 == 0x21)
        {
            param_1 = 0x36;
        }
        else if (param_1 == 0x3C)
        {
            param_1 = 0x38;
        }
        else if (param_1 == 0x5F)
        {
            param_1 = 0x37;
        }
        else if (param_1 == 0x23)
        {
            param_1 = 0x39;
        }
        else if (param_1 == 0x3D)
        {
            param_1 = 0x3A;
        }
        else if (param_1 < 0x41)
        {
            param_1 = param_1 + -0xA;
        }
        else
        {
            param_1 = param_1 + -0x41;
        }
        return param_1;
    }
}
