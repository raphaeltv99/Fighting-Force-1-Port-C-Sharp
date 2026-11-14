namespace FF1.Psx;

public static class Controles
{
    private static uint _buffer1;
    private static uint _buffer2;
    private static int _tamanho1;
    private static int _tamanho2;
    private static bool _ligado;

    public static void Inicializar(uint buffer1, int tamanho1, uint buffer2, int tamanho2)
    {
        _buffer1 = buffer1;
        _tamanho1 = tamanho1;
        _buffer2 = buffer2;
        _tamanho2 = tamanho2;
        _ligado = false;
        Log.Info($"InitPAD buffer1=0x{buffer1:X8} tamanho1=0x{tamanho1:X} buffer2=0x{buffer2:X8} tamanho2=0x{tamanho2:X}");
    }

    public static void Iniciar() => _ligado = true;

    public static void Parar() => _ligado = false;

    public static void AtualizarBuffers()
    {
        if (!_ligado)
            return;

        AtualizarBuffer(0, _buffer1, _tamanho1);
        AtualizarBuffer(1, _buffer2, _tamanho2);
    }

    private static void AtualizarBuffer(int porta, uint endereco, int tamanho)
    {
        if (endereco == 0)
            return;
        if (tamanho < 4)
            throw new InvalidOperationException($"Buffer PAD da porta {porta} pequeno demais: {tamanho} bytes.");

        ushort botoes = unchecked((ushort)~Plataforma.Janela.LerBotoes(porta));
        Mem.W8(endereco, Plataforma.Janela.ControleConectado(porta) ? 0u : 0xFFu);
        Mem.W8(unchecked(endereco + 1), 0x41);
        Mem.W8(unchecked(endereco + 2), (uint)(botoes & 0xFF));
        Mem.W8(unchecked(endereco + 3), (uint)(botoes >> 8));
    }
}
