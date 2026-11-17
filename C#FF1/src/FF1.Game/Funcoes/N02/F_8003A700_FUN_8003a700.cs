// PS1 0x8003A700  FUN_8003a700
// Traduzido de: referencia/GAME/8003A700_FUN_8003a700.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003A700)]
    public static void FUN_8003a700(uint param_1)
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        W32(0x8008D4A8, S32(0x8008D4A8) >> 1);
        if (S32(0x80093DD0) < S32(0x800941C0))
        {
            W32(0x8009403C, 0x21u);
            W32(0x800B8D98, 0x350u);
            FUN_80047a40((int)param_1, -0x7FF47268, 1);
            if (S32(0x80093DD0) == 0xCA)
            {
                FUN_80031c50(0x37Cu, U32(0x800B8D9C), 0xFFC00000u, U32(0x800B8DA4));
                FUN_80031c50(0x25Bu, U32(0x800B8D9C), 0u, U32(0x800B8DA4));
                W32(0x800941A8, 8u);
                W32(0x80094190, 4u);
            }
            W32(0x800B8DBC, 0x352u);
            FUN_80047a40((int)param_1, -0x7FF47244, 2);
            W32(0x800B8DE0, 0x351u);
            FUN_80047a40((int)param_1, -0x7FF47220, 3);
            W32(0x800B8E04, 0x350u);
            FUN_80047a40((int)param_1, -0x7FF471FC, 4);
            if (S32(0x80093DD0) == 0x12A)
            {
                FUN_80031c50(0x37Cu, U32(0x800B8E08), 0xFFC00000u, U32(0x800B8E10));
                FUN_80031c50(0x25Bu, U32(0x800B8E08), 0u, U32(0x800B8E10));
                W32(0x800941A8, 8u);
                W32(0x80094190, 4u);
            }
            W32(0x800B8E28, 0x34Fu);
            FUN_80047a40((int)param_1, -0x7FF471D8, 5);
            if (S32(0x80093DD0) == 0xFE)
            {
                FUN_80031c50(0x37Cu, U32(0x800B8E2C), 0xFFC00000u, U32(0x800B8E34));
                FUN_80031c50(0x25Bu, U32(0x800B8E2C), 0u, U32(0x800B8E34));
                W32(0x800941A8, 8u);
                W32(0x80094190, 4u);
            }
            W32(0x800B8E4C, 0x34Eu);
            FUN_80047a40((int)param_1, -0x7FF471B4, 6);
            W32(0x800B8E70, 0x34Eu);
            FUN_80047a40((int)param_1, -0x7FF47190, 7);
        }
        return;
    }
}
