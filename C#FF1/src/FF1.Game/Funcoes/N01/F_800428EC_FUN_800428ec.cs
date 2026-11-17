// PS1 0x800428EC  FUN_800428ec
// Traduzido de: referencia/GAME/800428EC_FUN_800428ec.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C mostra FUN_8001033c()/FUN_800104a0()/FUN_800101cc() sem argumentos; o assembly lê o S16 em
// a0 (8004290C, 80042924, 8004293C) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800428EC)]
    public static void FUN_800428ec(uint param_1)   // param_1: int*
    {
        int v;

        if (0 < S32(0x80093D60))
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
