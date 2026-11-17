// PS1 0x800237CC  FUN_800237cc
// Traduzido de: referencia/GAME/800237CC_FUN_800237cc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8002371c() sem argumento; o assembly mantém a0 = param_1 (s1 desde 0x800237E0) no jal.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800237CC)]
    public static void FUN_800237cc(int param_1, uint param_2, int param_3)
    {
        ushort uVar1;
        int iVar2;

        uVar1 = (ushort)FUN_8002371c(param_1);
        W16((uint)(param_1 + 0x40), uVar1);
        if ((S8((uint)(param_1 + 0x7D))) != -1)
        {
            if ((U32(Enderecos.g_weapons + (uint)(((S8((uint)(param_1 + 0x7D))) * 9) * 4))) == 0x203u)
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x49;
                }
                if (param_3 == 0x52)
                {
                    param_3 = 0x53;
                }
                if (param_3 == 0x57)
                {
                    param_3 = 0x58;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x5F;
                }
            }
            else if ((U32(Enderecos.g_weapons + (uint)(((S8((uint)(param_1 + 0x7D))) * 9) * 4))) == 0x1F8u)
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x4E;
                }
                if (param_3 == 0x52)
                {
                    param_3 = 0x56;
                }
                if (param_3 == 0x57)
                {
                    param_3 = 0x5A;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x61;
                }
            }
        }
        if ((S8((uint)(param_1 + 0x7E))) != -1)
        {
            iVar2 = (int)(U32(Enderecos.g_weapons + (uint)(((S8((uint)(param_1 + 0x7E))) * 9) * 4)));
            if (iVar2 == 0x203)
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x49;
                }
                if (param_3 == 0x52)
                {
                    param_3 = 0x53;
                }
                if (param_3 == 0x57)
                {
                    param_3 = 0x58;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x5F;
                }
            }
            else if ((((uint)iVar2 - 0x1F3u) < 5u) || (iVar2 == 0x1F9))
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x48;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x5E;
                }
            }
            else if ((((iVar2 == 0x1DD) || (iVar2 == 0x1EB)) || (iVar2 == 0x1ED)) || ((((uint)iVar2 - 0x1E4u) < 2u) || (((uint)iVar2 - 0x1EEu) < 2u)))
            {
                if ((param_3 == 0x45) && ((iVar2 = (int)FUN_8001a068((int)param_2, 0x47)) != 0))
                {
                    param_3 = 0x47;
                }
            }
            else if ((iVar2 == 0x1FD) || (((uint)iVar2 - 0x1FAu) < 2u))
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x4C;
                }
                if (param_3 == 0x52)
                {
                    param_3 = 0x54;
                }
                if (param_3 == 0x57)
                {
                    param_3 = 0x59;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x60;
                }
            }
            else if (0x209 < iVar2)
            {
                if (param_3 == 0x45)
                {
                    param_3 = 0x46;
                }
                if (param_3 == 0x52)
                {
                    param_3 = 0x55;
                }
                if (param_3 == 0x5C)
                {
                    param_3 = 0x5D;
                }
                if (param_3 == 0x57)
                {
                    return;
                }
                if (param_3 == 0x23)
                {
                    return;
                }
            }
        }
        FUN_80019f00((uint)param_1, (int)param_2, param_3);
        return;
    }
}
