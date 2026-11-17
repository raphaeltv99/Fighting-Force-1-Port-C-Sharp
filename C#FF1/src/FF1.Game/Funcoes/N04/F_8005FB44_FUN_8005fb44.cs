// PS1 0x8005FB44  FUN_8005fb44
// Traduzido de: referencia/GAME/8005FB44_FUN_8005fb44.c
// Tela de "continue" (0x80093DD4 e o contador da animacao): desenha a moldura que fecha/abre
// (FUN_80011ccc/FUN_80011fec, esta ultima e vazia no MIPS) e, quando o contador chega a 0xbf,
// monta as linhas de texto com sprintf no buffer de 128 bytes (auStack_90 = sp+0x10) e desenha
// os dois rotulos (0x80093BE4/0x80093BF0) com FUN_80062c0c.
// O C chama FUN_80011ccc(iVar3,iVar5) com dois argumentos, mas o MIPS 0x8005FBB8 passa o mesmo
// valor tambem em a2 (a funcao usa os tres); FUN_80011fec recebe 4 argumentos e nao usa nenhum.
// Globais: DAT_800924d8/0x800924dc (ponteiros dos rotulos), DAT_800924ec (numero/valor),
// s_80093a24 e s_80093a2c (formatos do sprintf), s_ANZAHL_DER_CONTINUES____d_80093a30 e
// s__sS____d_80093a4c (formatos da segunda linha), DAT_80093be4/DAT_80093bf0 (rotulos),
// DAT_80093d48 (lado selecionado, byte), DAT_80093d4c (contador, 0x149 no maximo) e
// DAT_80093d50 (continues restantes), DAT_80093d70 (modo), DAT_80093dd4 (animacao),
// DAT_800940b0 (quantidade de pads) e pad_ids = 0x80094288 / DAT_8009428c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005FB44)]
    public static void FUN_8005fb44()
    {
        using var quadro = new Quadro(0xA0);   // addiu sp,sp,-160; auStack_90 em sp+0x10

        uint uVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        uint puVar7;

        iVar6 = S32(0x80093DD4u) - 0x80;
        if (0 < S32(0x80093DD4u))
        {
            iVar5 = iVar6 * 2;
            if (iVar6 < 0)
            {
                iVar6 = 0;
                iVar5 = 0;
            }
            iVar5 = -iVar5;
            iVar3 = 0;
            if (iVar5 < -0x100)
            {
                iVar5 = -0x100;
            }
            if (0x40 < iVar6)
            {
                iVar3 = (iVar6 - 0x40) * -2;
                if (iVar3 < -0x100)
                {
                    iVar3 = -0x100;
                }
            }
            FUN_80011ccc(iVar3, iVar5, iVar5);   // MIPS 0x8005FBB8: a1 = a2 = iVar5
            iVar6 = 0xA0 - iVar6;
            iVar5 = -iVar6;
            if (iVar6 < 0)
            {
                iVar6 = 0;
                iVar5 = 0;
            }
            iVar4 = 0x70 - iVar6;
            iVar3 = iVar6 + 0xA0;
            if (iVar4 < 0)
            {
                iVar4 = 0;
            }
            iVar6 = iVar6 + 0x70;
            if (0x13F < iVar3)
            {
                iVar3 = 0x13F;
            }
            if (0xDF < iVar6)
            {
                iVar6 = 0xDF;
            }
            FUN_80011fec();   // C: FUN_80011fec(iVar5 + 0xa0, iVar4, iVar3, iVar6) — o MIPS so tem jr ra
            if (S32(0x80093D50u) < S32(0x800940B0u))
            {
                W32(0x80093D4Cu, 0x149);
            }
            else if (S32(0x80093DD4u) == 0xBF)
            {
                FUN_80067d3c();
                sprintf(quadro.Endereco + 0x10, 0x80093A24u, U32(0x800924ECu));
                FUN_80061adc(quadro.Endereco + 0x10, 100);
                sprintf(quadro.Endereco + 0x10, 0x80093A2Cu, (uint)(10 - S32(0x80093D4Cu) / 0x1E));
                if (S32(0x80093D4Cu) % 0x1E < 4)
                {
                    FUN_80061b28(quadro.Endereco + 0x10, 0x82);
                }
                else
                {
                    FUN_80061adc(quadro.Endereco + 0x10, 0x82);
                }
                if (S32(0x80093D70u) == 2)
                {
                    sprintf(quadro.Endereco + 0x10, 0x80093A30u, U32(0x80093D50u));
                }
                else
                {
                    sprintf(quadro.Endereco + 0x10, 0x80093A4Cu, U32(0x800924ECu), U32(0x80093D50u));
                }
                FUN_80061adc(quadro.Endereco + 0x10, 0xBE);
                iVar6 = FUN_8005efb8(U32(0x800924DCu));
                iVar5 = FUN_8005efb8(U32(0x800924D8u));
                puVar7 = 0x80093BF0u;
                iVar6 = ((0x140 - iVar6) - iVar5) >> 1;
                if (U8(0x80093D48u) == 0)
                {
                    puVar7 = 0x80093BE4u;
                }
                FUN_80062c0c(U32(0x800924D8u), iVar6, 0xA0, puVar7);
                puVar7 = 0x80093BF0u;
                if (U8(0x80093D48u) == 1)
                {
                    puVar7 = 0x80093BE4u;
                }
                iVar5 = FUN_8005efb8(U32(0x800924D8u));
                FUN_80062c0c(U32(0x800924DCu), iVar6 + iVar5 + 10, 0xA0, puVar7);
                uVar1 = (uint)FUN_8005f5ac(S32(0x80094288u));
                if (S32(0x800940B0u) == 2)
                {
                    uVar2 = (uint)FUN_8005f5ac(S32(0x8009428Cu));
                    uVar1 = uVar1 | uVar2;
                }
                if ((uVar1 & 0x80) != 0)
                {
                    W8(0x80093D48u, 0);
                }
                if ((uVar1 & 0x20) != 0)
                {
                    W8(0x80093D48u, 1);
                }
                W32(0x80093D4Cu, (uint)(S32(0x80093D4Cu) + 1));
                if (S32(0x80093D4Cu) == 0x149)
                {
                    W32(0x80093DD4u, (uint)(S32(0x80093DD4u) + 2));
                }
                if ((uVar1 & 0x4000) == 0)
                {
                    return;
                }
                if (U8(0x80093D48u) != 1)
                {
                    W32(0x80093DD4u, 0x180);
                    return;
                }
                W32(0x80093D4Cu, 0x149);
                W32(0x80093D50u, 0);
            }
            W32(0x80093DD4u, (uint)(S32(0x80093DD4u) + 2));
        }
        return;
    }
}
