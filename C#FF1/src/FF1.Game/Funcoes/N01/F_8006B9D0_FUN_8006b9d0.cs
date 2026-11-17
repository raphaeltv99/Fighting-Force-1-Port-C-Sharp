// PS1 0x8006B9D0  FUN_8006b9d0
// Traduzido de: referencia/GAME/8006B9D0_FUN_8006b9d0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C passa 4 argumentos a FUN_8006b77c; a callee so declara 3 (a3=0x2000 nao e lido),
// por isso a chamada no C# tem 3 argumentos (mesmo caso de 0x800173B0).
// As quatro leituras 0x000E2F40..43 sao da area carregada do CD (lbu em 8006BA0C..8006BA24).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B9D0)]
    public static void FUN_8006b9d0()
    {
        uint iVar1;

        W8(0x80093CF0, (byte)0xFF);
        iVar1 = FUN_8006b77c(0, 0x80093C04u, 0xE2D40u);
        if (iVar1 == 0)
        {
            W8(0x80093CF0, (byte)0xFE);
        }
        else
        {
            W8(0x80093CF0, U8(0x000E2F40));
            W8(0x80093CF1, U8(0x000E2F41));
            W8(0x80093CF2, U8(0x000E2F42));
            W8(0x80093CF3, U8(0x000E2F43));
        }
        return;
    }
}
