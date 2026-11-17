// PS1 0x800673BC  FUN_800673bc
// Traduzido de: referencia/GAME/800673BC_FUN_800673bc.c
// Dois sprites com tpage 0x7fc0 (144 x 0xff e 0x40 x 0x100) mais dois DrawMode.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800673BC)]
    public static void FUN_800673bc()
    {
        int iVar1;

        FUN_80067284();
        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x14));
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), 0x7FC0);
        W8((uint)(iVar1 + 0xC), 0);
        W8((uint)(iVar1 + 0xD), 0);
        W16((uint)(iVar1 + 0x10), 0x100);
        W16((uint)(iVar1 + 0x12), 0xFF);
        W16((uint)(iVar1 + 8), 0);
        W16((uint)(iVar1 + 0xA), 0xFFF8);
        SetShadeTex((uint)iVar1, 1);
        FUN_80011e40(U32(0x8008D4B4u), (uint)iVar1);

        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0xC));
        SetDrawMode((uint)iVar1, 1, 0, 0x8A, 0);
        FUN_80011e40(U32(0x8008D4B4u), (uint)iVar1);

        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x14));
        SetSprt((uint)iVar1);
        W16((uint)(iVar1 + 0xE), 0x7FC0);
        W8((uint)(iVar1 + 0xC), 0);
        W8((uint)(iVar1 + 0xD), 0);
        W16((uint)(iVar1 + 0x10), 0x40);
        W16((uint)(iVar1 + 0x12), 0x100);
        W16((uint)(iVar1 + 8), 0x100);
        W16((uint)(iVar1 + 0xA), 0xFFF8);
        SetShadeTex((uint)iVar1, 1);
        FUN_80011e40(U32(0x8008D4B4u) + 4, (uint)iVar1);

        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0xC));
        SetDrawMode((uint)iVar1, 1, 0, 0x8C, 0);
        FUN_80011e40(U32(0x8008D4B4u) + 4, (uint)iVar1);
        FUN_80067358();
        return;
    }
}
