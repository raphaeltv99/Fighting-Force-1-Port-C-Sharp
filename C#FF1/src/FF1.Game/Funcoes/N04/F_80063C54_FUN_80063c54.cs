// PS1 0x80063C54  FUN_80063c54
// Traduzido de: referencia/GAME/80063C54_FUN_80063c54.c
// Desenha tres sprites (SetSprt/SetShadeTex) ligados a uma variante de 0xc bytes da tabela
// 0x800A8768. iVar2 = S16(0x8009ACC8 + S16(0x800AF4AE) * 2) escolhe a linha; os campos sao
// lidos como (&DAT_800a8768)[iVar3], (&DAT_800a8769)[iVar3] (bytes) e
// (&DAT_800a876e)[iVar2 * 6] (short, ou seja 0x800A876E + iVar2 * 0xc), repetindo a cada
// +0xc (0x800A8774/0x800A877A e 0x800A8780/0x800A8786). Globais: DAT_8008d4b0 (cursor da
// OT), DAT_8008d4b4 (base; os pacotes entram em base + 4), DAT_8009acc8, DAT_800af4ae e a
// tabela 0x800a8768/0x800a8769/0x800a876e/0x800a8774/0x800a8775/0x800a877a/0x800a8780/
// 0x800a8781/0x800a8786.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063C54)]
    public static void FUN_80063c54()
    {
        int iVar1;
        int iVar2;

        FUN_80067284();
        iVar2 = S16(0x8009ACC8u + (uint)(S16(0x800AF4AEu) * 2));
        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x14));
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8768u + (uint)(iVar2 * 0xC)));
        W8((uint)(iVar1 + 0xD), U8(0x800A8769u + (uint)(iVar2 * 0xC)));
        W16((uint)(iVar1 + 0x10), 0x80);
        W16((uint)(iVar1 + 0x12), 0xFF);
        W16((uint)(iVar1 + 8), 0);
        W16((uint)(iVar1 + 0xA), 0);
        SetShadeTex((uint)iVar1, 1);
        FUN_80011e40(U32(0x8008D4B4u) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A876Eu + (uint)(iVar2 * 0xC)), 1);
        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x14));
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8774u + (uint)(iVar2 * 0xC)));
        W8((uint)(iVar1 + 0xD), U8(0x800A8775u + (uint)(iVar2 * 0xC)));
        W16((uint)(iVar1 + 0x10), 0x80);
        W16((uint)(iVar1 + 0x12), 0xFF);
        W16((uint)(iVar1 + 8), 0x80);
        W16((uint)(iVar1 + 0xA), 0);
        SetShadeTex((uint)iVar1, 1);
        FUN_80011e40(U32(0x8008D4B4u) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A877Au + (uint)(iVar2 * 0xC)), 1);
        iVar1 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, (uint)(iVar1 + 0x14));
        SetSprt((uint)iVar1);
        W8((uint)(iVar1 + 0xC), U8(0x800A8780u + (uint)(iVar2 * 0xC)));
        W8((uint)(iVar1 + 0xD), U8(0x800A8781u + (uint)(iVar2 * 0xC)));
        W16((uint)(iVar1 + 0x10), 0x40);
        W16((uint)(iVar1 + 0x12), 0xFF);
        W16((uint)(iVar1 + 8), 0x100);
        W16((uint)(iVar1 + 0xA), 0);
        SetShadeTex((uint)iVar1, 1);
        FUN_80011e40(U32(0x8008D4B4u) + 4, (uint)iVar1);
        FUN_80066a44((uint)S16(0x800A8786u + (uint)(iVar2 * 0xC)), 1);
        FUN_80067358();
        return;
    }
}
