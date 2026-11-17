// PS1 0x8005A690  FUN_8005a690
// Traduzido de: referencia/GAME/8005A690_FUN_8005a690.c
// Tela de creditos/logo com o fundo rolando: soma de iVar5*0x40 (iVar5 de 1 a 0x78) em
// DAT_8008d4b0... na verdade a soma fica em iVar6/s2 e encolhe (0x78-(i+1))*0x40 a cada passo
// ate i = 0x78; o laco vai a 0xd2. Retorna 1 se algum pad aperta o botao 8 (com 0x8005ed78 /
// 0x80067724 / 0x8005ee58(0)) e 0 se o 0x4000 de algum pad ou se a contagem termina (rotulo
// LAB_8005a8c0). Globais: DAT_8001000c/0x8001000e/0x80010010 (soma dos pads, lidos com lh),
// DAT_8008d4b0 (cursor da OT), DAT_8008d4b4 (base da OT), DAT_800940b0 (quantidade de pads) e
// pad_ids = 0x80094288 (0x8009428c no cabecalho do C), DAT_80081e28 (argumento de 80010b18).
// O C declara a moldura de 64 bytes, mas nenhum local tem endereco (os registradores bastam).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005A690)]
    public static int FUN_8005a690()
    {
        int iVar2;
        int iVar4;
        int iVar5;
        int iVar6;

        iVar6 = 0;
        FUN_800638b8(0x18);
        iVar5 = 0;
        iVar2 = 0;
        do
        {
            iVar6 = iVar6 + iVar2;
            iVar5 = iVar5 + 1;
            iVar2 = iVar5 * 0x40;
        } while (iVar5 < 0x78);
        iVar2 = 0;
        do
        {
            if (iVar2 < 0x78)
            {
                // C: iVar6 += (0x78 - (iVar2 + 1)) * -0x40; (-0x40 = -0x59 + 0x19 na aritmetica do C)
                iVar6 = iVar6 + (0x78 - (iVar2 + 1)) * -0x40;
            }
            if (iVar2 < 0x11)
            {
                FUN_8005ee58(iVar2 << 4);
            }
            iVar5 = 0x78 - (iVar2 + -0x59);
            if (iVar5 < 0x11)
            {
                FUN_8005ee58(iVar5 * 0x10);
            }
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
            FUN_80011d20();
            // MIPS 0x8005A7F0: sra a2,s2,9; addiu a2,136; sll a2,16
            FUN_800100c4(0, 0, ((iVar6 >> 9) + 0x88) * 0x10000);
            FUN_800101cc(0x8000);
            FUN_800104a0(iVar6);
            FUN_80010b18(U32(0x80081E28u), 0, 0);
            iVar4 = 0;
            FUN_80067358();
            if (0 < S32(0x800940B0u))
            {
                do
                {
                    uint uVar3 = (uint)FUN_8005f5ac(S32(0x80094288u + (uint)(iVar4 * 4)));
                    if ((uVar3 & 8) != 0)
                    {
                        FUN_8005ed78();
                        FUN_80067724();
                        FUN_8005ee58(0);
                        return 1;
                    }
                    if ((uVar3 & 0x4000) != 0)
                    {
                        goto fimLab;   // LAB_8005a8c0
                    }
                    iVar4 = iVar4 + 1;
                } while (iVar4 < S32(0x800940B0u));
            }
            iVar2 = iVar2 + 1;
        } while (iVar2 < 0xD2);
    fimLab:
        FUN_80067724();
        return 0;
    }
}
