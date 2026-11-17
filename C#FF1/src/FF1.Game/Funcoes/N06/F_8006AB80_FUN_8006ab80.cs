// PS1 0x8006AB80  FUN_8006ab80
// Traduzido de: referencia/GAME/8006AB80_FUN_8006ab80.c
// Transicao de tela (fim de fase/derrota): prepara o desenho (DrawSync, DAT_80094844 recebe o
// ponteiro 0x80093CFC, FUN_80056ccc(0xC5), FUN_80061448(3,0x116000), FUN_80063870(0x18),
// FUN_80060394(0), FUN_800645e8), guarda a posicao de cada jogador em 0x80093E2C (3 words por
// entrada) via FUN_8006adf8 e escurece a tela em 0x20 passos de FUN_8005ee58(0..0x100) ate o botao
// 0x1000 (FUN_80068114) ou o fim do tempo, terminando com FUN_8004f490 e um fade de 0x100 a 8.
// Em duas pessoas (0x80093D5C != 0) o menor indice vai para a posicao 1 e o maior para a 2; o
// segundo jogador usa 3 - iVar5. O MIPS confirma os 3 argumentos de FUN_80011ccc (-256 em a0/a1/a2)
// e que o valor guardado em 0x80093E2C e o word local_20[0] (lwl 0x13/lwr 0x10 em sp+0x10).
// Globais com os nomes do C: PTR_DAT_80093cfc (0x80093CFC), DAT_80093d5c (0x80093D5C),
//   DAT_80093dd0 (0x80093DD0), DAT_80093e2c (0x80093E2C, 3 words por jogador), DAT_800940b0
//   (0x800940B0), DAT_80094844 (0x80094844); LAB_8006acdc = 0x8006ACDC (aqui o rotulo lab6acdc).
// Constantes: 0xc5, 3, 0x116000, 0x18, 1, 2, 0xc (3 words por jogador), 0xffffff00, 0x21, 8, 0x1000,
//   0x100.
// Chama: 80011CCC, 8004F490, 80056CCC, 8005EE58, 80060394, 80061448, 80063870, 800645E8, 80067358,
//   80068114, 8006A5B8, 8006A968, 8006AA70, 8006ADF8, DrawSync (0x8006F1B4).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006AB80)]
    public static void FUN_8006ab80(int param_1, int param_2)
    {
        using var quadro = new Quadro(8);   // addiu sp,sp,-48; local_20 em sp+0x10

        int iVar1;
        int iVar5;

        DrawSync(0);
        W32(0x80094844u, U32(0x80093CFCu));
        FUN_80056ccc(0xC5u);
        FUN_80061448(3, 0x116000u);
        FUN_80063870(0x18);
        FUN_80060394(0);
        FUN_800645e8();
        if (S32(0x80093D5Cu) == 0)
        {
            iVar1 = FUN_8006aa70(unchecked((uint)param_1));
            iVar5 = 0;
            if (iVar1 == -1) goto lab6acdc;
        }
        else
        {
            if (param_2 < param_1)
            {
                iVar5 = 1;
                iVar1 = param_1;
                param_1 = param_2;
            }
            else
            {
                iVar5 = 2;
                iVar1 = param_2;
            }
            int iVar2 = FUN_8006aa70(unchecked((uint)iVar1));
            if (iVar2 != -1)
            {
                FUN_8006adf8(iVar5, unchecked((uint)iVar1), quadro.Endereco);
                W32(0x80093E2Cu + unchecked((uint)(iVar2 * 0xC)), U32(quadro.Endereco));
            }
            iVar1 = FUN_8006aa70(unchecked((uint)param_1));
            if (iVar1 == -1) goto lab6acdc;
            iVar5 = 3 - iVar5;
        }
        FUN_8006adf8(iVar5, unchecked((uint)param_1), quadro.Endereco);
        W32(0x80093E2Cu + unchecked((uint)(iVar1 * 0xC)), U32(quadro.Endereco));

    lab6acdc:
        FUN_80011ccc(unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u));
        W32(0x80093DD0u, 0u);
        while (true)
        {
            if (S32(0x80093DD0u) < 0x21)
            {
                FUN_8005ee58(S32(0x80093DD0u) << 3);
            }
            W32(0x80093DD0u, unchecked((uint)(S32(0x80093DD0u) + 1)));
            FUN_8006a5b8();
            FUN_8006a968();
            uint uVar3 = FUN_80068114(0);
            if (1 < S32(0x800940B0u))
            {
                uint uVar4 = FUN_80068114(1);
                uVar3 = uVar3 | uVar4;
            }
            if ((uVar3 & 0x1000u) != 0) break;
            FUN_80067358();
        }
        int iVar1b = 0x100;
        FUN_8004f490();
        FUN_80067358();
        do
        {
            W32(0x80093DD0u, unchecked((uint)(S32(0x80093DD0u) + 1)));
            FUN_8005ee58(iVar1b);
            iVar1b = iVar1b + -8;
            FUN_8006a5b8();
            FUN_8006a968();
            FUN_80067358();
        } while (0 < iVar1b);
    }
}
