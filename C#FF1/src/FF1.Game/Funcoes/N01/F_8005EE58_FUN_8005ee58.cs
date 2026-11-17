// PS1 0x8005EE58  FUN_8005ee58
// Traduzido de: referencia/GAME/8005EE58_FUN_8005ee58.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80093e10, DAT_80093e12 e DAT_80093e14 (deslocamento de fundo, shorts).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EE58)]
    public static void FUN_8005ee58(int param_1)
    {
        int iVar1;
        int iVar2;

        param_1 = param_1 + -0x100;
        iVar1 = S16(0x80093E10) + param_1;
        if (iVar1 < -0x100)
        {
            iVar1 = -0x100;
        }
        iVar2 = S16(0x80093E12) + param_1;
        if (iVar2 < -0x100)
        {
            iVar2 = -0x100;
        }
        param_1 = S16(0x80093E14) + param_1;
        if (param_1 < -0x100)
        {
            param_1 = -0x100;
        }
        FUN_80011ccc(iVar1, iVar2, param_1);
        return;
    }
}
