// PS1 0x8005ED78  FUN_8005ed78
// Traduzido de: referencia/GAME/8005ED78_FUN_8005ed78.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4b4, DAT_80093564, loading_max_files (0x80093566), DAT_80093e10,
// DAT_80093e12, DAT_80093e14, DAT_80094190 e DAT_800941a8.
// auStack_18: 16 bytes em sp+0x10 (addiu a0,sp,16 em 8005EDA8) preenchidos como
// RECT/DR_AREA antes de SetBlockFill/DrawPrim; todos os campos cabem no bloco.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005ED78)]
    public static void FUN_8005ed78()
    {
        using var quadro = new Quadro(16);   // locais com endereço: auStack_18 +0x0, local_14 +0x4, local_13 +0x5, local_12 +0x6, local_10 +0x8, local_e +0xA, local_c +0xC, local_a +0xE

        W16(0x80093564, (ushort)0x280);
        W16(Enderecos.loading_max_files, (ushort)0xFFFF);
        DrawSync(0);
        VSync(2);
        SetBlockFill(quadro.Endereco);
        W8(quadro.Endereco + 0x4, (byte)0);
        W8(quadro.Endereco + 0x5, (byte)0);
        W8(quadro.Endereco + 0x6, (byte)0);
        W16(quadro.Endereco + 0x8, (ushort)0);
        W16(quadro.Endereco + 0xA, (ushort)0);
        W16(quadro.Endereco + 0xC, (ushort)0x280);
        W16(quadro.Endereco + 0xE, (ushort)0x100);
        DrawPrim(quadro.Endereco);
        DrawSync(0);
        VSync(2);
        W32(0x80094190, 0u);
        W32(0x800941A8, 0u);
        W16(0x80093E14, (ushort)0);
        W16(0x80093E12, (ushort)0);
        W16(0x80093E10, (ushort)0);
        FUN_80011ccc(-0x100, -0x100, -0x100);
        FUN_80011d50((uint)S32(0x8008D4B4));
        FUN_80064684();
        FUN_80011d50((uint)S32(0x8008D4B4));
        return;
    }
}
