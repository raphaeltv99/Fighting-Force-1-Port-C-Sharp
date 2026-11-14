// PS1 0x8006E240  LoadClut
// Traduzido de: referencia/GAME/8006E240_LoadClut.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E240)]
    public static ushort LoadClut(uint param_1, uint param_2, uint param_3)
    {
        using var quadro = new Quadro(8);
        uint local_18 = quadro.Endereco;
        W16(local_18, param_2);
        W16(local_18 + 2, param_3);
        W16(local_18 + 4, 0x100);
        W16(local_18 + 6, 1);
        LoadImage(local_18, param_1);
        return (ushort)GetClut((int)param_2, param_3);
    }
}
