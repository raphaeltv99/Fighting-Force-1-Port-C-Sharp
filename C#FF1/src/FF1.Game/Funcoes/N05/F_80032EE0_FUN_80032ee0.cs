// PS1 0x80032EE0  FUN_80032ee0
// Traduzido de: referencia/GAME/80032EE0_FUN_80032ee0.c
// Som do personagem (FUN_80029854) e efeito de particula 0x25F na posicao X/Z do slot (0xF4 bytes cada).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032EE0)]
    public static void FUN_80032ee0(int param_1)
    {
        uint s = 0x800B4318u + (uint)param_1 * 0xF4; // C: &DAT_800b4340 + param_1 * 0x3d (palavras) -> base 0x800B4318
        FUN_80029854(param_1);
        FUN_80031c50(0x25Fu, U32(s + 0x28), 0, U32(s + 0x30)); // C: (&DAT_800b4340)[param_1*0x3d], 0, (&DAT_800b4348)[param_1*0x3d]
    }
}
