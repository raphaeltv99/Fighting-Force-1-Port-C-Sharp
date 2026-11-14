// Funções auxiliares que aparecem no C gerado pelo Ghidra, com os MESMOS nomes,
// para o código traduzido ficar igual ao C. Ver docs/03_TRADUCAO_C_PARA_CSHARP.md, seção 9.
// trap(0x1c00) = divisão por zero; trap(0x1800) = overflow: o jogo nunca chega lá, então não faz nada.
// As funções do GTE (setCopReg etc.) são acrescentadas na fase 5, em GhidraGte.cs.
namespace FF1.Runtime;

public static partial class Ghidra
{
    public static ushort CONCAT11(uint alto, uint baixo) => (ushort)(((alto & 0xFF) << 8) | (baixo & 0xFF));
    public static uint CONCAT12(uint alto, uint baixo) => ((alto & 0xFF) << 16) | (baixo & 0xFFFF);
    public static uint CONCAT13(uint alto, uint baixo) => ((alto & 0xFF) << 24) | (baixo & 0xFFFFFF);
    public static uint CONCAT21(uint alto, uint baixo) => ((alto & 0xFFFF) << 8) | (baixo & 0xFF);
    public static uint CONCAT22(uint alto, uint baixo) => ((alto & 0xFFFF) << 16) | (baixo & 0xFFFF);
    public static uint CONCAT31(uint alto, uint baixo) => ((alto & 0xFFFFFF) << 8) | (baixo & 0xFF);
    public static void trap(uint codigo) { }
    public static void halt_baddata() =>
        throw new InvalidOperationException("halt_baddata: código que o Ghidra não entendeu");
}
