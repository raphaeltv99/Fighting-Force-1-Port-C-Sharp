// PS1 0x8001ED1C  FUN_8001ed1c
// Traduzido de: referencia/GAME/8001ED1C_FUN_8001ed1c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001ED1C)]
    public static void FUN_8001ed1c()
    {
        uint piVar1;   // int*
        int iVar2;

        piVar1 = Enderecos.g_weapons;
        iVar2 = 0;
        do
        {
            if (S32(piVar1) != -1)
            {
                if ((U32(0x800BBF78 + (uint)(S32(piVar1) * 4))) == 0u)
                {
                    FUN_8002ba48(piVar1);
                }
                else
                {
                    Despacho.Chamar(U32(0x800BBF78 + (uint)(S32(piVar1) * 4)), piVar1);
                }
            }
            iVar2 = iVar2 + 1;
            piVar1 = piVar1 + 9 * 4;
        } while (iVar2 < 0x40);
        return;
    }
}
