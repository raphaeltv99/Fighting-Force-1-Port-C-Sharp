// PS1 0x8004C4A4  FUN_8004c4a4
// Traduzido de: referencia/GAME/8004C4A4_FUN_8004c4a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C4A4)]
    public static uint FUN_8004c4a4(int param_1)
    {
        uint uVar1 = 0;   // C não inicializa; todas as rotas atribuem antes do return

        // Operador vírgula reescrito mantendo a ordem e o curto-circuito (doc 03, seção 7.2).
        bool cond = (S32((uint)(param_1 + 4)) == -1) || (S32((uint)(param_1 + 0xC)) == 0x52);
        if (!cond)
        {
            uVar1 = 0;
            cond = S32((uint)(param_1 + 0xC)) == 0x57;
        }
        if (cond)
        {
            uVar1 = 1u;
        }
        return uVar1;
    }
}
