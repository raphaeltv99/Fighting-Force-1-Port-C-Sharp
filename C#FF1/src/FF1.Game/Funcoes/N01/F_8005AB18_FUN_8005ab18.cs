// PS1 0x8005AB18  FUN_8005ab18
// Traduzido de: referencia/GAME/8005AB18_FUN_8005ab18.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005AB18)]
    public static void FUN_8005ab18(uint param_1)   // param_1: int*
    {
        int iVar1;
        short sVar2;

        iVar1 = (int)FUN_80011e5c();
        if (iVar1 != 0)
        {
            if ((sVar2 = S16(param_1 + 4 * 4)) != 0)
            {
                FUN_8001033c(sVar2);
            }
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
