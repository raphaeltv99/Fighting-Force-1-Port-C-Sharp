// PS1 0x80062AB4  FUN_80062ab4
// Traduzido de: referencia/GAME/80062AB4_FUN_80062ab4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b0 (cursor da ordering table, avança 0x24 no G4 e 0x18 no F4) e
// DAT_8008d4b4 (base da OT; FUN_80011e40 recebe base + 0x1ffc). Sem quadro de pilha.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80062AB4)]
    public static void FUN_80062ab4(short param_1, short param_2, int param_3)
    {
        int iVar1;
        short sVar2;

        iVar1 = S32(0x8008D4B0);
        if (0 < (param_3 >> 2))
        {
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x24);
            SetPolyG4((uint)iVar1);
            W8((uint)(iVar1 + 4), (byte)0);
            W8((uint)(iVar1 + 5), (byte)0);
            W8((uint)(iVar1 + 6), (byte)0xFF);
            W8((uint)(iVar1 + 0xC), (byte)0);
            W8((uint)(iVar1 + 0xD), (byte)0);
            W8((uint)(iVar1 + 0xE), (byte)0xFF);
            W8((uint)(iVar1 + 0x14), (byte)0xFF);
            W8((uint)(iVar1 + 0x15), (byte)0xFF);
            W8((uint)(iVar1 + 0x16), (byte)0);
            W8((uint)(iVar1 + 0x1C), (byte)0xFF);
            W8((uint)(iVar1 + 0x1D), (byte)0xFF);
            W8((uint)(iVar1 + 0x1E), (byte)0);
            W16((uint)(iVar1 + 8), param_1 + 1);
            W16((uint)(iVar1 + 0xA), param_2 + 1);
            W16((uint)(iVar1 + 0x10), param_1 + 1);
            W16((uint)(iVar1 + 0x12), param_2 + 5);
            sVar2 = (short)((param_1 + ((short)(param_3 >> 2))) + 1);
            W16((uint)(iVar1 + 0x18), sVar2);
            W16((uint)(iVar1 + 0x1A), param_2 + 1);
            W16((uint)(iVar1 + 0x20), sVar2);
            W16((uint)(iVar1 + 0x22), param_2 + 5);
            FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        }
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        W8((uint)(iVar1 + 4), (byte)0);
        W8((uint)(iVar1 + 5), (byte)0);
        W8((uint)(iVar1 + 6), (byte)0);
        W16((uint)(iVar1 + 8), param_1 + 0x42);
        W16((uint)(iVar1 + 0xA), param_2);
        W16((uint)(iVar1 + 0xC), param_1 + 0x42);
        W16((uint)(iVar1 + 0xE), param_2 + 6);
        W16((uint)(iVar1 + 0x10), param_1);
        W16((uint)(iVar1 + 0x12), param_2);
        W16((uint)(iVar1 + 0x14), param_1);
        W16((uint)(iVar1 + 0x16), param_2 + 6);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        return;
    }
}
