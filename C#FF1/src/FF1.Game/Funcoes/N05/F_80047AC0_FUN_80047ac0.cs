// PS1 0x80047AC0  FUN_80047ac0
// Traduzido de: referencia/GAME/80047AC0_FUN_80047ac0.c
// Casamento de golpe entre dois slots: exige cada um dentro do cone de 0x2000 do outro (angulo +0x38 x -0x20),
// gravidade < 0x100, estado +0x42 != 0 e +0x78 == -1. Se FUN_8004c9b0 devolver 0x45/0x52/0x67/0x71/0x6C,
// marca +0x78/+0x79 em param_2 e +0x7A em param_1, toca a voz e dispara FUN_800237cc (slot < 2) ou
// FUN_8004c4d8 nos dois lados (0xA6 e 0xAB), devolvendo 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047AC0)]
    public static int FUN_80047ac0(int param_1, int param_2)
    {
        if (param_2 != -1)
        {
            uint s1 = 0x800B4318u + (uint)param_1 * 0xF4; // C: &g_chars + param_1 * 0x3d
            uint s0 = 0x800B4318u + (uint)param_2 * 0xF4; // C: puVar5
            int id1 = S16(s1 + 0x34u);                    // C: (&DAT_800b434c)[param_1 * 0x7a]
            uint uVar7 = U32(0x800B3BE8u + unchecked((uint)(id1 * 4)));
            short sVar1 = unchecked((short)FUN_8001614c( // C: x1,z1 = *(short*)((int)&DAT_800b4340 + iVar2 + 2), (int)&DAT_800b4348 + iVar2 + 2
                                        S16(s1 + 0x2Au), S16(s1 + 0x32u),
                                        S16(s0 + 0x2Au), S16(s0 + 0x32u)));
            if (unchecked((ushort)(sVar1 + U16(s1 + 0x38u) * -0x20 + 0x1000)) > 0x2000) // C: (&DAT_800b4350)[param_1 * 0x7a]
            {
                return 0;
            }
            sVar1 = unchecked((short)FUN_8001614c(
                        S16(s0 + 0x2Au), S16(s0 + 0x32u),
                        S16(s1 + 0x2Au), S16(s1 + 0x32u)));
            if (unchecked((ushort)(sVar1 + U16(s0 + 0x38u) * -0x20 + 0x1000)) > 0x2000)
            {
                return 0;
            }
            if (0x100 < S32(0x800941A0u))
            {
                return 0;
            }
            if (S16(s0 + 0x42u) == 0) // C: (&DAT_800b435a)[param_2 * 0x7a]
            {
                return 0;
            }
            if (S8(s0 + 0x78u) != -1) // C: (&DAT_800b4390)[iVar3]
            {
                return 0;
            }
            int iVar4 = FUN_8004c9b0(unchecked((int)s0));
            if (iVar4 == 0x45 || iVar4 == 0x52 || iVar4 == 0x67 || iVar4 == 0x71 || iVar4 == 0x6C)
            {
                W8(s0 + 0x78u, (byte)param_1); // C: (&DAT_800b4390)[iVar3] = (char)param_1
                W8(s0 + 0x79u, 0);             // C: (&DAT_800b4391)[iVar3]
                W8(s1 + 0x7Au, (byte)param_2); // C: (&DAT_800b4392)[iVar2] = (char)param_2
                W8(s0 + 0x7Bu, 0x7F);          // C: (&DAT_800b4393)[iVar3] = 0x7f
                FUN_800292f8(param_1);
                int id2 = S16(s0 + 0x34u);
                uint uVar6 = U32(0x800B3BE8u + unchecked((uint)(id2 * 4)));
                if (param_1 < 2)
                {
                    FUN_800237cc(unchecked((int)s1), uVar7, 0xA6);
                }
                else
                {
                    FUN_8004c4d8(unchecked((int)s1), unchecked((int)uVar7), 0xA6);
                }
                if (1 < param_2)
                {
                    FUN_8004c4d8(unchecked((int)s0), unchecked((int)uVar6), 0xAB);
                    return 1;
                }
                FUN_800237cc(unchecked((int)s0), uVar6, 0xAB);
                return 1;
            }
        }
        return 0;
    }
}
