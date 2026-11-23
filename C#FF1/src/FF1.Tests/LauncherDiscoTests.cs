using FF1.App;
using NUnit.Framework;

namespace FF1.Tests;

// T13.3 — escolha e validação da imagem do disco no launcher.
[NonParallelizable]
public class LauncherDiscoTests
{
    private string _pasta = null!;

    [SetUp]
    public void Antes() => _pasta = Directory.CreateTempSubdirectory("ff1_disco_").FullName;

    [TearDown]
    public void Depois()
    {
        try { Directory.Delete(_pasta, true); } catch (IOException) { }
    }

    [Test]
    public void Validacao_classifica_sem_imagem_inexistente_iso_lixo_e_o_disco_real()
    {
        string iso = Path.Combine(_pasta, "jogo.iso");
        File.WriteAllBytes(iso, new byte[4096]);
        string lixo = Path.Combine(_pasta, "lixo.bin");
        File.WriteAllBytes(lixo, new byte[2352 * 32]);
        Assert.Multiple(() =>
        {
            Assert.That(ValidadorDisco.Validar("").Estado, Is.EqualTo(EstadoDisco.NaoEscolhido));
            Assert.That(ValidadorDisco.Validar(Path.Combine(_pasta, "nao.cue")).Estado, Is.EqualTo(EstadoDisco.Incompativel));
            Assert.That(ValidadorDisco.Validar(iso).Estado, Is.EqualTo(EstadoDisco.Incompativel));
            ResultadoDisco r = ValidadorDisco.Validar(lixo);
            Assert.That(r.Estado, Is.EqualTo(EstadoDisco.Incompativel));
            Assert.That(r.PodeJogar, Is.False);
            // Um .bin sozinho (sem .cue nem audio/ ao lado): o jogo certo, mas sem as faixas de música.
            string pasta = string.Empty;
            try
            {
                ResultadoDisco sozinho = ValidadorDisco.Validar(ImagemJogadorTests.Disc01Sozinho(out pasta));
                Assert.That(sozinho.Estado, Is.EqualTo(EstadoDisco.ValidoSemMusica));
                Assert.That(sozinho.PodeJogar, Is.True);
            }
            finally { ImagemJogadorTests.ApagarPasta(pasta); }
            // O DISC01.bin da pasta dados (fase 1): DISC.cue + audio/TRACKnn.raw ao lado, com música.
            ResultadoDisco real = ValidadorDisco.Validar(CdTests.CaminhoDisc01());
            Assert.That(real.Estado, Is.EqualTo(EstadoDisco.Valido));
            Assert.That(real.PodeJogar, Is.True);
        });
    }

    [Test]
    public void Imagem_escolhida_persiste_e_entrada_arrastada_e_normalizada()
    {
        string bin = Path.Combine(_pasta, "Fighting Force (USA).bin");
        File.WriteAllBytes(bin, new byte[2352]);
        File.WriteAllText(Path.ChangeExtension(bin, ".cue"), "");
        Assert.That(EditorDiscoRaylib.NormalizarEntrada($"  \"{bin}\" "), Is.EqualTo(Path.ChangeExtension(bin, ".cue")),
            "um .bin com .cue ao lado vira o .cue (o .cue sabe das faixas de música)");

        string caminho = Path.Combine(_pasta, "config.json");
        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Disco.Caminho, Is.Empty);
        configuracao.Disco.Caminho = "\"" + bin + "\"";
        configuracao.Normalizar();
        Assert.That(configuracao.Disco.Caminho, Is.EqualTo(bin));
        ArmazenamentoConfiguracao.Salvar(caminho, configuracao);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Disco.Caminho, Is.EqualTo(bin));
    }

    [Test]
    public void Linha_de_comando_tem_prioridade_e_testes_com_roteiro_ignoram_a_imagem_salva()
    {
        var configuracao = new ConfiguracaoUsuario();
        configuracao.Disco.Caminho = Path.Combine(_pasta, "meu.cue");
        configuracao.Normalizar();

        Opcoes launcher = Opcoes.Ler(Array.Empty<string>());
        launcher.AplicarConfiguracao(configuracao);
        Assert.That(launcher.Disco, Is.EqualTo(configuracao.Disco.Caminho), "pelo launcher vale a imagem escolhida");

        Opcoes explicito = Opcoes.Ler(new[] { "--disco", Path.Combine(_pasta, "outro.cue") });
        explicito.AplicarConfiguracao(configuracao);
        Assert.That(explicito.Disco, Is.EqualTo(Path.Combine(_pasta, "outro.cue")));

        Opcoes dados = Opcoes.Ler(new[] { "--dados", _pasta });
        dados.AplicarConfiguracao(configuracao);
        Assert.That(dados.Disco, Is.Null, "--dados explícito usa a pasta de desenvolvimento");

        Opcoes roteiro = Opcoes.Ler(new[] { "--sem-janela", "--quadros", "10" });
        roteiro.AplicarConfiguracao(configuracao);
        Assert.That(roteiro.Disco, Is.Null, "execução de teste com C#FF1/dados presente não usa a imagem do jogador");
    }

    [Test]
    public void Jogar_exige_imagem_valida_ou_a_pasta_de_desenvolvimento()
    {
        var configuracao = new ConfiguracaoUsuario();
        Assert.Multiple(() =>
        {
            Assert.That(LauncherRaylib.EstadoParaJogar(configuracao, temDadosDesenvolvimento: false).PodeJogar, Is.False);
            Assert.That(LauncherRaylib.EstadoParaJogar(configuracao, temDadosDesenvolvimento: true).PodeJogar, Is.True);
        });
        configuracao.Disco.Caminho = Path.Combine(_pasta, "nao_existe.cue");
        Assert.That(LauncherRaylib.EstadoParaJogar(configuracao, temDadosDesenvolvimento: true).PodeJogar, Is.False,
            "com uma imagem escolhida, ela é que vale (e tem de ser válida)");
    }
}
