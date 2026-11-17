// PS1 0x80063E50  FUN_80063e50
// Traduzido de: referencia/GAME/80063E50_FUN_80063e50.c
// Um POLY_F4 semitransparente preto (0x18 bytes) cobrindo a tela inteira (0x140 x 0x100) na OT.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063E50)]
    public static void FUN_80063e50()
    {
        int iVar1;

        FUN_80067284();
        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x18));
        SetPolyF4((uint)iVar1);
        SetSemiTrans((uint)iVar1, 1);
        W8((uint)(iVar1 + 4), 0);
        W8((uint)(iVar1 + 5), 0);
        W8((uint)(iVar1 + 6), 0);
        W16((uint)(iVar1 + 8), 0);
        W16((uint)(iVar1 + 0xA), 0);
        W16((uint)(iVar1 + 0xC), 0x140);
        W16((uint)(iVar1 + 0xE), 0);
        W16((uint)(iVar1 + 0x10), 0);
        W16((uint)(iVar1 + 0x12), 0x100);
        W16((uint)(iVar1 + 0x14), 0x140);
        W16((uint)(iVar1 + 0x16), 0x100);
        FUN_80011e40(U32(0x8008D4B4u), (uint)iVar1);
        FUN_80067358();
        return;
    }
}
