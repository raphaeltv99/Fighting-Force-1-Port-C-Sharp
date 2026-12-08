using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text.Json;
using FF1.Rede;
using FF1.Servidor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace FF1.Tests;

// T14.2 — servidor de salas: testes de integração com o servidor real numa porta local e clientes WebSocket.
// Fase 18 — campanhas: cada teste usa uma pasta de dados própria e apagada no fim.
[NonParallelizable]
public class ServidorTests
{
    private static readonly Identidade Id = new(Protocolo.Versao, "abc1234", "AA11");

    private sealed class Cliente : IAsyncDisposable
    {
        private readonly ClientWebSocket _ws = new();
        public static async Task<Cliente> Conectar(Uri sala)
        {
            var c = new Cliente();
            await c._ws.ConnectAsync(sala, CancellationToken.None);
            return c;
        }
        public Task Enviar(Mensagem m) => _ws.SendAsync(CodecMensagens.Codificar(m), WebSocketMessageType.Text, true, CancellationToken.None);
        public Task EnviarBruto(string texto) => _ws.SendAsync(System.Text.Encoding.UTF8.GetBytes(texto), WebSocketMessageType.Text, true, CancellationToken.None);
        public async Task<Mensagem?> Receber(int ms = 3000)
        {
            var buffer = new byte[Protocolo.TamanhoMaximoMensagem];
            using var limite = new CancellationTokenSource(ms);
            try
            {
                int lidos = 0;
                ValueWebSocketReceiveResult r;
                do { r = await _ws.ReceiveAsync(buffer.AsMemory(lidos), limite.Token); lidos += r.Count; } while (!r.EndOfMessage);
                return r.MessageType == WebSocketMessageType.Close ? null : CodecMensagens.Decodificar(buffer.AsSpan(0, lidos));
            }
            catch (Exception ex) when (ex is OperationCanceledException or WebSocketException) { return null; }
        }
        public async Task<T> Esperar<T>() where T : Mensagem
        {
            Mensagem? m = await Receber();
            Assert.That(m, Is.InstanceOf<T>(), $"esperava {typeof(T).Name}, chegou {m?.ToString() ?? "nada"}");
            return (T)m!;
        }
        public WebSocketState Estado => _ws.State;
        public async ValueTask DisposeAsync()
        {
            try { if (_ws.State == WebSocketState.Open) await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "fim", CancellationToken.None); }
            catch (WebSocketException) { }
            _ws.Dispose();
        }
    }

    private WebApplication _app = null!;
    private Uri _http = null!, _ws = null!;
    private string _dados = null!;

    [SetUp]
    public void PastaDeDados() => _dados = Path.Combine(Path.GetTempPath(), "ff1-servidor-teste-" + Guid.NewGuid().ToString("N"));

    private async Task Subir(Action<ConfiguracaoServidor>? ajustar = null)
    {
        _app = ServidorFf1.Criar(new[] { "--urls", "http://127.0.0.1:0", "--Logging:LogLevel:Default=Warning" }, c =>
        {
            c.PastaDados = _dados;
            // Todos os clientes dos testes vêm de 127.0.0.1; o limite por IP tem o seu próprio teste.
            c.MaxConexoesPorIp = 100;
            ajustar?.Invoke(c);
        });
        await _app.StartAsync();
        string endereco = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        _http = new Uri(endereco);
        _ws = new Uri(endereco.Replace("http://", "ws://") + Protocolo.CaminhoSala);
    }

    private async Task Reiniciar()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
        await Subir();
    }

    [TearDown]
    public async Task Descer()
    {
        if (_app != null) { await _app.StopAsync(); await _app.DisposeAsync(); _app = null!; }
        if (Directory.Exists(_dados)) Directory.Delete(_dados, true);
    }

    /// <summary>Um save do jogo inventado para o teste: cabeçalho "SC", fase e jogadores em +0x200.</summary>
    private static byte[] Save(int fase, int jogadores, byte semente = 1)
    {
        var dados = new byte[Protocolo.TamanhoSave];
        for (int i = 0; i < dados.Length; i++) dados[i] = (byte)(i * 31 + semente);
        dados[0] = (byte)'S';
        dados[1] = (byte)'C';
        dados[ArquivoSave.InicioDados] = (byte)fase;
        dados[ArquivoSave.InicioDados + 1] = (byte)jogadores;
        return dados;
    }

    /// <summary>Abre a campanha (nova com codigo null) e devolve a resposta.</summary>
    private static async Task<Campanha> Abrir(Cliente c, string? codigo = null)
    {
        await c.Enviar(new AbrirCampanha(codigo, Id));
        return await c.Esperar<Campanha>();
    }

    /// <summary>Abre a campanha e a sala dela; devolve o código.</summary>
    private static async Task<string> AbrirSala(Cliente c, string? codigo = null, string? save = null)
    {
        Campanha campanha = await Abrir(c, codigo);
        await c.Enviar(new CriarSala(ModoSala.Classico, Id, campanha.Codigo, save));
        SalaCriada criada = await c.Esperar<SalaCriada>();
        Assert.That(criada.Codigo, Is.EqualTo(campanha.Codigo));
        return criada.Codigo;
    }

    private async Task<(Cliente A, Cliente B, string Codigo, Pareado PA)> Parear(string? codigo = null, string? save = null)
    {
        Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        string sala = await AbrirSala(a, codigo, save);
        // O código digitado em minúsculas e com o traço também vale.
        await b.Enviar(new EntrarSala(CodigoSala.Formatar(sala).ToLowerInvariant(), Id));
        Pareado pa = await a.Esperar<Pareado>(), pb = await b.Esperar<Pareado>();
        Assert.Multiple(() =>
        {
            Assert.That((pa.Jogador, pb.Jogador), Is.EqualTo((1, 2)));
            Assert.That(pa.Atraso, Is.EqualTo(pb.Atraso));
            Assert.That((pa.Modo, pb.Modo), Is.EqualTo((ModoSala.Classico, ModoSala.Classico)));
            Assert.That(pb.Cartao, Is.EqualTo(pa.Cartao), "os dois começam com o mesmo cartão");
        });
        return (a, b, sala, pa);
    }

    [Test]
    public async Task Saude_responde_com_o_estado_do_servidor()
    {
        await Subir();
        using var http = new HttpClient { BaseAddress = _http };
        JsonElement saude = await http.GetFromJsonAsync<JsonElement>(Protocolo.CaminhoSaude);
        Assert.Multiple(() =>
        {
            Assert.That(saude.GetProperty("servico").GetString(), Is.EqualTo("ff1-servidor"));
            Assert.That(saude.GetProperty("protocolo").GetInt32(), Is.EqualTo(Protocolo.Versao));
            Assert.That(saude.GetProperty("salas").GetInt32(), Is.Zero);
            Assert.That(saude.GetProperty("campanhas").GetInt32(), Is.Zero);
        });
    }

    [Test]
    public async Task Criar_entrar_parear_e_repassar_entradas_nos_dois_sentidos()
    {
        await Subir();
        var (a, b, codigo, pareado) = await Parear();
        await using var _a = a; await using var _b = b;
        Assert.That(CodigoSala.Valido(codigo), Is.True);
        Assert.That(codigo, Has.Length.EqualTo(8));
        Assert.That(pareado.Cartao, Is.Null, "começar do início = cartão vazio");

        await a.Enviar(new Entradas(4, new ushort[] { 1, 2, 3 }, 3));
        Entradas recebidaB = await b.Esperar<Entradas>();
        await b.Enviar(new Entradas(4, new ushort[] { 9 }, 6));
        Entradas recebidaA = await a.Esperar<Entradas>();
        await a.Enviar(new Ping(77));
        Assert.Multiple(async () =>
        {
            Assert.That((recebidaB.Inicio, recebidaB.Botoes, recebidaB.Recebido), Is.EqualTo((4L, new ushort[] { 1, 2, 3 }, 3L)));
            Assert.That(recebidaA.Botoes, Is.EqualTo(new ushort[] { 9 }));
            Assert.That((await a.Esperar<Pong>()).Marca, Is.EqualTo(77));
        });
    }

    [Test]
    public async Task Codigo_inexistente_sala_cheia_e_versoes_diferentes_sao_recusados_com_mensagem()
    {
        await Subir();
        var (a, b, codigo, _) = await Parear();
        await using var _a = a; await using var _b = b;
        await using Cliente c = await Cliente.Conectar(_ws);
        await c.Enviar(new EntrarSala("ZZZZZZZZ", Id));
        Assert.That((await c.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SalaNaoExiste));

        await using Cliente d = await Cliente.Conectar(_ws);
        await d.Enviar(new EntrarSala(codigo, Id));
        Assert.That((await d.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SalaCheia));

        await using Cliente e = await Cliente.Conectar(_ws), f = await Cliente.Conectar(_ws);
        string outra = await AbrirSala(e);
        await f.Enviar(new EntrarSala(outra, Id with { Programa = "outra" }));
        Erro diferente = await f.Esperar<Erro>();
        Assert.Multiple(() =>
        {
            Assert.That(diferente.Codigo, Is.EqualTo(CodigoErro.Incompativel));
            Assert.That(diferente.Texto, Does.Contain("mesma versão"));
        });

        // Versão de protocolo antiga (ex.: o programa da Fase 14): recusada já ao abrir a campanha.
        await using Cliente g = await Cliente.Conectar(_ws);
        await g.Enviar(new AbrirCampanha(null, Id with { Protocolo = 1 }));
        Assert.That((await g.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Incompativel));

        // Criar sala sem abrir a campanha antes, e a sala modificada (desligada nesta versão).
        await using Cliente h = await Cliente.Conectar(_ws);
        await h.Enviar(new CriarSala(ModoSala.Classico, Id, "ZZZZZZZZ"));
        Assert.That((await h.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo));
        await using Cliente i = await Cliente.Conectar(_ws);
        Campanha campanha = await Abrir(i);
        await i.Enviar(new CriarSala(ModoSala.Modificado, Id, campanha.Codigo));
        Assert.That((await i.Esperar<Erro>()).Texto, Does.Contain("desligada"));
    }

    [Test]
    public async Task Hash_divergente_encerra_a_partida_para_os_dois()
    {
        await Subir();
        var (a, b, _, _) = await Parear();
        await using var _a = a; await using var _b = b;
        await a.Enviar(new HashQuadro(30, 0x1234));
        await b.Enviar(new HashQuadro(30, 0x1234));
        await a.Enviar(new HashQuadro(60, 0xAAAA));
        await b.Enviar(new HashQuadro(60, 0xBBBB));
        Erro ea = await a.Esperar<Erro>(), eb = await b.Esperar<Erro>();
        Assert.Multiple(() =>
        {
            Assert.That((ea.Codigo, eb.Codigo), Is.EqualTo((CodigoErro.Dessincronia, CodigoErro.Dessincronia)));
            Assert.That(ea.Texto, Does.Contain("quadro 60"));
        });
    }

    [Test]
    public async Task Quando_um_sai_o_outro_e_avisado()
    {
        await Subir();
        var (a, b, _, _) = await Parear();
        await using var _b = b;
        await a.DisposeAsync();
        Assert.That((await b.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.OutroSaiu));
    }

    [Test]
    public async Task Sala_sem_par_expira_e_conexao_parada_cai()
    {
        await Subir(c => { c.ExpiracaoSalaSemPar = TimeSpan.FromMilliseconds(300); c.Inatividade = TimeSpan.FromSeconds(1); });
        await using Cliente a = await Cliente.Conectar(_ws);
        await AbrirSala(a);
        Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Expirada));

        await using Cliente parado = await Cliente.Conectar(_ws);
        await Task.Delay(1600);
        Assert.That(await parado.Receber(1000), Is.Null, "sem mensagens a conexão é fechada");
        Assert.That(parado.Estado, Is.Not.EqualTo(WebSocketState.Open));
    }

    [Test]
    public async Task Limites_por_ip_mensagens_por_segundo_e_mensagens_invalidas()
    {
        await Subir(c => { c.MaxSalasPorIp = 1; c.MensagensPorSegundo = 5; });
        await using Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        await AbrirSala(a);
        Campanha outra = await Abrir(b);
        await b.Enviar(new CriarSala(ModoSala.Classico, Id, outra.Codigo));
        Assert.That((await b.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Limite), "uma sala por IP");

        await using Cliente inundador = await Cliente.Conectar(_ws);
        for (int i = 0; i < 10; i++) await inundador.Enviar(new Ping(i));
        Mensagem? ultima = null;
        for (Mensagem? m; (m = await inundador.Receber(1000)) != null;) ultima = m;
        Assert.That(ultima, Is.InstanceOf<Erro>().And.Property("Codigo").EqualTo(CodigoErro.Limite));

        await using Cliente fora = await Cliente.Conectar(_ws);
        await fora.Enviar(new Entradas(0, new ushort[] { 1 }, 0));
        Assert.That((await fora.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo), "entradas antes de parear");

        await using Cliente semCampanha = await Cliente.Conectar(_ws);
        await semCampanha.Enviar(new EnviarSave(Convert.ToBase64String(Save(5, 2))));
        Assert.That((await semCampanha.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo), "enviar save sem abrir campanha");

        await using Cliente lixo = await Cliente.Conectar(_ws);
        await lixo.EnviarBruto("isto não é uma mensagem");
        Assert.That((await lixo.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo));
    }

    [Test]
    public async Task Conexoes_abertas_por_ip_tem_limite_e_liberam_ao_fechar()
    {
        await Subir(c => c.MaxConexoesPorIp = 2);
        await using Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        var recusada = new ClientWebSocket();
        var erro = Assert.ThrowsAsync<WebSocketException>(() => recusada.ConnectAsync(_ws, CancellationToken.None));
        Assert.That(erro!.Message, Does.Contain("429"), "a terceira conexão do mesmo IP é recusada");
        recusada.Dispose();

        await a.DisposeAsync();
        for (int i = 0; i < 50; i++)
        {
            await using Cliente c = await TentarConectar();
            if (c != null!) { await Abrir(c); return; }
            await Task.Delay(20);
        }
        Assert.Fail("a conexão fechada não liberou a vaga");
    }

    private async Task<Cliente> TentarConectar()
    {
        try { return await Cliente.Conectar(_ws); }
        catch (WebSocketException) { return null!; }
    }

    [Test]
    public void Ip_do_cliente_so_confia_no_cloudflare_quando_a_conexao_vem_do_cloudflare()
    {
        var cloudflare = System.Net.IPAddress.Parse("172.70.1.2");
        var direto = System.Net.IPAddress.Parse("203.0.113.9");
        Assert.Multiple(() =>
        {
            Assert.That(IpCliente.De(null, "198.51.100.7", cloudflare), Is.EqualTo("198.51.100.7"), "pelo Cloudflare, vale o CF-Connecting-IP");
            Assert.That(IpCliente.De("172.70.1.2", "198.51.100.7", null), Is.EqualTo("198.51.100.7"), "Traefik com X-Forwarded-For do Cloudflare");
            Assert.That(IpCliente.De(null, "198.51.100.7", direto), Is.EqualTo("203.0.113.9"), "direto na VPS, o CF-Connecting-IP é ignorado");
            Assert.That(IpCliente.De("203.0.113.9, 10.0.0.1", null, null), Is.EqualTo("203.0.113.9"));
            Assert.That(IpCliente.De(null, null, null), Is.EqualTo("?"));
        });
    }

    [Test]
    public async Task Save_da_partida_volta_para_a_campanha_e_a_proxima_sala_comeca_com_ele()
    {
        await Subir();
        var (a, b, codigo, _) = await Parear();
        byte[] gravado = Save(5, 2);
        string hash = ArquivoSave.Hash(gravado);
        // O jogador 2 manda só o hash; o 1 manda o hash e o arquivo. A ordem de chegada não importa.
        await b.Enviar(new SaveFeito(hash));
        await a.Enviar(new SaveFeito(hash, Convert.ToBase64String(gravado)));
        SaveGuardado ga = await a.Esperar<SaveGuardado>(), gb = await b.Esperar<SaveGuardado>();
        Assert.Multiple(() =>
        {
            Assert.That(gb.Save, Is.EqualTo(ga.Save));
            Assert.That((ga.Save.Fase, ga.Save.Jogadores, ga.Save.Origem), Is.EqualTo((5, 2, "partida")));
        });
        await a.DisposeAsync();
        await b.DisposeAsync();

        // De outro PC, com o código: o save está lá; a sala aberta com ele manda o mesmo cartão aos dois.
        await using Cliente c = await Cliente.Conectar(_ws);
        Campanha campanha = await Abrir(c, CodigoSala.Formatar(codigo));
        Assert.Multiple(() =>
        {
            Assert.That(campanha.Saves.Select(s => s.Id), Is.EqualTo(new[] { ga.Save.Id }));
            Assert.That(campanha.ExpiraEm, Is.GreaterThan(DateTime.UtcNow.AddDays(180)));
            Assert.That((campanha.Nova, campanha.SalaAberta, campanha.Expirou), Is.EqualTo((false, false, false)));
        });
        await c.DisposeAsync();
        var (a2, b2, _, pareado) = await Parear(codigo, ga.Save.Id);
        await using var _a2 = a2; await using var _b2 = b2;
        Assert.That(Convert.FromBase64String(pareado.Cartao!), Is.EqualTo(gravado));
    }

    [Test]
    public async Task Sala_ja_aberta_e_saves_diferentes_dos_dois_nao_sao_guardados()
    {
        await Subir();
        await using Cliente a = await Cliente.Conectar(_ws), outro = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        string codigo = await AbrirSala(a);

        // Outro PC abre a mesma campanha enquanto a sala espera: é avisado e não consegue abrir outra sala.
        Campanha vista = await Abrir(outro, codigo);
        Assert.That(vista.SalaAberta, Is.True);
        await outro.Enviar(new CriarSala(ModoSala.Classico, Id, codigo));
        Erro ocupada = await outro.Esperar<Erro>();
        Assert.That(ocupada.Codigo, Is.EqualTo(CodigoErro.SalaOcupada));
        Assert.That(ocupada.Texto, Does.Contain("CONECTAR"));

        await b.Enviar(new EntrarSala(codigo, Id));
        await a.Esperar<Pareado>();
        await b.Esperar<Pareado>();
        byte[] deA = Save(7, 2, 1), deB = Save(7, 2, 2);
        await a.Enviar(new SaveFeito(ArquivoSave.Hash(deA), Convert.ToBase64String(deA)));
        await b.Enviar(new SaveFeito(ArquivoSave.Hash(deB)));
        Assert.That(await a.Receber(500), Is.Null, "hashes diferentes: nada é guardado");
        await using Cliente c = await Cliente.Conectar(_ws);
        Assert.That((await Abrir(c, codigo)).Saves, Is.Empty);
    }

    [Test]
    public async Task Enviar_e_baixar_save_guardam_so_os_dez_mais_novos()
    {
        await Subir();
        await using Cliente a = await Cliente.Conectar(_ws);
        Campanha campanha = await Abrir(a);
        Assert.That(campanha.Nova, Is.True);
        for (int i = 0; i < 12; i++)
        {
            await a.Enviar(new EnviarSave(Convert.ToBase64String(Save(i, 1, (byte)i))));
            campanha = await a.Esperar<Campanha>();
        }
        Assert.Multiple(() =>
        {
            Assert.That(campanha.Saves, Has.Length.EqualTo(10));
            Assert.That(campanha.Saves.Select(s => s.Fase), Is.EqualTo(Enumerable.Range(2, 10).Reverse()), "do mais novo para o mais antigo");
            Assert.That(campanha.Saves.All(s => s.Origem == "enviado" && s.Jogadores == 1), Is.True);
            Assert.That(Directory.GetFiles(Path.Combine(_dados, "campanhas", campanha.Codigo), "*.sav"), Has.Length.EqualTo(10));
        });

        await a.Enviar(new BaixarSave(campanha.Saves[0].Id));
        SaveBaixado baixado = await a.Esperar<SaveBaixado>();
        Assert.That(Convert.FromBase64String(baixado.Dados), Is.EqualTo(Save(11, 1, 11)));

        await a.Enviar(new EnviarSave(Convert.ToBase64String(new byte[100])));
        Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SaveInvalido));
        await a.Enviar(new BaixarSave("nao-existe"));
        Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SaveInvalido));
    }

    [Test]
    public async Task Codigos_errados_demais_bloqueiam_o_ip_por_um_tempo()
    {
        await Subir(c => c.TentativasErradasPorIp = 3);
        await using Cliente a = await Cliente.Conectar(_ws);
        string certo = (await Abrir(a)).Codigo;
        for (int i = 0; i < 3; i++)
        {
            await a.Enviar(new AbrirCampanha("ZZZZZZZ" + "ABC"[i], Id));
            Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SalaNaoExiste));
        }
        await a.Enviar(new AbrirCampanha(certo, Id));
        Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Limite), "mesmo o código certo espera o bloqueio passar");
        await a.Enviar(new EntrarSala(certo, Id));
        Assert.That((await a.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Limite));
    }

    [Test]
    public async Task Campanha_existente_sem_sala_aberta_avisa_quem_tenta_conectar()
    {
        await Subir();
        await using Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        string codigo = (await Abrir(a)).Codigo;
        await b.Enviar(new EntrarSala(codigo, Id));
        Erro erro = await b.Esperar<Erro>();
        Assert.That(erro.Texto, Does.Contain("ainda não foi aberta"));
    }

    [Test]
    public async Task Painel_so_existe_com_senha_e_mostra_a_sala_ao_vivo_e_depois_a_partida()
    {
        await Subir();
        using (var semSenha = new HttpClient { BaseAddress = _http })
            Assert.That((int)(await semSenha.GetAsync("/painel")).StatusCode, Is.EqualTo(404), "sem senha configurada o painel não existe");
        await _app.StopAsync(); await _app.DisposeAsync();
        await Subir(c => c.SenhaPainel = "senha-do-teste");

        using var anonimo = new HttpClient { BaseAddress = _http };
        var pedido = await anonimo.GetAsync("/painel-dados");
        Assert.That((int)pedido.StatusCode, Is.EqualTo(401));
        Assert.That(pedido.Headers.WwwAuthenticate.ToString(), Does.Contain("Basic"));
        using var errado = new HttpClient { BaseAddress = _http };
        errado.DefaultRequestHeaders.Authorization = new("Basic", Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("admin:errada")));
        Assert.That((int)(await errado.GetAsync("/painel")).StatusCode, Is.EqualTo(401));

        using var admin = new HttpClient { BaseAddress = _http };
        admin.DefaultRequestHeaders.Authorization = new("Basic", Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("admin:senha-do-teste")));
        string pagina = await admin.GetStringAsync("/painel");
        Assert.That(pagina, Does.Contain("FIGHTING").And.Contain("/painel-dados"));
        Assert.That((await admin.GetByteArrayAsync("/painel/barlow-bold.ttf")).Length, Is.GreaterThan(50_000));
        Assert.That((await admin.GetByteArrayAsync("/painel/fundo.jpg")).Length, Is.GreaterThan(50_000));

        // Uma partida com nomes: aparece ao vivo e, quando acaba, no histórico.
        await using Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        Campanha campanha;
        await a.Enviar(new AbrirCampanha(null, Id with { Nome = "Alana" }));
        campanha = await a.Esperar<Campanha>();
        await a.Enviar(new CriarSala(ModoSala.Classico, Id with { Nome = "Alana" }, campanha.Codigo));
        await a.Esperar<SalaCriada>();
        await b.Enviar(new EntrarSala(campanha.Codigo, Id with { Nome = "  Hawk <b>\u0007 " }));
        await a.Esperar<Pareado>(); await b.Esperar<Pareado>();
        await a.Enviar(new HashQuadro(300, 1)); await b.Enviar(new HashQuadro(300, 1));
        await Task.Delay(200);

        JsonElement ao = await admin.GetFromJsonAsync<JsonElement>("/painel-dados");
        JsonElement sala = ao.GetProperty("salas")[0];
        Assert.Multiple(() =>
        {
            Assert.That(sala.GetProperty("codigo").GetString(), Is.EqualTo(CodigoSala.Formatar(campanha.Codigo)));
            Assert.That(sala.GetProperty("estado").GetString(), Is.EqualTo("jogando"));
            Assert.That(sala.GetProperty("jogador1").GetString(), Is.EqualTo("Alana"));
            Assert.That(sala.GetProperty("jogador2").GetString(), Is.EqualTo("Hawk b"), "nome limpo: sem controles nem < >");
            Assert.That(sala.GetProperty("quadro").GetInt64(), Is.EqualTo(300));
            Assert.That(ao.GetProperty("totais").GetProperty("emJogo").GetInt32(), Is.EqualTo(1));
            Assert.That(ao.GetRawText(), Does.Not.Contain("127.0.0.1"), "nenhum IP no painel");
        });

        await b.DisposeAsync();
        await a.Esperar<Erro>();
        await Task.Delay(200);
        JsonElement depois = await admin.GetFromJsonAsync<JsonElement>("/painel-dados");
        JsonElement partida = depois.GetProperty("partidas")[0];
        Assert.Multiple(() =>
        {
            Assert.That(depois.GetProperty("salas").GetArrayLength(), Is.Zero);
            Assert.That(partida.GetProperty("jogador1").GetString(), Is.EqualTo("Alana"));
            Assert.That(partida.GetProperty("motivo").GetString(), Is.EqualTo("um jogador saiu"));
            Assert.That(depois.GetProperty("campanhas")[0].GetProperty("partidas").GetInt32(), Is.EqualTo(1));
            Assert.That(File.ReadAllText(Path.Combine(_dados, "partidas.jsonl")), Does.Contain("Alana"));
        });

        // O histórico some depois de 6 meses, como os saves.
        RegistroPartidas registro = _app.Services.GetRequiredService<RegistroPartidas>();
        Assert.That(registro.Limpar(DateTime.UtcNow.AddDays(100)), Is.Zero);
        Assert.That(registro.Limpar(DateTime.UtcNow.AddDays(200)), Is.EqualTo(1));
        Assert.That(registro.Todas, Is.Empty);
    }

    [Test]
    public async Task Limpeza_apaga_os_saves_parados_e_o_codigo_continua_reservado_depois_de_reiniciar()
    {
        await Subir();
        string codigo;
        await using (Cliente a = await Cliente.Conectar(_ws))
        {
            codigo = (await Abrir(a)).Codigo;
            await a.Enviar(new EnviarSave(Convert.ToBase64String(Save(3, 2))));
            Assert.That((await a.Esperar<Campanha>()).Saves, Has.Length.EqualTo(1));
        }

        // O servidor reinicia (deploy): a campanha e o save continuam na pasta de dados.
        await Reiniciar();
        ArmazemCampanhas armazem = _app.Services.GetRequiredService<ArmazemCampanhas>();
        Assert.That(armazem.Existe(codigo), Is.True);
        Assert.That(armazem.Limpar(DateTime.UtcNow.AddDays(100)), Is.Zero, "antes de 6 meses nada sai");
        Assert.That(armazem.Limpar(DateTime.UtcNow.AddDays(200)), Is.EqualTo(1));

        await using Cliente b = await Cliente.Conectar(_ws);
        Campanha depois = await Abrir(b, codigo);
        Assert.Multiple(() =>
        {
            Assert.That(depois.Saves, Is.Empty);
            Assert.That(depois.Expirou, Is.True);
            Assert.That(Directory.GetFiles(Path.Combine(_dados, "campanhas", codigo), "*.sav"), Is.Empty);
            Assert.That(File.ReadAllText(Path.Combine(_dados, "codigos.txt")), Does.Contain(codigo), "o código nunca sai da lista");
        });
    }
}
