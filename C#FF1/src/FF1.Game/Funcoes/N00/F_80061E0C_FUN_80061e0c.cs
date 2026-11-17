// PS1 0x80061E0C  FUN_80061e0c
// Traduzido de: referencia/GAME/80061E0C_FUN_80061e0c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061E0C)]
    public static void FUN_80061e0c(int param_1, uint param_2)   // param_2: char*
    {
        sbyte cVar1;

        if (param_1 < 0xA)
        {
            W8(param_2, ((sbyte)param_1) + 0x30);
            W8(param_2 + 1, (byte)0);
        }
        else
        {
            cVar1 = (sbyte)(param_1 / 0xA);
            W8(param_2, cVar1 + 0x30);
            W8(param_2 + 1, (((sbyte)param_1) + (cVar1 * -0xA)) + 0x30);
            W8(param_2 + 2, (byte)0);
        }
        return;
    }
}
