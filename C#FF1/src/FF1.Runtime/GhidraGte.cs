// Funções do GTE com os nomes usados pelo C do Ghidra. O segundo argumento pode ser o campo rd
// deslocado 11 bits (0xC800) ou o número direto do registrador (0x19).
namespace FF1.Runtime;

public static partial class Ghidra
{
    public static void setCopReg(int cop, uint reg, uint valor) => Gte.EscreverDado(NumeroRegistrador(reg), valor);
    public static void setCopReg(int cop, uint reg, int valor) => Gte.EscreverDado(NumeroRegistrador(reg), (uint)valor);
    public static uint getCopReg(int cop, uint reg) => Gte.LerDado(NumeroRegistrador(reg));
    public static void setCopControlWord(int cop, uint reg, uint valor) => Gte.EscreverControle(NumeroRegistrador(reg) + 32, valor);
    public static void setCopControlWord(int cop, uint reg, int valor) => Gte.EscreverControle(NumeroRegistrador(reg) + 32, (uint)valor);
    public static uint getCopControlWord(int cop, uint reg) => Gte.LerControle(NumeroRegistrador(reg) + 32);
    public static void copFunction(int cop, uint comando) => Gte.Comando(comando);

    private static int NumeroRegistrador(uint reg) => reg <= 31 ? (int)reg : (int)(reg >> 11);
}
