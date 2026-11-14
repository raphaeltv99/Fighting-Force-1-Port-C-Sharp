// PS1 0x8006F09C  GetGraphType
// Traduzido de: referencia/GAME/8006F09C_GetGraphType.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006F09C)]
    public static byte GetGraphType()
    {
        return U8(0x800872EC);
    }
}
