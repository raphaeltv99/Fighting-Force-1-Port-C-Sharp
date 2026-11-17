// PS1 0x8006A968  FUN_8006a968
// Traduzido de: referencia/GAME/8006A968_FUN_8006a968.c
// Lista os cartoes de memoria (10 linhas): cada linha usa a entrada de passo 0xC bytes em
// 0x80093E28..0x80093E30 (sll 3+sub+sll 1 em 8006A9A4-8006A9B0 = i*0xC) e o texto e formatado
// com sprintf em 0x8006D4A4 e, se o bit 0 da entrada estiver ligado, concatenado com 0x80093C68
// (strcat em 0x8006D388). O sprintf do C recebe (&DAT_80093E28)[iVar2] como terceiro argumento;
// o assembly carrega a palavra 0x80093E28 + i*0xC (lw 0x3e28(at) em 8006A9D0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A968)]
    public static void FUN_8006a968()
    {
        using var quadro = new Quadro(64);   // auStack_30 em sp+0x10
        int iVar1;
        int iVar2;
        int iVar3;

        FUN_80061adc(U32(0x80092528u), 0x20u);
        iVar3 = 0;
        iVar2 = 0;
        do
        {
            iVar2 = iVar2 + iVar3;
            FUN_80061b7c(0x80093E2Cu + (uint)(iVar3 * 0xC), 0x46, (uint)(iVar3 * 0xE + 0x38));
            sprintf(quadro.Endereco, 0x80093C64u, U32(0x80093E28u + (uint)(iVar3 * 0xC)));
            iVar1 = FUN_8005efb8(quadro.Endereco);
            if ((U32(0x80093E30u + (uint)(iVar3 * 0xC)) & 1) != 0)
            {
                strcat(quadro.Endereco, 0x80093C68u);
            }
            FUN_80061b7c(quadro.Endereco, 0xFA - iVar1, (uint)(iVar3 * 0xE + 0x38));
            iVar3 = iVar3 + 1;
            iVar2 = iVar3 * 2;
        } while (iVar3 < 10);
        FUN_80061adc(U32(0x80094684u), 0xD6u);
        return;
    }
}
