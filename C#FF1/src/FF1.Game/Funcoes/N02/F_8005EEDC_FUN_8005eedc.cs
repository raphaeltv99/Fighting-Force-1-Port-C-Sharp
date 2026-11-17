// PS1 0x8005EEDC  FUN_8005eedc
// Traduzido de: referencia/GAME/8005EEDC_FUN_8005eedc.c
// Zera os tres contadores de 16 bits e varre 0x00..0x100 em passos de 0x20 (slti 0x101).
// Globais: 0x80093E10, 0x80093E12 e 0x80093E14.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EEDC)]
    public static void FUN_8005eedc()
    {
        int iVar1;

        W16(0x80093E14, 0);
        W16(0x80093E12, 0);
        W16(0x80093E10, 0);
        iVar1 = 0;
        do
        {
            FUN_8005ee58(iVar1);
            iVar1 = iVar1 + 0x20;
        } while (iVar1 < 0x101);
        return;
    }
}
