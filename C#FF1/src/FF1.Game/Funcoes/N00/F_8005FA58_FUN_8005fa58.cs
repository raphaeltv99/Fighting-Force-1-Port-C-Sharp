// PS1 0x8005FA58  FUN_8005fa58
// Traduzido de: referencia/GAME/8005FA58_FUN_8005fa58.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005FA58)]
    public static void FUN_8005fa58(int param_1, uint param_2)
    {
// Assembly: base 0x80094100 é char*; deslocamento em bytes (escala 1).
        if ((param_2 & 0x400u) != 0u)
        {
            W8(0x80094100 + (uint)(((int)((sbyte)(U8(0x80093D7C + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6))))) + (param_1 * 6)), (byte)1);
        }
        if ((param_2 & 0x800u) != 0u)
        {
            W8(0x80094100 + (uint)(((int)((sbyte)(U8(0x80093D7D + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6))))) + (param_1 * 6)), (byte)1);
        }
        return;
    }
}
