// PS1 0x80010F94  FUN_80010f94
// Traduzido de: referencia/GAME/80010F94_FUN_80010f94.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80010F94)]
    public static void FUN_80010f94(int param_1, int param_2, int param_3)
    {
        uint psVar1;   // short*
        int iVar2;

        iVar2 = 3;
        psVar1 = U32(0x8008D494);
        do
        {
            iVar2 = iVar2 + -1;
            W16(psVar1, (short)(param_1 * S16(psVar1) >> 0xE));
            W16(psVar1 + 1 * 2, (short)(param_2 * S16(psVar1 + 1 * 2) >> 0xE));   // psVar1[1]
            W16(psVar1 + 2 * 2, (short)(param_3 * S16(psVar1 + 2 * 2) >> 0xE));
            psVar1 = psVar1 + 3 * 2;                                               // +3 elementos de 2 bytes
        } while (iVar2 != 0);
        return;
    }
}
