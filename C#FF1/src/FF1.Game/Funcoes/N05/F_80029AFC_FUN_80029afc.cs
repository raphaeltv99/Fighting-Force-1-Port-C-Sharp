// PS1 0x80029AFC  FUN_80029afc
// Traduzido de: referencia/GAME/80029AFC_FUN_80029afc.c
// Golpe de projétil/varredura: para cada personagem com alvo, projeta o deslocamento
// no referencial do atacante (tabelas de seno 0x800802D0 / cosseno 0x800806D0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029AFC)]
    public static void FUN_80029afc(uint param_1, int param_2)
    {
        int slot = 0;
        // C: puVar8 = &g_chars; puVar8 = puVar8 + 0x3d (0xF4 bytes por personagem);
        // termina quando 7 < iVar9.
        do
        {
            uint s = 0x800B4318u + (uint)(slot * 0xF4);
            // C: *(short *)(puVar8 + 0xd) -> identificador em 0x800B434C.
            // C: puVar8[3] != 0x93 (índice 3 de palavra -> +0xC) e *(short *)(puVar8 + 0x14) == 0.
            if (S16(s + 0x34) != -1 && S16(s + 0x34) != 0x11 && 0 < S16(s + 0x42)
                && S32(s + 0xC) != 0x93 && S16(s + 0x50) == 0)
            {
                uint iVar3 = FUN_8001627c(S16(s + 0x2A), S16(s + 0x32),
                                          S16((uint)(param_2 + 6)), S16((uint)(param_2 + 0xE)));
                uint indiceBase = (iVar3 << 0x10) >> 0xF;
                // C: iVar7 = (seno[indice] * 0x10 + puVar8[10] >> 0x10) - *(short *)(param_2 + 6);
                int dx = ((S16(0x800802D0u + indiceBase) * 0x10 + S32(s + 0x28)) >> 0x10)
                         - S16((uint)(param_2 + 6));
                int dz = ((S32(s + 0x30) + S16(0x800806D0u + indiceBase) * -0x10) >> 0x10)
                         - S16((uint)(param_2 + 0xE));
                ushort uVar1 = U16((uint)(param_2 + 0x10));
                uint indice = (uint)(uVar1 >> 5) * 2;
                // C: iVar6 = iVar7 * (short)(&DAT_800806d0)[..] + iVar5 * (short)(&DAT_800802d0)[..] >> 0xf;
                int alvo = (dx * S16(0x800806D0u + indice) + dz * S16(0x800802D0u + indice)) >> 0xF;
                int desvio = (dz * S16(0x800806D0u + indice) - dx * S16(0x800802D0u + indice)) >> 0xF;
                if (-S16(param_1) < alvo && alvo < S16(param_1)
                    && -S16(param_1 + 2) < desvio && desvio < S16(param_1 + 2))
                {
                    uint uVar4;
                    if (unchecked((int)((iVar3 * 0x20u - uVar1) * 0x10000u)) < 1)
                    {
                        uVar4 = (uint)(S16((uint)(param_2 + 0x10)) - 0x4000);
                    }
                    else
                    {
                        uVar4 = (uint)((int)(short)uVar1 + 0x4000);
                    }
                    ushort uVar2 = (ushort)(uVar4 >> 5);
                    W16(s + 0x3E, uVar2);
                    W16(s + 0x38, uVar2);
                    if (S32(Enderecos.g_level) == 0x12)
                    {
                        W16(s + 0x38, 0);
                    }
                    W16(s + 0x38, U16(s + 0x38) & 0x7FF);
                    W8(s + 0x78, 0xFF); // C: *(undefined1 *)(puVar8 + 0x1e) = 0xff
                    W16(s + 0x4A, 0);
                    FUN_80017e30(slot);
                    FUN_8001f230(-1, (uint)slot, -100);
                    W8(s + 0x81, 0xFF);
                    FUN_80019f00(s, S32(0x800B3BE8u + (uint)(S16(s + 0x34) * 4)), 0x93);
                    char_hit_sfx(slot);
                    // C: &DAT_800ba210 + iVar9 * 0x7e (índice em palavras -> 0x1F8 bytes).
                    FUN_80011a50(S32(0x80081720u + (uint)(S16(s + 0x34) * 4)), s,
                                 unchecked((int)(0x800BA210u + (uint)(slot * 0x1F8))));
                    W32(0x80093D54u, 0);
                    FUN_8001b2c4(slot);
                    int b;
                    do
                    {
                        // C: puVar8[10] = puVar8[10] + (short)(&DAT_800802d0)[..] * -0x80;
                        W32(s + 0x28,
                            (uint)(S32(s + 0x28) - S16(0x800802D0u + (uint)(S16(s + 0x38) * 2)) * 0x80));
                        int pos = S16(0x800806D0u + (uint)(S16(s + 0x38) * 2)) * 0x80 + S32(s + 0x30);
                        W32(s + 0x30, (uint)pos);
                        uint ang = FUN_8001627c(S16(s + 0x2A), pos >> 0x10,
                                                S16((uint)(param_2 + 6)), S16((uint)(param_2 + 0xE)));
                        uint idx = (ang << 0x10) >> 0xF;
                        int dx2 = ((S16(0x800802D0u + idx) * 0x10 + S32(s + 0x28)) >> 0x10)
                                  - S16((uint)(param_2 + 6));
                        int dz2 = ((S32(s + 0x30) + S16(0x800806D0u + idx) * -0x10) >> 0x10)
                                  - S16((uint)(param_2 + 0xE));
                        uint ind = (uint)(U16((uint)(param_2 + 0x10)) >> 5) * 2;
                        int a = (dx2 * S16(0x800806D0u + ind) + dz2 * S16(0x800802D0u + ind)) >> 0xF;
                        b = (dz2 * S16(0x800806D0u + ind) - dx2 * S16(0x800802D0u + ind)) >> 0xF;
                        if (a < -S16(param_1))
                        {
                            return;
                        }
                        if (S16(param_1) < a)
                        {
                            return;
                        }
                        if (b < -S16(param_1 + 2))
                        {
                            return;
                        }
                    } while (b <= S16(param_1 + 2));
                    return;
                }
            }
            slot = slot + 1;
        } while (slot < 8);
        return;
    }
}
