// PS1 0x8006E2A8  LoadClut2
// Traduzido de: referencia/GAME/8006E2A8_LoadClut2.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E2A8)]
    public static ushort LoadClut2(uint param_1, uint param_2, uint param_3)
    {
        using var quadro = new Quadro(8);
        uint local_18 = quadro.Endereco;
        W16(local_18, param_2);
        W16(local_18 + 2, param_3);
        W16(local_18 + 4, 0x10);
        W16(local_18 + 6, 1);
        LoadImage(local_18, param_1);
        return (ushort)GetClut((int)param_2, param_3);
    }
}
