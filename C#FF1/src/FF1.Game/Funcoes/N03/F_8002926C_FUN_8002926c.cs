// PS1 0x8002926C  FUN_8002926c
// Trazido de: referencia/GAME/8002926C_FUN_8002926c.c
// Mesma restauracao de camera de 0x80029090/0x80029110, sem o ajuste de angulo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002926C)]
    public static void FUN_8002926c()
    {
        FUN_80027d68((int)U32(0x800B4528), (int)U32(0x800B4530));
        FUN_800474b8();
        return;
    }
}
