// PS1 0x8006B8DC  FUN_8006b8dc
// Traduzido de: referencia/GAME/8006B8DC_FUN_8006b8dc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B8DC)]
    public static uint FUN_8006b8dc()
    {
        int iVar1;

        // Handles em DAT_80093cc0, DAT_80093cc4, DAT_80093cc8 e DAT_80093ccc.
        do
        {
            iVar1 = TestEvent(U32(0x80093CC0));
            if (iVar1 == 1)
            {
                return 0u;
            }
            iVar1 = TestEvent(U32(0x80093CC4));
            if (iVar1 == 1)
            {
                return 1u;
            }
            iVar1 = TestEvent(U32(0x80093CC8));
            if (iVar1 == 1)
            {
                return 2u;
            }
            iVar1 = TestEvent(U32(0x80093CCC));
        } while (iVar1 != 1);
        return 3u;
    }
}
