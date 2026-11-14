// Funções do GTE com os nomes usados pelo C do Ghidra. O segundo argumento é o número do
// registrador deslocado 11 bits para a esquerda (campo rd da instrução): 0x800 = registrador 1,
// 0xC800 = 25 (MAC1). O primeiro argumento é sempre 2 (coprocessador 2).
namespace FF1.Runtime;

public static partial class Ghidra
{
    public static void setCopReg(int cop, uint reg, uint valor) => Gte.EscreverDado((int)(reg >> 11), valor);
    public static void setCopReg(int cop, uint reg, int valor) => Gte.EscreverDado((int)(reg >> 11), (uint)valor);
    public static uint getCopReg(int cop, uint reg) => Gte.LerDado((int)(reg >> 11));
    public static void setCopControlWord(int cop, uint reg, uint valor) => Gte.EscreverControle((int)(reg >> 11), valor);
    public static void setCopControlWord(int cop, uint reg, int valor) => Gte.EscreverControle((int)(reg >> 11), (uint)valor);
    public static uint getCopControlWord(int cop, uint reg) => Gte.LerControle((int)(reg >> 11));
    public static void copFunction(int cop, uint comando) => Gte.Comando(comando);
}
