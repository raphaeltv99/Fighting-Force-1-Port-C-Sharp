// PS1 0x80033C44  FUN_80033c44
// Traduzido de: referencia/GAME/80033C44_FUN_80033c44.c
// Estado 0 em +0x54: FUN_80029944. Estado 1 com id 3 em +0x34: pega a posicao do slot por FUN_8001b9f4(4),
// toca o som 0x5F e emite a particula 0x361; depois 4x FUN_8003124c e 12x FUN_80031164 com o angulo +0x38.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033C44)]
    public static void FUN_80033c44(int param_1)
    {
        using var quadro = new Quadro(0x28);
        uint l30 = quadro.Endereco + 0x18;
        uint l2c = quadro.Endereco + 0x1C;
        uint l28 = quadro.Endereco + 0x20;
        uint s = 0x800B4318u + (uint)param_1 * 0xF4; // C: &DAT_800b436c/&DAT_800b434c com passo param_1 * 0x7a

        if (S16(s + 0x54u) == 0) // C: (&DAT_800b436c)[param_1 * 0x7a]
        {
            FUN_80029944(param_1);
        }
        else if (S16(s + 0x54u) == 1 && S16(s + 0x34u) == 3) // C: &DAT_800b434c -> +0x34
        {
            FUN_8001b9f4(param_1, 4, l30);
            int x = S32(l30);
            int y = S32(l2c);
            int z = S32(l28);
            FUN_80056670(0x5F, 0xFF, 0x1800);
            FUN_8001697c(0x361, x, y, z);
            short angulo = S16(s + 0x38u); // C: (&DAT_800b4350)[param_1 * 0x7a]
            int iVar2 = 0;
            do
            {
                FUN_8003124c(S8(s + 0x74u), (uint)x, (uint)y, (uint)z, angulo); // C: (&DAT_800b438c)[param_1 * 0xf4]
                iVar2++;
            } while (iVar2 < 4);
            iVar2 = 0;
            do
            {
                FUN_80031164(S8(s + 0x74u), (uint)x, (uint)y, (uint)z, angulo);
                iVar2++;
            } while (iVar2 < 0xC);
        }
    }
}
