// PS1 0x80054988  FUN_80054988
// Traduzido de: referencia/GAME/80054988_FUN_80054988.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054988)]
    public static void FUN_80054988(int param_1)
    {
        uint puVar1;   // byte*

        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            puVar1 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
            if ((((puVar1 != 0x800849A4u) && (puVar1 != 0x80083794u)) && (puVar1 != 0x80082A08u)) && (puVar1 != 0x80082E8Cu))
            {
                W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) ^ 0x400);
            }
            FUN_800532b8(param_1);
        }
        return;
    }
}
