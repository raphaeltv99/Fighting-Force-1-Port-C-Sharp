// PS1 0x80057CA4  FUN_80057ca4
// Traduzido de: referencia/GAME/80057CA4_FUN_80057ca4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057CA4)]
    public static void FUN_80057ca4(int param_1)
    {
        uint puVar1;   // ushort*
        int iVar2;

        puVar1 = U32(U32(0x80081720 + (uint)(param_1 * 4)));
        iVar2 = 0;
        do
        {
            W16(puVar1, (ushort)0);
            W16(puVar1 + 1 * 2, (ushort)0);
            W16(puVar1 + 2 * 2, (ushort)0);
            iVar2 = iVar2 + 1;
            puVar1 = puVar1 + 4 * 2;
        } while (iVar2 < 0x12);
        return;
    }
}
