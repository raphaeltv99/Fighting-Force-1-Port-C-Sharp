// Quadro de pilha: reserva espaço na PILHA EMULADA (RAM) para variáveis locais cujo endereço é
// passado para outras funções (arrays locais, &local). Use sempre com "using var":
//     using var quadro = new Quadro(16);
//     uint auStack_18 = quadro.Endereco;
namespace FF1.Runtime;

public readonly struct Quadro : IDisposable
{
    private readonly uint _spAnterior;
    public uint Endereco { get; }

    public Quadro(int tamanho)
    {
        if (tamanho <= 0) throw new ArgumentOutOfRangeException(nameof(tamanho));
        _spAnterior = Cpu.R[Cpu.SP];
        uint alinhado = (uint)((tamanho + 7) & ~7);
        Cpu.R[Cpu.SP] = _spAnterior - alinhado;
        Endereco = Cpu.R[Cpu.SP];
    }

    public void Dispose() => Cpu.R[Cpu.SP] = _spAnterior;
}
