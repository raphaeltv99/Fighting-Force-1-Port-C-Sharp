using FF1.Psx;

namespace FF1.Psx.Hardware;

public static class Dma4
{
    private const uint EnderecoBase = 0x1F8010C0;
    private static uint EnderecoRam;
    private static uint TamanhoBlocos;
    private static uint Controle;
    private static uint Reservado;

    public static uint Ler(uint endereco, int tamanho)
    {
        uint baseRegistrador = endereco & ~3u;
        uint valor = baseRegistrador switch
        {
            EnderecoBase => EnderecoRam,
            EnderecoBase + 4 => TamanhoBlocos,
            EnderecoBase + 8 => Controle,
            EnderecoBase + 12 => Reservado,
            _ => throw new ArgumentOutOfRangeException(nameof(endereco), endereco, "Endereço DMA4 inválido.")
        };
        int deslocamento = (int)(endereco & 3) * 8;
        return tamanho switch
        {
            1 => (valor >> deslocamento) & 0xFF,
            2 => (valor >> deslocamento) & 0xFFFF,
            4 => valor,
            _ => throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "Tamanho de acesso DMA4 inválido.")
        };
    }

    public static void Escrever(uint endereco, int tamanho, uint valor)
    {
        uint baseRegistrador = endereco & ~3u;
        uint anterior = Ler(baseRegistrador, 4);
        int deslocamento = (int)(endereco & 3) * 8;
        uint mascara = tamanho switch
        {
            1 => 0xFFu << deslocamento,
            2 => 0xFFFFu << deslocamento,
            4 => uint.MaxValue,
            _ => throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "Tamanho de acesso DMA4 inválido.")
        };
        uint combinado = (anterior & ~mascara) | ((valor << deslocamento) & mascara);

        switch (baseRegistrador)
        {
            case EnderecoBase:
                EnderecoRam = combinado;
                break;
            case EnderecoBase + 4:
                TamanhoBlocos = combinado;
                break;
            case EnderecoBase + 8:
                Controle = combinado;
                if ((Controle & 0x01000000) != 0)
                    ExecutarTransferencia();
                break;
            case EnderecoBase + 12:
                Reservado = combinado;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(endereco), endereco, "Endereço DMA4 inválido.");
        }
    }

    public static void Reiniciar()
    {
        EnderecoRam = 0;
        TamanhoBlocos = 0;
        Controle = 0;
        Reservado = 0;
    }

    private static void ExecutarTransferencia()
    {
        ulong blocos = TamanhoBlocos >> 16;
        ulong palavrasPorBloco = TamanhoBlocos & 0xFFFF;
        ulong quantidadeBytes = blocos * palavrasPorBloco * 4;
        Spu.TransferirDma(EnderecoRam, quantidadeBytes, (Controle & 1) != 0);
        Controle &= ~0x01000000u;
        PsyQ.DispararEvento(0xF0000009, 0x20);
    }
}
