// PS1 0x8005D67C  FUN_8005d67c
// Traduzido de: referencia/GAME/8005D67C_FUN_8005d67c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80081720, DAT_8008d4a4, DAT_8008d4a8, DAT_8008d4ac e DAT_800990d8
// (tabela de alturas indexada por personagem, lida como int em &DAT + id*4).
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (lh 0x10/0x14/0x12).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D67C)]
    public static void FUN_8005d67c(uint param_1)   // param_1: int*
    {
        uint uVar1;

        FUN_80010040();
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), (S32(param_1 + 2 * 4) + (S32(0x800990D8 + (uint)(S32(param_1) * 4)))) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_800101cc(0x8000);
        short sVar2;

        if ((sVar2 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar2);
        }
        if ((sVar2 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar2);
        }
        if ((sVar2 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar2);
        }
        if (S32(param_1) == 0x211)
        {
            uVar1 = 0xFFC40000u;
        }
        else
        {
            uVar1 = 0xFFD00000u;
            if (S32(param_1) == 0x212)
            {
                uVar1 = 0xFFC80000u;
            }
        }
        FUN_800100c4(0, 0, (int)uVar1);
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
