// PS1 0x80064CAC  FUN_80064cac
// Traduzido de: referencia/GAME/80064CAC_FUN_80064cac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b0 (cursor da OT, +0x18 F4) e DAT_8008d4b4 (base passada direto à
// FUN_80011e40, sem +0x1ffc).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064CAC)]
    public static void FUN_80064cac()
    {
        int iVar1;

        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        W8((uint)(iVar1 + 4), (byte)0);
        W8((uint)(iVar1 + 5), (byte)0);
        W8((uint)(iVar1 + 6), (byte)0);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0xA0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0xA0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        W16((uint)(iVar1 + 0x12), (ushort)0xFF);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), (ushort)0xFF);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
