// PS1 0x800620BC  FUN_800620bc
// Traduzido de: referencia/GAME/800620BC_FUN_800620bc.c
// Grande (2552 bytes) — trechos marcados abaixo.
// HUD de vida: nos 8 slots suaviza a barra (+0x44 rumo a +0x42, com +0x46 recebendo o HP); desenha
// os paineis dos jogadores 1 e 2 conforme 0x80093D5C (== 2: so um; < 2 com HP > 0: dois; senao
// FUN_80061e6c(0) / FUN_80061e6c(1)); nas fases 6 e 0xD desenha titulos/rotulos com FUN_80062c0c; e,
// quando DAT_800941B8 > 0xF, os textos de pontos com sprintf no buffer de 96 bytes (sp+0x10).
// Globais com os nomes do C: g_chars (0x800B4318), g_level (0x80093D58), g_weapons (0x8009A3C8,
//   0x24 bytes por item); DAT_80092424/28/2C/30/34/38/3C/40/EC (textos e ponteiros do HUD);
//   0x80093A4C e 0x80093A68 (formatos do sprintf), 0x80093A60 (texto do bonus de arma);
//   0x80093BE4/0x80093BF0 (rotulos branco/cinza), 0x80093D50/0x80093D5C/0x80093D60/0x80093DD0/
//   0x80093DE0, 0x80094004/0x80094006/0x80094008, 0x800940B0, 0x800941A4/0x800941B8/0x800941C8/
//   0x800941CC/0x800941D0, 0x80094674, 0x80094738/0x80094740, 0x8009A3DE (tabela de shorts de
//   g_weapons, +0x16 de cada item), 0x800B434C (+0x34 do slot 0), 0x800B435A/5C/5E (+0x42/44/46 do
//   slot 0), 0x800B438C/8E, 0x800B4395/96 (+0x7D/7E do slot 0), 0x800B43A2/A4 (+0x48/4A do slot 0),
//   0x800B4408 (linha do P1), 0x800B440C (linha do P2), 0x800B4440/4E, 0x800B4480/82/89/8A/96/98,
//   0x800B44FC (ponteiro do texto do P2).
// Constantes: 0x3d (passo 0xF4), 0x34, 0x44 (0x11 de word), 0x46, 0x42, 4, 0x10000, 8, 7 (limite do
//   laco: 7 < iVar9), 0x7d, 0x7e, 0x7a, 0xf4, 0x24, 9 (words por item de g_weapons), 0x12 (passo
//   shorts de (&DAT_8009a3de)[iVar9 * 0x12] = 0x24 bytes), 0x10, 200 (0xc8), 0x203, 0x1f9, 499, 0x1f8,
//   0x1fa, 0xe0, 0x13a, 0x130, 10, 0x1a0010, 0x2e0010, 0x1a0130, 0x2e0130, 2, 6, 0xd, 0x28, 0x3c,
//   100, 0x200, 0xfffffa00, -0x2000, 0x2000, 300 (0x12c), 0x4b, 0x1e, 0x140, 0x37, 0x36, 0x14000001,
//   15, 0xbe, 0x78, 0xfa.
// Chama: 8001614C, 80047600, 8005EFB8, 80061ADC, 80061B7C, 80061D0C, 80061E0C, 80061E6C, 80062C0C,
//   80063100, 8006351C, 80067D3C, 8006D4A4 (sprintf).
// O C le com cast para short valores que o MIPS carrega com lh (sinal): (int)DAT_80094004._2_2_ em
//   0x800626F4 e (int)DAT_800b43a2 em 0x80062A08 sao S16 no assembly; o store de +0x46 em 0x80062144
//   usa lhu (U16). DAT_800b4394._2_1_ e ._1_1_ sao os bytes S8 em +0x7E e +0x7D do slot 0 (lb).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800620BC)]
    public static void FUN_800620bc()
    {
        using var quadro = new Quadro(96);   // addiu sp,sp,-128; auStack_70 em sp+0x10

        // --- trecho 1/5 (linhas 77-104 do .c): suaviza a barra de vida dos 8 slots ---
        int iVar9 = 0;
        uint puVar6 = Enderecos.g_chars;
        do
        {
            if (S16(puVar6 + 0x34u) != -1)
            {
                int iVar5 = S16(puVar6 + 0x44u);
                if (S16(puVar6 + 0x42u) < iVar5)
                {
                    W16(puVar6 + 0x44u, unchecked((uint)(iVar5 - 4)));
                    iVar5 = unchecked((short)(iVar5 - 4)); // C: (iVar5 + -4) * 0x10000 >> 0x10
                    short sVar3 = S16(puVar6 + 0x42u);
                    short sVar1 = sVar3;
                    if (iVar5 <= sVar1)
                    {
                        W16(puVar6 + 0x44u, unchecked((uint)sVar3));
                        W16(puVar6 + 0x46u, unchecked((uint)sVar3));
                    }
                }
                else if (S16(puVar6 + 0x42u) > iVar5) // C: HP <= iVar5 -> goto LAB_8006216c
                {
                    W16(puVar6 + 0x44u, unchecked((uint)(S16(puVar6 + 0x44u) + 4)));
                    W16(puVar6 + 0x46u, U16(puVar6 + 0x42u)); // C: *(undefined2 *); MIPS lhu em 0x8006213C
                    short sVar1 = S16(puVar6 + 0x44u);
                    short sVar3 = S16(puVar6 + 0x42u);
                    iVar5 = sVar3;
                    if (iVar5 <= sVar1)
                    {
                        W16(puVar6 + 0x44u, unchecked((uint)sVar3));
                        W16(puVar6 + 0x46u, unchecked((uint)sVar3));
                    }
                }
            }
            iVar9 = iVar9 + 1;
            puVar6 = puVar6 + 0xF4u;
        } while (iVar9 < 8);

        // --- trecho 2/5 (linhas 105-145 do .c): painel do jogador 1 ---
        if (S16(0x800B434Cu) != -1)
        {
            if (S32(0x80093D5Cu) == 2 || (S32(0x80093D5Cu) < 2 && 0 < S16(0x800B435Au)))
            {
                if (S32(0x80093D5Cu) < 2)
                {
                    int uVar4a = FUN_80061b7c(U32(0x800B4408u), 0x10, 0x10);
                    FUN_80061d0c(0x80094738u, uVar4a, 0x10);
                }
                else if (S32(0x80093D5Cu) == 2)
                {
                    FUN_80061b7c(U32(0x800B4408u), 0x10, 0x10);
                }
                FUN_80063100(0x1A0010u, unchecked((int)Enderecos.g_chars));
                int i9 = S8(0x800B4396u); // C: DAT_800b4394._2_1_
                if (i9 != -1)
                {
                    int arma = S32(Enderecos.g_weapons + unchecked((uint)(i9 * 0x24)));
                    if (arma == 0x203 ||
                        unchecked((uint)(arma - 0x1F9)) < 2u ||
                        unchecked((uint)(arma - 499)) < 5u)
                    {
                        FUN_80061e0c(S16(0x8009A3DEu + unchecked((uint)(i9 * 0x24))), quadro.Endereco);
                        int uVar4b = FUN_80061b7c(0x80093A60u, 0x10, 200);
                        FUN_80061b7c(quadro.Endereco, uVar4b, 200);
                    }
                }
                i9 = S8(0x800B4395u); // C: DAT_800b4394._1_1_
                if (i9 != -1)
                {
                    int arma = S32(Enderecos.g_weapons + unchecked((uint)(i9 * 0x24)));
                    if (arma == 0x203 || arma == 0x1F8)
                    {
                        FUN_80061e0c(S16(0x8009A3DEu + unchecked((uint)(i9 * 0x24))), quadro.Endereco);
                        int uVar4c = FUN_80061b7c(0x80093A60u, 0x10, 200);
                        FUN_80061b7c(quadro.Endereco, uVar4c, 200);
                    }
                }
                if (S8(0x800B438Eu) != 0 && (i9 = S8(0x800B438Cu)) != -1)
                {
                    if (S16(0x800B435Au + unchecked((uint)(i9 * 0xF4))) < 1 ||
                        S16(0x800B434Cu + unchecked((uint)(i9 * 0xF4))) == -1)
                    {
                        W8(0x800B438Eu, 0);
                    }
                    else
                    {
                        FUN_80061b7c(U32(0x800B4408u + unchecked((uint)(i9 * 0xF4))), 0x10, 0x24);
                        FUN_80063100(0x2E0010u, unchecked((int)(Enderecos.g_chars + unchecked((uint)(i9 * 0xF4)))));
                    }
                }
            }
            else
            {
                FUN_80061e6c(0);
            }
        }

        // --- trecho 3/5 (linhas 146-193 do .c): painel do jogador 2 ---
        uint uVar4 = U32(0x800B44FCu);
        if (S16(0x800B4440u) != -1)
        {
            if (S32(0x800940B0u) == 2 &&
                (S32(0x80093D5Cu) == 2 || (S32(0x80093D5Cu) < 2 && 0 < S16(0x800B444Eu))))
            {
                if (S32(0x80093D5Cu) < 2)
                {
                    int len1 = FUN_8005efb8(uVar4);
                    FUN_80061b7c(uVar4, -len1 + 0x13A, 0x10);
                    int len2 = FUN_8005efb8(0x80094740u);
                    FUN_80061d0c(0x80094740u, (-len1 + 0x130) - len2, 0x10);
                }
                else if (S32(0x80093D5Cu) == 2)
                {
                    int len1 = FUN_8005efb8(uVar4);
                    FUN_80061b7c(uVar4, 0x13A - len1, 0x10);
                }
                FUN_8006351c(0x1A0130u, unchecked((int)0x800B440Cu));
                int i9 = S8(0x800B448Au);
                if (i9 != -1)
                {
                    int arma = S32(Enderecos.g_weapons + unchecked((uint)(i9 * 0x24)));
                    if (arma == 0x203 ||
                        arma == 0x1FA ||
                        unchecked((uint)(arma - 499)) < 5u)
                    {
                        FUN_80061e0c(S16(0x8009A3DEu + unchecked((uint)(i9 * 0x24))), quadro.Endereco);
                        int uVar4b = FUN_80061b7c(0x80093A60u, 0xE0, 200);
                        FUN_80061b7c(quadro.Endereco, uVar4b, 200);
                    }
                }
                i9 = S8(0x800B4489u);
                if (i9 != -1)
                {
                    int arma = S32(Enderecos.g_weapons + unchecked((uint)(i9 * 0x24)));
                    if (arma == 0x203 || arma == 0x1F8)
                    {
                        FUN_80061e0c(S16(0x8009A3DEu + unchecked((uint)(i9 * 0x24))), quadro.Endereco);
                        int uVar4c = FUN_80061b7c(0x80093A60u, 0xE0, 200);
                        FUN_80061b7c(quadro.Endereco, uVar4c, 200);
                    }
                }
                if (S8(0x800B4482u) != 0 && (i9 = S8(0x800B4480u)) != -1)
                {
                    if (S16(0x800B435Au + unchecked((uint)(i9 * 0xF4))) < 1 ||
                        S16(0x800B434Cu + unchecked((uint)(i9 * 0xF4))) == -1)
                    {
                        W8(0x800B4482u, 0);
                    }
                    else
                    {
                        uint uVar4d = U32(0x800B4408u + unchecked((uint)(i9 * 0xF4)));
                        int len = FUN_8005efb8(uVar4d);
                        FUN_80061b7c(uVar4d, 0x13A - len, 0x24);
                        FUN_8006351c(0x2E0130u, unchecked((int)(Enderecos.g_chars + unchecked((uint)(i9 * 0xF4)))));
                    }
                }
            }
            else
            {
                FUN_80061e6c(1);
            }
        }

        // --- trecho 4/5 (linhas 194-259 do .c): telas das fases 6 e 0xD ---
        uint iVar5c = U32(0x800941CCu);
        uint iVar9d = U32(0x800941C8u);
        if (S32(Enderecos.g_level) == 6 && S32(0x80093D60u) != 0 && S32(0x800941B8u) == 0)
        {
            W16(U32(0x800941D0u) + 0xCu, 0);
            W16(iVar5c + 0xCu, 0);
            W16(iVar9d + 0xCu, 0);
            if ((S32(0x80093DD0u) & 8) != 0)
            {
                FUN_80061adc(U32(0x80092438u), 0x28);
            }
            FUN_80047600();
            FUN_80067d3c();
            short sVar3 = unchecked((short)FUN_8001614c(
                unchecked((int)0xFFFFFA00u), 0x200, S16(0x80094006u),
                unchecked(-S32(0x80094008u)) >> 0x10));
            sbyte cVar8;
            if (sVar3 < -0x2000)
            {
                cVar8 = 0;
            }
            else
            {
                cVar8 = 2;
                if (0x2000 < sVar3)
                {
                    cVar8 = 1;
                }
            }
            int lenA = FUN_8005efb8(U32(0x8009242Cu));
            int lenB = FUN_8005efb8(U32(0x80092430u));
            uint puVar7 = 0x80093BF0u;
            int iVar9b = (300 - lenA) - lenB >> 1;
            if (cVar8 == 0)
            {
                puVar7 = 0x80093BE4u;
            }
            FUN_80062c0c(U32(0x8009242Cu), iVar9b, 0x4Bu, puVar7);
            puVar7 = 0x80093BF0u;
            if (cVar8 == 1)
            {
                puVar7 = 0x80093BE4u;
            }
            int iVar5b = FUN_8005efb8(U32(0x8009242Cu));
            FUN_80062c0c(U32(0x80092430u), iVar9b + iVar5b + 0x1E, 0x4Bu, puVar7);
            int iVar9c = FUN_8005efb8(U32(0x80092434u));
            puVar7 = 0x80093BF0u;
            if (cVar8 == 2)
            {
                puVar7 = 0x80093BE4u;
            }
            FUN_80062c0c(U32(0x80092434u), 0x140 - iVar9c >> 1, 0x37u, puVar7);
            W8(0x80093DE0u, unchecked((byte)cVar8));
        }
        if (S32(Enderecos.g_level) == 0xD && S8(0x800941A4u) != 0 &&
            0 < S32(0x80094674u) && S32(0x800941B8u) == 0)
        {
            if ((S32(0x80093DD0u) & 8) != 0)
            {
                FUN_80061adc(U32(0x80092438u), 0x28);
            }
            FUN_80047600();
            FUN_80067d3c();
            bool bVar2 = S32(0x80094004u) < 0x14000001;
            int lenA = FUN_8005efb8(U32(0x80092428u));
            int lenB = FUN_8005efb8(U32(0x80092424u));
            uint puVar7 = 0x80093BF0u;
            int iVar9b = (0x140 - lenA) - lenB >> 1;
            if (bVar2)
            {
                puVar7 = 0x80093BE4u;
            }
            FUN_80062c0c(U32(0x80092424u), iVar9b, 0x36u, puVar7);
            puVar7 = 0x80093BF0u;
            if (!bVar2)
            {
                puVar7 = 0x80093BE4u;
            }
            int iVar5b = FUN_8005efb8(U32(0x80092424u));
            FUN_80062c0c(U32(0x80092428u), iVar9b + iVar5b + 10, 0x36u, puVar7);
        }

        // --- trecho 5/5 (linhas 260-276 do .c): textos de pontos (DAT_800941B8 > 0xF) ---
        if (0xF < S32(0x800941B8u))
        {
            if ((S32(0x800941B8u) & 8) != 0)
            {
                FUN_80061adc(U32(0x8009243Cu), 0x3C);
            }
            FUN_80061adc(U32(0x80092440u), 100);
            sprintf(quadro.Endereco, 0x80093A4Cu, U32(0x800924ECu), U32(0x80093D50u));
            FUN_80061adc(quadro.Endereco, 0xBE);
            if (0 < S16(0x800B435Au))
            {
                sprintf(quadro.Endereco, 0x80093A68u,
                    unchecked((uint)S16(0x800B43A2u)), unchecked((uint)(S16(0x800B43A4u) * 0xFA)));
                FUN_80061b7c(quadro.Endereco, 0x10, 0x78);
            }
            if (S32(0x800940B0u) == 2 && 0 < S16(0x800B444Eu))
            {
                sprintf(quadro.Endereco, 0x80093A68u,
                    unchecked((uint)S16(0x800B4496u)), unchecked((uint)(S16(0x800B4498u) * 0xFA)));
                int len = FUN_8005efb8(quadro.Endereco);
                FUN_80061b7c(quadro.Endereco, 0x13A - len, 0x78);
            }
        }
    }
}
