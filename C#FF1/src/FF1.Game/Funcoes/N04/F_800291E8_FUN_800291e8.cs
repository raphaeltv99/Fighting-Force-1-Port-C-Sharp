// PS1 0x800291E8  FUN_800291e8
// Traduzido de: referencia/GAME/800291E8_FUN_800291e8.c
// Camera simples: angulo 0x8009419C de 0x4800000 - 0x80094004, FUN_80028c08 e, com 0x80094198 < 1,
// atualiza a matriz; 0x80094668 nunca abaixo de -0xB400000.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800291E8)]
    public static void FUN_800291e8()
    {
        W16(0x8009419Cu, unchecked((ushort)(short)(unchecked(0x4800000 - S32(0x80094004u)) >> 0xD)));
        FUN_80028c08();
        if (S32(0x80094198u) < 1)
        {
            FUN_800476e8();
        }
        if (S32(0x80094668u) < -0xB400000)
        {
            W32(0x80094668u, unchecked((uint)-0xB400000));
        }
        FUN_800474b8();
    }
}
