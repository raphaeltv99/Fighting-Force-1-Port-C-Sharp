// PS1 0x8001453C  FUN_8001453c
// Traduzido de: referencia/GAME/8001453C_FUN_8001453c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001453C)]
    public static void FUN_8001453c(uint param_1)
    {
        FUN_80058634();
        FUN_8005c2a0();
        FUN_8001d640();
        FUN_80058c14();
        FUN_8005ee58((int)param_1);
        return;
    }
}
