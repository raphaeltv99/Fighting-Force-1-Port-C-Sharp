// PS1 0x80048CFC  FUN_80048cfc
// Traduzido de: referencia/GAME/80048CFC_FUN_80048cfc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048CFC)]
    public static uint FUN_80048cfc(int param_1)
    {
        uint uVar1 = 0;   // C não inicializa; todas as rotas atribuem antes do return

        // Operador vírgula reescrito mantendo a ordem e o curto-circuito (doc 03, seção 7.2).
        // As vírgulas `uVar1 = 1` só repetem o valor 1 que a rota já tem; só a última (`uVar1 = 0`) muda algo.
        bool cond = (param_1 == 0x93) || (param_1 == 0x9A);
        if (!cond)
        {
            uVar1 = 1;
            cond = 1 < (uint)(param_1 - 0x95);
            if (cond)
            {
                cond = (param_1 == 0x29) || (param_1 == 0x84);
                if (!cond)
                {
                    cond = (2 < (uint)(param_1 - 0xB1)) &&
                           (9 < (uint)(param_1 - 0xB4)) &&
                           (1 < (uint)(param_1 - 0x82));
                    if (cond)
                    {
                        cond = (param_1 == 0x4D) ||
                               ((param_1 == 0xA7) || (param_1 == 0xA9)) || (param_1 == 0x84) ||
                               (param_1 == 0x21) || (param_1 == 0x94) ||
                               (param_1 == 0xCD) || (param_1 == 0xCB) || (param_1 == 0xAC);
                        if (!cond)
                        {
                            uVar1 = 0;
                            cond = param_1 == 0x24;
                        }
                    }
                }
            }
        }
        if (cond)
        {
            uVar1 = 1;
        }
        return uVar1;
    }
}
