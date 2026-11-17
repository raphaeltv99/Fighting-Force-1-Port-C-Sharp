// PS1 0x8001559C  FUN_8001559c
// Traduzido de: referencia/GAME/8001559C_FUN_8001559c.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001559C)]
    public static void FUN_8001559c()
    {
        FUN_8004799c(S32(0x80093DD0u));
        if (S32(Enderecos.g_level) == 0x1B)
        {
            FUN_8003a6ac((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x1C)
        {
            FUN_8003a700((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x1D)
        {
            FUN_8003a934((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x1E)
        {
            FUN_8003aa00((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x1F)
        {
            FUN_8003aa54((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x20)
        {
            FUN_8003ab18((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x21)
        {
            FUN_8003aed8(S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x22)
        {
            FUN_8003b5f0((uint)S32(0x80093DD0u));
        }
        if (S32(Enderecos.g_level) == 0x23)
        {
            FUN_8003b774(); // C: FUN_8003b774(DAT_80093dd0) — corpo de 8 bytes ignora o argumento
        }
        W32(0x80093DD0u, (uint)(S32(0x80093DD0u) + 1));
        return;
    }
}
