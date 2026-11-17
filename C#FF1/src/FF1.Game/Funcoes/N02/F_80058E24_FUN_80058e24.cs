// PS1 0x80058E24  FUN_80058e24
// Traduzido de: referencia/GAME/80058E24_FUN_80058e24.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x800802D0, 0x80081720, 0x80082490, 0x800824FC, 0x80082500, 0x8008D490, 0x8008D492,
// 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8008D4BC, 0x8008D4C0, 0x8009272C, 0x8009278C, 0x8009357C,
// 0x80093580, 0x800990D8, 0x800B4328, 0x800B4338, 0x800B4340, 0x800B4344, 0x800B4348, 0x800B434C,
// 0x800B4350, 0x800B43B4..0x800B43B7 (via g_chars) e 0x800BA210.
// FUN_80011d20 nao usa argumentos (C: void; a0 = 0 no call site). FUN_8001060c tem 2 ponteiros no C;
// o terceiro argumento do C (0) cai em a2, que a funcao nao le (conferido no assembly 0x800591D0).
// Os goto LAB_800590bc/LAB_800590cc (para dentro do else, proibido em C#) viraram o bool fazOr: no C so
// o caminho que cai no rotulo faz o OR do byte 0x9C; o "goto LAB_800590cc" nao faz nada e so pula.
// g_chars: 0xF4 bytes por personagem (puVar4 += 0x3D words); offset 0x9C = puVar4[0x27] byte.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058E24)]
    public static void FUN_80058e24(uint param_1, int param_2)
    {
        sbyte cVar1;
        int iVar2;
        uint uVar3 = 0;   // o ramo que nao chama FUN_80067b8c nao le uVar3
        uint puVar4;
        int iVar5;
        bool fazOr;
        bool vai350;

        if (S16(0x8008D492) < 0x1001)
        {
            FUN_80011d20();
            iVar5 = 0;
            FUN_800101cc((int)S16(0x8008D492));
            FUN_8001033c((int)S16(0x8008D490));
            W32(0x80093580, (S32(0x80093580) + 0x40) & 0x7FF);
            puVar4 = Enderecos.g_chars;
            do
            {
                fazOr = false;
                if ((param_2 < 1) || (iVar5 != S32(param_1)))
                {
                    if ((param_2 < 2) || (iVar5 != S32(param_1 + 4)))
                    {
                        if (S32(0x8009278C) == 0)
                        {
                            cVar1 = S8(puVar4 + 0x9D);
                            if (0 < cVar1)
                            {
                                W8(puVar4 + 0x9D, cVar1 + -1);
                                W8(puVar4 + 0x9E, S8(puVar4 + 0x9E) + -1);
                                W8(puVar4 + 0x9F, S8(puVar4 + 0x9F) + -1);
                                W8(puVar4 + 39 * 4, U8(puVar4 + 39 * 4) | 1);
                                cVar1 = S8(puVar4 + 0x9D);
                            }
                            if (-1 < cVar1)
                            {
                                // goto LAB_800590cc: nao faz o OR do byte 0x9C
                            }
                            else
                            {
                                W8(puVar4 + 0x9D, cVar1 + 1);
                                W8(puVar4 + 0x9E, S8(puVar4 + 0x9E) + 1);
                                W8(puVar4 + 0x9F, S8(puVar4 + 0x9F) + 1);
                                fazOr = true;
                            }
                        }
                        else
                        {
                            cVar1 = (sbyte)(((sbyte)S32(0x8009278C)) * -4);
                            if (0x80 < S32(0x8009278C) * 4)
                            {
                                cVar1 = -0x80;
                            }
                            W8(puVar4 + 0x9F, cVar1);
                            W8(puVar4 + 0x9E, cVar1);
                            W8(puVar4 + 0x9D, cVar1);
                            fazOr = true;
                        }
                    }
                    else if ((S32(0x8009272C) & 2) == 0)
                    {
                        cVar1 = (sbyte)(((short)(U16(0x800802D0 + (uint)(S32(0x80093580) * 2)))) >> 0xA);
                        W8(puVar4 + 0x9F, cVar1);
                        W8(puVar4 + 0x9E, cVar1);
                        W8(puVar4 + 0x9D, cVar1);
                        fazOr = true;
                    }
                    else
                    {
                        iVar2 = S8(puVar4 + 0x9D) + 4;
                        if (S8(puVar4 + 0x9D) < 0x20)
                        {
                            W8(puVar4 + 0x9D, (sbyte)iVar2);
                            if (0x20 < (iVar2 * 0x1000000) >> 0x18)
                            {
                                W8(puVar4 + 0x9D, (byte)0x20);
                            }
                            W8(puVar4 + 0x9F, U8(puVar4 + 0x9D));
                            W8(puVar4 + 0x9E, U8(puVar4 + 0x9D));
                            fazOr = true;
                        }
                    }
                }
                else
                {
                    if ((S32(0x8009272C) & 1) == 0)
                    {
                        cVar1 = (sbyte)(((short)(U16(0x800802D0 + (uint)(S32(0x80093580) * 2)))) >> 0xA);
                        W8(puVar4 + 0x9F, cVar1);
                        W8(puVar4 + 0x9E, cVar1);
                        W8(puVar4 + 0x9D, cVar1);
                    }
                    else
                    {
                        iVar2 = S8(puVar4 + 0x9D) + 4;
                        if (0x1F < S8(puVar4 + 0x9D))
                        {
                            // goto LAB_800590cc: nao faz o OR do byte 0x9C
                            goto lab_800590cc;
                        }
                        W8(puVar4 + 0x9D, (sbyte)iVar2);
                        if (0x20 < (iVar2 * 0x1000000) >> 0x18)
                        {
                            W8(puVar4 + 0x9D, (byte)0x20);
                        }
                        W8(puVar4 + 0x9F, U8(puVar4 + 0x9D));
                        W8(puVar4 + 0x9E, U8(puVar4 + 0x9D));
                    }
                    fazOr = true;
                }
                if (fazOr)
                {
                    // LAB_800590bc:
                    W8(puVar4 + 39 * 4, U8(puVar4 + 39 * 4) | 1);
                }
            lab_800590cc:
                // LAB_800590cc:
                FUN_80010040();
                FUN_800100c4((int)(U32(puVar4 + 10 * 4) - (uint)S32(0x8008D4A4)),
                    (int)((U32(puVar4 + 11 * 4) + (uint)(S32(0x800990D8 + (uint)(S16(puVar4 + 13 * 4) * 4)))) -
                    (uint)S32(0x8008D4A8)), (int)(U32(puVar4 + 12 * 4) - (uint)S32(0x8008D4AC)));
                FUN_8001033c(((S16(puVar4 + 14 * 4) * -0x200000) >> 0x10) + 0x8000);
                FUN_800100c4(0, (int)U32(puVar4 + 4 * 4), (int)U32(puVar4 + 8 * 4));
                W32(0x8008D4BC, (((S8(puVar4 + 0x9F) + 0x80) * 0x10000) + ((S8(puVar4 + 0x9E) + 0x80) * 0x100)) +
                    0x2C000080 + (int)S8(puVar4 + 0x9D));
                W32(0x8008D4C0, 0u);
                FUN_8001060c(U32(0x80081720 + (uint)(S16(puVar4 + 13 * 4) * 4)), 0x800BA210u + (uint)((iVar5 * 0x7E) * 4));
                FUN_80010028();
                FUN_80010040();
                FUN_800100c4((int)(U32(puVar4 + 10 * 4) - (uint)S32(0x8008D4A4)), -S32(0x8008D4A8),
                    (int)(U32(puVar4 + 12 * 4) - (uint)S32(0x8008D4AC)));
                FUN_800101cc(0x8000);
                FUN_8001033c(((int)S16(puVar4 + 14 * 4)) << 0x15 >> 0x10);
                FUN_80067b8c((uint)S32(0x80082490), 0u, 0);
                FUN_80010028();
                W32(0x8009357C, (S32(0x8009357C) + 8) & 0x7FF);
                vai350 = false;
                if ((param_2 < 1) || (iVar5 != S32(param_1)))
                {
                    if ((1 < param_2) && (iVar5 == S32(param_1 + 4)))
                    {
                        FUN_80010040();
                        FUN_800100c4((int)(U32(puVar4 + 10 * 4) - (uint)S32(0x8008D4A4)), -S32(0x8008D4A8),
                            (int)(U32(puVar4 + 12 * 4) - (uint)S32(0x8008D4AC)));
                        FUN_800101cc(0x8000);
                        FUN_8001033c((S32(0x8009357C) << 0x15) >> 0x10);
                        uVar3 = (uint)S32(0x80082500);
                        vai350 = true;
                    }
                }
                else
                {
                    FUN_80010040();
                    FUN_800100c4((int)(U32(puVar4 + 10 * 4) - (uint)S32(0x8008D4A4)), -S32(0x8008D4A8),
                        (int)(U32(puVar4 + 12 * 4) - (uint)S32(0x8008D4AC)));
                    FUN_800101cc(0x8000);
                    FUN_8001033c((S32(0x8009357C) << 0x15) >> 0x10);
                    uVar3 = (uint)S32(0x800824FC);
                    vai350 = true;
                }
                if (vai350)
                {
                    // LAB_80059350:
                    FUN_80067b8c(uVar3, 0u, 0);
                    FUN_80010028();
                }
                iVar5 = iVar5 + 1;
                puVar4 = puVar4 + 61 * 4;
            } while (iVar5 < 4);
        }
        return;
    }
}
