// PS1 0x8003EFEC  FUN_8003efec
// Traduzido de: referencia/GAME/8003EFEC_FUN_8003efec.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003EFEC)]
    public static void FUN_8003efec()
    {
        int iVar1;
        int iVar2;

        iVar2 = 0;
        if (0 < S32(0x8009403C))
        {
            iVar1 = 0;
            do
            {
                if ((S32((uint)((unchecked((int)0x800B89F0u)) + iVar1))) == 0x30D)
                {
                    W16((uint)((unchecked((int)0x800B8A0Au)) + iVar1), (ushort)1);
                    FUN_80056670(0x6E, 0xFF, 0x1730);
                }
                iVar2 = iVar2 + 1;
                iVar1 = iVar1 + 0x24;
            } while (iVar2 < S32(0x8009403C));
        }
        return;
    }
}
