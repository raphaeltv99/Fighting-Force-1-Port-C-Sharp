// PS1 0x800675FC  FUN_800675fc
// Traduzido de: referencia/GAME/800675FC_FUN_800675fc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Do nothing block with infinite loop
// Lê o TOC para 0x80094948 e guarda o numero de entradas em 0x80093BA8; bgtz depois do
// jal (signed) equivale a < 1 para o retorno nao-negativo de CdGetToc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800675FC)]
    public static void FUN_800675fc()
    {
        W32(0x80093BA8, CdGetToc(0x80094948u));
        if (U32(0x80093BA8) < 1u)
        {
            do
            {
            } while (true);
        }
        FUN_80067640((byte)0);
        return;
    }
}
