// PS1 0x800667B8  FUN_800667b8
// Traduzido de: referencia/GAME/800667B8_FUN_800667b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Retangulo G4 320x128 com gradientes fixos; cursor OT +0x24; FUN_80011e40 sem +0x1FFC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800667B8)]
    public static void FUN_800667b8()
    {
        int iVar1;

        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
        SetPolyG4((uint)iVar1);
        W8((uint)(iVar1 + 4), (byte)0);
        W8((uint)(iVar1 + 5), (byte)0);
        W8((uint)(iVar1 + 6), (byte)0x20);
        W8((uint)(iVar1 + 0xC), (byte)0);
        W8((uint)(iVar1 + 0xD), (byte)0);
        W8((uint)(iVar1 + 0xE), (byte)0x20);
        W8((uint)(iVar1 + 0x14), (byte)0x40);
        W8((uint)(iVar1 + 0x15), (byte)0x20);
        W8((uint)(iVar1 + 0x16), (byte)0x10);
        W8((uint)(iVar1 + 0x1C), (byte)0x40);
        W8((uint)(iVar1 + 0x1D), (byte)0x20);
        W8((uint)(iVar1 + 0x1E), (byte)0x10);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0x140);
        W16((uint)(iVar1 + 0x12), (ushort)0);
        W16((uint)(iVar1 + 0x18), (ushort)0);
        W16((uint)(iVar1 + 0x1A), (ushort)0x80);
        W16((uint)(iVar1 + 0x20), (ushort)0x140);
        W16((uint)(iVar1 + 0x22), (ushort)0x80);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
