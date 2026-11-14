using FF1.Psx.Spu;

namespace FF1.Psx.Hardware;

public static class Spu
{
    private const uint EnderecoBase = 0x1F801C00;
    private const uint EnderecoFim = 0x1F802000;
    private const uint MascaraRam = 0x7FFFF;

    public static readonly byte[] Ram = new byte[0x80000];
    public static readonly Voz[] Vozes = Enumerable.Range(0, 24).Select(numero => new Voz(numero)).ToArray();

    private static readonly ushort[] Registradores = new ushort[(EnderecoFim - EnderecoBase) / 2];
    private static uint EnderecoTransferencia;

    public static uint Ler(uint endereco, int tamanho) => tamanho switch
    {
        1 => LerByte(endereco),
        2 => LerPalavra(endereco),
        4 => (uint)(LerPalavra(endereco) | (LerPalavra(unchecked(endereco + 2)) << 16)),
        _ => throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "Tamanho de acesso SPU inválido.")
    };

    public static void Escrever(uint endereco, int tamanho, uint valor)
    {
        switch (tamanho)
        {
            case 1:
                uint alinhado = endereco & ~1u;
                ushort atual = LerPalavra(alinhado);
                int deslocamento = (int)(endereco & 1) * 8;
                uint mascara = 0xFFu << deslocamento;
                ushort combinado = (ushort)(((uint)atual & ~mascara)
                    | ((valor & 0xFF) << deslocamento));
                EscreverPalavra(alinhado, combinado);
                break;
            case 2:
                EscreverPalavra(endereco, (ushort)valor);
                break;
            case 4:
                EscreverPalavra(endereco, (ushort)valor);
                EscreverPalavra(unchecked(endereco + 2), (ushort)(valor >> 16));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "Tamanho de acesso SPU inválido.");
        }
    }

    public static void Reiniciar()
    {
        Array.Clear(Ram);
        Array.Clear(Registradores);
        EnderecoTransferencia = 0;
        foreach (Voz voz in Vozes)
            voz.Reiniciar();
    }

    internal static void MarcarEndx(int numero)
    {
        if ((uint)numero >= 24)
            throw new ArgumentOutOfRangeException(nameof(numero));

        uint endereco = numero < 16 ? 0x1F801D9Cu : 0x1F801D9Eu;
        int bit = numero < 16 ? numero : numero - 16;
        int indice = IndiceRegistrador(endereco);
        Registradores[indice] |= (ushort)(1 << bit);
    }

    internal static void TransferirDma(uint enderecoRam, ulong quantidade, bool ramParaSpu)
    {
        for (ulong i = 0; i < quantidade; i++)
        {
            if (ramParaSpu)
                Ram[(int)EnderecoTransferencia] = Mem.U8(unchecked(enderecoRam + (uint)i));
            else
                Mem.W8(unchecked(enderecoRam + (uint)i), Ram[(int)EnderecoTransferencia]);

            EnderecoTransferencia = (EnderecoTransferencia + 1u) & MascaraRam;
        }
    }

    private static byte LerByte(uint endereco)
    {
        ushort palavra = LerPalavra(endereco & ~1u);
        return (byte)(palavra >> ((int)(endereco & 1) * 8));
    }

    private static ushort LerPalavra(uint endereco)
    {
        uint alinhado = endereco & ~1u;
        int indice = IndiceRegistrador(alinhado);
        if (alinhado == 0x1F801DAE)
            return (ushort)(Registradores[IndiceRegistrador(0x1F801DAA)] & 0x003F);
        if (alinhado == 0x1F801DB8)
            return Registradores[IndiceRegistrador(0x1F801D80)];
        if (alinhado == 0x1F801DBA)
            return Registradores[IndiceRegistrador(0x1F801D82)];
        if (alinhado >= 0x1F801E00 && alinhado < 0x1F801E60)
        {
            uint deslocamento = alinhado - 0x1F801E00;
            return (deslocamento & 3) == 0 ? (ushort)Vozes[deslocamento / 4].NivelAdsr : (ushort)0;
        }
        return Registradores[indice];
    }

    private static void EscreverPalavra(uint endereco, ushort valor)
    {
        uint alinhado = endereco & ~1u;
        int indice = IndiceRegistrador(alinhado);
        Registradores[indice] = valor;

        if (alinhado == 0x1F801DA6)
            EnderecoTransferencia = ((uint)valor << 3) & MascaraRam;
        else if (alinhado == 0x1F801DA8)
        {
            Ram[(int)EnderecoTransferencia] = (byte)valor;
            Ram[(int)((EnderecoTransferencia + 1) & MascaraRam)] = (byte)(valor >> 8);
            EnderecoTransferencia = (EnderecoTransferencia + 2u) & MascaraRam;
        }
        else if (alinhado == 0x1F801D88 || alinhado == 0x1F801D8A)
            IniciarVozes(alinhado, valor);
        else if (alinhado == 0x1F801D8C || alinhado == 0x1F801D8E)
            SoltarVozes(alinhado, valor);
    }

    private static void IniciarVozes(uint endereco, ushort mascara)
    {
        int deslocamento = endereco == 0x1F801D8A ? 16 : 0;
        for (int bit = 0; bit < 16; bit++)
        {
            if ((mascara & (1 << bit)) == 0 || deslocamento + bit >= Vozes.Length)
                continue;

            int numero = deslocamento + bit;
            uint baseVoz = EnderecoBase + (uint)(numero * 0x10);
            uint enderecoInicial = (uint)Registradores[IndiceRegistrador(baseVoz + 6)] << 3;
            uint enderecoRepeticao = (uint)Registradores[IndiceRegistrador(baseVoz + 0x0E)] << 3;
            Vozes[numero].Iniciar(
                enderecoInicial,
                Registradores[IndiceRegistrador(baseVoz + 4)],
                Registradores[IndiceRegistrador(baseVoz + 8)],
                Registradores[IndiceRegistrador(baseVoz + 0x0A)],
                enderecoRepeticao);
            LimparEndx(numero);
        }
    }

    private static void SoltarVozes(uint endereco, ushort mascara)
    {
        int deslocamento = endereco == 0x1F801D8E ? 16 : 0;
        for (int bit = 0; bit < 16; bit++)
        {
            if ((mascara & (1 << bit)) != 0 && deslocamento + bit < Vozes.Length)
                Vozes[deslocamento + bit].Soltar();
        }
    }

    private static void LimparEndx(int numero)
    {
        uint endereco = numero < 16 ? 0x1F801D9Cu : 0x1F801D9Eu;
        int bit = numero < 16 ? numero : numero - 16;
        int indice = IndiceRegistrador(endereco);
        Registradores[indice] &= (ushort)~(1 << bit);
    }

    private static int IndiceRegistrador(uint endereco)
    {
        if (endereco < EnderecoBase || endereco >= EnderecoFim)
            throw new ArgumentOutOfRangeException(nameof(endereco), endereco, "Endereço SPU fora da faixa.");
        return (int)((endereco - EnderecoBase) / 2);
    }
}
