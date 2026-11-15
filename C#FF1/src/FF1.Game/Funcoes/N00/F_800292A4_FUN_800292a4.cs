// PS1 0x800292A4  FUN_800292a4
// Traduzido de: referencia/GAME/800292A4_FUN_800292a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800292A4)]
    public static void FUN_800292a4(int param_1)
    {
        int iVar1;
        uint puVar2;   // ushort*

        puVar2 = 0x8009EC70u;
        iVar1 = 0;
        if (0 < S32(0x8009479C))
        {
            do
            {
                if (S32(puVar2 + 10 * 2) == param_1)
                {
                    break;
                }
                iVar1 = iVar1 + 1;
                puVar2 = puVar2 + 12 * 2;
            } while (iVar1 < S32(0x8009479C));
        }
        W16(puVar2 + 6 * 2, (ushort)0);
        return;
    }
}
