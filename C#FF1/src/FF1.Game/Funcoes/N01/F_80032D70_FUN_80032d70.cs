// PS1 0x80032D70  FUN_80032d70
// Traduzido de: referencia/GAME/80032D70_FUN_80032d70.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8001033c/FUN_800104a0/FUN_800101cc sem argumento; o desmonte mostra
// `lh a0, 0x10(s0)`, `lh a0, 0x14(s0)` e `lh a0, 0x12(s0)` antes dos jal correspondentes.
// O operador vírgula do C (`iVar1 = FUN_800473b0(...), iVar1 != 0`) foi reescrito em dois passos,
// preservando a ordem e o curto-circuito.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032D70)]
    public static void FUN_80032d70(uint param_1)   // param_1: int*
    {
        int iVar1;
        bool desenhar;

        desenhar = 0 < S32(0x80094674);
        if (!desenhar)
        {
            desenhar = FUN_800473b0(-0x12000000);
        }
        if (desenhar)
        {
            if ((iVar1 = (short)S32(param_1 + 4 * 4)) != 0)
            {
                FUN_8001033c(iVar1);
            }
            if ((iVar1 = (short)S32(param_1 + 5 * 4)) != 0)
            {
                FUN_800104a0(iVar1);
            }
            if ((iVar1 = S16((uint)(((int)param_1) + 0x12))) != 0)
            {
                FUN_800101cc(iVar1);
            }
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
