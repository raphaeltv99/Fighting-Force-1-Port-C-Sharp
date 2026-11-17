// PS1 0x8005A280  run_end_credits
// Traduzido de: referencia/GAME/8005A280_run_end_credits.c
// Rascunho + revisao manual (1040 bytes). Laco infinito que so sai quando algum pad aperta
// 0x4008 depois da ultima linha (iVar12 == 0x80e). Moldura de 224 bytes (addiu sp,sp,-224):
// local_d0[4] em sp+0x10 e local_c0[128] em sp+0x20 sao passados por endereco, entao ficam
// no Quadro; local_40 (sp+0xA0) e so o ponteiro devolvido por FUN_800611f8.
// Globais: DAT_8001000c/0x8001000e/0x80010010 (soma dos ids de pad, lidos com lh),
// DAT_8008d4b0 (cursor da OT), DAT_8008d4b4 (base da OT), DAT_8008d4bc (cor), 0x80093584
// (s_CREDITS_TXT_80093584), DAT_800940b0 (quantidade de pads) e pad_ids = 0x80094288
// (0x8009428c entra no cabecalho do C, mas nao e usado), DAT_8009467c (fonte do texto),
// DAT_8009acc8 e DAT_800af41a (tabelas de variante). Rotulo do C: LAB_8005a5e4 (iVar4 += 10).
// Detalhes do MIPS: (1) 0x8005A3F4/0x8005A4C4 calculam a cor com s3 = iVar4 * 2, igual a
// iVar4 * -0x20202 / iVar4 * 0x20202 do C; (2) a copia da linha do C (pbVar6/pbVar7) avanca
// 1 byte depois do terminador (0x8005A5A4); (3) 0x98 e o 3o argumento (a2) das chamadas a
// FUN_80012594, que a funcao nao usa; (4) o texto e copiado byte a byte por U8/S8 e a linha
// comeca com '@' (0x40) manda local_c0+1 para FUN_80061b28.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005A280)]
    public static void run_end_credits()
    {
        using var quadro = new Quadro(0xE0);   // addiu sp,sp,-224

        int local_40;
        int iVar4;
        int iVar5;
        int iVar9;
        int iVar10;
        int iVar12;
        uint uVar11;

        iVar12 = 0;
        local_40 = FUN_800611f8(0x80093584u);
        FUN_80063870(0xC);
        uVar11 = 0;
        while (true)
        {
            iVar4 = (int)(uVar11 & 0xFF) - 0xC0;
            if (iVar4 < 0)
            {
                iVar4 = 0;
            }
            iVar10 = ((int)uVar11 >> 8) % 5;
            if ((int)uVar11 < 0x11)
            {
                FUN_8005ee58((int)(uVar11 << 4));
            }
            FUN_80067d3c();
            FUN_80067284();
            if (S16(0x8001000Cu) + S16(0x8001000Eu) + S16(0x80010010u) != 0)
            {
                FUN_8006471c();
            }
            iVar5 = S32(0x8008D4B0);
            W32(0x8008D4B0u, (uint)(iVar5 + 0x18));
            SetPolyF4((uint)iVar5);
            SetSemiTrans((uint)iVar5, 0);
            W8((uint)(iVar5 + 4), 0);
            W8((uint)(iVar5 + 5), 0);
            W8((uint)(iVar5 + 6), 0);
            W16((uint)(iVar5 + 8), 0);
            W16((uint)(iVar5 + 0xA), 0);
            W16((uint)(iVar5 + 0xC), 0x140);
            W16((uint)(iVar5 + 0xE), 0);
            W16((uint)(iVar5 + 0x10), 0);
            W16((uint)(iVar5 + 0x12), 0x100);
            W16((uint)(iVar5 + 0x14), 0x140);
            W16((uint)(iVar5 + 0x16), 0x100);
            FUN_80011e40(U32(0x8008D4B4u), (uint)iVar5);
            iVar9 = S16(0x8009ACC8u + (uint)(S16(0x800AF41Au + (uint)(iVar10 * 2)) * 2));
            W32(quadro.Endereco + 0x10, 0x60);
            W32(quadro.Endereco + 0x14, 0x80);
            W32(quadro.Endereco + 0x18, 0x100);
            W32(quadro.Endereco + 0x1C, 0x80);
            iVar5 = iVar4 * -0x20202 + 0x2C808080;
            W32(0x8008D4BCu, (uint)iVar5);
            FUN_80012594(quadro.Endereco + 0x10, iVar9);
            W32(quadro.Endereco + 0x10, (uint)(S32(quadro.Endereco + 0x10) + 0x7F));
            W32(0x8008D4BCu, (uint)iVar5);
            FUN_80012594(quadro.Endereco + 0x10, iVar9 + 1);
            W32(quadro.Endereco + 0x10, (uint)(S32(quadro.Endereco + 0x10) - 0x7F));
            iVar9 = iVar9 + 2;
            if (iVar10 == 4)
            {
                iVar9 = S16(0x8009ACC8u + (uint)(S16(0x800AF41Au) * 2));
            }
            iVar5 = iVar4 * 0x20202 + 0x2C000000;
            W32(0x8008D4BCu, (uint)iVar5);
            FUN_80012594(quadro.Endereco + 0x10, iVar9);
            W32(quadro.Endereco + 0x10, (uint)(S32(quadro.Endereco + 0x10) + 0x7F));
            W32(0x8008D4BCu, (uint)iVar5);
            FUN_80012594(quadro.Endereco + 0x10, iVar9 + 1);
            if (iVar12 < 0x80E)
            {
                iVar12 = iVar12 + 1;
            }
            if (iVar12 == 0x80E)
            {
                FUN_80061adc(U32(0x8009467Cu), 0xD6);
            }
            iVar4 = 0x100 - (iVar12 >> 1);
            uint pbVar8 = (uint)local_40;
            while (true)
            {
                if (S8(pbVar8) == 0x3C)   // C: *pbVar8 == 0x3c
                {
                    break;
                }
                uint a1 = quadro.Endereco + 0x20;
                uint uVar2 = U8(pbVar8);
                bool achouFim = false;
                while (true)
                {
                    W8(a1, (byte)uVar2);
                    pbVar8 = pbVar8 + 1;
                    a1 = a1 + 1;
                    sbyte v = S8(pbVar8);
                    if (v == 10)   // C: uVar2 == 10 ('\n')
                    {
                        break;
                    }
                    if (v == 0x3C)
                    {
                        achouFim = true;
                        break;
                    }
                    uVar2 = (uint)(byte)v;
                }
                if (achouFim)   // C: if (*pbVar7 == 0x3c) break
                {
                    break;
                }
                pbVar8 = pbVar8 + 1;   // MIPS 0x8005A5A4: addiu s0, s0, 1
                W8(a1 - 1, 0);          // MIPS 0x8005A5B4: sb zero, -1(a1)
                if ((uint)(iVar4 + 9) < 0x109)
                {
                    if (S8(quadro.Endereco + 0x20) != 0x40)   // '@'
                    {
                        FUN_80061adc(quadro.Endereco + 0x20, (uint)iVar4);
                    }
                    else
                    {
                        FUN_80061b28(quadro.Endereco + 0x21, (uint)iVar4);
                    }
                }
                iVar4 = iVar4 + 10;   // LAB_8005a5e4
            }
            FUN_80067358();
            if (iVar12 == 0x80E)
            {
                int iVar6 = 0;
                if (0 < S32(0x800940B0u))
                {
                    do
                    {
                        uint uVar2 = (uint)FUN_8005f5ac(S32(0x80094288u + (uint)(iVar6 * 4)));
                        iVar6 = iVar6 + 1;
                        if ((uVar2 & 0x4008) != 0)
                        {
                            return;
                        }
                    } while (iVar6 < S32(0x800940B0u));
                }
            }
            uVar11 = uVar11 + 1;
        }
    }
}
