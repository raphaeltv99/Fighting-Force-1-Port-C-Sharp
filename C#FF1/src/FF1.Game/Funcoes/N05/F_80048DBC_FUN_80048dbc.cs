// PS1 0x80048DBC  FUN_80048dbc
// Traduzido de: referencia/GAME/80048DBC_FUN_80048dbc.c
// Golpe de param_1 em param_2: pega a posicao por FUN_8001b9f4 e varre os slots 0 e 1 (ignorando o proprio
// param_1) que tenham id != -1, estado livre em FUN_80048cfc e estejam no cone (gravidade 0x800941A0 dentro
// de 0x80094120[id]). Emite a particula 0x361, FUN_80017c78/char_hit_sfx, 8x FUN_800310b8/FUN_8003100c,
// zera +0x32, chama FUN_8001f41c e aplica o empurrao/reacao conforme +0x12 e +0x1A (0xB/0x28 usam as tabelas
// de seno/cosseno; senao som por rand). Grava som por FUN_80019f00 e limpa 0x800B4392/0x800B4390.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048DBC)]
    public static int FUN_80048dbc(int param_1, int param_2)
    {
        using var quadro = new Quadro(0x34);
        uint l60 = quadro.Endereco + 0x10; // C: local_60 (x)
        uint l5c = quadro.Endereco + 0x14; // C: local_5c (y)
        uint l58 = quadro.Endereco + 0x18; // C: local_58 (z)
        uint l40 = quadro.Endereco + 0x30; // C: local_40
        uint slot1 = 0x800B4318u + (uint)param_1 * 0xF4; // C: local_38 = &g_chars + param_1 * 0x3d

        FUN_8001b9f4(param_1, param_2, l60);
        int iVar8 = 0;
        int local_30 = 0;
        do
        {
            uint s1 = 0x800B4348u + (uint)iVar8 * 0xF4; // C: piVar5 = &DAT_800b4348 (+ 0x3d palavras)
            int id = S16(s1 + 4u);
            if (iVar8 != param_1 && id != -1 && FUN_80048cfc(S32(0x800B4324u + (uint)iVar8 * 0xF4)) == 0) // C: piVar5[-9]
            {
                // C: operador virgula - o retorno desta chamada e descartado
                FUN_8001614c(S16(s1 - 6u), S16(s1 + 2u), S32(l60) >> 0x10, S32(l58) >> 0x10);
                if (S32(0x800941A0u) <= S16(0x80094120u + unchecked((uint)(id * 2))))
                {
                    short sVar1 = unchecked((short)FUN_8001614c(S16(s1 - 6u), S16(s1 + 2u), // C: (int)*(short*)((int)&DAT_800b4340 + iVar2 + 2) / &DAT_800b4348 + 2
                                                                S16(slot1 + 0x2Au), S16(slot1 + 0x32u)));
                    int iVar10 = S32(s1 - 8u); // C: piVar5[-2] (x)
                    int iVar9 = S32(s1);       // C: *piVar5 (z)
                    int sVar2 = S16(s1 + 8u) * 0x20 - sVar1 + 0xC000; // C: ((short)piVar5[2] * 0x20 - sVar1) + 0xc000
                    W16(l40, unchecked((ushort)sVar2));
                    FUN_8001697c(0x361, iVar10, S32(l5c), iVar9);
                    FUN_80017c78(iVar8);
                    char_hit_sfx(iVar8);
                    short uVar6 = unchecked((short)(S16(s1 + 8u) ^ 0x400)); // C: (short)piVar5[2] ^ 0x400
                    int iVar2 = 0;
                    do
                    {
                        FUN_800310b8((uint)iVar10, (uint)S32(l5c), (uint)iVar9, uVar6);
                        iVar2++;
                    } while (iVar2 < 4);
                    iVar2 = 0;
                    do
                    {
                        FUN_8003100c((uint)iVar10, (uint)S32(l5c), (uint)iVar9, uVar6);
                        iVar2++;
                    } while (iVar2 < 4);
                    W16(s1 + 0x32u, 0); // C: *(undefined2 *)((int)piVar5 + 0x32) = 0
                    FUN_8001f41c((uint)param_1, (uint)iVar8, S32(slot1 + 0xCu));
                    if (param_2 == 3 && unchecked(U16(slot1 + 0x34u) - 0x28u) < 4u) // C: (*(ushort*)(local_38 + 0xd) - 0x28 < 4)
                    {
                        W16(s1 + 0x1Au, 0x7F);
                        FUN_80056670(0xB9, 0xFF, 0x1800);
                        FUN_80056670(0xAB, 0xFF, 0x1800);
                        int iVar2b = unchecked(S32(0x80093DD0u) + 0x14);
                        W32(s1 + 0xB8u, U32(s1 + 0xB8u) | 1u);      // C: piVar5[0x2e] = piVar5[0x2e] | 1
                        W32(s1 + 0x80u, unchecked((uint)iVar2b));   // C: piVar5[0x20] = DAT_80093dd0 + 0x14
                    }
                    uint uVar3;
                    uint uVar6b;
                    if (S16(s1 + 0x12u) < 1) // C: *(short*)((int)piVar5 + 0x12)
                    {
                        FUN_80029530(iVar8);
                        W16(s1 + 0x12u, 0);
                        W32(0x8009466Cu, (uint)iVar8);
                        FUN_80017e30(iVar8); // C: FUN_80017e30() sem argumento no C, mas o MIPS passa a0 = iVar8
                        uVar3 = U32(0x800B3BE8u + unchecked((uint)(id * 4)));
                        uVar6b = S16(l40) < 0 ? 0x93u : 0x9Au;
                    }
                    else if (S16(s1 + 0x1Au) < 0x31)
                    {
                        if (S16(l40) < 0)
                        {
                            int estado = S32(slot1 + 0xCu);
                            if (estado == 0xB)
                            {
                                FUN_80019f00(0x800B4318u + (uint)iVar8 * 0xF4,
                                             S32(0x800B3BE8u + unchecked((uint)(id * 4))), 0x8B);
                                W32(s1 - 8u, unchecked((uint)(S32(s1 - 8u)
                                    + S16(0x800802D0u + unchecked((uint)(S16(s1 + 8u) * 2))) * -0x40)));
                                W32(s1, unchecked((uint)(S32(s1)
                                    + unchecked(S16(0x800806D0u + unchecked((uint)(S16(s1 + 8u) * 2))) << 6))));
                                goto LAB_80049260;
                            }
                            if (estado == 0x28)
                            {
                                FUN_80019f00(0x800B4318u + (uint)iVar8 * 0xF4,
                                             S32(0x800B3BE8u + unchecked((uint)(id * 4))), 0x8B);
                                W32(s1 - 8u, unchecked((uint)(S32(s1 - 8u)
                                    + S16(0x800802D0u + unchecked((uint)(S16(s1 + 8u) * 2))) * -0x70)));
                                W32(s1, unchecked((uint)(S32(s1)
                                    + S16(0x800806D0u + unchecked((uint)(S16(s1 + 8u) * 2))) * 0x70)));
                                goto LAB_80049260;
                            }
                            uVar3 = U32(0x800B3BE8u + unchecked((uint)(id * 4)));
                            uVar6b = unchecked((uint)((rand() & 1) + 0x85));
                        }
                        else
                        {
                            uVar3 = U32(0x800B3BE8u + unchecked((uint)(id * 4)));
                            uVar6b = unchecked(((uint)(rand() & 1)) | 0x98u);
                        }
                    }
                    else
                    {
                        FUN_80029a40(param_1);
                        W16(s1 + 0x1Au, 0);
                        FUN_80017e30(iVar8);
                        uVar3 = U32(0x800B3BE8u + unchecked((uint)(id * 4)));
                        uVar6b = S16(l40) < 0 ? 0x93u : 0x9Au;
                    }
                LAB_80049258:
                    FUN_80019f00(0x800B4318u + (uint)iVar8 * 0xF4, unchecked((int)uVar3), (int)uVar6b);
                LAB_80049260:
                    sbyte anterior = S8(0x800B4392u + (uint)local_30); // C: (char)(&DAT_800b4392)[local_30]
                    if (anterior != -1)
                    {
                        W8(0x800B4390u + unchecked((uint)(anterior * 0xF4)), 0xFF); // C: (&DAT_800b4390)[...]
                        W8(0x800B4392u + (uint)local_30, 0xFF);
                    }
                    return 1;
                }
            }
            iVar8++;
            local_30 += 0xF4;
            if (1 < iVar8)
            {
                return 0;
            }
        } while (true);
    }
}
