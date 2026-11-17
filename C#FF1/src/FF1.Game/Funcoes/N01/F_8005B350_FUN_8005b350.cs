// PS1 0x8005B350  FUN_8005b350
// Traduzido de: referencia/GAME/8005B350_FUN_8005b350.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (lh 0x10/0x14/0x12).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005B350)]
    public static void FUN_8005b350(uint param_1)   // param_1: int*
    {
        short sVar1;

        if ((sVar1 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar1);
        }
        FUN_80010b18((uint)S32(0x80081830), 0u, 0x2000);
        FUN_800100c4(0, 0x400000, 0);
        if ((sVar1 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar1);
        }
        if ((sVar1 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar1);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
