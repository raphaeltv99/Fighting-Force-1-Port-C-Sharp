// PS1 0x80058238  FUN_80058238
// Traduzido de: referencia/GAME/80058238_FUN_80058238.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058238)]
    public static void FUN_80058238()
    {
        int iVar1;

        if ((S8(0x80093DDA) != 0) || (((sbyte)U32(0x80093DDC)) != 0))
        {
            W32(0x80093DDC, U32(0x80093DDC) + 2u);
            iVar1 = (int)((((U32(0x80093DDC) * 2u) + 0x80u) & 0xFFu) - 0x80u);
            if (0 < iVar1)
            {
                iVar1 = -iVar1;
            }
            FUN_80011ccc(0, iVar1, iVar1);
            W16(0x80093E10, (ushort)0);
            W16(0x80093E12, (ushort)iVar1);
            W16(0x80093E14, U16(0x80093E12));
        }
        return;
    }
}
