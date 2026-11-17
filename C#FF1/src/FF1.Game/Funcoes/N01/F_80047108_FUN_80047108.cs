// PS1 0x80047108  FUN_80047108
// Traduzido de: referencia/GAME/80047108_FUN_80047108.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C mostra FUN_8001033c()/FUN_800104a0()/FUN_800101cc() sem argumentos; o assembly lê o S16 em
// a0 (80047118, 80047130, 80047148) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047108)]
    public static void FUN_80047108(int param_1)
    {
        int v;

        if ((v = S16((uint)(param_1 + 0x10))) != 0)
        {
            FUN_8001033c(v);
        }
        if ((v = S16((uint)(param_1 + 0x14))) != 0)
        {
            FUN_800104a0(v);
        }
        if ((v = S16((uint)(param_1 + 0x12))) != 0)
        {
            FUN_800101cc(v);
        }
        return;
    }
}
