// PS1 0x80034244  FUN_80034244
// Traduzido de: referencia/GAME/80034244_FUN_80034244.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80034244)]
    public static uint FUN_80034244(uint param_1, int param_2, int param_3, uint param_4)   // param_1: uint*
    {
        ushort uVar1;
        uint uVar2;
        uint puVar3;   // uint*

        if (param_2 == 0x398)
        {
            W16(param_1 - 5 * 4, (ushort)0xC000);
            W32(param_1 - 8 * 4, 0x50000000u);
            W32(param_1 - 6 * 4, 0xE9A00000u);
            W32(param_1 - 9 * 4, 0x4Fu);
            W16(param_1 + 4 * 4, (ushort)0xC000);
            W32(param_1 + 1 * 4, 0x50000000u);
            W32(param_1 + 3 * 4, 0xE7200000u);
            W32(param_1, 0x4Fu);
            W16(param_1 + 13 * 4, (ushort)0xC000);
            W32(param_1 + 10 * 4, 0x50000000u);
            W32(param_1 + 12 * 4, 0xE4900000u);
            W32(param_1 + 9 * 4, 0x4Fu);
            return 2u;
        }
        if (((uint)param_2 - 0x5Eu) < 2u)
        {
            W32(param_1 + 1 * 4, param_3);
            W32(param_1 + 3 * 4, param_4);
            W32(param_1, 0x5Du);
            uVar1 = (ushort)0x4900;
        }
        else if (((uint)param_2 - 0x6Cu) < 2u)
        {
            W32(param_1 + 1 * 4, param_3);
            W32(param_1 + 3 * 4, param_4);
            W32(param_1, 0x5Du);
            uVar1 = (ushort)0xA000;
        }
        else if (param_2 == 0x2D0)
        {
            W32(param_1 + 1 * 4, param_3);
            W32(param_1 + 3 * 4, param_4);
            W32(param_1, 0x2D3u);
            uVar1 = (ushort)0xE000;
        }
        else
        {
            if (param_2 != 0x3E)
            {
                if (param_2 == 0x85)
                {
                    W32(0x80094620, S32(0x8009403C) + -1);
                    W32(param_1 + 1 * 4, param_3);
                    W32(param_1 + 3 * 4, param_4);
                    W32(param_1, 0x85u);
                    W32(param_1 + 10 * 4, param_3);
                    W32(param_1 + 12 * 4, param_4);
                    W32(param_1 + 9 * 4, 0x85u);
                    W32(param_1 + 19 * 4, param_3);
                    W32(param_1 + 21 * 4, param_4);
                    W32(param_1 + 18 * 4, 0x85u);
                    W32(param_1 + 28 * 4, param_3);
                    W32(param_1 + 30 * 4, param_4);
                    W32(param_1 + 27 * 4, 0x86u);
                    W32(param_1 + 37 * 4, param_3);
                    W32(param_1 + 39 * 4, param_4);
                    W32(param_1 + 36 * 4, 0x86u);
                    W32(param_1 + 46 * 4, param_3);
                    W32(param_1 + 48 * 4, param_4);
                    W32(param_1 + 45 * 4, 0x86u);
                    W32(param_1 + 55 * 4, param_3);
                    W32(param_1 + 57 * 4, param_4);
                    W32(param_1 + 54 * 4, 0x86u);
                    return 7u;
                }
                if (param_2 == 0x297)
                {
                    W32(param_1 + 1 * 4, -param_3);
                    W32(param_1 + 3 * 4, param_4);
                    W16(param_1 + 4 * 4, (ushort)0x8000);
                    W32(param_1, 0x297u);
                    return 1u;
                }
                uVar2 = 0xD4u;
                if (param_2 == 0xD3)
                {
                    W32(param_1 + 1 * 4, param_3);
                    W32(param_1 + 3 * 4, param_4);
                }
                else
                {
                    puVar3 = param_1;
                    if (param_2 == 0x308)
                    {
                        puVar3 = param_1 - 9 * 4;
                        W16(param_1 - 5 * 4, (ushort)0xC000);
                    }
                    uVar2 = 0x30Fu;
                    param_1 = puVar3;
                    if (param_2 == 0x310)
                    {
                        W32(puVar3 + 1 * 4, param_3);
                        W32(puVar3 + 3 * 4, param_4);
                    }
                    else
                    {
                        if (((uint)param_2 - 0x38Fu) < 4u)
                        {
                            param_1 = puVar3 - 9 * 4;
                            W32(param_1, 0x32Du);
                            W16(puVar3 - 5 * 4, U16(0x8007ACBE + (uint)(param_2 * 2)));
                        }
                        uVar2 = 0x18Fu;
                        if (param_2 != 0x18E)
                        {
                            if ((param_2 == 0x1AD) || (param_2 == 0x1AF))
                            {
                                W32(param_1 + 1 * 4, param_3);
                                W32(param_1 + 3 * 4, param_4);
                                W32(param_1, 0x1B1u);
                                W16((uint)(((int)param_1) + 0x1A), (ushort)0);
                                W32(0x80094338, 0x270u);
                                return 1u;
                            }
                            if (param_2 == 0x89)
                            {
                                W32(0x800940D0, param_1 - 9 * 4);
                            }
                            if (param_2 == 0x8A)
                            {
                                W32(0x800940D4, param_1 - 9 * 4);
                            }
                            if (param_2 != 0x155)
                            {
                                return 0u;
                            }
                            W32(0x800947C8, param_1 - 9 * 4);
                            return 0u;
                        }
                        W32(param_1 + 1 * 4, param_3);
                        W32(param_1 + 3 * 4, param_4);
                    }
                }
                W32(param_1, uVar2);
                return 1u;
            }
            W32(param_1 + 1 * 4, param_3);
            W32(param_1 + 3 * 4, param_4);
            W32(param_1, 0x41u);
            uVar1 = (ushort)0xBC00;
        }
        W16(param_1 + 4 * 4, uVar1);
        W16(param_1 - 5 * 4, uVar1);
        return 1u;
    }
}
