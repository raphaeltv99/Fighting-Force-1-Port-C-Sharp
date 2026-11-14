// PS1 0x80011E40  FUN_80011e40
// Traduzido de: referencia/GAME/80011E40_FUN_80011e40.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011E40)]
    public static void FUN_80011e40(uint param_1, uint param_2)   // param_1, param_2: uint*
    {
        sbyte cVar1;
        uint uVar2;

        cVar1 = S8(param_2 + 3);                          // *(char *)((int)param_2 + 3)
        uVar2 = U32(param_1);
        W32(param_1, param_2);
        W32(param_2, uVar2 | (uint)((int)cVar1 << 0x18));
        return;
    }
}
