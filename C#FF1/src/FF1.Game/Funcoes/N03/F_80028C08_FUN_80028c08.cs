// PS1 0x80028C08  FUN_80028c08
// Trazido de: referencia/GAME/80028C08_FUN_80028c08.c
// g_weapons = 0x8009A3C8 (lui s0,0x800a; addiu s0,s0,-23608 em 80028C44). Cada arma tem 9 palavras:
// o C faz piVar2 + 9 (int*) e o assembly addiu s0,s0,36 por iteracao. O C le os campos por
// (int)piVar2 + 6 e + 0xe, que sao DAT_8009A3CE (0x8009A3C8 + 6) e DAT_8009A3D6 (0x8009A3C8 + 0xe)
// (lh 0x6(s0)/0xe(s0) em 80028C60/80028C64). DAT_80094004._2_2_/DAT_80094008._2_2_ sao os lh
// 0x4006/0x400a.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028C08)]
    public static void FUN_80028c08()
    {
        int iVar1;
        uint piVar2;
        int iVar3;

        if (0 < S32(0x80094198))
        {
            W32(0x80094198, (uint)(S32(0x80094198) - 1));
        }
        iVar3 = 0;
        piVar2 = 0x8009A3C8u;
        do
        {
            if (((S32(piVar2) == 0x1CC) || (S32(piVar2) == 0x1CE)) &&
                ((iVar1 = FUN_800163f4((int)S16(piVar2 + 6), (int)S16(piVar2 + 0xE),
                                       (int)S16(0x80094004 + 2), (int)S16(0x80094008 + 2))) < 0x7FFF))
            {
                W32(0x80094198, 0x3Cu);
                W32(0x8008E50C, (uint)iVar3);
            }
            iVar3 = iVar3 + 1;
            piVar2 = piVar2 + 9 * 4;
        } while (iVar3 < 0x40);
        if (0 < S32(0x80094198))
        {
            FUN_80027db4(S32(0x8009A3CC + (uint)(S32(0x8008E50C) * 9 * 4)),
                         S32(0x8009A3D4 + (uint)(S32(0x8008E50C) * 9 * 4)));
        }
        return;
    }
}
