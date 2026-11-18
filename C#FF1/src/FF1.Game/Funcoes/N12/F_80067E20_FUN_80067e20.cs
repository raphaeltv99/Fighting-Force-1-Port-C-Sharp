// PS1 0x80067E20  FUN_80067e20
// Traduzido de: referencia/GAME/80067E20_FUN_80067e20.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067E20)]
    public static void FUN_80067e20()
    {
        int iVar1;
        int iVar2;
        int iVar3;

        FUN_80067d3c();
        if (S32(0x80093BA4) == 0)
        {
            FUN_80067284();
            iVar1 = S32(0x8008D4B0);
            iVar2 = (int)((short)(U16(0x8009ACC8 + (uint)(S16(0x800AF4AE) * 2))));
            iVar3 = iVar2 * 0xC;
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar1);
            W8((uint)(iVar1 + 0xC), U8(0x800A8768 + (uint)iVar3));
            W8((uint)(iVar1 + 0xD), U8(0x800A8769 + (uint)iVar3));
            W16((uint)(iVar1 + 0x10), (ushort)0x80);
            W16((uint)(iVar1 + 0x12), (ushort)0xFF);
            W16((uint)(iVar1 + 8), (ushort)0);
            W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
            W8((uint)(iVar1 + 4), (byte)0x20);
            W8((uint)(iVar1 + 5), (byte)0x20);
            W8((uint)(iVar1 + 6), (byte)0x20);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 4), (uint)iVar1);
            FUN_80066a44((uint)((int)((short)(U16(0x800A876E + (uint)((iVar2 * 6) * 2))))), 1);
            iVar1 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar1);
            W8((uint)(iVar1 + 0xC), U8(0x800A8774 + (uint)iVar3));
            W8((uint)(iVar1 + 0xD), U8(0x800A8775 + (uint)iVar3));
            W16((uint)(iVar1 + 0x10), (ushort)0x80);
            W16((uint)(iVar1 + 0x12), (ushort)0xFF);
            W16((uint)(iVar1 + 8), (ushort)0x80);
            W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
            W8((uint)(iVar1 + 4), (byte)0x20);
            W8((uint)(iVar1 + 5), (byte)0x20);
            W8((uint)(iVar1 + 6), (byte)0x20);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 4), (uint)iVar1);
            FUN_80066a44((uint)((int)((short)(U16(0x800A877A + (uint)((iVar2 * 6) * 2))))), 1);
            iVar1 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
            SetSprt((uint)iVar1);
            W8((uint)(iVar1 + 0xC), U8(0x800A8780 + (uint)iVar3));
            W8((uint)(iVar1 + 0xD), U8(0x800A8781 + (uint)iVar3));
            W16((uint)(iVar1 + 0x10), (ushort)0x40);
            W16((uint)(iVar1 + 0x12), (ushort)0xFF);
            W16((uint)(iVar1 + 8), (ushort)0x100);
            W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
            W8((uint)(iVar1 + 4), (byte)0x20);
            W8((uint)(iVar1 + 5), (byte)0x20);
            W8((uint)(iVar1 + 6), (byte)0x20);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 4), (uint)iVar1);
            FUN_80066a44((uint)((int)((short)(U16(0x800A8786 + (uint)((iVar2 * 6) * 2))))), 1);
            iVar1 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar1);
            SetSemiTrans((uint)iVar1, 0);
            W8((uint)(iVar1 + 4), (byte)0);
            W8((uint)(iVar1 + 5), (byte)0);
            W8((uint)(iVar1 + 6), (byte)0);
            W16((uint)(iVar1 + 8), (ushort)0);
            W16((uint)(iVar1 + 0xA), (ushort)0);
            W16((uint)(iVar1 + 0xC), (ushort)0x140);
            W16((uint)(iVar1 + 0xE), (ushort)0);
            W16((uint)(iVar1 + 0x10), (ushort)0);
            W16((uint)(iVar1 + 0x12), (ushort)0x100);
            W16((uint)(iVar1 + 0x14), (ushort)0x140);
            W16((uint)(iVar1 + 0x16), (ushort)0x100);
            FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        }
        else
        {
            FUN_800524b0();
        }
        FUN_80061adc(0x80094628u, 0x1Eu);
        return;
    }
}
