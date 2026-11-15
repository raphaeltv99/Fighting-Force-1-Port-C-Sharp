// PS1 0x8001EDB8  FUN_8001edb8
// Traduzido de: referencia/GAME/8001EDB8_FUN_8001edb8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001EDB8)]
    public static void FUN_8001edb8()
    {
        uint piVar1;   // int*
        int iVar2;

        piVar1 = 0x8009D1D0u;
        iVar2 = 0;
        do
        {
            if ((S32(piVar1) != -1) && ((U32(0x800BE5E0 + (uint)(S32(piVar1) * 4))) != 0u))
            {
                Despacho.Chamar(U32(0x800BE5E0 + (uint)(S32(piVar1) * 4)), piVar1);
            }
            iVar2 = iVar2 + 1;
            piVar1 = piVar1 + 9 * 4;
        } while (iVar2 < 0x80);
        return;
    }
}
