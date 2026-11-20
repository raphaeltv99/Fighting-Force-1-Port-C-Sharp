using Raylib_cs;

namespace FF1.App;

public enum FonteEntrada
{
    Automatico,
    Teclado,
    Gamepad
}

public enum BotaoPs1
{
    Select,
    L3,
    R3,
    Start,
    Cima,
    Direita,
    Baixo,
    Esquerda,
    L2,
    R2,
    L1,
    R1,
    Triangulo,
    Circulo,
    X,
    Quadrado
}

public sealed class ConfiguracaoControles
{
    public ConfiguracaoJogador Jogador1 { get; set; } = ConfiguracaoJogador.Padrao(0);
    public ConfiguracaoJogador Jogador2 { get; set; } = ConfiguracaoJogador.Padrao(1);

    public void Normalizar()
    {
        Jogador1 ??= ConfiguracaoJogador.Padrao(0);
        Jogador2 ??= ConfiguracaoJogador.Padrao(1);
        Jogador1.Normalizar(0);
        Jogador2.Normalizar(1);
    }

    public ConfiguracaoJogador Obter(int porta) => porta switch
    {
        0 => Jogador1,
        1 => Jogador2,
        _ => throw new ArgumentOutOfRangeException(nameof(porta))
    };
}

public sealed class ConfiguracaoJogador
{
    public FonteEntrada Fonte { get; set; }
    public int IndiceGamepad { get; set; }
    public float ZonaMorta { get; set; } = 0.25f;
    public Dictionary<BotaoPs1, int> Teclas { get; set; } = new();
    public Dictionary<BotaoPs1, int> BotoesGamepad { get; set; } = new();

    public static ConfiguracaoJogador Padrao(int jogador)
    {
        var resultado = new ConfiguracaoJogador();
        resultado.RestaurarPadrao(jogador);
        return resultado;
    }

    public void RestaurarPadrao(int jogador)
    {
        Fonte = jogador == 0 ? FonteEntrada.Automatico : FonteEntrada.Gamepad;
        IndiceGamepad = jogador;
        ZonaMorta = 0.25f;
        Teclas = jogador == 0 ? TeclasPadraoJogador1() : TeclasPadraoJogador2();
        BotoesGamepad = BotoesPadrao();
    }

    public void Normalizar(int jogador)
    {
        if (!Enum.IsDefined(Fonte))
            Fonte = jogador == 0 ? FonteEntrada.Automatico : FonteEntrada.Gamepad;
        IndiceGamepad = Math.Clamp(IndiceGamepad, 0, 7);
        ZonaMorta = Math.Clamp(ZonaMorta, 0.05f, 0.95f);
        Teclas ??= new Dictionary<BotaoPs1, int>();
        BotoesGamepad ??= new Dictionary<BotaoPs1, int>();
        Dictionary<BotaoPs1, int> teclasPadrao = jogador == 0 ? TeclasPadraoJogador1() : TeclasPadraoJogador2();
        Dictionary<BotaoPs1, int> botoesPadrao = BotoesPadrao();
        foreach (BotaoPs1 botao in Enum.GetValues<BotaoPs1>())
        {
            Teclas.TryAdd(botao, teclasPadrao[botao]);
            BotoesGamepad.TryAdd(botao, botoesPadrao[botao]);
        }
    }

    public IReadOnlySet<BotaoPs1> ConflitosTeclado() => Conflitos(Teclas);
    public IReadOnlySet<BotaoPs1> ConflitosGamepad() => Conflitos(BotoesGamepad);

    private static IReadOnlySet<BotaoPs1> Conflitos(Dictionary<BotaoPs1, int> mapa) => mapa
        .GroupBy(item => item.Value)
        .Where(grupo => grupo.Key > 0 && grupo.Count() > 1)
        .SelectMany(grupo => grupo.Select(item => item.Key))
        .ToHashSet();

    private static Dictionary<BotaoPs1, int> TeclasPadraoJogador1() => new()
    {
        [BotaoPs1.Select] = (int)KeyboardKey.Backspace,
        [BotaoPs1.L3] = (int)KeyboardKey.Null,
        [BotaoPs1.R3] = (int)KeyboardKey.Null,
        [BotaoPs1.Start] = (int)KeyboardKey.Enter,
        [BotaoPs1.Cima] = (int)KeyboardKey.Up,
        [BotaoPs1.Direita] = (int)KeyboardKey.Right,
        [BotaoPs1.Baixo] = (int)KeyboardKey.Down,
        [BotaoPs1.Esquerda] = (int)KeyboardKey.Left,
        [BotaoPs1.L2] = (int)KeyboardKey.One,
        [BotaoPs1.R2] = (int)KeyboardKey.Two,
        [BotaoPs1.L1] = (int)KeyboardKey.Q,
        [BotaoPs1.R1] = (int)KeyboardKey.W,
        [BotaoPs1.Triangulo] = (int)KeyboardKey.S,
        [BotaoPs1.Circulo] = (int)KeyboardKey.X,
        [BotaoPs1.X] = (int)KeyboardKey.Z,
        [BotaoPs1.Quadrado] = (int)KeyboardKey.A
    };

    private static Dictionary<BotaoPs1, int> TeclasPadraoJogador2() =>
        Enum.GetValues<BotaoPs1>().ToDictionary(botao => botao, _ => (int)KeyboardKey.Null);

    private static Dictionary<BotaoPs1, int> BotoesPadrao() => new()
    {
        [BotaoPs1.Select] = (int)GamepadButton.MiddleLeft,
        [BotaoPs1.L3] = (int)GamepadButton.LeftThumb,
        [BotaoPs1.R3] = (int)GamepadButton.RightThumb,
        [BotaoPs1.Start] = (int)GamepadButton.MiddleRight,
        [BotaoPs1.Cima] = (int)GamepadButton.LeftFaceUp,
        [BotaoPs1.Direita] = (int)GamepadButton.LeftFaceRight,
        [BotaoPs1.Baixo] = (int)GamepadButton.LeftFaceDown,
        [BotaoPs1.Esquerda] = (int)GamepadButton.LeftFaceLeft,
        [BotaoPs1.L2] = (int)GamepadButton.LeftTrigger2,
        [BotaoPs1.R2] = (int)GamepadButton.RightTrigger2,
        [BotaoPs1.L1] = (int)GamepadButton.LeftTrigger1,
        [BotaoPs1.R1] = (int)GamepadButton.RightTrigger1,
        [BotaoPs1.Triangulo] = (int)GamepadButton.RightFaceUp,
        [BotaoPs1.Circulo] = (int)GamepadButton.RightFaceRight,
        [BotaoPs1.X] = (int)GamepadButton.RightFaceDown,
        [BotaoPs1.Quadrado] = (int)GamepadButton.RightFaceLeft
    };
}

public static class MapeadorControles
{
    public static ushort Ler(ConfiguracaoJogador configuracao, bool gamepadConectado,
                             Func<int, bool> teclaPressionada, Func<int, bool> botaoPressionado,
                             float eixoX = 0, float eixoY = 0)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        ArgumentNullException.ThrowIfNull(teclaPressionada);
        ArgumentNullException.ThrowIfNull(botaoPressionado);
        ushort resultado = 0;
        bool usarTeclado = configuracao.Fonte is FonteEntrada.Automatico or FonteEntrada.Teclado;
        bool usarGamepad = gamepadConectado
            && configuracao.Fonte is FonteEntrada.Automatico or FonteEntrada.Gamepad;

        foreach (BotaoPs1 botao in Enum.GetValues<BotaoPs1>())
        {
            bool pressionado = usarTeclado && configuracao.Teclas.TryGetValue(botao, out int tecla)
                && tecla > 0 && teclaPressionada(tecla);
            pressionado |= usarGamepad && configuracao.BotoesGamepad.TryGetValue(botao, out int fisico)
                && fisico >= 0 && botaoPressionado(fisico);
            if (pressionado)
                resultado |= (ushort)(1 << (int)botao);
        }

        if (usarGamepad)
        {
            float zona = configuracao.ZonaMorta;
            if (eixoX <= -zona) resultado |= (ushort)(1 << (int)BotaoPs1.Esquerda);
            if (eixoX >= zona) resultado |= (ushort)(1 << (int)BotaoPs1.Direita);
            if (eixoY <= -zona) resultado |= (ushort)(1 << (int)BotaoPs1.Cima);
            if (eixoY >= zona) resultado |= (ushort)(1 << (int)BotaoPs1.Baixo);
        }
        return resultado;
    }

    /// <summary>ESC no teclado também é START do jogador 1 (abre o menu do jogo em vez de fechar a janela).</summary>
    public static ushort AplicarEscComoStart(ushort botoes, int porta, ConfiguracaoJogador configuracao, bool escPressionado)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        bool teclado = configuracao.Fonte is FonteEntrada.Automatico or FonteEntrada.Teclado;
        return porta == 0 && teclado && escPressionado ? (ushort)(botoes | (1 << (int)BotaoPs1.Start)) : botoes;
    }

    public static bool ControleDisponivel(ConfiguracaoJogador configuracao, bool gamepadConectado) =>
        configuracao.Fonte switch
        {
            FonteEntrada.Teclado => true,
            FonteEntrada.Gamepad => gamepadConectado,
            _ => true
        };
}
