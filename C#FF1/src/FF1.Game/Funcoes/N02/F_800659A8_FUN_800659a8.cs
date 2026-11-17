// PS1 0x800659A8  FUN_800659a8
// Traduzido de: referencia/GAME/800659A8_FUN_800659a8.c
// Fundo preto de tela cheia (POLY_F4 0x18) e, quando o indice (0x80093DD0 & 0x1ff) >= 0x1d8 e
// 0x8007FFCC[indice] != 0 (lb em 80065A40, so testado contra zero, por isso U8), um segundo POLY_F4 semitransparente cinza (0x80) de
// altura 0x100 com DR_MODE 0xCE, ambos na OT deslocada (+0x1FFC). O primeiro vai direto na base
// 0x8008D4B4. FUN_80056f08(0x800944BC, uVar2) recebe 0 por padrao e 0xFF quando o segundo quad
// foi desenhado.
// Globais: 0x8007FFCC, 0x8008D4B0, 0x8008D4B4, 0x80093DD0 e 0x800944BC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800659A8)]
    public static void FUN_800659a8()
    {
        int iVar1;
        int uVar2;

        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        W8((uint)(iVar1 + 4), 0);
        W8((uint)(iVar1 + 5), 0);
        W8((uint)(iVar1 + 6), 0);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        W16((uint)(iVar1 + 0x12), (ushort)0xA0);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), (ushort)0xA0);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar1);
        iVar1 = S32(0x8008D4B0);
        uVar2 = 0;
        if (-1 < (int)((U32(0x80093DD0) & 0x1FFu) - 0x1D8) &&
            U8(0x8007FFCCu + (U32(0x80093DD0) & 0x1FFu)) != 0)
        {
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
            SetPolyF4((uint)iVar1);
            SetSemiTrans((uint)iVar1, 1);
            W8((uint)(iVar1 + 4), 0x80);
            W8((uint)(iVar1 + 5), 0x80);
            W8((uint)(iVar1 + 6), 0x80);
            W16((uint)(iVar1 + 8), (ushort)0);
            W16((uint)(iVar1 + 0xA), (ushort)0);
            W16((uint)(iVar1 + 0xC), (ushort)0x140);
            W16((uint)(iVar1 + 0xE), (ushort)0);
            W16((uint)(iVar1 + 0x10), (ushort)0);
            W16((uint)(iVar1 + 0x12), (ushort)0x100);
            W16((uint)(iVar1 + 0x14), (ushort)0x140);
            W16((uint)(iVar1 + 0x16), (ushort)0x100);
            FUN_80011e40(U32(0x8008D4B4) + 0x1FFC, (uint)iVar1);
            iVar1 = S32(0x8008D4B0);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
            SetDrawMode((uint)iVar1, 1u, 0u, (ushort)0xCE, 0u);
            FUN_80011e40(U32(0x8008D4B4) + 0x1FFC, (uint)iVar1);
            uVar2 = 0xFF;
        }
        FUN_80056f08(U32(0x800944BC), uVar2);
        return;
    }
}
