// PS1 0x8005D340  FUN_8005d340
// Traduzido de: referencia/GAME/8005D340_FUN_8005d340.c
// FUN_80010f94 recebe a2 = iVar1 no MIPS (lh a2,0x16(s0) seguido de sll a2,12, 0x8005D35C);
// como a versao portada declara 3 parametros, repassa-se iVar1 nos tres.
// Cor: ((*(short *)(param_1+0x16) * -2 + 0x40) * 0x10101) + 0x2c000000.
// Globais: 0x80082088 e 0x8008D4BC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D340)]
    public static void FUN_8005d340(uint param_1)   // param_1: int*
    {
        int iVar1;

        FUN_80010040();
        FUN_8005c740(param_1);
        iVar1 = (int)S16(param_1 + 0x16) << 0xC;
        FUN_80010f94(iVar1, iVar1, iVar1);
        W32(0x8008D4BC, (uint)(((S16(param_1 + 0x16) * -2) + 0x40) * 0x10101 + 0x2C000000));
        FUN_80010b18(U32(0x80082088), 0u, 0);
        FUN_80010028();
        return;
    }
}
