// PS1 0x8003B5F0  FUN_8003b5f0
// Traduzido de: referencia/GAME/8003B5F0_FUN_8003b5f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003B5F0)]
    public static void FUN_8003b5f0(uint param_1)
    {
        if (S32(0x80093DD0) < 0x12C)
        {
            W32(0x8009403C, 7u);
            W32(0x800B8A14, 0x356u);
            FUN_80047a40((int)param_1, -0x7FF475EC, 1);
            W32(0x800B8A38, 0x356u);
            FUN_80047a40((int)param_1, -0x7FF475C8, 2);
            W32(0x800B8A5C, 0x1C4u);
            FUN_80047a40((int)param_1, -0x7FF475A4, 3);
            W32(0x800B8A80, 0x1C4u);
            FUN_80047a40((int)param_1, -0x7FF47580, 4);
            W32(0x800B8AA4, 0x1C4u);
            FUN_80047a40((int)param_1, -0x7FF4755C, 5);
            W32(0x800B8AC8, 0x1C4u);
            FUN_80047a40((int)param_1, -0x7FF47538, 6);
        }
        else
        {
            W32(0x80094348, S32(0x80094364));
            FUN_8004799c(S32(0x80093DD0) + -0x12C);
            W32(0x8009403C, 2u);
            memset(0x800B89F0u, 0, 0x48);
            W32(0x800B89F0, 0x1C1u);
            W32(0x800B89F4, 0u);
            W32(0x800B89FC, 0u);
            W32(0x800B8A14, 0x1C5u);
            W32(0x800B8A18, 0xF00000u);
            W32(0x800B8A1C, 0x280000u);
            W32(0x800B8A20, 0u);
            W16(0x800B8A24, (ushort)0x2000);
        }
        return;
    }
}
