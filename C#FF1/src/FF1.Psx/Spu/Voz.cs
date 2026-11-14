using HardwareSpu = FF1.Psx.Hardware.Spu;

namespace FF1.Psx.Spu;

public sealed class Voz
{
    private const uint MascaraRam = 0x7FFFF;
    private const int NivelMaximo = 0x7FFF;
    private static readonly int[] F0 = { 0, 60, 115, 98, 122 };
    private static readonly int[] F1 = { 0, 0, -52, -55, -60 };

    private enum FaseEnvelope
    {
        Parada,
        Ataque,
        Decaimento,
        Sustentacao,
        Liberacao
    }

    private readonly short[] _amostras = new short[28];
    private byte _bandeiras;
    private bool _blocoCarregado;
    private FaseEnvelope _faseEnvelope;
    private int _contadorEnvelope;

    public int Numero { get; }
    public uint EnderecoAtual { get; private set; }
    public uint EnderecoRepeticao { get; private set; }
    public ushort Pitch { get; set; }
    public ushort Adsr1 { get; private set; }
    public ushort Adsr2 { get; private set; }
    public int PosicaoNoBloco { get; private set; }
    public int ContadorPitch { get; private set; }
    public short Antigo { get; private set; }
    public short MaisAntigo { get; private set; }
    public short NivelAdsr { get; internal set; }
    public bool Parada { get; private set; }

    public Voz(int numero)
    {
        if ((uint)numero >= 24)
            throw new ArgumentOutOfRangeException(nameof(numero));
        Numero = numero;
        Reiniciar();
    }

    public void Iniciar(uint endereco, ushort pitch)
    {
        Iniciar(endereco, pitch, 0, 0, endereco);
    }

    internal void Iniciar(uint endereco, ushort pitch, ushort adsr1, ushort adsr2, uint enderecoRepeticao)
    {
        EnderecoAtual = endereco & MascaraRam;
        EnderecoRepeticao = enderecoRepeticao & MascaraRam;
        Pitch = pitch;
        Adsr1 = adsr1;
        Adsr2 = adsr2;
        PosicaoNoBloco = 0;
        ContadorPitch = 0;
        Antigo = 0;
        MaisAntigo = 0;
        NivelAdsr = 0;
        Parada = false;
        _faseEnvelope = FaseEnvelope.Ataque;
        _contadorEnvelope = 0;
        _bandeiras = 0;
        _blocoCarregado = false;
        Array.Clear(_amostras);
    }

    public short ProximaAmostra()
    {
        if (Parada)
            return 0;
        if (!_blocoCarregado)
            CarregarBloco();

        short resultado = _amostras[PosicaoNoBloco];
        ContadorPitch += Pitch;
        int avanco = ContadorPitch >> 12;
        ContadorPitch &= 0xFFF;
        for (int i = 0; i < avanco && !Parada; i++)
            AvancarAmostra();
        AvancarEnvelope();
        return resultado;
    }

    internal void Soltar()
    {
        if (Parada)
            return;
        _faseEnvelope = FaseEnvelope.Liberacao;
        _contadorEnvelope = 0;
    }

    internal void Reiniciar()
    {
        EnderecoAtual = 0;
        EnderecoRepeticao = 0;
        Pitch = 0;
        Adsr1 = 0;
        Adsr2 = 0;
        PosicaoNoBloco = 0;
        ContadorPitch = 0;
        Antigo = 0;
        MaisAntigo = 0;
        NivelAdsr = 0;
        Parada = true;
        _faseEnvelope = FaseEnvelope.Parada;
        _contadorEnvelope = 0;
        _bandeiras = 0;
        _blocoCarregado = false;
        Array.Clear(_amostras);
    }

    private void CarregarBloco()
    {
        Span<byte> bloco = stackalloc byte[16];
        for (int i = 0; i < bloco.Length; i++)
            bloco[i] = HardwareSpu.Ram[(int)((EnderecoAtual + (uint)i) & MascaraRam)];

        int deslocamento = bloco[0] & 0x0F;
        int filtro = Math.Min((bloco[0] >> 4) & 0x07, 4);
        _bandeiras = bloco[1];
        if ((_bandeiras & 0x04) != 0)
            EnderecoRepeticao = EnderecoAtual;

        for (int i = 0; i < _amostras.Length; i++)
        {
            byte dados = bloco[2 + i / 2];
            int nibble = (i & 1) == 0 ? dados & 0x0F : dados >> 4;
            if ((nibble & 0x08) != 0)
                nibble -= 16;

            int amostra = ((short)(nibble << 12)) >> deslocamento;
            amostra += (Antigo * F0[filtro] + MaisAntigo * F1[filtro] + 32) >> 6;
            amostra = Math.Clamp(amostra, short.MinValue, short.MaxValue);
            MaisAntigo = Antigo;
            Antigo = (short)amostra;
            _amostras[i] = (short)amostra;
        }

        PosicaoNoBloco = 0;
        _blocoCarregado = true;
    }

    private void AvancarEnvelope()
    {
        if (Parada)
            return;

        switch (_faseEnvelope)
        {
            case FaseEnvelope.Ataque:
                AtualizarEnvelope((Adsr1 >> 10) & 0x1F, (Adsr1 >> 8) & 0x03,
                    true, (Adsr1 & 0x8000) != 0);
                if (NivelAdsr >= NivelMaximo)
                {
                    _faseEnvelope = FaseEnvelope.Decaimento;
                    _contadorEnvelope = 0;
                }
                break;

            case FaseEnvelope.Decaimento:
                int sustentacao = Math.Min(NivelMaximo, ((Adsr1 & 0x0F) + 1) * 0x800);
                if (NivelAdsr <= sustentacao)
                {
                    _faseEnvelope = FaseEnvelope.Sustentacao;
                    _contadorEnvelope = 0;
                    break;
                }
                AtualizarEnvelope((Adsr1 >> 4) & 0x0F, 0, false, true);
                if (NivelAdsr <= sustentacao)
                {
                    _faseEnvelope = FaseEnvelope.Sustentacao;
                    _contadorEnvelope = 0;
                }
                break;

            case FaseEnvelope.Sustentacao:
                bool decrescente = (Adsr2 & 0x4000) != 0;
                AtualizarEnvelope((Adsr2 >> 8) & 0x1F, (Adsr2 >> 6) & 0x03,
                    !decrescente, (Adsr2 & 0x8000) != 0);
                break;

            case FaseEnvelope.Liberacao:
                AtualizarEnvelope(Adsr2 & 0x1F, 0, false, (Adsr2 & 0x20) != 0);
                if (NivelAdsr == 0)
                {
                    _faseEnvelope = FaseEnvelope.Parada;
                    Parada = true;
                }
                break;
        }
    }

    private void AtualizarEnvelope(int deslocamento, int passoCodigo, bool crescente, bool exponencial)
    {
        int ciclos = 1 << Math.Max(0, deslocamento - 11);
        int passo = crescente ? 7 - passoCodigo : -8 + passoCodigo;
        passo <<= Math.Max(0, 11 - deslocamento);

        if (exponencial && crescente && NivelAdsr > 0x6000)
            ciclos *= 4;
        if (exponencial && !crescente)
            passo = passo * NivelAdsr >> 15;

        _contadorEnvelope++;
        if (_contadorEnvelope < ciclos)
            return;

        _contadorEnvelope = 0;
        NivelAdsr = (short)Math.Clamp(NivelAdsr + passo, 0, NivelMaximo);
    }

    private void AvancarAmostra()
    {
        PosicaoNoBloco++;
        if (PosicaoNoBloco < _amostras.Length)
            return;

        PosicaoNoBloco = 0;
        if ((_bandeiras & 0x01) != 0)
        {
            HardwareSpu.MarcarEndx(Numero);
            if ((_bandeiras & 0x02) == 0)
            {
                Parada = true;
                NivelAdsr = 0;
                return;
            }

            EnderecoAtual = EnderecoRepeticao;
        }
        else
        {
            EnderecoAtual = (EnderecoAtual + 16) & MascaraRam;
        }

        _blocoCarregado = false;
    }
}
