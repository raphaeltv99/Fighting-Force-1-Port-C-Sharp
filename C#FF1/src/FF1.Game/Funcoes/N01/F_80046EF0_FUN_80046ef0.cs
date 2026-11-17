// PS1 0x80046EF0  FUN_80046ef0
// Traduzido de: referencia/GAME/80046EF0_FUN_80046ef0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C salta com "goto" para LAB_80046fe4 (0x80046FE4) e code_r0x80046ff8 (0x80046FF8) entre os dois
// ramos do if; como o C# não permite saltar para dentro de bloco, o caminho virou o bool
// testarPosicao (a leitura de param_1[3] foi repetida nos dois ramos, como no C).
// O operador vírgula do uVar1 foi reescrito mantendo a ordem (uVar1 = 0 antes do teste de 0xD3).
// FUN_8001033c/FUN_800104a0/FUN_800101cc aparecem sem argumentos no C; o assembly lê o S16 em a0
// (80046F08, 80046F20, 80046F38) e o mesmo valor testado vai como argumento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80046EF0)]
    public static void FUN_80046ef0(uint param_1)   // param_1: int*
    {
        uint uVar1;
        int iVar2;
        bool testarPosicao;
        int v;

        iVar2 = S32(param_1);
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
        uVar1 = 0x200u;
        if (((1u < ((uint)iVar2 - 0xCFu)) && (1u < ((uint)iVar2 - 0xD1u))) && (iVar2 != 0xD6))
        {
            uVar1 = 0u;
            if (iVar2 == 0xD3)
            {
                uVar1 = 0x200u;
            }
        }
        testarPosicao = false;
        if (S32(0x80093D60) == 0)
        {
            iVar2 = S32(param_1 + 3 * 4);
            if (iVar2 < -0xD6FFFFF)
            {
                goto LAB_800470d0;
            }
            testarPosicao = S32(0x80094674) != 0;
        }
        else if (((uint)S32(0x80093D60) - 1u) < 2u)
        {
            iVar2 = S32(param_1 + 3 * 4);
            testarPosicao = true;
        }
        if ((testarPosicao && (-0xD700000 < iVar2)) && (0x6000000 < S32(param_1 + 1 * 4)))
        {
            goto LAB_800470d0;
        }
        if ((((S32(0x80093D60) != 2) || (S32(0x80094674) == 0)) && ((1u < ((uint)S32(0x80093D60) - 3u)) && (S32(0x80093D60) != 5))) || (0x13FFFFFEu < ((uint)S32(param_1 + 1 * 4) + 0xDFFFFFFu)))
        {
            if (((S32(0x80093D60) != 4) || (S32(0x80094674) == 0)) && (1u < ((uint)S32(0x80093D60) - 5u)))
            {
                return;
            }
            if (-0xE000001 < S32(param_1 + 1 * 4))
            {
                return;
            }
        }
    LAB_800470d0:
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, (int)uVar1);
        return;
    }
}
