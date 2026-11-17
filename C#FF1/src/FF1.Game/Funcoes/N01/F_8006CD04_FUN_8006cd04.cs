// PS1 0x8006CD04  FUN_8006cd04
// Traduzido de: referencia/GAME/8006CD04_FUN_8006cd04.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006CD04)]
    public static uint FUN_8006cd04()
    {
        short sVar1;
        uint uVar2;

        VSync(0);
        FUN_8006c784(0);
        FUN_8006cae0();
        VSync(0);
        sVar1 = (short)FUN_8006cb10();
        uVar2 = 1;
        if (0x11e < sVar1)
        {
            uVar2 = 2;
        }
        return uVar2;
    }
}
