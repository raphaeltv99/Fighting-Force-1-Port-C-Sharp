// setjmp/longjmp no modo NATIVO (fase 9, função main): longjmp vira esta exceção.
namespace FF1.Runtime;

public sealed class SaltoLongoException : Exception
{
    public uint Buffer { get; }
    public int Valor { get; }

    public SaltoLongoException(uint buffer, int valor) : base($"longjmp(0x{buffer:X8}, {valor})")
    {
        Buffer = buffer;
        Valor = valor;
    }
}
