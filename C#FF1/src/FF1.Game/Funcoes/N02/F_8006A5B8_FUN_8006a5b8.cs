// PS1 0x8006A5B8  FUN_8006a5b8
// Traduzido de: referencia/GAME/8006A5B8_FUN_8006a5b8.c
// Variante de FUN_80069cc8 para outra tela do menu: chama FUN_80067d3c antes de FUN_80067284,
// usa o indice 0x800AF4AE em 0x8009ACC8 (dois lh) e pinta os SPRT com cinza 0x20. O resto e igual:
// tres SPRT (0x14) da moldura 0x800A8768 + iVar2*0xC com texto FUN_80066a44(S16 do +6, 1) na OT
// base+4, depois um POLY_F4 (0x18) preto 0x140 x 0x100 na base 0x8008D4B4.
// Globais: 0x8001000C, 0x8001000E, 0x80010010, 0x8008D4B0, 0x8008D4B4, 0x8009ACC8, 0x800A8768,
// 0x800A8769, 0x800A876E, 0x800A8774, 0x800A8775, 0x800A877A, 0x800A8780, 0x800A8781,
// 0x800A8786 e 0x800AF4AE.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A5B8)]
    public static void FUN_8006a5b8()
    {
        int iVar1;
        int iVar2;
        int iVar3;

        FUN_80067d3c();
        FUN_80067284();
        if (S16(0x8001000C) + S16(0x8001000E) + S16(0x80010010) != 0)
        {
            FUN_8006471c();
        }
        iVar1 = S32(0x8008D4B0);
        iVar2 = S16(0x8009ACC8u + (uint)(S16(0x800AF4AE) * 2));
        iVar3 = iVar2 * 0xC;
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8768u + (uint)iVar3));
        W8((uint)(iVar1 + 0xD), U8(0x800A8769u + (uint)iVar3));
        W16((uint)(iVar1 + 0x10), (ushort)0x80);
        W16((uint)(iVar1 + 0x12), (ushort)0xFF);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
        W8((uint)(iVar1 + 4), 0x20);
        W8((uint)(iVar1 + 5), 0x20);
        W8((uint)(iVar1 + 6), 0x20);
        FUN_80011e40(U32(0x8008D4B4) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A876Eu + (uint)(iVar2 * 6) * 2), 1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8774u + (uint)iVar3));
        W8((uint)(iVar1 + 0xD), U8(0x800A8775u + (uint)iVar3));
        W16((uint)(iVar1 + 0x10), (ushort)0x80);
        W16((uint)(iVar1 + 0x12), (ushort)0xFF);
        W16((uint)(iVar1 + 8), (ushort)0x80);
        W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
        W8((uint)(iVar1 + 4), 0x20);
        W8((uint)(iVar1 + 5), 0x20);
        W8((uint)(iVar1 + 6), 0x20);
        FUN_80011e40(U32(0x8008D4B4) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A877Au + (uint)(iVar2 * 6) * 2), 1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x14);
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8780u + (uint)iVar3));
        W8((uint)(iVar1 + 0xD), U8(0x800A8781u + (uint)iVar3));
        W16((uint)(iVar1 + 0x10), (ushort)0x40);
        W16((uint)(iVar1 + 0x12), (ushort)0xFF);
        W16((uint)(iVar1 + 8), (ushort)0x100);
        W16((uint)(iVar1 + 0xA), (ushort)0xFFF9);
        W8((uint)(iVar1 + 4), 0x20);
        W8((uint)(iVar1 + 5), 0x20);
        W8((uint)(iVar1 + 6), 0x20);
        FUN_80011e40(U32(0x8008D4B4) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A8786u + (uint)(iVar2 * 6) * 2), 1);
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        SetSemiTrans((uint)iVar1, 0);
        W8((uint)(iVar1 + 4), 0);
        W8((uint)(iVar1 + 5), 0);
        W8((uint)(iVar1 + 6), 0);
        W16((uint)(iVar1 + 8), (ushort)0);
        W16((uint)(iVar1 + 0xA), (ushort)0);
        W16((uint)(iVar1 + 0xC), (ushort)0x140);
        W16((uint)(iVar1 + 0xE), (ushort)0);
        W16((uint)(iVar1 + 0x10), (ushort)0);
        W16((uint)(iVar1 + 0x12), (ushort)0x100);
        W16((uint)(iVar1 + 0x14), (ushort)0x140);
        W16((uint)(iVar1 + 0x16), (ushort)0x100);
        FUN_80011e40(U32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
