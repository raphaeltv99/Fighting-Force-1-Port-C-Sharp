// PS1 0x80056640  FUN_80056640
// Traduzido de: referencia/GAME/80056640_FUN_80056640.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056640)]
    public static int FUN_80056640()
    {
        int iVar1;
        int iVar2;

        iVar2 = S32(0x80093550) + 1;
        iVar1 = S32(0x80093550) * 0x40;
        W32(0x80093550, iVar2);
        if (0xF < iVar2)
        {
            W32(0x80093550, 0u);
        }
        return iVar1 + -0x7FF58638;
    }
}
