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

    private async Task Subir(Action<ConfiguracaoServidor>? ajustar = null)
    {
        _app = ServidorFf1.Criar(new[] { "--urls", "http://127.0.0.1:0", "--Logging:LogLevel:Default=Warning" }, ajustar);
        await _app.StartAsync();
        string endereco = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        _http = new Uri(endereco);
        _ws = new Uri(endereco.Replace("http://", "ws://") + Protocolo.CaminhoSala);
    }

    [TearDown]
    public async Task Descer()
    {
        if (_app != null) { await _app.StopAsync(); await _app.DisposeAsync(); }
    }

    private async Task<(Cliente A, Cliente B, string Codigo)> Parear(ModoSala modo = ModoSala.Classico)
    {
        Cliente a = await Cliente.Conectar(_ws), b = await Cliente.Conectar(_ws);
        await a.Enviar(new CriarSala(modo, Id));
        SalaCriada criada = await a.Esperar<SalaCriada>();
        await b.Enviar(new EntrarSala(criada.Codigo.ToLowerInvariant(), Id));   // o código digitado em minúsculas também vale
        Pareado pa = await a.Esperar<Pareado>(), pb = await b.Esperar<Pareado>();
        Assert.Multiple(() =>
        {
            Assert.That((pa.Jogador, pb.Jogador), Is.EqualTo((1, 2)));
            Assert.That(pa.Atraso, Is.EqualTo(pb.Atraso));
            Assert.That((pa.Modo, pb.Modo), Is.EqualTo((modo, modo)));
        });
        return (a, b, criada.Codigo);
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
        });
    }

    [Test]
    public async Task Criar_entrar_parear_e_repassar_entradas_nos_dois_sentidos()
    {
        await Subir();
        var (a, b, codigo) = await Parear(ModoSala.Modificado);
        await using var _a = a; await using var _b = b;
        Assert.That(CodigoSala.Valido(codigo), Is.True);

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
        var (a, b, codigo) = await Parear();
        await using var _a = a; await using var _b = b;
        await using Cliente c = await Cliente.Conectar(_ws);
        await c.Enviar(new EntrarSala("ZZZZZ", Id));
        Assert.That((await c.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SalaNaoExiste));

        await using Cliente d = await Cliente.Conectar(_ws);
        await d.Enviar(new EntrarSala(codigo, Id));
        Assert.That((await d.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.SalaCheia));

        await using Cliente e = await Cliente.Conectar(_ws), f = await Cliente.Conectar(_ws);
        await e.Enviar(new CriarSala(ModoSala.Classico, Id));
        SalaCriada outra = await e.Esperar<SalaCriada>();
        await f.Enviar(new EntrarSala(outra.Codigo, Id with { Programa = "outra" }));
        Erro diferente = await f.Esperar<Erro>();
        Assert.Multiple(() =>
        {
            Assert.That(diferente.Codigo, Is.EqualTo(CodigoErro.Incompativel));
            Assert.That(diferente.Texto, Does.Contain("mesma versão"));
        });

        await using Cliente g = await Cliente.Conectar(_ws);
        await g.Enviar(new CriarSala(ModoSala.Classico, Id with { Protocolo = 99 }));
        Assert.That((await g.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Incompativel));
    }

    [Test]
    public async Task Hash_divergente_encerra_a_partida_para_os_dois()
    {
        await Subir();
        var (a, b, _) = await Parear();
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
        var (a, b, _) = await Parear();
        await using var _b = b;
        await a.DisposeAsync();
        Assert.That((await b.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.OutroSaiu));
    }

    [Test]
    public async Task Sala_sem_par_expira_e_conexao_parada_cai()
    {
        await Subir(c => { c.ExpiracaoSalaSemPar = TimeSpan.FromMilliseconds(300); c.Inatividade = TimeSpan.FromSeconds(1); });
        await using Cliente a = await Cliente.Conectar(_ws);
        await a.Enviar(new CriarSala(ModoSala.Classico, Id));
        await a.Esperar<SalaCriada>();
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
        await a.Enviar(new CriarSala(ModoSala.Classico, Id));
        await a.Esperar<SalaCriada>();
        await b.Enviar(new CriarSala(ModoSala.Classico, Id));
        Assert.That((await b.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Limite), "uma sala por IP");

        await using Cliente inundador = await Cliente.Conectar(_ws);
        for (int i = 0; i < 10; i++) await inundador.Enviar(new Ping(i));
        Mensagem? ultima = null;
        for (Mensagem? m; (m = await inundador.Receber(1000)) != null;) ultima = m;
        Assert.That(ultima, Is.InstanceOf<Erro>().And.Property("Codigo").EqualTo(CodigoErro.Limite));

        await using Cliente fora = await Cliente.Conectar(_ws);
        await fora.Enviar(new Entradas(0, new ushort[] { 1 }, 0));
        Assert.That((await fora.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo), "entradas antes de parear");

        await using Cliente lixo = await Cliente.Conectar(_ws);
        await lixo.EnviarBruto("isto não é uma mensagem");
        Assert.That((await lixo.Esperar<Erro>()).Codigo, Is.EqualTo(CodigoErro.Protocolo));
    }
}
