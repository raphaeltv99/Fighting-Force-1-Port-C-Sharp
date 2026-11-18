// PS1 0x80054A40  FUN_80054a40
// Traduzido de: referencia/GAME/80054A40_FUN_80054a40.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054A40)]
    public static void FUN_80054a40(int param_1)
    {
        uint puVar1;   // byte*

        puVar1 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x33u) || ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x35u)) && (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x3000u) == 0x3000u))
        {
            W8(0x800B43B4 + (uint)(param_1 * 0xF4), (U8(0x800B43B4 + (uint)(param_1 * 0xF4))) | 8);
        }
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            if (((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x1Cu) && (((puVar1 == 0x80082A08u) || (puVar1 == 0x80082E8Cu)) || ((puVar1 == 0x80083794u) || (puVar1 == 0x800849A4u))))
            {
                FUN_8004c4d8((int)(Enderecos.g_chars + (uint)(param_1 * 0x3D * 4)), (int)puVar1, 0x95);
            }
            else
            {
                FUN_800532b8(param_1);
            }
        }
        return;
    }
}
