// PS1 0x80064D34  FUN_80064d34
// Traduzido de: referencia/GAME/80064D34_FUN_80064d34.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d490 e DAT_8008d492 (lidos como S16, lh em 80064D58/80064D68),
// DAT_8008d4a4/DAT_8008d4a8 (origem da câmera), DAT_8008d4b0 (cursor da OT, +0x18 F4) e
// DAT_8008d4b4 (base passada direto à FUN_80011e40).
// Quadro(96) cobre o frame inteiro (addiu sp,sp,-96): os quatro vetores ficam em sp+0x10,
// sp+0x20, sp+0x30 e sp+0x40 (addiu a3,sp,16/32/48/64) e os campos lidos são as meias-palavras
// 0x10/0x14 (local_50 [2]/4c), 0x20/0x24 (local_40 [2]/3c), 0x30/0x34 (local_30 [2]/2c) e
// 0x40/0x44 (local_20 [2]/1c), como nos lhu de 80064EB0–80064F04; o C vê variáveis e não modela a escrita
// da função chamada.
// FUN_80011d20 está portada no N00 sem parâmetros (stub); o a0 = 0 do assembly é descartado.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064D34)]
    public static void FUN_80064d34(int param_1, int param_2)
    {
        using var quadro = new Quadro(96);   // local_50 +0x10, local_40 +0x20, local_30 +0x30, local_20 +0x40
        int iVar1;

        FUN_80011d20();
        FUN_800101cc((int)S16(0x8008D492));
        FUN_8001033c((int)S16(0x8008D490));
        FUN_80010040();
        FUN_800100c4(param_1 - S32(0x8008D4A4), -S32(0x8008D4A8), 0x7FFF0000);
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(param_2 - S32(0x8008D4A4), -S32(0x8008D4A8), 0x7FFF0000);
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x20);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(param_1 - S32(0x8008D4A4), -S32(0x8008D4A8), 0xFFF0000);
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x30);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(param_2 - S32(0x8008D4A4), -S32(0x8008D4A8), 0xFFF0000);
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x40);
        FUN_80010028();
        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0x18);
        SetPolyF4((uint)iVar1);
        W8((uint)(iVar1 + 4), (byte)0);
        W8((uint)(iVar1 + 5), (byte)0);
        W8((uint)(iVar1 + 6), (byte)0);
        W16((uint)(iVar1 + 8), U16(quadro.Endereco + 0x10));
        W16((uint)(iVar1 + 0xA), U16(quadro.Endereco + 0x14));
        W16((uint)(iVar1 + 0xC), U16(quadro.Endereco + 0x20));
        W16((uint)(iVar1 + 0xE), U16(quadro.Endereco + 0x24));
        W16((uint)(iVar1 + 0x10), U16(quadro.Endereco + 0x30));
        W16((uint)(iVar1 + 0x12), U16(quadro.Endereco + 0x34));
        W16((uint)(iVar1 + 0x14), U16(quadro.Endereco + 0x40));
        W16((uint)(iVar1 + 0x16), U16(quadro.Endereco + 0x44));
        FUN_80011e40((uint)S32(0x8008D4B4), (uint)iVar1);
        return;
    }
}
