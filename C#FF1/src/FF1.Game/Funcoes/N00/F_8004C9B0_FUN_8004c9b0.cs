// PS1 0x8004C9B0  FUN_8004c9b0
// Traduzido de: referencia/GAME/8004C9B0_FUN_8004c9b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C9B0)]
    public static int FUN_8004c9b0(int param_1)
    {
        // O goto LAB_8004ca40 saltava para dentro do primeiro bloco (CS0159): trocado por bool (doc 03, seção 8).
        bool bVar2 = false;
        int iVar1;

        iVar1 = S32((uint)(param_1 + 0xC));
        if (((((iVar1 == 0x4F) || (iVar1 == 0x50)) || (iVar1 == 0x51)) || ((iVar1 == 0x46) || (iVar1 == 0x49))) || ((iVar1 == 0x4A) || (iVar1 == 0x4C)))
        {
            return S32((uint)(param_1 + 0xC8));
        }
        if ((iVar1 == 0x55) || (iVar1 == 0x53))
        {
            return S32((uint)(param_1 + 0xCC));
        }
        if (iVar1 == 0x64)
        {
            bVar2 = true;
        }
        else
        {
            if (iVar1 == 0x69)
            {
                return 0x67;
            }
            if (iVar1 == 0x73)
            {
                return 0x71;
            }
            if (iVar1 != 0x6E)
            {
                if (iVar1 == 0x66)
                {
                    bVar2 = true;
                }
                if (iVar1 == 0x6B)
                {
                    return 0x67;
                }
                if (iVar1 == 0x75)
                {
                    return 0x71;
                }
                if (iVar1 != 0x70)
                {
                    if (iVar1 == 0xA1)
                    {
                        return 0x9F;
                    }
                    if (iVar1 == 0xA2)
                    {
                        return 0xA0;
                    }
                    if (iVar1 == 0x3D)
                    {
                        return 0x39;
                    }
                    if (iVar1 != 0x3F)
                    {
                        if (iVar1 == 0x40)
                        {
                            return 0x3C;
                        }
                        if (iVar1 != 0x3E)
                        {
                            if (iVar1 != 0x31)
                            {
                                if (!bVar2)
                                {
                                    return iVar1;
                                }
                            }
                            else
                            {
                                return 0x24;
                            }
                        }
                        else
                        {
                            return 0x3A;
                        }
                    }
                    else
                    {
                        return 0x3B;
                    }
                }
            }
            if (!bVar2)
            {
                iVar1 = 0x6C;
            }
        }
        if (bVar2)
        {
            iVar1 = 0x62;
        }
        return iVar1;
    }
}
