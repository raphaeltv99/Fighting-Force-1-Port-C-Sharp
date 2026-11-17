// PS1 0x80065918  FUN_80065918
// Traduzido de: referencia/GAME/80065918_FUN_80065918.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// 0x8008D4D0 lido com lhu (2 bytes); soma em 16 bits gravada em 0x12/0x16.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80065918)]
    public static void FUN_80065918()
    {
        int iVar1;
        ushort sVar2;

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
        sVar2 = (ushort)(U16(0x8008D4D0) + 0x14);
        W16((uint)(iVar1 + 0x12), sVar2);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), sVar2);
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
