using FF1.App;
using Raylib_cs;

namespace FF1.Tests;

[TestFixture]
public sealed class ConfiguracaoTests
{
    private string _pasta = null!;

    [SetUp]
    public void Preparar()
    {
        _pasta = Path.Combine(Path.GetTempPath(), "ff1_config_testes", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_pasta);
    }

    [TearDown]
    public void Limpar()
    {
        if (Directory.Exists(_pasta))
            Directory.Delete(_pasta, true);
    }

    [Test]
    public void Salva_e_carrega_configuracao_versionada()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        var original = new ConfiguracaoUsuario { UltimaSecao = "Vídeo" };
        original.Controles.Jogador1.Teclas[BotaoPs1.X] = (int)KeyboardKey.Space;

        ArmazenamentoConfiguracao.Salvar(caminho, original);
        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Vídeo"));
            Assert.That(carregada.Controles.Jogador1.Teclas[BotaoPs1.X], Is.EqualTo((int)KeyboardKey.Space));
            Assert.That(File.Exists(caminho + ".tmp"), Is.False);
        });
    }

    [Test]
    public void Configuracao_corrompida_e_preservada_e_recupera_padrao()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        File.WriteAllText(caminho, "{ isto não é json");

        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Jogar"));
            Assert.That(File.Exists(caminho), Is.False);
            Assert.That(File.Exists(caminho + ".corrompido"), Is.True);
        });
    }

    [Test]
    public void Configuracao_antiga_e_normalizada_para_versao_atual()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        File.WriteAllText(caminho, "{\"Versao\":0,\"UltimaSecao\":\"\"}");

        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Jogar"));
        });
    }

    [Test]
    public void Modos_automatizados_nao_abrem_launcher()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Opcoes.Ler(new[] { "--sem-janela" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--quadros", "1" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--entrada", "teste.txt" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--sem-launcher" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(Array.Empty<string>()).DeveAbrirLauncher, Is.True);
        });
    }

    [Test]
    public void Mapeamento_combina_teclado_gamepad_e_analogico_na_mascara_ps1()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(0);
        int teclaCima = jogador.Teclas[BotaoPs1.Cima];
        int botaoCirculo = jogador.BotoesGamepad[BotaoPs1.Circulo];

        ushort mascara = MapeadorControles.Ler(jogador, true,
            tecla => tecla == teclaCima,
            botao => botao == botaoCirculo,
            eixoX: -0.8f,
            eixoY: 0);

        ushort esperado = (ushort)((1 << (int)BotaoPs1.Cima)
            | (1 << (int)BotaoPs1.Circulo)
            | (1 << (int)BotaoPs1.Esquerda));
        Assert.That(mascara, Is.EqualTo(esperado));
    }

    [Test]
    public void Conflitos_ignoram_tecla_nula_e_detectam_duplicata_real()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(0);
        jogador.Teclas[BotaoPs1.X] = (int)KeyboardKey.Space;
        jogador.Teclas[BotaoPs1.Circulo] = (int)KeyboardKey.Space;

        IReadOnlySet<BotaoPs1> conflitos = jogador.ConflitosTeclado();

        Assert.That(conflitos, Is.EquivalentTo(new[] { BotaoPs1.X, BotaoPs1.Circulo }));
    }

    [Test]
    public void Fonte_gamepad_exige_conexao_e_teclado_nao()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(1);
        Assert.That(MapeadorControles.ControleDisponivel(jogador, false), Is.False);
        jogador.Fonte = FonteEntrada.Teclado;
        Assert.That(MapeadorControles.ControleDisponivel(jogador, false), Is.True);
    }
}
