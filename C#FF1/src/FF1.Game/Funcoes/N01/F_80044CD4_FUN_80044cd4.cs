// PS1 0x80044CD4  FUN_80044cd4
// Traduzido de: referencia/GAME/80044CD4_FUN_80044cd4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_80093DD0 é lido com "lhu a0, 0x3dd0(a0)" (80044D4C): meia-palavra, como no C ((ushort) << 0xc).
// FUN_800104a0/FUN_800101cc aparecem sem argumentos no C; o assembly lê o S16 em a0 (80044CF4,
// 80044D0C) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80044CD4)]
    public static void FUN_80044cd4(uint param_1)   // param_1: int*
    {
        int v;

        FUN_80010040();
        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        if ((v = (short)S32(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(v);
        }
        if ((v = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(v);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_8001033c((int)(U16(0x80093DD0) << 0xC));
        FUN_80010b18((uint)S32(0x80081FF0), 0u, 0);
        FUN_80010028();
        return;
    }
}
