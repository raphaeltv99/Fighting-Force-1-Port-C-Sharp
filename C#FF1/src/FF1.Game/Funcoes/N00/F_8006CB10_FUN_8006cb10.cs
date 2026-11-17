// PS1 0x8006CB10  FUN_8006cb10
// Traduzido de: referencia/GAME/8006CB10_FUN_8006cb10.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006CB10)]
    public static int FUN_8006cb10()
    {
        int iVar1;

        // DAT_80093fa4 lido com lh; DAT_80093fa8 gravado com sh. O C devolve "(int)DAT_80093fa8"
        // (undefined2, sem sinal), então a leitura sem sinal é a do C. O assembly estende o sinal
        // no retorno (sll 16/sra 16), mas só diverge se DAT_80093fa4 & 0x1f for 0.
        StopRCnt(0xF2000001u);
        iVar1 = GetRCnt(0xF2000001u);
        W16(0x80093FA8, (short)(iVar1 >> ((int)S16(0x80093FA4) & 0x1F)));
        return (int)U16(0x80093FA8);
    }
}
