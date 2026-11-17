// PS1 0x8005D3D8  FUN_8005d3d8
// Traduzido de: referencia/GAME/8005D3D8_FUN_8005d3d8.c
// FUN_80010f94 recebe a2 = iVar1 no MIPS (lh a2,0x16(s0) seguido de sll a2,12, 0x8005D3F4);
// a versao portada declara 3 parametros e recebe iVar1 nos tres.
// Cor: ((*(short *)(param_1+0x16) * -4 + 0x40) * 0x10101) + 0x2c000000.
// Terceiro argumento de FUN_80010b18: (*param_1 != 0x25c) << 13 (xori/sltu/sll).
// Globais: 0x80081720 e 0x8008D4BC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005D3D8)]
    public static void FUN_8005d3d8(uint param_1)   // param_1: int*
    {
        int iVar1;

        FUN_80010040();
        FUN_8005c740(param_1);
        iVar1 = (int)S16(param_1 + 0x16) << 0xC;
        FUN_80010f94(iVar1, iVar1, iVar1);
        W32(0x8008D4BC, (uint)(((S16(param_1 + 0x16) * -4) + 0x40) * 0x10101 + 0x2C000000));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u,
            (S32(param_1) != 0x25C ? 1 : 0) << 0xD);
        FUN_80010028();
        return;
    }
}
