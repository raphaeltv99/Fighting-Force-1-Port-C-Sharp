// PS1 0x800163AC  FUN_800163ac
// Traduzido de: referencia/GAME/800163AC_FUN_800163ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800163AC)]
    public static int FUN_800163ac(uint param_1, int param_2, int param_3)   // param_1: int*
    {
        short sVar1;
        uint psVar2;   // short*
        uint psVar3;   // short*

        psVar3 = (uint)((param_2 * 8) + S32(param_1));
        psVar2 = (uint)((param_3 * 8) + S32(param_1));
        sVar1 = (short)(FUN_8001614c((int)S16(psVar3), (int)S16(psVar3 + 2 * 2), (int)S16(psVar2), (int)S16(psVar2 + 2 * 2)));
        return (int)sVar1;
    }
}
