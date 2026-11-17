// PS1 0x8001EF68  FUN_8001ef68
// Traduzido de: referencia/GAME/8001EF68_FUN_8001ef68.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001EF68)]
    public static void FUN_8001ef68()
    {
        uint piVar1;   // int*
        int iVar2;

        piVar1 = 0x8009D1D0u;
        iVar2 = 0;
        do
        {
            if (S32(piVar1) != -1)
            {
                if ((U32(0x80098270 + (uint)(S32(piVar1) * 4))) == 0u)
                {
                    FUN_8005c66c(piVar1);
                }
                else
                {
                    Despacho.Chamar(U32(0x80098270 + (uint)(S32(piVar1) * 4)), piVar1);
                }
            }
            iVar2 = iVar2 + 1;
            piVar1 = piVar1 + 9 * 4;
        } while (iVar2 < 0x80);
        return;
    }
}
