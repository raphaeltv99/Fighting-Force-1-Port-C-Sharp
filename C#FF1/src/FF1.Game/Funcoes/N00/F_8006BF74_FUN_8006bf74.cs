// PS1 0x8006BF74  FUN_8006bf74
// Traduzido de: referencia/GAME/8006BF74_FUN_8006bf74.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BF74)]
    public static int FUN_8006bf74(uint param_1, int param_2)
    {
        using var quadro = new Quadro(128);   // locais com endereço: auStack_90 [128] +0x0
        int iVar1;
        int iVar2;
        int iVar3;

        // s_bu_2_2x__80093cdc em 0x80093CDC; o sufixo do padrão está em DAT_80093cf4 (0x80093CF4).
        sprintf(quadro.Endereco, 0x80093CDCu, param_1);
        strcat(quadro.Endereco, 0x80093CF4u);
        iVar1 = (int)(firstfile2(quadro.Endereco, (uint)param_2));
        iVar2 = 0;
        if (iVar1 == param_2)
        {
            iVar1 = 1;
            do
            {
                iVar2 = iVar1;
                param_2 = param_2 + 0x28;
                iVar3 = (int)(nextfile((uint)param_2));
                iVar1 = iVar2 + 1;
            } while (iVar3 == param_2);
        }
        return iVar2;
    }
}
