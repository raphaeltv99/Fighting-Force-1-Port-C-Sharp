// PS1 0x8007675C  GetVideoMode
// Traduzido de: referencia/GAME/8007675C_GetVideoMode.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8007675C)]
    public static uint GetVideoMode()
    {
        return U32(0x8008CB18);
    }
}
