// PS1 0x8005AB84  FUN_8005ab84
// Traduzido de: referencia/GAME/8005AB84_FUN_8005ab84.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra: DAT_800b4340._2_2_ e DAT_800b4348._2_2_ sao os shorts 0x800B4342 e 0x800B434A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005AB84)]
    public static void FUN_8005ab84(uint param_1)   // param_1: int*
    {
        short sVar1;
        int iVar2;

        iVar2 = (int)FUN_80011e5c();
        if (iVar2 != 0)
        {
            sVar1 = (short)(FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), (int)S16(0x800B4342), (int)S16(0x800B434A)));
            W16(param_1 + 4 * 4, sVar1);
            FUN_8001033c((int)sVar1);
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
