// PS1 0x80048964  FUN_80048964
// Traduzido de: referencia/GAME/80048964_FUN_80048964.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048964)]
    public static void FUN_80048964(int param_1)
    {
        uint puVar1;   // uint*
        int iVar2;

        puVar1 = 0x800BF238 + (uint)(param_1 * 0x108);
        iVar2 = 0x41;
        do
        {
            W32(puVar1, 0xFFFFFFFFu);
            iVar2 = iVar2 + -1;
            puVar1 = puVar1 + 1 * 4;
        } while (-1 < iVar2);
        return;
    }
}
