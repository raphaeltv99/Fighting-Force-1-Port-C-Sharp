// PS1 0x8003AA54  FUN_8003aa54
// Traduzido de: referencia/GAME/8003AA54_FUN_8003aa54.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003AA54)]
    public static void FUN_8003aa54(uint param_1)
    {
        W32(0x8009403C, 6u);
        W32(0x800B8A14, 0x354u);
        FUN_80047a40((int)param_1, -0x7FF475EC, 1);
        W32(0x800B8A38, 0x356u);
        FUN_80047a40((int)param_1, -0x7FF475C8, 2);
        W32(0x800B8A5C, 0x356u);
        FUN_80047a40((int)param_1, -0x7FF475A4, 3);
        W32(0x800B8A80, 0x355u);
        FUN_80047a40((int)param_1, -0x7FF47580, 4);
        W32(0x800B8AA4, 0x356u);
        FUN_80047a40((int)param_1, -0x7FF4755C, 5);
        return;
    }
}
