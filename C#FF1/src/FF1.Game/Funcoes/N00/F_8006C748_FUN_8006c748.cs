// PS1 0x8006C748  FUN_8006c748
// Traduzido de: referencia/GAME/8006C748_FUN_8006c748.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006C748)]
    public static void FUN_8006c748()
    {
        int iVar1;

        // DAT_80093fa4 lido com lh (2 bytes, com sinal); o shift é srav (aritmético, com o
        // deslocamento mascarado em 0x1f) e a escrita em DAT_80093fac é sh.
        iVar1 = GetRCnt(0xF2000001u);
        W16(0x80093FAC, (short)(iVar1 >> ((int)S16(0x80093FA4) & 0x1F)));
        return;
    }
}
