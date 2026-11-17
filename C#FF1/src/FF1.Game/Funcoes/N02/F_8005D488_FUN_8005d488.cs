// PS1 0x8005D488  FUN_8005d488
// Traduzido de: referencia/GAME/8005D488_FUN_8005d488.c
// iVar1 = *(short *)(param_1+0x16) << 13; quando *param_1 == 0x25f sofre >> 1 aritmetico.
// FUN_80010f94 recebe a2 = iVar1 no MIPS (a2 carrega o valor e vai tambem em a0/a1); a versao
// portada declara 3 parametros e recebe iVar1 nos tres.
// Cor: ((*(short *)(param_1+0x16) * -8 + 0x40) * 0x10101) + 0x2c000000.
// Globais: 0x80081720 e 0x8008D4BC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D488)]
    public static void FUN_8005d488(uint param_1)   // param_1: int*
    {
        int iVar1;

        FUN_80010040();
        FUN_8005c740(param_1);
        iVar1 = (int)S16(param_1 + 0x16) << 0xD;
        if (S32(param_1) == 0x25F)
        {
            iVar1 >>= 1;
        }
        FUN_80010f94(iVar1, iVar1, iVar1);
        W32(0x8008D4BC, (uint)(((S16(param_1 + 0x16) * -8) + 0x40) * 0x10101 + 0x2C000000));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
