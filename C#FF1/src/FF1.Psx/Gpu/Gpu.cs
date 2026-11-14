namespace FF1.Psx;

public static class Gpu
{
    public static readonly ushort[] Vram = new ushort[1024 * 512];

    public static int Texpage { get; internal set; }
    public static int ModoSemitransparencia { get; internal set; }
    public static int ProfundidadeTextura { get; internal set; }
    public static bool Dither { get; internal set; }
    public static bool DesenharNaAreaExibida { get; internal set; }
    public static bool TexturaDesligada { get; internal set; }

    public static int JanelaMascaraX { get; internal set; }
    public static int JanelaMascaraY { get; internal set; }
    public static int JanelaDesvioX { get; internal set; }
    public static int JanelaDesvioY { get; internal set; }

    public static int AreaX1 { get; internal set; }
    public static int AreaY1 { get; internal set; }
    public static int AreaX2 { get; internal set; }
    public static int AreaY2 { get; internal set; }
    public static int OffsetX { get; internal set; }
    public static int OffsetY { get; internal set; }

    public static bool ForcarBitMascara { get; internal set; }
    public static bool VerificarBitMascara { get; internal set; }

    public static int ExibicaoX { get; internal set; }
    public static int ExibicaoY { get; internal set; }
    public static int ExibicaoLargura { get; internal set; }
    public static int ExibicaoAltura { get; internal set; }
    public static bool ExibicaoEntrelaçada { get; internal set; }
    public static bool Exibicao24Bits { get; internal set; }
    public static bool ExibicaoLigada { get; internal set; }

    public static void ExecutarGp0(uint[] palavras)
    {
        ArgumentNullException.ThrowIfNull(palavras);

        int i = 0;
        while (i < palavras.Length)
        {
            uint palavra = palavras[i];
            byte comando = (byte)(palavra >> 24);

            switch (comando)
            {
                case 0x00:
                case 0x01:
                    i++;
                    break;

                case 0x02:
                    if (i + 2 >= palavras.Length)
                        throw new InvalidDataException("Pacote GP0 0x02 incompleto.");
                    PreencherRetangulo(palavra, palavras[i + 1], palavras[i + 2]);
                    i += 3;
                    break;

                case 0xE1:
                    Texpage = (int)(palavra & 0x1FF);
                    ModoSemitransparencia = (int)((palavra >> 5) & 3);
                    ProfundidadeTextura = (int)((palavra >> 7) & 3);
                    Dither = (palavra & (1u << 9)) != 0;
                    DesenharNaAreaExibida = (palavra & (1u << 10)) != 0;
                    TexturaDesligada = (palavra & (1u << 11)) != 0;
                    i++;
                    break;

                case 0xE2:
                    JanelaMascaraX = (int)(palavra & 0x1F);
                    JanelaMascaraY = (int)((palavra >> 5) & 0x1F);
                    JanelaDesvioX = (int)((palavra >> 10) & 0x1F);
                    JanelaDesvioY = (int)((palavra >> 15) & 0x1F);
                    i++;
                    break;

                case 0xE3:
                    AreaX1 = (int)(palavra & 0x3FF);
                    AreaY1 = (int)((palavra >> 10) & 0x3FF);
                    i++;
                    break;

                case 0xE4:
                    AreaX2 = (int)(palavra & 0x3FF);
                    AreaY2 = (int)((palavra >> 10) & 0x3FF);
                    i++;
                    break;

                case 0xE5:
                    OffsetX = Assinar11((int)(palavra & 0x7FF));
                    OffsetY = Assinar11((int)((palavra >> 11) & 0x7FF));
                    i++;
                    break;

                case 0xE6:
                    ForcarBitMascara = (palavra & 1) != 0;
                    VerificarBitMascara = (palavra & 2) != 0;
                    i++;
                    break;

                default:
                    Log.AvisoUmaVez($"gp0-{comando:X2}", $"Comando GP0 não implementado: 0x{comando:X2}");
                    return;
            }
        }
    }

    public static void ExecutarLista(uint enderecoOt)
    {
        var visitados = new HashSet<uint>();
        uint endereco = enderecoOt;

        while ((endereco & 0x00FFFFFF) != 0x00FFFFFF)
        {
            if (!visitados.Add(endereco))
                throw new InvalidDataException($"Ciclo na ordering table em 0x{endereco:X8}.");

            uint cabecalho = Mem.U32(endereco);
            int quantidade = (int)(cabecalho >> 24);
            var palavras = new uint[quantidade];
            for (int i = 0; i < quantidade; i++)
                palavras[i] = Mem.U32(unchecked(endereco + 4u + (uint)(i * 4)));

            if (quantidade > 0)
                ExecutarGp0(palavras);

            endereco = 0x80000000u | (cabecalho & 0x00FFFFFF);
        }
    }

    public static void Apresentar()
    {
    }

    private static void PreencherRetangulo(uint comando, uint xy, uint wh)
    {
        int r = (int)(comando & 0xFF);
        int g = (int)((comando >> 8) & 0xFF);
        int b = (int)((comando >> 16) & 0xFF);
        ushort cor = (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));
        int x = (int)(xy & 0xFFFF);
        int y = (int)(xy >> 16);
        int largura = Math.Min((int)(wh & 0xFFFF), 1024);
        int altura = Math.Min((int)(wh >> 16), 512);

        for (int dy = 0; dy < altura; dy++)
        {
            int linha = ((y + dy) & 511) * 1024;
            for (int dx = 0; dx < largura; dx++)
                Vram[linha + ((x + dx) & 1023)] = cor;
        }
    }

    private static int Assinar11(int valor) => (valor & 0x400) != 0 ? valor - 0x800 : valor;
}
