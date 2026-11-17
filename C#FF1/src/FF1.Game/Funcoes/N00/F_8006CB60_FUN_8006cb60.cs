// PS1 0x8006CB60  FUN_8006cb60
// Traduzido de: referencia/GAME/8006CB60_FUN_8006cb60.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006CB60)]
    public static int FUN_8006cb60()
    {
        int iVar1;

        // Igual a FUN_8006cb10 sem StopRCnt. O C devolve "(int)DAT_80093fa8" (undefined2, sem
        // sinal); o assembly estende o sinal (sll 16/sra 16), mas só diverge se DAT_80093fa4 & 0x1f
        // for 0.
        iVar1 = GetRCnt(0xF2000001u);
        W16(0x80093FA8, (short)(iVar1 >> ((int)S16(0x80093FA4) & 0x1F)));
        return (int)U16(0x80093FA8);
    }
}
