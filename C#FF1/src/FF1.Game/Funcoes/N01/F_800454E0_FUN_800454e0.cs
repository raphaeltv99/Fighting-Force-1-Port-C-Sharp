// PS1 0x800454E0  FUN_800454e0
// Traduzido de: referencia/GAME/800454E0_FUN_800454e0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C mostra FUN_800104a0()/FUN_800101cc() sem argumentos; o assembly lê o S16 em a0 (800454FC,
// 80045514) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800454E0)]
    public static void FUN_800454e0(uint param_1)   // param_1: int*
    {
        int v;

        FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        if ((v = (short)S32(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(v);
        }
        if ((v = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(v);
        }
        FUN_800100c4(-0x5000000, 0, 0);
        FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_800100c4(0x5000000, 0, 0);
        FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_800100c4(0x5000000, 0, 0);
        FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
