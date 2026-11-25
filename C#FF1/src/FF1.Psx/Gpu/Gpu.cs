namespace FF1.Psx;

public static partial class Gpu
{
    // PX/PY: posição precisa da geometria opcional (T12.1); NaN = sem posição precisa. Só o rasterizador
    // ampliado usa PX/PY/Z; o canônico continua só com os inteiros X/Y.
    private readonly record struct VerticeGpu(int X, int Y, int R, int G, int B, int U, int V,
        double PX = double.NaN, double PY = double.NaN, double Z = 0, bool DoGte = false, ulong Id = 0)
    {
        public double XR => double.IsNaN(PX) ? X : PX;
        public double YR => double.IsNaN(PY) ? Y : PY;
    }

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
    public static long RevisaoTransferenciasVram { get; private set; }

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

                case 0x80:
                    if (i + 3 >= palavras.Length)
                        throw new InvalidDataException("Pacote GP0 0x80 incompleto.");
                    CopiarRetanguloVram(palavras[i + 1], palavras[i + 2], palavras[i + 3]);
                    i += 4;
                    break;

                case 0xA0:
                    if (i + 2 >= palavras.Length)
                        throw new InvalidDataException("Pacote GP0 0xA0 incompleto.");
                    int larguraA0 = (int)(palavras[i + 2] & 0xFFFF);
                    int alturaA0 = (int)(palavras[i + 2] >> 16);
                    ValidarDimensoesTransferencia(larguraA0, alturaA0);
                    long quantidadePixels = (long)larguraA0 * alturaA0;
                    long quantidadePalavrasA0 = (quantidadePixels + 1) / 2;
                    if (i + 3L + quantidadePalavrasA0 > palavras.Length)
                        throw new InvalidDataException("Dados insuficientes no pacote GP0 0xA0.");
                    int xA0 = (int)(palavras[i + 1] & 0xFFFF);
                    int yA0 = (int)(palavras[i + 1] >> 16);
                    var placaA0 = Placa;
                    for (int indicePixel = 0; indicePixel < quantidadePixels; indicePixel++)
                    {
                        uint dados = palavras[i + 3 + indicePixel / 2];
                        ushort pixel = (ushort)(indicePixel % 2 == 0 ? dados : dados >> 16);
                        int x = xA0 + indicePixel % larguraA0;
                        int y = yA0 + indicePixel / larguraA0;
                        Vram[IndiceVram(x, y)] = pixel;
                        if (placaA0 == null) SincronizarPixelAlta(x, y, pixel);
                    }
                    MarcarAlterado(xA0, yA0, larguraA0, alturaA0);
                    placaA0?.GpuSincronizarRegiao(Vram, xA0 & 1023, yA0 & 511, larguraA0, alturaA0);
                    RevisaoTransferenciasVram++;
                    i += 3 + (int)quantidadePalavrasA0;
                    break;

                case >= 0x20 and <= 0x23:
                case >= 0x24 and <= 0x27:
                case >= 0x28 and <= 0x2B:
                case >= 0x2C and <= 0x2F:
                case >= 0x30 and <= 0x33:
                case >= 0x34 and <= 0x37:
                case >= 0x38 and <= 0x3B:
                case >= 0x3C and <= 0x3F:
                    ExecutarPoligono(palavras, ref i, comando);
                    break;

                case >= 0x40 and <= 0x43:
                case >= 0x48 and <= 0x4B:
                case >= 0x50 and <= 0x53:
                case >= 0x58 and <= 0x5B:
                    ExecutarLinha(palavras, ref i, comando);
                    break;

                case >= 0x60 and <= 0x7F:
                    ExecutarRetangulo(palavras, ref i, comando);
                    break;

                case 0xE1:
                    AtualizarTexpage((int)(palavra & 0x1FF));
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
        if (!Exibicao24Bits && Placa is { } placa)
        {
            LimparTriangulosModernos();
            placa.GpuApresentar(ExibicaoX, ExibicaoY, ExibicaoLargura, ExibicaoAltura, ExibicaoLigada);
            return;
        }
        if (_escalaInterna > 1 && !Exibicao24Bits && Plataforma.Janela is IJanelaRenderizacaoModerna moderna
            && moderna.RenderizacaoModernaAtiva)
        {
            try
            {
                moderna.ApresentarQuadroRenderizacaoModerna(
                    Vram, _vramAlta, 1024 * _escalaInterna, 512 * _escalaInterna,
                    ExibicaoX * _escalaInterna, ExibicaoY * _escalaInterna,
                    ExibicaoLargura * _escalaInterna, ExibicaoAltura * _escalaInterna,
                    ExibicaoLigada, _triangulosModernos);
            }
            finally
            {
                LimparTriangulosModernos();
            }
            return;
        }
        LimparTriangulosModernos();
        if (_escalaInterna > 1 && !Exibicao24Bits && Plataforma.Janela is IJanelaAltaResolucao alta)
        {
            alta.ApresentarQuadroAltaResolucao(_vramAlta, 1024 * _escalaInterna, 512 * _escalaInterna,
                ExibicaoX * _escalaInterna, ExibicaoY * _escalaInterna,
                ExibicaoLargura * _escalaInterna, ExibicaoAltura * _escalaInterna, ExibicaoLigada);
            return;
        }
        Plataforma.Janela.ApresentarQuadro(
            Vram, ExibicaoX, ExibicaoY, ExibicaoLargura, ExibicaoAltura, Exibicao24Bits, ExibicaoLigada);
    }

    internal static void ResetarEstado(bool limparVram)
    {
        if (limparVram)
        {
            Array.Clear(Vram);
            if (_escalaInterna > 1) Array.Clear(_vramAlta);
            MarcarTudoAlterado();
            Placa?.GpuSincronizarRegiao(Vram, 0, 0, 1024, 512);
            RevisaoTransferenciasVram++;
        }

        Texpage = 0;
        ModoSemitransparencia = 0;
        ProfundidadeTextura = 0;
        Dither = false;
        DesenharNaAreaExibida = false;
        TexturaDesligada = false;
        JanelaMascaraX = 0;
        JanelaMascaraY = 0;
        JanelaDesvioX = 0;
        JanelaDesvioY = 0;
        AreaX1 = 0;
        AreaY1 = 0;
        AreaX2 = 0;
        AreaY2 = 0;
        OffsetX = 0;
        OffsetY = 0;
        ForcarBitMascara = false;
        VerificarBitMascara = false;
        ExibicaoX = 0;
        ExibicaoY = 0;
        ExibicaoLargura = 0;
        ExibicaoAltura = 0;
        ExibicaoEntrelaçada = false;
        Exibicao24Bits = false;
        ExibicaoLigada = false;
    }

    internal static int IndiceVram(int x, int y) => (y & 511) * 1024 + (x & 1023);

    private static void CopiarRetanguloVram(uint origem, uint destino, uint wh)
    {
        int largura = (int)(wh & 0xFFFF);
        int altura = (int)(wh >> 16);
        ValidarDimensoesTransferencia(largura, altura);

        int xOrigem = (int)(origem & 0xFFFF);
        int yOrigem = (int)(origem >> 16);
        int xDestino = (int)(destino & 0xFFFF);
        int yDestino = (int)(destino >> 16);
        var pixels = new ushort[largura * altura];
        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
                pixels[y * largura + x] = Vram[IndiceVram(xOrigem + x, yOrigem + y)];
        }

        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
                Vram[IndiceVram(xDestino + x, yDestino + y)] = pixels[y * largura + x];
        }
        SincronizarRetanguloAlta(xDestino, yDestino, largura, altura);
        RevisaoTransferenciasVram++;
    }

    internal static void ValidarDimensoesTransferencia(int largura, int altura)
    {
        if (largura < 0 || largura > 1024 || altura < 0 || altura > 512)
            throw new InvalidDataException($"Dimensões de transferência GPU inválidas: {largura}×{altura}.");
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
        PreencherAlta(x, y, largura, altura, cor);
    }

    private static void ExecutarRetangulo(uint[] palavras, ref int i, byte comando)
    {
        int baseComando = comando & 0xFC;
        bool texturizado = baseComando is 0x64 or 0x6C or 0x74 or 0x7C;
        bool tamanhoVariavel = baseComando is 0x60 or 0x64;
        int quantidade = tamanhoVariavel ? (texturizado ? 4 : 3) : (texturizado ? 3 : 2);

        if (i + quantidade > palavras.Length)
            throw new InvalidDataException($"Pacote GP0 0x{comando:X2} incompleto.");

        uint cor = palavras[i];
        uint xy = palavras[i + 1];
        uint uvClut = texturizado ? palavras[i + 2] : 0;
        uint wh = tamanhoVariavel ? palavras[i + quantidade - 1] : 0;
        int largura = tamanhoVariavel
            ? (int)(wh & 0xFFFF)
            : baseComando is 0x68 or 0x6C ? 1 : baseComando is 0x70 or 0x74 ? 8 : 16;
        int altura = tamanhoVariavel
            ? (int)(wh >> 16)
            : baseComando is 0x68 or 0x6C ? 1 : baseComando is 0x70 or 0x74 ? 8 : 16;

        DesenharRetangulo(comando, cor, xy, uvClut, largura, altura, texturizado);
        i += quantidade;
    }

    private static void ExecutarPoligono(uint[] palavras, ref int i, byte comando)
    {
        int baseComando = comando & 0xFC;
        bool texturizado = baseComando is 0x24 or 0x2C or 0x34 or 0x3C;
        bool quadrilatero = baseComando is 0x28 or 0x2C or 0x38 or 0x3C;
        bool gouraud = baseComando is 0x30 or 0x34 or 0x38 or 0x3C;
        int quantidadeVertices = quadrilatero ? 4 : 3;
        int quantidadePalavras = 1;
        for (int indice = 0; indice < quantidadeVertices; indice++)
        {
            if (gouraud && indice > 0)
                quantidadePalavras++;
            quantidadePalavras++;
            if (texturizado)
                quantidadePalavras++;
        }

        if (i + quantidadePalavras > palavras.Length)
            throw new InvalidDataException($"Pacote GP0 0x{comando:X2} incompleto.");

        var vertices = new VerticeGpu[quantidadeVertices];
        uint corUnica = palavras[i];
        uint uvClut = 0;
        int indicePalavra = i + 1;
        for (int indice = 0; indice < quantidadeVertices; indice++)
        {
            uint cor = gouraud && indice > 0 ? palavras[indicePalavra++] : corUnica;
            uint xy = palavras[indicePalavra++];
            uint uv = texturizado ? palavras[indicePalavra++] : 0;
            if (indice == 0)
                uvClut = uv;
            else if (indice == 1 && texturizado)
                AtualizarTexpage((int)((uv >> 16) & 0x1FF));
            vertices[indice] = CriarVertice(xy, cor, uv);
        }

        bool crua = (comando & 1) != 0;
        bool semitransparente = (comando & 2) != 0;
        DesenharTriangulo(vertices[0], vertices[1], vertices[2], texturizado, crua, semitransparente, uvClut);
        if (quadrilatero)
            DesenharTriangulo(vertices[1], vertices[2], vertices[3], texturizado, crua, semitransparente, uvClut);

        i += quantidadePalavras;
    }

    private static void ExecutarLinha(uint[] palavras, ref int i, byte comando)
    {
        int baseComando = comando & 0xFC;
        bool polilinha = baseComando is 0x48 or 0x58;
        bool gouraud = baseComando is 0x50 or 0x58;
        bool semitransparente = (comando & 2) != 0;

        if (polilinha)
        {
            ExecutarPolilinha(palavras, ref i, comando, gouraud, semitransparente);
            return;
        }

        int quantidade = gouraud ? 4 : 3;
        if (i + quantidade > palavras.Length)
            throw new InvalidDataException($"Pacote GP0 0x{comando:X2} incompleto.");

        uint cor0 = palavras[i];
        VerticeGpu v0 = CriarVertice(palavras[i + 1], cor0);
        VerticeGpu v1 = gouraud
            ? CriarVertice(palavras[i + 3], palavras[i + 2])
            : CriarVertice(palavras[i + 2], cor0);
        DesenharLinha(v0, v1, semitransparente);
        i += quantidade;
    }

    private static void ExecutarPolilinha(
        uint[] palavras, ref int i, byte comando, bool gouraud, bool semitransparente)
    {
        var vertices = new List<VerticeGpu>();
        uint cor = palavras[i];
        int indice = i + 1;
        if (indice >= palavras.Length)
            throw new InvalidDataException($"Polilinha GP0 0x{comando:X2} incompleta.");

        vertices.Add(CriarVertice(palavras[indice++], cor));
        bool terminou = false;
        while (indice < palavras.Length)
        {
            if (EhFimPolilinha(palavras[indice]))
            {
                indice++;
                terminou = true;
                break;
            }

            if (gouraud)
            {
                cor = palavras[indice++];
                if (indice >= palavras.Length || EhFimPolilinha(palavras[indice]))
                    throw new InvalidDataException($"Polilinha GP0 0x{comando:X2} sem vértice após a cor.");
            }

            vertices.Add(CriarVertice(palavras[indice++], cor));
        }

        if (!terminou || vertices.Count < 2)
            throw new InvalidDataException($"Polilinha GP0 0x{comando:X2} sem terminador ou com menos de dois vértices.");

        for (int indiceVertice = 0; indiceVertice < vertices.Count - 1; indiceVertice++)
            DesenharLinha(vertices[indiceVertice], vertices[indiceVertice + 1], semitransparente, indiceVertice > 0);

        i = indice;
    }

    private static bool EhFimPolilinha(uint palavra) =>
        (palavra & 0xF000F000) == 0x50005000;

    private static void DesenharLinha(
        VerticeGpu inicio, VerticeGpu fim, bool semitransparente, bool pularInicio = false)
    {
        int dx = Math.Abs(fim.X - inicio.X);
        int sx = inicio.X < fim.X ? 1 : -1;
        int dy = -Math.Abs(fim.Y - inicio.Y);
        int sy = inicio.Y < fim.Y ? 1 : -1;
        int erro = dx + dy;
        int passos = Math.Max(dx, -dy);
        int x = inicio.X;
        int y = inicio.Y;
        int passo = 0;

        while (true)
        {
            if ((!pularInicio || passo > 0)
                && x >= AreaX1 && x <= AreaX2 && y >= AreaY1 && y <= AreaY2
                && x >= 0 && x < 1024 && y >= 0 && y < 512)
            {
                double t = passos == 0 ? 0 : (double)passo / passos;
                int r = Interpolar(inicio.R, fim.R, t);
                int g = Interpolar(inicio.G, fim.G, t);
                int b = Interpolar(inicio.B, fim.B, t);
                ushort pixel = (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));
                EscreverPixel(x, y, pixel, semitransparente, false, false);
                MarcarAlterado(x, y, 1, 1);
                if (Placa is { } placaLinha) placaLinha.GpuSincronizarRegiao(Vram, x, y, 1, 1);
                else SincronizarPixelAlta(x, y, Vram[IndiceVram(x, y)]);
            }

            if (x == fim.X && y == fim.Y)
                break;

            int erroDuplo = erro * 2;
            if (erroDuplo >= dy)
            {
                erro += dy;
                x += sx;
            }
            if (erroDuplo <= dx)
            {
                erro += dx;
                y += sy;
            }
            passo++;
        }
    }

    private static VerticeGpu CriarVertice(uint xy, uint cor, uint uv = 0)
    {
        int x = Assinar11((int)(xy & 0x7FF)) + OffsetX;
        int y = Assinar11((int)((xy >> 16) & 0x7FF)) + OffsetY;
        double px = double.NaN, py = double.NaN, z = 0;
        ulong id = 0;
        if (_escalaInterna > 1 && GeometriaPrecisa.TentarObter(xy, out VerticePreciso preciso))
        {
            // Só a fração muda: soma ao inteiro já deslocado (OffsetX/Y e 11 bits) a diferença entre o
            // valor preciso e o SXY inteiro que o GTE gravou.
            px = x + (preciso.X - (short)xy);
            py = y + (preciso.Y - (short)(xy >> 16));
            z = preciso.Z;
            if (CamadaPc.Interpolar60) id = preciso.Id;
        }
        // T15.3: além de widescreen/60 FPS, o catálogo HD usa esta origem comprovada para não aplicar uma
        // substituição de HUD a uma página que também apareça num modelo ou cenário.
        bool doGte = _escalaInterna > 1 && GeometriaPrecisa.VeioDoGte(xy);
        return new VerticeGpu(x, y,
            (int)(cor & 0xFF),
            (int)((cor >> 8) & 0xFF),
            (int)((cor >> 16) & 0xFF),
            (int)(uv & 0xFF),
            (int)((uv >> 8) & 0xFF),
            px, py, z, doGte, id);
    }

    private static void DesenharTriangulo(
        VerticeGpu v0, VerticeGpu v1, VerticeGpu v2,
        bool texturizado = false, bool crua = false, bool semitransparente = false, uint uvClut = 0)
    {
        int minimoX = Math.Min(v0.X, Math.Min(v1.X, v2.X));
        int maximoX = Math.Max(v0.X, Math.Max(v1.X, v2.X));
        int minimoY = Math.Min(v0.Y, Math.Min(v1.Y, v2.Y));
        int maximoY = Math.Max(v0.Y, Math.Max(v1.Y, v2.Y));
        if (maximoX - minimoX > 1023 || maximoY - minimoY > 511)
            return;

        long area = Area(v0, v1, v2);
        if (area == 0)
            return;
        if (area < 0)
        {
            (v1, v2) = (v2, v1);
            area = -area;
        }

        int esquerda = Math.Max(Math.Max(minimoX, AreaX1), 0);
        int direita = Math.Min(Math.Min(maximoX - 1, AreaX2), 1023);
        int topo = Math.Max(Math.Max(minimoY, AreaY1), 0);
        int baseLinha = Math.Min(Math.Min(maximoY - 1, AreaY2), 511);
        if (esquerda > direita || topo > baseLinha)
            return;

        if (texturizado && ProfundidadeTextura > 2)
        {
            Log.AvisoUmaVez(
                $"gpu-profundidade-{ProfundidadeTextura}",
                $"Profundidade de textura GP0 não suportada: {ProfundidadeTextura}.");
            return;
        }

        long areaAmostrada = area * 2;
        for (int y = topo; y <= baseLinha; y++)
        {
            int py2 = y * 2 + 1;
            for (int x = esquerda; x <= direita; x++)
            {
                int px2 = x * 2 + 1;
                long e0 = Aresta(v1, v2, px2, py2);
                long e1 = Aresta(v2, v0, px2, py2);
                long e2 = Aresta(v0, v1, px2, py2);
                if (!Dentro(e0, v1, v2) || !Dentro(e1, v2, v0) || !Dentro(e2, v0, v1))
                    continue;

                double w0 = (double)e0 / areaAmostrada;
                double w1 = (double)e1 / areaAmostrada;
                double w2 = (double)e2 / areaAmostrada;
                ushort pixel;
                bool texelSemitransparente = false;
                if (texturizado)
                {
                    int u = Interpolar(v0.U, v1.U, v2.U, w0, w1, w2) & 0xFF;
                    int v = Interpolar(v0.V, v1.V, v2.V, w0, w1, w2) & 0xFF;
                    ushort texel = LerTexel(u, v, uvClut);
                    if (texel == 0)
                        continue;
                    texelSemitransparente = (texel & 0x8000) != 0;

                    if (crua)
                    {
                        pixel = (ushort)(texel & 0x7FFF);
                    }
                    else
                    {
                        int r = Interpolar(v0.R, v1.R, v2.R, w0, w1, w2);
                        int g = Interpolar(v0.G, v1.G, v2.G, w0, w1, w2);
                        int b = Interpolar(v0.B, v1.B, v2.B, w0, w1, w2);
                        pixel = Modular(texel, r, g, b);
                    }
                }
                else
                {
                    int r = Interpolar(v0.R, v1.R, v2.R, w0, w1, w2);
                    int g = Interpolar(v0.G, v1.G, v2.G, w0, w1, w2);
                    int b = Interpolar(v0.B, v1.B, v2.B, w0, w1, w2);
                    pixel = (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));
                }

                EscreverPixel(x, y, pixel, semitransparente, texturizado, texelSemitransparente);
            }
        }
        MarcarAlterado(esquerda, topo, direita - esquerda + 1, baseLinha - topo + 1);
        if (Placa is { } placa)
        {
            // Bit de máscara: a placa não o reproduz; a região sai da canônica (fiel, em 1x).
            if (ForcarBitMascara || VerificarBitMascara)
                placa.GpuSincronizarRegiao(Vram, esquerda, topo, direita - esquerda + 1, baseLinha - topo + 1);
            else
                EnviarTrianguloPlaca(placa, v0, v1, v2, texturizado, crua, semitransparente, uvClut);
            return;
        }
        RasterizarTrianguloAlta(v0, v1, v2, texturizado, crua, semitransparente, uvClut);
        RegistrarTrianguloModerno(v0, v1, v2, texturizado, crua, semitransparente, uvClut);
    }

    internal static void AtualizarTexpage(int texpage)
    {
        Texpage = texpage & 0x1FF;
        ModoSemitransparencia = (Texpage >> 5) & 3;
        ProfundidadeTextura = (Texpage >> 7) & 3;
    }

    private static long Area(VerticeGpu a, VerticeGpu b, VerticeGpu c) =>
        (long)(b.X - a.X) * (c.Y - a.Y) - (long)(b.Y - a.Y) * (c.X - a.X);

    private static long Aresta(VerticeGpu a, VerticeGpu b, int px2, int py2) =>
        (long)(b.X - a.X) * (py2 - 2 * a.Y) - (long)(b.Y - a.Y) * (px2 - 2 * a.X);

    private static bool Dentro(long valor, VerticeGpu a, VerticeGpu b) =>
        valor > 0 || (valor == 0 && BordaSuperiorEsquerda(a, b));

    private static bool BordaSuperiorEsquerda(VerticeGpu a, VerticeGpu b) =>
        b.Y < a.Y || (b.Y == a.Y && b.X > a.X);

    private static int Interpolar(int c0, int c1, int c2, double w0, double w1, double w2) =>
        Math.Clamp((int)(c0 * w0 + c1 * w1 + c2 * w2), 0, 255);

    private static int Interpolar(int c0, int c1, double t) =>
        Math.Clamp((int)(c0 + (c1 - c0) * t), 0, 255);

    private static void DesenharRetangulo(
        byte comando, uint cor, uint xy, uint uvClut, int largura, int altura, bool texturizado)
    {
        if (largura <= 0 || altura <= 0)
            return;

        int x = Assinar11((int)(xy & 0x7FF)) + OffsetX;
        int y = Assinar11((int)((xy >> 16) & 0x7FF)) + OffsetY;
        int esquerda = Math.Max(Math.Max(x, AreaX1), 0);
        int direita = Math.Min(Math.Min(x + largura - 1, AreaX2), 1023);
        int topo = Math.Max(Math.Max(y, AreaY1), 0);
        int baseLinha = Math.Min(Math.Min(y + altura - 1, AreaY2), 511);
        if (esquerda > direita || topo > baseLinha)
            return;

        if (texturizado && ProfundidadeTextura > 2)
        {
            Log.AvisoUmaVez(
                $"gpu-profundidade-{ProfundidadeTextura}",
                $"Profundidade de textura GP0 não suportada: {ProfundidadeTextura}.");
            return;
        }

        int r = (int)(cor & 0xFF);
        int g = (int)((cor >> 8) & 0xFF);
        int b = (int)((cor >> 16) & 0xFF);
        ushort corSolida = (ushort)(((b >> 3) << 10) | ((g >> 3) << 5) | (r >> 3));
        int uInicial = (int)(uvClut & 0xFF);
        int vInicial = (int)((uvClut >> 8) & 0xFF);

        for (int dy = topo; dy <= baseLinha; dy++)
        {
            int v = (vInicial + dy - y) & 0xFF;
            for (int dx = esquerda; dx <= direita; dx++)
            {
                ushort pixel = corSolida;
                bool texelSemitransparente = false;
                if (texturizado)
                {
                    int u = (uInicial + dx - x) & 0xFF;
                    ushort texel = LerTexel(u, v, uvClut);
                    if (texel == 0)
                        continue;

                    texelSemitransparente = (texel & 0x8000) != 0;
                    pixel = (comando & 1) != 0 ? (ushort)(texel & 0x7FFF) : Modular(texel, r, g, b);
                }

                EscreverPixel(dx, dy, pixel, (comando & 2) != 0, texturizado, texelSemitransparente);
            }
        }
        MarcarAlterado(esquerda, topo, direita - esquerda + 1, baseLinha - topo + 1);
        if (Placa is { } placa)
        {
            if (ForcarBitMascara || VerificarBitMascara)
                placa.GpuSincronizarRegiao(Vram, esquerda, topo, direita - esquerda + 1, baseLinha - topo + 1);
            else
                EnviarRetanguloPlaca(placa, comando, cor, x, y, uvClut, esquerda, direita, topo, baseLinha, texturizado);
            return;
        }
        RasterizarRetanguloAlta(comando, cor, x, y, uvClut, esquerda, direita, topo, baseLinha, texturizado);
        RegistrarRetanguloModerno(comando, cor, x, y, uvClut, esquerda, direita, topo, baseLinha, texturizado);
    }

    private static ushort LerTexel(int u, int v, uint uvClut)
    {
        u = (u & ~(JanelaMascaraX * 8)) | ((JanelaDesvioX & JanelaMascaraX) * 8);
        v = (v & ~(JanelaMascaraY * 8)) | ((JanelaDesvioY & JanelaMascaraY) * 8);

        int baseX = (Texpage & 0xF) * 64;
        int baseY = ((Texpage >> 4) & 1) * 256;
        int x;
        ushort palavra;
        int indice;

        switch (ProfundidadeTextura)
        {
            case 0:
                x = (baseX + u / 4) & 1023;
                palavra = Vram[((baseY + v) & 511) * 1024 + x];
                indice = (palavra >> ((u & 3) * 4)) & 0xF;
                break;

            case 1:
                x = (baseX + u / 2) & 1023;
                palavra = Vram[((baseY + v) & 511) * 1024 + x];
                indice = (palavra >> ((u & 1) * 8)) & 0xFF;
                break;

            default:
                x = (baseX + u) & 1023;
                return Vram[((baseY + v) & 511) * 1024 + x];
        }

        int clut = (int)(uvClut >> 16);
        int clutX = (clut & 0x3F) * 16;
        int clutY = (clut >> 6) & 0x1FF;
        return Vram[clutY * 1024 + ((clutX + indice) & 1023)];
    }

    private static ushort Modular(ushort texel, int r, int g, int b)
    {
        int tr = texel & 0x1F;
        int tg = (texel >> 5) & 0x1F;
        int tb = (texel >> 10) & 0x1F;
        int mr = Math.Min(31, (tr * r) >> 7);
        int mg = Math.Min(31, (tg * g) >> 7);
        int mb = Math.Min(31, (tb * b) >> 7);
        return (ushort)((mb << 10) | (mg << 5) | mr);
    }

    private static void EscreverPixel(
        int x, int y, ushort pixel, bool semitransparente, bool texturizado, bool texelSemitransparente)
    {
        int indice = (y & 511) * 1024 + (x & 1023);
        ushort destino = Vram[indice];
        if (VerificarBitMascara && (destino & 0x8000) != 0)
            return;

        if (semitransparente && (!texturizado || texelSemitransparente))
            pixel = Misturar(destino, pixel);
        if (ForcarBitMascara)
            pixel |= 0x8000;

        Vram[indice] = pixel;
    }

    private static ushort Misturar(ushort fundo, ushort frente)
    {
        int r = MisturarCanal(fundo & 0x1F, frente & 0x1F);
        int g = MisturarCanal((fundo >> 5) & 0x1F, (frente >> 5) & 0x1F);
        int b = MisturarCanal((fundo >> 10) & 0x1F, (frente >> 10) & 0x1F);
        return (ushort)((b << 10) | (g << 5) | r);
    }

    private static int MisturarCanal(int fundo, int frente) => ModoSemitransparencia switch
    {
        0 => (fundo / 2) + (frente / 2),
        1 => Math.Min(31, fundo + frente),
        2 => Math.Max(0, fundo - frente),
        3 => Math.Min(31, fundo + frente / 4),
        _ => throw new InvalidOperationException($"Modo de semitransparência inválido: {ModoSemitransparencia}.")
    };

    private static int Assinar11(int valor) => (valor & 0x400) != 0 ? valor - 0x800 : valor;
}
