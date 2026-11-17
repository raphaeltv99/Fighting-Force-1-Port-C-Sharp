// PS1 0x80064C1C  FUN_80064c1c
// Traduzido de: referencia/GAME/80064C1C_FUN_80064c1c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b0 (cursor da OT, +0x18 F4), DAT_8008d4b4 (base passada direto à
// FUN_80011e40) e DAT_8008d4d0, lido como meia-palavra (lhu em 80064C70), por isso U16.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064C1C)]
    public static void FUN_80064c1c()
    {
        int iVar1;
        short sVar2;

iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        W8((uint)(iVar1 + 4), (byte)0);
        W8((uint)(iVar1 + 5), (byte)0);
        W8((uint)(iVar1 + 6), (byte)0);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        sVar2 = (short)(U16(0x8008D4D0) + 0x14);
        W16((uint)(iVar1 + 0x12), sVar2);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), sVar2);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
