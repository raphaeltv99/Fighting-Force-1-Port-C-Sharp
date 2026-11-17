// PS1 0x800593FC  FUN_800593fc
// Traduzido de: referencia/GAME/800593FC_FUN_800593fc.c
// Desenha os chars 2..7 (com id != -1 e bit 1 de +0x77) e os jogadores: cor GTE a partir das
// cores do slot (0x9C..0x9F), modelo em 0x800BA210 + indice*0x1F8, copia de sombra em
// 0x800BB1D0/0x800BB3C8 para o id 0xE, e as armas nos bytes +0x7E/+0x7D (tabela 0x8009A3C8,
// passo 36; registros em 0x8009D208) com deslocamentos proprios por id de jogador.
//
// Equivalencias C -> C# (puVar14 = slot 0x800B4318; indice de palavra iVar2, passo 0x3D palavras):
//   puVar14[2] = +0x08, puVar14[4] = +0x10, puVar14[8] = +0x20
//   puVar14[0xa] = +0x28, puVar14[0xb] = +0x2C, puVar14[0xc] = +0x30
//   puVar14[0xd] = +0x34 (id), puVar14[0xe] = +0x38 (angulo)
//   puVar14[0x27] = +0x9C (flags), puVar14[0x3a] = +0xE8 (flags)
//   DAT_800b4328 = +0x10, DAT_800b4338 = +0x20, DAT_800b4340 = +0x28,
//   DAT_800b4344 = +0x2C, DAT_800b4348 = +0x30, DAT_800b434c = +0x34,
//   DAT_800b4350 = +0x38, DAT_800b4354 = +0x3C, DAT_800b438f = +0x77,
//   DAT_800b4394 = +0x7C (bytes +1 e +2 = +0x7D/+0x7E),
//   DAT_800b43b4 = +0x9C, DAT_800b43b5 = +0x9D, DAT_800b43b6 = +0x9E, DAT_800b43b7 = +0x9F,
//   DAT_800b4400 = +0xE8.
//   g_weapons (passo 9 palavras): DAT_8009a3cc = +0x04 (x), DAT_8009a3d4 = +0x0C (z),
//   DAT_8009a3de = +0x16 (short; indice iVar4*0x12 shorts = iVar4*0x24 bytes).
//   Copia de 0x800BB1D0 -> 0x800BB3C8 termina em 0x800BB3C0 (+0x1F0) mais 2 palavras = 0x1F8 bytes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800593FC)]
    public static void FUN_800593fc()
    {
        FUN_80011c60();
        FUN_8005fb44();

        // --- trecho 1/4 (linhas 102-155 do .c): loop dos chars 2..7, id 0x11 ---
        int iVar15 = 2;
        int iVar2 = 0x20;
        do
        {
            // C: iVar2 = iVar2 * 4 + iVar15 * -3 (indice de palavra; slot a cada 0xF4 = 0x3D palavras)
            iVar2 = iVar2 * 4 + iVar15 * -3;
            int iVar3 = iVar2 * 4;
            uint slot = 0x800B4318u + unchecked((uint)iVar3);
            int id = S16(slot + 0x34u);
            // C: (~(&DAT_800b438f)[iVar3] & 2) != 0 -> processa quando o bit 1 de +0x77 esta LIMPO
            if (id != -1 && (U8(slot + 0x77u) & 2) == 0)
            {
                FUN_80010040();
                if (id == 0x11)
                {
                    FUN_800100c4(S32(slot + 0x28u) - S32(0x8008D4A4u),
                                 (S32(slot + 0x2Cu) + S32(0x8009911Cu)) - S32(0x8008D4A8u),
                                 S32(slot + 0x30u) - S32(0x8008D4ACu));
                    FUN_800101cc(0x8000);
                    FUN_8001033c((S16(slot + 0x38u) << 0x15) >> 0x10);
                    FUN_80010b18(U32(0x80081824u), 0, 0);
                    FUN_80010040();
                    FUN_800104a0(S16(slot + 0x3Cu));
                    FUN_800100c4(0, 0x400000, 0);
                    FUN_80010b18(U32(0x80081764u), 0, 0);
                    FUN_80010028();
                    FUN_80010b18(U32(0x80081830u), 0, 0x1000);
                    FUN_800100c4(0, 0, 0x1D00000);
                    FUN_8001033c(0x4000);
                    FUN_80059394();
                }
                else
                {
                    // --- trecho 2/4 (linhas 156-260 do .c): cor GTE, copias de sombra e modelo ---
                    FUN_800100c4(S32(slot + 0x28u) - S32(0x8008D4A4u),
                                 (S32(slot + 0x2Cu) + S32(0x800990D8u + unchecked((uint)id) * 4u)) - S32(0x8008D4A8u),
                                 S32(slot + 0x30u) - S32(0x8008D4ACu));
                    if (id == 0x33 || FUN_80011e5c() != 0)
                    {
                        W32(slot + 0xE8u, U32(slot + 0xE8u) & 0xFFFFFFFDu);
                        uint vermelho = unchecked((uint)(S8(slot + 0x9Du) + 0x80));
                        int verde = S8(slot + 0x9Eu) + 0x80;
                        W32(0x8008D4BCu, 0x2C000000u);
                        if ((U8(slot + 0x9Cu) & 2) != 0)
                        {
                            W32(0x8008D4BCu, 0x2E000000u);
                            W32(0x8008D4C0u, U8(slot + 0x9Cu) >> 4);
                        }
                        uint azul = unchecked((uint)((S8(slot + 0x9Fu) + 0x80) * 0x10000));
                        if ((U8(slot + 0x9Cu) & 4) != 0)
                        {
                            int r = S8(slot + 0x9Du) + 0x100;
                            if (0xFF < r)
                            {
                                r = 0xFF;
                            }
                            vermelho = unchecked((uint)r);
                            int g = S8(slot + 0x9Eu) + 0x100;
                            if (0xFF < g)
                            {
                                g = 0xFF;
                            }
                            verde = g;
                            int b = S8(slot + 0x9Fu) + 0x100;
                            if (0xFF < b)
                            {
                                b = 0xFF;
                            }
                            W8(slot + 0x9Cu, U8(slot + 0x9Cu) & 0xFB);
                            azul = unchecked((uint)(b << 0x10));
                        }
                        uint cor = unchecked(azul | ((uint)verde << 8) | vermelho | U32(0x8008D4BCu));
                        W32(0x8008D4BCu, cor);
                        if (id == 0x33)
                        {
                            FUN_8001033c(0x8000);
                        }
                        FUN_8001033c((S16(slot + 0x38u) * -0x200000 >> 0x10) + 0x8000);
                        FUN_800100c4(0, S32(slot + 0x10u), S32(slot + 0x20u));
                        uint corBase = U32(0x8008D4BCu);
                        if (id == 0xE && (U8(slot + 0x9Cu) & 8) != 0)
                        {
                            W32(0x8008D4BCu, corBase | 0x2000000u);
                            W32(0x8008D4C0u, 4u);
                            FUN_8001060c(U32(0x80081720u + unchecked((uint)(S16(slot + 0x34u) * 4))), 0x800BB3C8u);
                            if (S8(0x80093DD8u) == 0 && (U32(0x80093DD0u) & 1u) == 0)
                            {
                                memcpy(0x800BB3C8u, 0x800BB1D0u, 0x1F8);
                            }
                            W32(0x8008D4BCu, corBase | 0x2000000u);
                            W32(0x8008D4C0u, 1u);
                            FUN_8001060c(U32(0x80081720u + unchecked((uint)(S16(slot + 0x34u) * 4))), 0x800BB1D0u);
                            if (S8(0x80093DD8u) == 0)
                            {
                                if ((U32(0x80093DD0u) & 1u) == 0)
                                {
                                    memcpy(0x800BB1D0u, 0x800BA210u + unchecked((uint)iVar15) * 0x1F8u, 0x1F8);
                                }
                                if (S8(0x80093DD8u) == 0)
                                {
                                    W8(slot + 0x9Cu, U8(slot + 0x9Cu) & 0xF7);
                                }
                            }
                        }
                        W32(0x8008D4BCu, corBase);
                        FUN_8001060c(U32(0x80081720u + unchecked((uint)(S16(slot + 0x34u) * 4))),
                                     0x800BA210u + unchecked((uint)iVar15) * 0x1F8u);

                        // --- trecho 3/4 (linhas 261-299 do .c): armas dos chars 2..7 (+0x7E e +0x7D) ---
                        int idArma = S8(slot + 0x7Eu);
                        if (idArma != -1)
                        {
                            uint registro = 0x8009A3C8u + unchecked((uint)idArma) * 0x24u;
                            int arma = S32(registro);
                            if (arma == -1)
                            {
                                W8(slot + 0x7Eu, 0xFF);
                            }
                            else
                            {
                                FUN_80011f74(0x800BA234u + unchecked((uint)iVar15) * 0x1F8u);
                                FUN_800100c4(0, unchecked((int)0xFFF40000u), 0);
                                FUN_8001033c(0x1800);
                                W32(registro + 4u, S32(slot + 0x28u));
                                W32(registro + 0xCu, S32(slot + 0x30u));
                                FUN_80058d9c(0x8009D208u + unchecked((uint)arma) * 0xCu);
                                W32(0x8008D4BCu, cor);
                                FUN_80010b18(U32(0x80081720u + unchecked((uint)arma) * 4u), 0, 0);
                                if (unchecked((uint)(arma - 0x1F0)) < 2u && S16(registro + 0x16u) > 0)
                                {
                                    FUN_8002bdd0(unchecked((int)registro));
                                }
                            }
                        }
                        idArma = S8(slot + 0x7Du);
                        if (idArma != -1)
                        {
                            uint registro = 0x8009A3C8u + unchecked((uint)idArma) * 0x24u;
                            int arma = S32(registro);
                            if (arma == -1)
                            {
                                W8(slot + 0x7Du, 0xFF);
                            }
                            else
                            {
                                FUN_80011f74(0x800BA214u + unchecked((uint)iVar15) * 0x1F8u);
                                FUN_800100c4(0, unchecked((int)0xFFF40000u), 0);
                                FUN_8001033c(0x1800);
                                W32(registro + 4u, S32(slot + 0x28u));
                                W32(registro + 0xCu, S32(slot + 0x30u));
                                FUN_80058d9c(0x8009D208u + unchecked((uint)arma) * 0xCu);
                                W32(0x8008D4BCu, cor);
                                FUN_80010b18(U32(0x80081720u + unchecked((uint)arma) * 4u), 0, 0);
                            }
                        }
                        FUN_80010028();
                        FUN_80010040();
                        FUN_800100c4(S32(slot + 0x28u) - S32(0x8008D4A4u),
                                     -S32(0x8008D4A8u),
                                     S32(slot + 0x30u) - S32(0x8008D4ACu));
                        FUN_8001033c((S16(slot + 0x38u) * -0x200000 >> 0x10) + 0x8000);
                        if (id == 0x1C || id == 0x33)
                        {
                            FUN_8001033c(0x4000);
                        }
                        int altura;
                        if (id == 0x32)
                        {
                            altura = (S32(slot + 0x2Cu) + S32(slot + 0x10u)) >> 0xC;
                            altura = altura + 0x6000;
                        }
                        else
                        {
                            altura = (S32(slot + 0x2Cu) + S32(slot + 0x10u)) >> 0xC;
                            altura = altura + 0x4000;
                        }
                        if (0 < altura)
                        {
                            FUN_80010f94(altura, altura, altura); // MIPS: a0 = a1 = a2 = altura
                            FUN_80010b18(U32(0x80082490u), 0, 0);
                        }
                    }
                    else
                    {
                        W32(slot + 0xE8u, 2u);
                    }
                }
                FUN_80010028();
            }
            iVar15 = iVar15 + 1;
            iVar2 = iVar15 * 0x10;
        } while (iVar15 < 8);

        // --- trecho 4/4 (linhas 300-467 do .c): loop dos jogadores ---
        uint uVar16 = 0;
        uint slotP = 0x800B4318u;
        if (0 < S32(0x800940B0u))
        {
            do
            {
                if (S32(0x80093E04u) == 2)
                {
                    return;
                }
                int idP = S16(slotP + 0x34u);
                if (idP != -1 && (U8(slotP + 0x77u) & 2) == 0)
                {
                    if (S16(slotP + 0x62u) != 0)
                    {
                        FUN_80010040();
                        FUN_800100c4(S32(slotP + 0x28u) - S32(0x8008D4A4u),
                                     S32(slotP + 0x2Cu) - S32(0x8008D4A8u),
                                     S32(slotP + 0x30u) - S32(0x8008D4ACu));
                        FUN_80010b18(U32(0x800824ACu + (uVar16 & 1u) * 4u), U32(slotP + 0x8u), 0);
                        FUN_80010028();
                    }
                    FUN_80010040();
                    FUN_800100c4(S32(slotP + 0x28u) - S32(0x8008D4A4u),
                                 (S32(slotP + 0x2Cu) + S32(0x800990D8u + unchecked((uint)idP) * 4u)) - S32(0x8008D4A8u),
                                 S32(slotP + 0x30u) - S32(0x8008D4ACu));
                    if (FUN_80011e5c() == 0)
                    {
                        W32(slotP + 0xE8u, U32(slotP + 0xE8u) | 2u);
                    }
                    else
                    {
                        W32(slotP + 0xE8u, U32(slotP + 0xE8u) & 0xFFFFFFFDu);
                        uint vermelhoP = unchecked((uint)(S8(slotP + 0x9Du) + 0x80));
                        int verdeP = S8(slotP + 0x9Eu) + 0x80;
                        W32(0x8008D4BCu, 0x2C000000u);
                        if ((U8(slotP + 0x9Cu) & 2) != 0)
                        {
                            W32(0x8008D4BCu, 0x2E000000u);
                            W32(0x8008D4C0u, U8(slotP + 0x9Cu) >> 4);
                        }
                        uint azulP = unchecked((uint)((S8(slotP + 0x9Fu) + 0x80) * 0x10000));
                        if ((U8(slotP + 0x9Cu) & 4) != 0)
                        {
                            int r = S8(slotP + 0x9Du) + 0xE0;
                            if (0xFF < r)
                            {
                                r = 0xFF;
                            }
                            vermelhoP = unchecked((uint)r);
                            int g = S8(slotP + 0x9Eu) + 0xE0;
                            if (0xFF < g)
                            {
                                g = 0xFF;
                            }
                            verdeP = g;
                            int b = S8(slotP + 0x9Fu) + 0xE0;
                            if (0xFF < b)
                            {
                                b = 0xFF;
                            }
                            W8(slotP + 0x9Cu, U8(slotP + 0x9Cu) & 0xFB);
                            azulP = unchecked((uint)(b << 0x10));
                        }
                        uint corP = unchecked(azulP | ((uint)verdeP << 8) | vermelhoP | U32(0x8008D4BCu));
                        W32(0x8008D4BCu, corP);
                        FUN_8001033c((S16(slotP + 0x38u) * -0x200000 >> 0x10) + 0x8000);
                        FUN_800100c4(0, S32(slotP + 0x10u), S32(slotP + 0x20u));
                        FUN_8001060c(U32(0x80081720u + unchecked((uint)(S16(slotP + 0x34u) * 4))),
                                     0x800BA210u + uVar16 * 0x1F8u);
                        int idArmaP = S8(slotP + 0x7Eu);
                        if (idArmaP != -1)
                        {
                            uint registroP = 0x8009A3C8u + unchecked((uint)idArmaP) * 0x24u;
                            int armaP = S32(registroP);
                            if (armaP == -1)
                            {
                                W8(slotP + 0x7Eu, 0xFF);
                            }
                            else
                            {
                                FUN_80011f74(0x800BA234u + uVar16 * 0x1F8u);
                                FUN_800100c4(0, unchecked((int)0xFFF40000u), 0);
                                FUN_8001033c(0x1800);
                                int idJog = S16(slotP + 0x34u);
                                if (idJog == 1)
                                {
                                    if (armaP == 0x1FA)
                                    {
                                        FUN_800100c4(0, 0, unchecked((int)0xFFF40000u));
                                        FUN_800101cc(unchecked((int)0xFFFFFA00u));
                                        FUN_8001033c(unchecked((int)0xFFFFF800u));
                                    }
                                    else
                                    {
                                        FUN_8001033c(0xF000);
                                        FUN_800104a0(0x1000);
                                    }
                                    idJog = S16(slotP + 0x34u);
                                }
                                if (idJog == 2)
                                {
                                    if (armaP == 0x1FA)
                                    {
                                        FUN_800101cc(unchecked((int)0xFFFFF600u));
                                    }
                                    else
                                    {
                                        int uVar9;
                                        if (armaP == 0x203)
                                        {
                                            FUN_800100c4(0, 0, 0x20000);
                                            FUN_800101cc(0xFC00);
                                            uVar9 = 0x2800;
                                        }
                                        else
                                        {
                                            uVar9 = 0xF000;
                                        }
                                        FUN_8001033c(uVar9);
                                        FUN_800104a0(0xFC00);
                                    }
                                }
                                if (S16(slotP + 0x34u) == 3)
                                {
                                    if (armaP == 0x1FA)
                                    {
                                        FUN_800100c4(0, 0, unchecked((int)0xFFF40000u));
                                        FUN_8001033c(unchecked((int)0xFFFFF400u));
                                        FUN_800101cc(unchecked((int)0xFFFFFC00u));
                                    }
                                    else
                                    {
                                        FUN_8001033c(0xF000);
                                        FUN_800104a0(0x1000);
                                    }
                                }
                                W32(registroP + 4u, S32(slotP + 0x28u));
                                W32(registroP + 0xCu, S32(slotP + 0x30u));
                                FUN_80058d9c(0x8009D208u + unchecked((uint)armaP) * 0xCu);
                                W32(0x8008D4BCu, corP);
                                FUN_80010b18(U32(0x80081720u + unchecked((uint)armaP) * 4u), 0, 0);
                                if (unchecked((uint)(armaP - 0x1F0)) < 2u && S16(registroP + 0x16u) > 0)
                                {
                                    FUN_8002bdd0(unchecked((int)registroP));
                                }
                            }
                        }
                        idArmaP = S8(slotP + 0x7Du);
                        if (idArmaP != -1)
                        {
                            uint registroP = 0x8009A3C8u + unchecked((uint)idArmaP) * 0x24u;
                            int armaP = S32(registroP);
                            if (armaP == -1)
                            {
                                W8(slotP + 0x7Du, 0xFF);
                            }
                            else
                            {
                                FUN_80011f74(0x800BA214u + uVar16 * 0x1F8u);
                                FUN_800100c4(0, unchecked((int)0xFFF40000u), 0);
                                FUN_8001033c(0x1800);
                                int idJog2 = S16(slotP + 0x34u);
                                if (idJog2 == 1 && armaP == 0x203)
                                {
                                    FUN_800100c4(unchecked((int)0xFFF80000u), unchecked((int)0xFFF80000u),
                                                 unchecked((int)0xFFEC0000u));
                                    FUN_800101cc(0xE800);
                                    FUN_8001033c(0x1600);
                                    FUN_800104a0(0x1F00);
                                    idJog2 = S16(slotP + 0x34u);
                                }
                                if (idJog2 == 3 && armaP == 0x203)
                                {
                                    FUN_800100c4(unchecked((int)0xFFF80000u), unchecked((int)0xFFF80000u),
                                                 unchecked((int)0xFFEC0000u));
                                    FUN_800101cc(0xE800);
                                    FUN_8001033c(0x1600);
                                    FUN_800104a0(0x1F00);
                                }
                                W32(registroP + 4u, S32(slotP + 0x28u));
                                W32(registroP + 0xCu, S32(slotP + 0x30u));
                                FUN_80058d9c(0x8009D208u + unchecked((uint)armaP) * 0xCu);
                                W32(0x8008D4BCu, corP);
                                FUN_80010b18(U32(0x80081720u + unchecked((uint)armaP) * 4u), 0, 0);
                            }
                        }
                        FUN_80010028();
                        FUN_80010040();
                        FUN_800100c4(S32(slotP + 0x28u) - S32(0x8008D4A4u),
                                     -S32(0x8008D4A8u),
                                     S32(slotP + 0x30u) - S32(0x8008D4ACu));
                        FUN_8001033c((S16(slotP + 0x38u) * -0x200000 >> 0x10) + 0x8000);
                        FUN_80010b18(U32(0x80082490u), 0, 0);
                    }
                    FUN_80010028();
                }
                uVar16 = uVar16 + 1;
                slotP = slotP + 0xF4u;
            } while (unchecked((int)uVar16) < S32(0x800940B0u));
        }
    }
}
