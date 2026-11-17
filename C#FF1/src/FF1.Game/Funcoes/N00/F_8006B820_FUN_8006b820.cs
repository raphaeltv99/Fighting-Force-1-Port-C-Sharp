// PS1 0x8006B820  FUN_8006b820
// Traduzido de: referencia/GAME/8006B820_FUN_8006b820.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B820)]
    public static uint FUN_8006b820()
    {
        int iVar1;

        // Handles em DAT_80093cb0, DAT_80093cb4, DAT_80093cb8 e DAT_80093cbc.
        do
        {
            iVar1 = TestEvent(U32(0x80093CB0));
            if (iVar1 == 1)
            {
                return 0u;
            }
            iVar1 = TestEvent(U32(0x80093CB4));
            if (iVar1 == 1)
            {
                return 1u;
            }
            iVar1 = TestEvent(U32(0x80093CB8));
            if (iVar1 == 1)
            {
                return 2u;
            }
            iVar1 = TestEvent(U32(0x80093CBC));
        } while (iVar1 != 1);
        return 3u;
    }
}
