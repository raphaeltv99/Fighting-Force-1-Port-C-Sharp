// PS1 0x80067554  FUN_80067554
// Traduzido de: referencia/GAME/80067554_FUN_80067554.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// auStack_28 [4] local_24 no C.
// Quadro(56) = frame inteiro (addiu sp,sp,-56): CdSearchFile grava a entrada em sp+0x10
// (addiu a0,sp,16) e o tamanho e lido em sp+0x14 (lw); as leituras dessa area sao de pilha
// escrita pelo callee C. CdControl(2) recebe o mesmo sp+0x10.
// 0x80094570 recebe o tamanho; setores = (tamanho + 0x7FF) sra 11.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067554)]
    public static void FUN_80067554(uint param_1, uint param_2)
    {
        using var quadro = new Quadro(56);   // buffer do CdSearchFile em +0x10, tamanho em +0x14
        int iVar1;
        int tamanho;

        iVar1 = (int)CdSearchFile(quadro.Endereco + 0x10, param_1);
        if (iVar1 == 0)
        {
            do
            {
                FUN_80061120();
            } while (true);
        }
        tamanho = S32(quadro.Endereco + 0x14);
        W32(0x80094570, tamanho);
        CdControl((byte)2, quadro.Endereco + 0x10, 0u);
        CdRead((tamanho + 0x7FF) >> 0xB, param_2, 0x80);
        while ((iVar1 = CdReadSync(1, 0)) > 0)
        {
            VSync(0);
        }
        return;
    }
}
