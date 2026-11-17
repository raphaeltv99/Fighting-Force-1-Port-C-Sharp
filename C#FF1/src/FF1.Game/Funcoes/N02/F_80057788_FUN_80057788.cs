// PS1 0x80057788  FUN_80057788
// Traduzido de: referencia/GAME/80057788_FUN_80057788.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4a4, DAT_8008d4a8 e DAT_8008d4ac.
// Quadro com a disposicao do tradutor (topo 0x90 - N): local_90 +0x0, local_80 +0x10, local_70 +0x20,
// local_68 +0x28, local_66 +0x2A, local_64 +0x2C e local_60 +0x30 (52 bytes).
// FUN_800120bc escreve 4 words em &local_90 (e em &local_80 no laco): local_8c/local_88/local_84 e
// local_7c/local_78/local_74 sao lidos da RAM logo apos cada chamada (o C nao mostra essas escritas).
// As tres divisoes (iVar9/iVar1, iVar8/iVar1, iVar7/iVar1) sao feitas uma vez antes do laco no assembly
// (div + mflo + sll 1); dai os guards antes. rand = 0x8006D348; ((rand & 0x7f) - 0x40) << 17 = * 0x20000.
// conferir_traducao: cada bloco de 3 leituras apos FUN_800120bc aparece so no C# (falso positivo do
// modelo: o C le local_88/local_78 como variavel porque a escrita veio pelo ponteiro).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057788)]
    public static void FUN_80057788(int param_1, int param_2)
    {
        using var quadro = new Quadro(52);
        int iVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int local_8c;
        int local_88;
        int local_84;
        int local_7c;
        int local_78;
        int local_74;
        short local_6e;
        short local_6c;
        short local_6a;
        short local_62;
        int local_58;
        int local_50;
        int local_48;
        int local_40;
        int local_38;
        int local_30;

        iVar4 = S32((uint)param_1);
        iVar5 = S32((uint)(param_1 + 4));
        iVar3 = S32((uint)(param_1 + 8));
        local_40 = S32((uint)param_2);
        local_38 = S32((uint)(param_2 + 4));
        local_30 = S32((uint)(param_2 + 8));
        iVar1 = FUN_800163f4(iVar4 >> 0x10, iVar3 >> 0x10, local_40 >> 0x10, local_30 >> 0x10);
        iVar1 = iVar1 >> 8;
        if (iVar1 < 3)
        {
            iVar1 = 3;
        }
        iVar9 = local_40 - iVar4;
        if (iVar1 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar1 == -1) && (iVar9 == -0x80000000))
        {
            trap(0x1800u);
        }
        iVar8 = local_38 - iVar5;
        if (iVar1 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar1 == -1) && (iVar8 == -0x80000000))
        {
            trap(0x1800u);
        }
        iVar7 = local_30 - iVar3;
        if (iVar1 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar1 == -1) && (iVar7 == -0x80000000))
        {
            trap(0x1800u);
        }
        FUN_80010040();
        FUN_800100c4(iVar4 - S32(0x8008D4A4u), iVar5 - S32(0x8008D4A8u), iVar3 - S32(0x8008D4ACu));
        FUN_800120bc(0u, 0, 0u, quadro.Endereco);
        iVar6 = 1;
        FUN_80010028();
        local_8c = S32(quadro.Endereco + 4);
        local_88 = S32(quadro.Endereco + 8);
        local_84 = S32(quadro.Endereco + 0xC);
        if (0 < iVar1)
        {
            do
            {
                local_58 = iVar4 + (iVar9 / iVar1) * 2;
                local_50 = iVar5 + (iVar8 / iVar1) * 2;
                local_48 = iVar3 + (iVar7 / iVar1) * 2;
                iVar3 = local_30;
                iVar5 = local_38;
                iVar4 = local_40;
                if (iVar6 != iVar1)
                {
                    uVar2 = rand();
                    iVar4 = local_58 + ((int)(uVar2 & 0x7F) - 0x40) * 0x20000;
                    uVar2 = rand();
                    iVar5 = local_50 + ((int)(uVar2 & 0x7F) - 0x40) * 0x20000;
                    uVar2 = rand();
                    iVar3 = local_48 + ((int)(uVar2 & 0x7F) - 0x40) * 0x20000;
                }
                FUN_80010040();
                FUN_800100c4(iVar4 - S32(0x8008D4A4u), iVar5 - S32(0x8008D4A8u), iVar3 - S32(0x8008D4ACu));
                FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
                FUN_80010028();
                local_7c = S32(quadro.Endereco + 0x14);
                local_78 = S32(quadro.Endereco + 0x18);
                local_74 = S32(quadro.Endereco + 0x1C);
                if ((local_84 < 4) && (local_74 < 4))
                {
                    if (local_88 == 0)
                    {
                        trap(0x1C00u);
                    }
                    if (local_78 == 0)
                    {
                        trap(0x1C00u);
                    }
                    local_6c = (short)S32(quadro.Endereco);
                    local_6e = (short)(0x10000 / local_88);
                    local_6a = (short)((short)local_8c - local_6e);
                    W16(quadro.Endereco + 0x28, (short)S32(quadro.Endereco + 0x10));
                    local_62 = (short)(0x10000 / local_78);
                    W16(quadro.Endereco + 0x2A, (short)((short)local_7c - local_62));
                    W16(quadro.Endereco + 0x2C, (short)S32(quadro.Endereco + 0x10));
                    local_62 = (short)((short)local_7c + local_62);
                    W16(quadro.Endereco + 0x20, (short)S32(quadro.Endereco));
                    local_6e = (short)((short)local_8c + local_6e);
                    if ((iVar6 != 1) && (iVar6 != iVar1))
                    {
                        rand();
                    }
                    W16(quadro.Endereco + 0x30, 0x33f);
                    iVar3 = local_78 >> 2;
                    W16(quadro.Endereco + 0x20, (short)S32(quadro.Endereco + 0x10));
                    local_6e = (short)local_7c;
                    local_6c = (short)FUN_80057700(iVar3);
                    local_6c = (short)((short)S32(quadro.Endereco + 0x10) + local_6c);
                    local_6a = (short)FUN_80057700(iVar3);
                    local_6a = (short)((short)local_7c + local_6a);
                    W16(quadro.Endereco + 0x30, 0x55d);
                    FUN_80064638((int)(quadro.Endereco + 0x20), (uint)iVar3, 0x81u);
                    W16(quadro.Endereco + 0x20, (short)FUN_80057700(iVar3));
                    W16(quadro.Endereco + 0x20, (short)(local_6c + S16(quadro.Endereco + 0x20)));
                    local_6e = (short)FUN_80057700(iVar3);
                    local_6e = (short)(local_6a + local_6e);
                    W16(quadro.Endereco + 0x30, 0x33b);
                    FUN_80064638((int)(quadro.Endereco + 0x20), (uint)iVar3, 0x81u);
                    local_6c = (short)FUN_80057700(iVar3);
                    local_6c = (short)(S16(quadro.Endereco + 0x20) + local_6c);
                    local_6a = (short)FUN_80057700(iVar3);
                    local_6a = (short)(local_6e + local_6a);
                    W16(quadro.Endereco + 0x30, 0x66f);
                    FUN_80064638((int)(quadro.Endereco + 0x20), (uint)iVar3, 0x81u);
                    W16(quadro.Endereco + 0x20, (short)FUN_80057700(iVar3));
                    W16(quadro.Endereco + 0x20, (short)(local_6c + S16(quadro.Endereco + 0x20)));
                    local_6e = (short)FUN_80057700(iVar3);
                    local_6e = (short)(local_6a + local_6e);
                    W16(quadro.Endereco + 0x30, 0x229);
                    FUN_80064638((int)(quadro.Endereco + 0x20), (uint)iVar3, 0x81u);
                }
                W32(quadro.Endereco, U32(quadro.Endereco + 0x10));
                local_8c = local_7c;
                local_88 = local_78;
                local_84 = local_74;
                iVar6 = iVar6 + 1;
                iVar3 = local_48;
                iVar5 = local_50;
                iVar4 = local_58;
            } while (iVar6 <= iVar1);
        }
        return;
    }
}
