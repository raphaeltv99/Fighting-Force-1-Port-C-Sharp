// PS1 0x80056BC8  FUN_80056bc8
// Traduzido de: referencia/GAME/80056BC8_FUN_80056bc8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// A estrutura local_38 fica na moldura em sp+0x10 (writes em 0x10/0x14/0x16/0x20/0x22/0x28).
// puVar1 = FUN_80056640(): os writes de 1/2/4 bytes seguem o assembly 80056C30-80056C84;
// SpuSetVoiceAttr() recebe puVar1 em a0 (o C perdeu o argumento).
// conferir-ignora: 5 9 0xB 0xD (puVar1[k] em undefined4* = deslocamentos +0x14/+0x24/+0x2C/+0x34)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056BC8)]
    public static void FUN_80056bc8()
    {
        using var quadro = new Quadro(72);   // moldura original (addiu sp,sp,-72)
        int puVar1;
        uint uVar2;

        puVar1 = FUN_80056640();
        FUN_800569dc();
        SpuInit();
        SpuInitMalloc(2, 0x80094820u);
        W32(quadro.Endereco + 0x10, 0x2C3u);
        W16(quadro.Endereco + 0x14, 0x3FFF);
        W16(quadro.Endereco + 0x16, 0x3FFF);
        W16(quadro.Endereco + 0x20, 0x3FFF);
        W16(quadro.Endereco + 0x22, 0x3FFF);
        W32(quadro.Endereco + 0x28, 1u);
        SpuSetCommonAttr(quadro.Endereco + 0x10);
        SpuSetTransferMode(0);
        W32((uint)(puVar1 + 4), 0xFF1Fu);
        W16((uint)(puVar1 + 0x14), 0x1000);
        W32((uint)puVar1, 0xFFFFFFu);
        W16((uint)(puVar1 + 8), 0x3FFF);
        W16((uint)(puVar1 + 0xA), 0x3FFF);
        W16((uint)(puVar1 + 0xE), 0);
        W16((uint)(puVar1 + 0xC), 0);
        W32((uint)(puVar1 + 0x24), 1u);
        W32((uint)(puVar1 + 0x28), 1u);
        W32((uint)(puVar1 + 0x2C), 3u);
        W16((uint)(puVar1 + 0x30), 0);
        W16((uint)(puVar1 + 0x32), 0);
        W16((uint)(puVar1 + 0x34), 0);
        W16((uint)(puVar1 + 0x36), 0);
        W16((uint)(puVar1 + 0x38), 0);
        SpuSetVoiceAttr((uint)puVar1);
        uVar2 = 0;
        do
        {
            SpuSetKey(0, 1u << (int)(uVar2 & 0x1F));
            uVar2 = uVar2 + 1;
        } while ((int)uVar2 < 0x18);
        FUN_80056a18();
        return;
    }
}
