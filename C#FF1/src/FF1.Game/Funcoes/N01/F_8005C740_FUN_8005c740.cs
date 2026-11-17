// PS1 0x8005C740  FUN_8005c740
// Traduzido de: referencia/GAME/8005C740_FUN_8005c740.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4a4, DAT_8008d4a8, DAT_8008d4ac e DAT_800990d8 (tabela de alturas
// indexada por personagem, lida como int em &DAT + id*4).
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (lh 0x10/0x14/0x12).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C740)]
    public static void FUN_8005c740(uint param_1)   // param_1: int*
    {
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), (S32(param_1 + 2 * 4) + (S32(0x800990D8 + (uint)(S32(param_1) * 4)))) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_800101cc(0x8000);
        short sVar1;

        if ((sVar1 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar1);
        }
        if ((sVar1 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar1);
        }
        if ((sVar1 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar1);
        }
        return;
    }
}
