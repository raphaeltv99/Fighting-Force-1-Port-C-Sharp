// PS1 0x8005F0D8  FUN_8005f0d8
// Traduzido de: referencia/GAME/8005F0D8_FUN_8005f0d8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F0D8)]
    public static void FUN_8005f0d8(uint param_1)   // param_1: uint*
    {
        uint uVar1;

        W32(Enderecos.g_attract_mode, 2u);
        W32(0x80093D0C, param_1);
        W32(param_1, 0u);
        do
        {
            uVar1 = rand();
            W32(U32(0x80093D0C) + 1 * 4, uVar1 & 0xFFFFu);
        } while ((U32(U32(0x80093D0C) + 1 * 4)) == 0u);
        srand(U32(U32(0x80093D0C) + 1 * 4));
        W32(0x80093D10, 1u);
        W32(0x80093D14, 1u);
        return;
    }
}
