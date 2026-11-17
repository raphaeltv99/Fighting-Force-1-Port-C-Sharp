// PS1 0x8005AD54  FUN_8005ad54
// Traduzido de: referencia/GAME/8005AD54_FUN_8005ad54.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (8005AD6C/8005ADD0/8005ADE8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005AD54)]
    public static void FUN_8005ad54(uint param_1)   // param_1: int*
    {
        int iVar1;
        int iVar2;
        short sVar3;

        iVar1 = S32(param_1);
        if ((sVar3 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar3);
        }
        FUN_80010040();
        FUN_800100c4(0, S32(param_1 + 2 * 4), 0);
        iVar2 = 0x6A;
        if (iVar1 == 0x57)
        {
            iVar2 = 0x59;
        }
        FUN_80010b18(U32(0x80081720 + (uint)(iVar2 * 4)), 0u, 0x2000);
        FUN_80010028();
        if ((sVar3 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar3);
        }
        if ((sVar3 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar3);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
