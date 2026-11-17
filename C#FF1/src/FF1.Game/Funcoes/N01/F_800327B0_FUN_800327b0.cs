// PS1 0x800327B0  FUN_800327b0
// Traduzido de: referencia/GAME/800327B0_FUN_800327b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800327B0)]
    public static void FUN_800327b0()
    {
        int iVar1;

        iVar1 = S32(0x80093DD0) + -0x10E;
        if (iVar1 < 0)
        {
            iVar1 = 0;
        }
        else
        {
            if (0x80 < iVar1)
            {
                iVar1 = 0x80;
            }
            iVar1 = iVar1 << 7;
        }
        FUN_80010f94(0x4000, 0x4000, iVar1);
        FUN_80010b18((uint)S32(0x800821B8), 0u, 0);
        return;
    }
}
