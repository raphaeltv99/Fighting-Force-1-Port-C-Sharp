// PS1 0x8001B2C4  FUN_8001b2c4
// Traduzido de: referencia/GAME/8001B2C4_FUN_8001b2c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001B2C4)]
    public static void FUN_8001b2c4(int param_1)
    {
        using var quadro = new Quadro(72);   // locais com endereço: local_38 +0x10, local_34 +0x14 (addiu a1,sp,16 / a2,sp,20)
        bool bVar1;
        bool bVar2;
        uint uVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        uint piVar9;   // int*
        uint puVar10;   // uint*
        int iVar11;
        int local_30;

        bool pode;
        pode = (U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2))) == 0;
        if (pode)
        {
            // vírgula (doc 03, 7.2): DAT_80093d54 = DAT_80093d54 + 1 antes do teste
            W32(0x80093D54u, U32(0x80093D54u) + 1u);
            pode = S32(0x80093D54u) < 6;
        }
        if (pode)
        {
            iVar11 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
            iVar5 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            if (iVar11 == -1)
            {
                bVar2 = false;
            }
            else
            {
                // conferir-ignora: 0xB — o C escreve 0xB < iVar11; a condição equivalente usa iVar11 < 0xC.
                // 8001B358–8001B394: os efeitos laterais do operador vírgula do Ghidra
                // equivalem a estes três caminhos que deixam fp/bVar2 em 1.
                bVar2 = ((iVar5 == 0xB4) && (iVar11 < 0x14)) ||
                    ((iVar5 == 0x93) && (iVar11 < 0xC)) || (iVar5 == 0x94);
            }
            puVar10 = Enderecos.g_chars;
            iVar5 = 0;
            piVar9 = 0x800B4348u;
            local_30 = param_1;
            do
            {
                if ((((((short)(U16(0x800B4370 + (uint)((param_1 * 0x7A) * 2)))) != iVar5) && (iVar5 != local_30)) && ((iVar11 = (int)((short)S32(piVar9 + 1 * 4))) != -1)) && (((S8((uint)(((int)piVar9) + 0x47))) < 1) && (iVar11 != 0x32)))
                {
                    iVar6 = S32(piVar9 - 9 * 4);
                    if ((((0xCu < ((uint)iVar6 - 0xB1u)) && ((3u < ((uint)iVar6 - 0xAu)) && (4u < ((uint)iVar6 - 0xEu)))) && ((((4u < ((uint)iVar6 - 0x13u)) && ((((1u < ((uint)iVar6 - 0xFCu)) && (1u < ((uint)iVar6 - 0x9Bu))) && (1u < ((uint)iVar6 - 0x8Cu))) && (((iVar6 != 0x8E) && (iVar6 != 0x94)) && ((1u < ((uint)iVar6 - 0x91u)) && ((iVar6 != 0x8B) && (iVar6 != 0xAB)))))) && (iVar6 != 0x4A)) && ((((iVar6 != 0xA6) && (iVar6 != 0x4D)) && (iVar6 != 0xA9)) && ((iVar6 != 0xAE) && (iVar6 != 0xA8))))) && (((iVar6 != 0xAC) && ((iVar6 != 0xA7) && (iVar6 != 0xAD))) && ((iVar6 != 0xAA) && (((((iVar6 != 0x41) && (1u < ((uint)iVar6 - 3u))) && (iVar6 != 0xCD)) && ((iVar6 != 0xCB) && (iVar6 != 0x119))) && (iVar6 != 0x10D)))))
                    {
                        iVar8 = (int)((short)(U16(0x80094120 + (uint)(iVar11 * 2))));
                        if (((int)((short)(U16(0x80094120 + (uint)(iVar11 * 2))))) < ((int)((short)(U16(0x80094120 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 2))))))
                        {
                            iVar8 = (int)((short)(U16(0x80094120 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 2))));
                        }
                        iVar7 = (int)((uint)S32(piVar9 - 2 * 4) - (U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))));
                        iVar4 = (int)((uint)S32(piVar9) - (U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))));
                        iVar11 = (int)(FUN_80012b5c(((iVar7 >> 0x10) * (iVar7 >> 0x10)) + ((iVar4 >> 0x10) * (iVar4 >> 0x10))));
                        bVar1 = iVar11 < iVar8;
                        if (iVar11 == 0)
                        {
                            iVar11 = 1;
                            bVar1 = 1 < iVar8;
                        }
                        if (bVar1)
                        {
                            if (iVar11 == 0)
                            {
                                trap(0x1C00u);
                            }
                            if ((iVar11 == -1) && ((uint)iVar7 == 0x80000000u))
                            {
                                trap(0x1800u);
                            }
                            if (iVar11 == 0)
                            {
                                trap(0x1C00u);
                            }
                            if ((iVar11 == -1) && ((uint)iVar4 == 0x80000000u))
                            {
                                trap(0x1800u);
                            }
                            if (((short)S32(piVar9 + 8 * 4)) == 0)
                            {
                                W32(quadro.Endereco + 0x10, (U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) + (uint)(iVar8 * (iVar7 / iVar11)));
                                W32(quadro.Endereco + 0x14, (U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) + (uint)(iVar8 * (iVar4 / iVar11)));
                                FUN_8001a4d0((int)puVar10, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
                            }
                            else
                            {
                                W32(quadro.Endereco + 0x10, S32(piVar9 - 2 * 4));
                                W32(quadro.Endereco + 0x14, S32(piVar9));
                            }
                            iVar11 = (int)((short)S32(piVar9 + 1 * 4));
                            if ((iVar11 != 0x11) && (iVar11 != 0x33))
                            {
                                iVar11 = (int)(U32(0x800B3BE8 + (uint)(iVar11 * 4)));
                                if (((1u < ((uint)iVar6 - 0x32u)) && (((1u < ((uint)iVar6 - 0x34u)) && ((S32((uint)(iVar11 + 0x24C))) != 0)) && (1 < iVar5))) && (((((short)S32(piVar9 + 10 * 4)) == -1) && (bVar2)) && (3u < ((uint)S32(piVar9 - 9 * 4) - 0x85u))))
                                {
                                    uVar3 = rand();
                                    FUN_80019f00(puVar10, iVar11, (int)((uVar3 & 3u) + 0x85u));
                                }
                                iVar4 = (int)((U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) - (uint)S32(quadro.Endereco + 0x10));
                                iVar6 = (int)((U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) - (uint)S32(quadro.Endereco + 0x14));
                                iVar11 = (int)(FUN_80012b5c(((iVar4 >> 0x10) * (iVar4 >> 0x10)) + ((iVar6 >> 0x10) * (iVar6 >> 0x10))));
                                bVar1 = iVar11 < iVar8;
                                if (iVar11 == 0)
                                {
                                    iVar11 = 1;
                                    bVar1 = 1 < iVar8;
                                }
                                if (bVar1)
                                {
                                    if (iVar11 == 0)
                                    {
                                        trap(0x1C00u);
                                    }
                                    if ((iVar11 == -1) && ((uint)iVar4 == 0x80000000u))
                                    {
                                        trap(0x1800u);
                                    }
                                    if (iVar11 == 0)
                                    {
                                        trap(0x1C00u);
                                    }
                                    if ((iVar11 == -1) && ((uint)iVar6 == 0x80000000u))
                                    {
                                        trap(0x1800u);
                                    }
                                    W32(piVar9 - 2 * 4, S32(quadro.Endereco + 0x10));
                                    W32(piVar9, S32(quadro.Endereco + 0x14));
                                    W32(quadro.Endereco + 0x10, S32(quadro.Endereco + 0x10) + (iVar8 * (iVar4 / iVar11)));
                                    W32(quadro.Endereco + 0x14, S32(quadro.Endereco + 0x14) + (iVar8 * (iVar6 / iVar11)));
                                    FUN_8001a4d0((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), quadro.Endereco + 0x10, quadro.Endereco + 0x14);
                                    W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), S32(quadro.Endereco + 0x10));
                                    W32(0x800B4348 + (uint)((param_1 * 0x3D) * 4), S32(quadro.Endereco + 0x14));
                                }
                            }
                            FUN_8001b2c4(iVar5);
                        }
                    }
                }
                iVar5 = iVar5 + 1;
                piVar9 = piVar9 + 61 * 4;
                puVar10 = puVar10 + 61 * 4;
            } while (iVar5 < 8);
        }
        return;
    }
}
