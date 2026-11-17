// PS1 0x8005EF30  FUN_8005ef30
// Traduzido de: referencia/GAME/8005EF30_FUN_8005ef30.c
// Varre 0x100..0x20 em passos de -0x20 (bgtz) e depois zera os tres contadores de 16 bits.
// Globais: 0x80093E10, 0x80093E12 e 0x80093E14.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EF30)]
    public static void FUN_8005ef30()
    {
        int iVar1;

        iVar1 = 0x100;
        do
        {
            FUN_8005ee58(iVar1);
            iVar1 = iVar1 + -0x20;
        } while (0 < iVar1);
        W16(0x80093E14, 0);
        W16(0x80093E12, 0);
        W16(0x80093E10, 0);
        return;
    }
}
