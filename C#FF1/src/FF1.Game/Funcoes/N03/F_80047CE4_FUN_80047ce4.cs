// PS1 0x80047CE4  FUN_80047ce4
// Traduzido de: referencia/GAME/80047CE4_FUN_80047ce4.c
// Maquina de estados de IA do personagem param_1 (bloco de 0xF4): escolhe a animacao
// conforme a distancia a param_2/param_3, o bit de bloqueio de 0x800B4400 e param_4.
// DESVIO CONSCIENTE do C do Ghidra: a tabela 0x80012BDC foi lida do ELF
// (0->0x80047F68, 1..3->0x80047F14, 4..6->0x80047F38, 7->0x80047F14). No assembly os
// alvos sao blocos INTERNOS, nao funcoes: 0x80047F14/0x80047F38 ajustam a posicao pelos
// offsets de splay (lado bloqueado), limpam o bit 2 de param_4 e caem no fluxo comum em
// 0x80047F68. O C trata o salto como chamada e retorno; o porte segue o assembly.
// FUN_8006a0f8 e um stub de 8 bytes (jr ra): os argumentos do C nao tem efeito e ficam
// documentados no comentario de cada chamada.
// conferir-ignora: 0x801F 0x83E0 0xFFE0 (argumentos do stub FUN_8006a0f8)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047CE4)]
    public static uint FUN_80047ce4(int param_1, int param_2, int param_3, uint param_4)
    {
        short sVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        uint uVar5;
        int iVar6 = 0;
        int iVar7;
        short sVar8;
        uint uVar9 = 0;
        uint puVar10;
        int iVar11;
        uint puVar12;
        uint uVar13;
        int iVar14;
        int local_50;
        int local_40;

        iVar2 = param_1 * 0xF4;
        puVar12 = 0x800B4318u + (uint)(param_1 * 0x3D * 4);
        local_40 = 0;
        uVar3 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        iVar4 = FUN_8004c9b0((int)puVar12);
        if ((iVar4 == 0x71 || iVar4 == 0x6C || iVar4 == 0x62 ||
             (iVar4 == 0x67 || S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)) == 0x5B)) &&
            S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
        {
            FUN_800483bc(param_1, param_2, param_3);
            return 4;
        }
        local_50 = FUN_800163f4((int)S16(0x800B4342u + (uint)iVar2), (int)S16(0x800B434Au + (uint)iVar2), param_2 >> 0x10, param_3 >> 0x10);
        if (local_50 == 0)
        {
            local_50 = 1;
        }
        FUN_8006a0f8(); // (&DAT_800b4340)[..], (&DAT_800b4344)[..] + -0x1000000, (&DAT_800b4348)[..], 0x801F
        if (0x80 < local_50)
        {
            uVar5 = (uint)((S16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) - 0xB0) & 0x7FF);
            int sVar8a = S16(0x800802D0u + (uint)(uVar5 * 2));
            int sVar1a = S16(0x800806D0u + (uint)(uVar5 * 2));
            FUN_8006a0f8(); // (&DAT_800b4340)[..] + sVar8 * 0x100, (&DAT_800b4344)[..], (&DAT_800b4348)[..] + sVar1 * -0x100, 0x83E0
            iVar6 = (int)FUN_80019718(S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + sVar8a * 0x100,
                                      S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + sVar1a * -0x100);
            uVar13 = (uint)(iVar6 != 0 ? 1 : 0) << 1;
            uVar5 = (uint)((S16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) + 0xB0) & 0x7FF);
            int sVar8b = S16(0x800802D0u + (uint)(uVar5 * 2));
            int sVar1b = S16(0x800806D0u + (uint)(uVar5 * 2));
            FUN_8006a0f8(); // (&DAT_800b4340)[..] + sVar8 * 0x100, (&DAT_800b4344)[..], (&DAT_800b4348)[..] + sVar1 * -0x100, 0xFFE0
            iVar6 = (int)FUN_80019718(S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + sVar8b * 0x100,
                                      S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + sVar1b * -0x100);
            if (iVar6 != 0)
            {
                uVar13 = uVar13 | 4;
            }
            if (uVar13 < 8)
            {
                // Tabela 0x80012BDC: 0 -> fluxo comum; 2 -> bloco 0x80047F14 (offsets do 2o lado);
                // 4 e 6 -> bloco 0x80047F38 (offsets do 1o lado); os blocos limpam o bit 2 de param_4.
                if (uVar13 == 2)
                {
                    param_2 = S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + sVar8b * 0x100;
                    param_3 = S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + sVar1b * -0x100;
                    param_4 = param_4 & 0xFFFFFFFBu;
                    FUN_800483bc(param_1, param_2, param_3);
                }
                else if (uVar13 == 4 || uVar13 == 6)
                {
                    param_2 = S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + sVar8a * 0x100;
                    param_3 = S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + sVar1a * -0x100;
                    param_4 = param_4 & 0xFFFFFFFBu;
                    FUN_800483bc(param_1, param_2, param_3);
                }
            }
        }
        FUN_8006a0f8(); // param_2, (&DAT_800b4344)[..], param_3, 0xFFE0
        FUN_800483bc(param_1, param_2, param_3);
        iVar6 = 0;
        bool perto = false;
        if ((param_4 & 0x100) == 0 &&
            (S32(0x800B43ECu + (uint)iVar2) != 0x8000 || S32(0x800B43E8u + (uint)iVar2) <= S32(0x80093DD0u)))
        {
            iVar6 = FUN_8001614c((int)S16(0x800B4342u + (uint)iVar2), (int)S16(0x800B434Au + (uint)iVar2), param_2 >> 0x10, param_3 >> 0x10);
            perto = S32(0x800941A0u) < 0x280 &&
                    S32(0x800B43BCu + (uint)iVar2) != 4 && S32(0x800B43C0u + (uint)iVar2) != -1;
        }
        if (perto)
        {
            iVar11 = 2;
            iVar14 = S32(0x800941A0u);
            if (iVar14 == 0)
            {
                iVar14 = 1;
            }
            puVar10 = 0x800B4530u;
            do
            {
                if (iVar11 != param_1 && S16(puVar10 + 4) != -1 && 0 < S16(puVar10 + 0x12) &&
                    (S32(puVar10 + 0x1D * 4) != 4 && S32(puVar10 + 0x1E * 4) != -1))
                {
                    iVar7 = FUN_8001614c((int)S16(0x800B4342u + (uint)iVar2), (int)S16(0x800B434Au + (uint)iVar2),
                                         (int)S16(puVar10 - 6), (int)S16(puVar10 + 2));
                    sVar8 = (short)(iVar6 - iVar7);
                    if ((iVar6 - iVar7) * 0x10000 < 0)
                    {
                        sVar8 = (short)(sVar8 - 0x4000);
                    }
                    else
                    {
                        sVar8 = (short)(0x4000 - sVar8);
                    }
                    iVar7 = iVar14 - S32(0x800941A0u);
                    if (iVar7 < 0)
                    {
                        iVar7 = 0;
                    }
                    // trap(0x1c00) se iVar14 == 0 e trap(0x1800) se iVar14 == -1 e sVar8*iVar7 == -0x80000000;
                    // iVar14 comeca em 1 (nunca 0) e maior que zero, entao o trap e inalcancavel aqui.
                    local_40 = local_40 + (sVar8 * iVar7) / iVar14;
                }
                iVar11 = iVar11 + 1;
                puVar10 = puVar10 + 0x3D * 4;
            } while (iVar11 < 8);
            uVar5 = (uint)((U16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) + 0x200) & 0x7FF);
            sVar8 = S16(0x800802D0u + (uint)(uVar5 * 2));
            sVar1 = S16(0x800806D0u + (uint)(uVar5 * 2));
            iVar14 = sVar8 * 0x100;
            iVar6 = sVar1 * -0x100;
            FUN_8006a0f8(); // (&DAT_800b4340)[..] + iVar14, 0, (&DAT_800b4348)[..] + iVar6, 0xFFFF
            bool vaiLAB = false;
            if (local_40 < -0x300)
            {
                iVar7 = (int)FUN_80019718(S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + sVar8 * -0x100,
                                     S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + sVar1 * 0x100);
                if (iVar7 == 0)
                {
                    uVar9 = 0x6C;
                    vaiLAB = true;
                }
            }
            else if (0x300 < local_40)
            {
                iVar7 = (int)FUN_80019718(S32(0x800B4340u + (uint)(param_1 * 0x3D * 4)) + iVar14,
                                     S32(0x800B4348u + (uint)(param_1 * 0x3D * 4)) + iVar6);
                if (iVar7 == 0)
                {
                    uVar9 = 0x71;
                    vaiLAB = true;
                }
            }
            if (vaiLAB)
            {
                // LAB_800482BC
                FUN_8004c4d8((int)puVar12, (int)uVar3, (int)uVar9);
                return 3;
            }
        }
        if (S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) == 0x30 && 0x280 < local_50 &&
            S32(0x800B43C0u + (uint)iVar2) != -1)
        {
            FUN_8004c4d8((int)puVar12, (int)uVar3, 0x10B);
        }
        uVar5 = param_4 & 3;
        if (uVar5 == 0)
        {
            uVar13 = 0x6C;
        }
        else if (uVar5 == 1)
        {
            uVar13 = 0xD8;
            if ((param_4 & 0x100) != 0)
            {
                uVar13 = 0x158;
            }
        }
        else
        {
            uVar13 = 0x500;
            if (uVar5 == 2)
            {
                uVar13 = 0x280;
            }
        }
        bool entra;
        if (S32(0x80093DD0u) < S32(0x800B43C8u + (uint)(param_1 * 0x3D * 4)) || (param_4 & 0x100) != 0)
        {
            entra = true;
        }
        else
        {
            uVar9 = 0x67;
            entra = (int)(uVar13 >> 1) <= local_50;
        }
        if (entra)
        {
            if (local_50 < (int)uVar13)
            {
                return 0;
            }
            if (local_50 < 0x280 && (param_4 & 4) != 0)
            {
                if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1 && iVar4 == S32(0x800B43E4u + (uint)iVar2))
                {
                    return 1;
                }
                FUN_8004c4d8((int)puVar12, (int)uVar3, (int)U32(0x800B43E4u + (uint)iVar2));
                return 1;
            }
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) != -1)
            {
                return 4;
            }
            iVar4 = (int)FUN_8001a068((int)uVar3, 0x57);
            if (iVar4 == 0)
            {
                uVar9 = U32(0x800B43E4u + (uint)iVar2);
            }
            else
            {
                uVar9 = 0x57;
            }
            FUN_8004c4d8((int)puVar12, (int)uVar3, (int)uVar9);
            return 2;
        }
        // LAB_800482BC
        FUN_8004c4d8((int)puVar12, (int)uVar3, (int)uVar9);
        return 3;
    }
}
