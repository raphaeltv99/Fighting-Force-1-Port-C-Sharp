// PS1 0x8004F980  FUN_8004f980
// Traduzido de: referencia/GAME/8004F980_FUN_8004f980.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F980)]
    public static void FUN_8004f980(uint param_1, short param_2, short param_3)   // param_1: int*
    {
        W16(0x800927E8, (ushort)0x80);
        W16(0x800927DC, U16(0x8008D490));
        W16(0x800927DE, U16(0x8008D492));
        W32(0x800927B8, S32(0x8008D4A4));
        W32(0x800927BC, S32(0x8008D4A8));
        W32(0x800927C0, S32(0x8008D4AC));
        W16(0x800927E0, param_2 - U16(0x8008D490));
        W16(0x800927E2, param_3 - U16(0x8008D492));
        W32(0x800927C4, S32(param_1) - S32(0x8008D4A4));
        W32(0x800927C8, S32(param_1 + 1 * 4) - (S32(0x8008D4A8) + -0x600000));
        W32(0x800927CC, S32(param_1 + 2 * 4) - S32(0x8008D4AC));
        return;
    }
}
