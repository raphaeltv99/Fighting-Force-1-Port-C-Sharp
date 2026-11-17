// PS1 0x80042848  FUN_80042848
// Traduzido de: referencia/GAME/80042848_FUN_80042848.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_80093d60 é undefined4 no C (sem sinal) e o assembly usa "sltiu v0, v0, 2" (80042860):
// comparação sem sinal, então U32.
// O C mostra FUN_8001033c()/FUN_800104a0()/FUN_800101cc() sem argumentos; o assembly lê o S16 em
// a0 (8004286C, 80042884, 8004289C) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80042848)]
    public static void FUN_80042848(uint param_1)   // param_1: int*
    {
        int v;

        if (U32(0x80093D60) < 2u)
        {
            if ((v = (short)S32(param_1 + 4 * 4)) != 0)
            {
                FUN_8001033c(v);
            }
            if ((v = (short)S32(param_1 + 5 * 4)) != 0)
            {
                FUN_800104a0(v);
            }
            if ((v = S16((uint)(((int)param_1) + 0x12))) != 0)
            {
                FUN_800101cc(v);
            }
            FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
