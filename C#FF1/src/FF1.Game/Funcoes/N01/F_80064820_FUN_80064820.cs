// PS1 0x80064820  FUN_80064820
// Traduzido de: referencia/GAME/80064820_FUN_80064820.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80094190 (contador de fade), DAT_8008d4b0 (cursor da OT: +0x18 F4 e +0xc
// DrawMode) e DAT_8008d4b4 (base da OT, FUN_80011e40 recebe base + 0x1ffc).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064820)]
    public static void FUN_80064820()
    {
        int iVar1;
        sbyte cVar2;

        iVar1 = S32(0x8008D4B0);
        cVar2 = (sbyte)(S32(0x80094190) + -6);
        if ((S32(0x80094190) + -6) < 1)
        {
            cVar2 = (sbyte)(cVar2 * 0x2A);
        }
        else
        {
            cVar2 = (sbyte)(cVar2 * -0x55);
        }
        cVar2 = (sbyte)(cVar2 + -1);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        SetSemiTrans((uint)iVar1, 1);
        W8((uint)(iVar1 + 4), cVar2);
        W8((uint)(iVar1 + 5), cVar2);
        W8((uint)(iVar1 + 6), cVar2);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), (ushort)0x100);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar1, 1u, 0u, (ushort)0xAE, 0u);
        FUN_80011e40((uint)(S32(0x8008D4B4) + 0x1FFC), (uint)iVar1);
        return;
    }
}
