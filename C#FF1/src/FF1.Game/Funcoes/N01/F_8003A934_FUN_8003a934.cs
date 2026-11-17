// PS1 0x8003A934  FUN_8003a934
// Traduzido de: referencia/GAME/8003A934_FUN_8003a934.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A934)]
    public static void FUN_8003a934(uint param_1)
    {
        if (-0xD00000 < S32(0x8008D4A8))
        {
            W32(0x8008D4A8, 0xFF300000u);
        }
        W32(0x8009403C, 4u);
        W32(0x800B89F0, 0x353u);
        FUN_80047a40((int)param_1, -0x7FF47610, 1);
        W32(0x800B8A14, 0x356u);
        FUN_80047a40((int)param_1, -0x7FF475EC, 2);
        W32(0x800B8A38, 0x356u);
        FUN_80047a40((int)param_1, -0x7FF475C8, 3);
        W32(0x800B8A5C, 0x355u);
        FUN_80047a40((int)param_1, -0x7FF475A4, 4);
        return;
    }
}
