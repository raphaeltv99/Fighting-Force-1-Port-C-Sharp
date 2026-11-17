// PS1 0x80049864  FUN_80049864
// Traduzido de: referencia/GAME/80049864_FUN_80049864.c
// Acesso parcial do Ghidra: &DAT_800b4394 + param_1 * 0xF4 + 1/+2 são os bytes 0x800B4395/0x800B4396
// (lb 0x7d/0x7e(s4) no assembly, com s4 = 0x800B4318 + param_1 * 0xF4).
// (&DAT_800b4340)/(&DAT_800b4348)[param_1 * 0x3d] são os words 0x800B4340/0x800B4348 + param_1 * 0xF4
// (indexação em words de undefined4). piVar5 = 0x800B4348 + i * 0xF4:
//   piVar5[1]     -> short 0x800B434C,  *(short *)((int)piVar5 + 0x12) -> short 0x800B435A,
//   piVar5[-1]    -> word 0x800B4344,   piVar5[-2] -> word 0x800B4340.
// Operador vírgula (C:48): iVar1 recebe (&g_weapons)[iVar1 * 9] antes de comparar; o teste
// "0x1f2 < iVar1 && iVar1 < -0x1f7" é impossível (0x1f2 > -0x1f7), mas ficou por fidelidade.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80049864)]
    public static void FUN_80049864(int param_1)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint piVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;

        iVar9 = 0x2400000;
        iVar7 = 0x4000;
        if (S8(0x800B4395 + (uint)(param_1 * 0xf4)) != -1)
        {
            iVar9 = 0x3FFF0000;
            iVar7 = 0x2000;
        }
        iVar1 = S8(0x800B4396 + (uint)(param_1 * 0xf4));
        if (iVar1 != -1)
        {
            iVar1 = S32(Enderecos.g_weapons + (uint)(iVar1 * 9 * 4));
            if ((0x1F2 < iVar1 && (iVar1 < -0x1F7)) || ((uint)(iVar1 - 0x1F9) < 2u))
            {
                iVar9 = 0x3FFF0000;
                iVar7 = 0x2000;
            }
        }
        iVar8 = 0x7FFFFFFF;
        iVar1 = 0x7FFFFFFF;
        iVar6 = 0;
        piVar5 = 0x800B4348u;
        W32(0x80094118, 0);
        W32(0x80094110, 0);
        do
        {
            if ((iVar6 != param_1) && ((1 < S32(0x80093D5C)) || (1 < iVar6)))
            {
                if ((S32(0x80093D5C) == 2) && (1 < iVar6))
                {
                    return;
                }
                if ((((short)S32(piVar5 + 1 * 4) != -1) && ((short)S32(piVar5 + 1 * 4) != 0x11)) &&
                    ((0 < S16(piVar5 + 0x12) && (S32(piVar5 - 1 * 4) == 0))))
                {
                    iVar4 = S32(0x800B4340 + (uint)((param_1 * 0x3d) * 4)) - S32(piVar5 - 2 * 4);
                    if (iVar4 < 0)
                    {
                        iVar4 = -iVar4;
                    }
                    iVar2 = S32(0x800B4348 + (uint)((param_1 * 0x3d) * 4)) - S32(piVar5);
                    if (iVar2 < 0)
                    {
                        iVar2 = -iVar2;
                    }
                    if (iVar2 < iVar4)
                    {
                        iVar4 = iVar4 + (iVar2 >> 1);
                    }
                    else
                    {
                        iVar4 = iVar2 + (iVar4 >> 1);
                    }
                    if (iVar4 < iVar9)
                    {
                        iVar2 = FUN_8001614c(S16(0x800B4342 + (uint)(param_1 * 0xf4)),
                                             S16(0x800B434A + (uint)(param_1 * 0xf4)),
                                             S16(piVar5 - 6), S16(piVar5 + 2));
                        iVar2 = iVar2 + (int)U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2)) * -0x20;
                        if (iVar4 < iVar1)
                        {
                            iVar3 = iVar2 * 0x10000 >> 0x10;
                            if ((iVar3 < iVar7) && (-iVar7 < iVar3))
                            {
                                W32(0x80094118, 1);
                                W32(0x8009418C, (uint)(iVar4 >> 0x10));
                                W32(0x80094110, 0);
                                iVar1 = iVar4;
                                W32(0x80094010, (uint)iVar6);
                                W16(0x8009483C, (short)iVar2);
                            }
                        }
                        if (((S32(0x80094118) == 0) && (iVar4 < iVar8)) &&
                            (0x7FFE < ((uint)iVar2 + 0x3FFFu & 0xFFFF)))
                        {
                            W32(0x80094110, 1);
                            W16(0x8009410C, (ushort)((short)iVar2 + -0x8000));
                            iVar8 = iVar4;
                            W32(0x80094010, (uint)iVar6);
                        }
                    }
                }
            }
            iVar6 = iVar6 + 1;
            piVar5 = piVar5 + 61 * 4;
            if (7 < iVar6)
            {
                return;
            }
        } while (true);
    }
}
