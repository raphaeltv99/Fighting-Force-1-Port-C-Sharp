// PS1 0x80032818  FUN_80032818
// Traduzido de: referencia/GAME/80032818_FUN_80032818.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8001033c/FUN_800104a0/FUN_800101cc sem argumento; o desmonte mostra
// `lh a0, 0x10(s0)`, `lh a0, 0x14(s0)` e `lh a0, 0x12(s0)` antes dos jal correspondentes.
// O operador vírgula do C (`uVar1 = 0, iVar2 == 0xd3`) foi reescrito preservando ordem e curto-circuito.
// Os rótulos do C, que saltam para dentro de blocos (proibido no C#), viraram os bools chamar/testarLimites:
// LAB_800328fc (0x800328FC), LAB_80032928 (0x80032928) e LAB_80032a10 (0x80032A10).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032818)]
    public static void FUN_80032818(uint param_1)   // param_1: int*
    {
        int iVar2;
        uint uVar1;
        bool testarLimites;
        bool chamar;

        iVar2 = S32(param_1);
        if (((short)S32(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
        }
        if (((short)S32(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0((int)((short)S32(param_1 + 5 * 4)));
        }
        if ((S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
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

        chamar = false;
        testarLimites = true;

        if (S32(0x80093D60) == 0)
        {
            iVar2 = S32(param_1 + 3 * 4);
            if (iVar2 < -0xD6FFFFF)
            {
                chamar = true;
                testarLimites = false;
            }
            else if (S32(0x80094674) != 0)
            {
                if ((-0xD700000 < iVar2) && (0x6000000 < S32(param_1 + 1 * 4)))
                {
                    chamar = true;
                    testarLimites = false;
                }
            }
        }
        else if ((((uint)S32(0x80093D60) - 1u) < 2u) || (S32(0x80093D60) == 3))
        {
            iVar2 = S32(param_1 + 3 * 4);
            if ((-0xD700000 < iVar2) && (0x6000000 < S32(param_1 + 1 * 4)))
            {
                chamar = true;
                testarLimites = false;
            }
        }

        if (testarLimites)
        {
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
            chamar = true;
        }

        if (chamar)
        {
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, (int)uVar1);
        }
        return;
    }
}
