// PS1 0x8006ADF8  FUN_8006adf8
// Traduzido de: referencia/GAME/8006ADF8_FUN_8006adf8.c
// Loop de entrada de nome (teclado): escolhe caractere em 0x80093C70 (string <ABCDEFGHIJKLMNOPQRSTUVWXYZ0123),
// desenha com FUN_8006a5b8/FUN_8006a870, le FUN_80068114 e trata esquerda/direita (0x80/0x20) e
// confirmacao (0x4000). Com iVar3 == 0 confirma copiando 4 bytes de 0x80093C6C para param_3;
// senao termina a string em param_3[iVar3] e retorna. Estrutura identica ao C (laco infinito).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006ADF8)]
    public static void FUN_8006adf8(int param_1, uint param_2, uint param_3)
    {
        int iVar3 = 0;
        int iVar2 = 2;
        FUN_80011ccc(unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u));
        W32(0x80093DD0u, 0u);
        do
        {
            if (S32(0x80093DD0u) < 0x21)
            {
                FUN_8005ee58(S32(0x80093DD0u) << 3);
            }
            W32(0x80093DD0u, U32(0x80093DD0u) + 1u);
            W8(param_3 + unchecked((uint)iVar3), U8(0x80093C70u + unchecked((uint)iVar2)));
            W8(param_3 + unchecked((uint)iVar3) + 1u, 0);
            FUN_8006a5b8();
            FUN_8006a870(param_1, param_2, param_3);
            uint uVar1 = FUN_80068114(param_1 == 2 ? 1 : 0);
            if ((uVar1 & 0x80u) != 0)
            {
                iVar2 = iVar2 - 1;
                FUN_8004f468();
            }
            if ((uVar1 & 0x20u) != 0)
            {
                iVar2 = iVar2 + 1;
                FUN_8004f468();
            }
            if (iVar3 < 3)
            {
                if (iVar2 < 0)
                {
                    iVar2 = iVar2 + 0x28;
                }
                else if (0x27 < iVar2)
                {
                    iVar2 = iVar2 - 0x28;
                }
            }
            else if (iVar2 < 0)
            {
                iVar2 = iVar2 + 2;
            }
            else if (1 < iVar2)
            {
                iVar2 = iVar2 - 2;
            }
            if ((uVar1 & 0x4000u) != 0)
            {
                if (iVar2 == 0)
                {
                    if (iVar3 < 1)
                    {
                        FUN_80056670(5, 0xDF, 0x1F00);
                        FUN_80067358(); // C: goto LAB_8006af88 (0x8006AF88)
                        continue;
                    }
                    iVar3 = iVar3 - 1;
                }
                else
                {
                    if (iVar2 == 1)
                    {
                        iVar2 = 0x100;
                        FUN_8004f490();
                        FUN_80067358();
                        do
                        {
                            W32(0x80093DD0u, U32(0x80093DD0u) + 1u);
                            FUN_8005ee58(iVar2);
                            iVar2 = iVar2 - 8;
                            FUN_8006a5b8();
                            FUN_8006a870(param_1, param_2, param_3);
                            FUN_80067358();
                        } while (0 < iVar2);
                        if (iVar3 == 0)
                        {
                            W32(param_3, U32(0x80093C6Cu));
                        }
                        else
                        {
                            W8(param_3 + unchecked((uint)iVar3), 0);
                        }
                        return;
                    }
                    iVar3 = iVar3 + 1;
                    if (iVar3 == 3)
                    {
                        iVar2 = 1;
                    }
                }
                FUN_8004f490();
            }
            FUN_80067358();
        } while (true);
    }
}
