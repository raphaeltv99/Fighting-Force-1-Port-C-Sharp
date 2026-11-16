using FF1.App;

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

        ArmazenamentoConfiguracao.Salvar(caminho, original);
        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Vídeo"));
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
}
