#nullable enable
// T14.5 / Fase 18 — Seção ONLINE do launcher, em duas abas:
//   CRIAR / ABRIR: "Criar sala nova" (o servidor gera o código) ou "Abrir sala existente" (o código). As duas abrem a
//     campanha da sala: "Começar do início" e os saves guardados no servidor, com ENVIAR SAVE DESTE PC e BAIXAR CÓPIA.
//     CRIAR SALA abre a sala com o save escolhido e espera o outro jogador.
//   CONECTAR: quem entra digita o mesmo código e só conecta (os saves não aparecem para ele).
// Só salas CLÁSSICAS por enquanto: o protocolo e o servidor guardam o modo para o MODIFICADO voltar numa versão futura.
// FluxoOnline guarda o estado da tela sem Raylib (testável); EditorOnlineRaylib lê teclado, mouse e gamepad e desenha.
using FF1.Rede;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public enum AbaOnline { Criar, Entrar }

/// <summary>O que está com o foco do teclado/gamepad. Opcao = o campo do código; Botao = o botão principal da aba
/// (CRIAR SALA NOVA ou CONECTAR). Na aba CRIAR, ENTER no campo do código abre a sala existente.</summary>
public enum FocoOnline { Abas, Opcao, Botao, Servidor, Testar, Nome }

/// <summary>Inicio: as abas. Campanha: a lista dos saves da sala aberta (só para quem cria ou abre).</summary>
public enum EtapaOnline { Inicio, Campanha }

public sealed class FluxoOnline : IDisposable
{
    private static readonly FocoOnline[] Ordem = { FocoOnline.Abas, FocoOnline.Botao, FocoOnline.Opcao, FocoOnline.Servidor, FocoOnline.Testar, FocoOnline.Nome };
    private enum Operacao { Abrir, Enviar, Baixar }
    private const string Inicial = "Crie uma sala nova ou abra a sua com o código. Quem vai entrar usa CONECTAR.";

    private readonly ConfiguracaoOnline _config;
    private readonly Func<Identidade> _identidade;
    private readonly ContextoOnlineLocal? _local;
    private Task<ResultadoCampanha>? _operacao;
    private Operacao _tipoOperacao;
    private CancellationTokenSource? _cancelarOperacao;
    private Task<ResultadoTesteServidor>? _teste;
    private CancellationTokenSource? _cancelarTeste;
    private DateTime? _pareadoEm;

    public FluxoOnline(ConfiguracaoOnline config, Func<Identidade> identidade, string? aviso = null, ContextoOnlineLocal? local = null)
    {
        _config = config;
        // T18.8: o nome do jogador vai junto (só para o painel do servidor).
        _identidade = () => identidade() with { Nome = config.Nome.Length > 0 ? config.Nome : null };
        _local = local;
        Codigo = config.UltimoCodigo;
        Foco = FocoOnline.Botao;
        Estado = aviso ?? Inicial;
        EstadoErro = aviso != null;
        Recentes = local == null ? Array.Empty<(string, string?)>() : RegistroSalas.Recentes(local.ArquivoSalas, 4);
    }

    public AbaOnline Aba { get; private set; }
    public FocoOnline Foco { get; private set; }
    public EtapaOnline Etapa { get; private set; }
    public ModoSala Modo => ModoSala.Classico;
    public string Codigo { get; private set; }
    public string Servidor => _config.Servidor;
    /// <summary>T18.8: o nome que aparece no painel do servidor.</summary>
    public string Nome => _config.Nome;
    public string Estado { get; private set; }
    public bool EstadoErro { get; private set; }
    public bool Testando => _teste != null;
    /// <summary>Esperando uma resposta do servidor (abrir a campanha, enviar ou baixar um save).</summary>
    public bool Ocupado => _operacao != null;
    public PreparacaoOnline? Preparacao { get; private set; }
    /// <summary>A campanha aberta (etapa Campanha).</summary>
    public Campanha? Campanha { get; private set; }
    /// <summary>Linha escolhida na lista: 0 = começar do início; i = Campanha.Saves[i - 1].</summary>
    public int Selecionado { get; private set; }
    public IReadOnlyList<(string Codigo, string? Apelido)> Recentes { get; private set; }
    /// <summary>Tempo que a tela "pareado" fica visível antes de o jogo abrir.</summary>
    public TimeSpan PausaAoParear { get; set; } = TimeSpan.FromSeconds(1.2);
    /// <summary>Relógio (os testes fixam a data para o aviso de expiração).</summary>
    public Func<DateTime> Agora { get; set; } = () => DateTime.UtcNow;

    private bool Livre => Preparacao == null && _operacao == null;

    public void TrocarAba(AbaOnline aba)
    {
        if (!Livre || Etapa != EtapaOnline.Inicio) return;
        Aba = aba;
    }

    public void Focar(FocoOnline foco) { if (Livre) Foco = foco; }

    /// <summary>Cima/baixo: na lista da campanha escolhe o save; nas abas passa pelos itens.</summary>
    public void Mover(int passo)
    {
        if (!Livre) return;
        if (Etapa == EtapaOnline.Campanha && Campanha != null)
        {
            int linhas = Campanha.Saves.Length + 1;
            Selecionado = (Selecionado + passo + linhas) % linhas;
            return;
        }
        int i = Array.IndexOf(Ordem, Foco);
        Foco = Ordem[(i + passo + Ordem.Length) % Ordem.Length];
    }

    /// <summary>Esquerda/direita nas abas troca a aba.</summary>
    public void Alternar(int passo)
    {
        if (!Livre || passo == 0 || Etapa != EtapaOnline.Inicio) return;
        if (Foco == FocoOnline.Abas) Aba = Aba == AbaOnline.Criar ? AbaOnline.Entrar : AbaOnline.Criar;
    }

    public void Selecionar(int linha)
    {
        if (Livre && Campanha != null && linha >= 0 && linha <= Campanha.Saves.Length) Selecionado = linha;
    }

    /// <summary>Letra digitada: vai para o endereço (com o foco no SERVIDOR) ou para o código.</summary>
    public void Teclar(char c)
    {
        if (!Livre || Etapa != EtapaOnline.Inicio) return;
        if (Foco == FocoOnline.Nome)
        {
            if (!char.IsControl(c) && _config.Nome.Length < ConfiguracaoOnline.TamanhoMaximoNome) _config.Nome += c;
            return;
        }
        if (Foco == FocoOnline.Servidor)
        {
            if (c >= ' ' && c < 127 && _config.Servidor.Length < 200) _config.Servidor += c;
            return;
        }
        c = char.ToUpperInvariant(c);
        if (CodigoSala.Alfabeto.Contains(c) && Codigo.Length < CodigoSala.Tamanho)
        {
            Codigo += c;
            Foco = Codigo.Length == CodigoSala.Tamanho && Aba == AbaOnline.Entrar ? FocoOnline.Botao : FocoOnline.Opcao;
        }
    }

    public void Apagar()
    {
        if (!Livre || Etapa != EtapaOnline.Inicio) return;
        if (Foco == FocoOnline.Nome) { if (_config.Nome.Length > 0) _config.Nome = _config.Nome[..^1]; }
        else if (Foco == FocoOnline.Servidor) { if (_config.Servidor.Length > 0) _config.Servidor = _config.Servidor[..^1]; }
        else if (Codigo.Length > 0) { Codigo = Codigo[..^1]; Foco = FocoOnline.Opcao; }
    }

    /// <summary>Ctrl+V: o endereço inteiro (com o foco no SERVIDOR) ou o código (aceita espaços, traços e minúsculas).</summary>
    public void Colar(string? texto)
    {
        if (!Livre || Etapa != EtapaOnline.Inicio || string.IsNullOrWhiteSpace(texto)) return;
        if (Foco == FocoOnline.Servidor) { _config.Servidor = texto.Trim(); return; }
        if (Foco == FocoOnline.Nome) { _config.Nome = texto.Trim(); _config.Normalizar(); return; }
        UsarCodigo(texto);
    }

    /// <summary>Preenche o código (colado, ou clicado nas salas recentes).</summary>
    public void UsarCodigo(string texto)
    {
        if (!Livre || Etapa != EtapaOnline.Inicio) return;
        string codigo = CodigoSala.Normalizar(texto);
        Codigo = new string(codigo.Where(c => CodigoSala.Alfabeto.Contains(c)).Take(CodigoSala.Tamanho).ToArray());
        Foco = Codigo.Length == CodigoSala.Tamanho && Aba == AbaOnline.Entrar ? FocoOnline.Botao : FocoOnline.Opcao;
    }

    public void RestaurarServidor()
    {
        if (Livre && Foco == FocoOnline.Servidor) _config.Servidor = Protocolo.EnderecoPadrao;
    }

    /// <summary>ENTER: aciona o que está com o foco.</summary>
    public void Confirmar()
    {
        if (!Livre) return;
        if (Etapa == EtapaOnline.Campanha) { if (Campanha?.SalaAberta == true) ConectarNaSalaAberta(); else CriarSala(); return; }
        if (Foco is FocoOnline.Servidor or FocoOnline.Testar) { TestarServidor(); return; }
        if (Foco == FocoOnline.Nome) { Foco = FocoOnline.Botao; return; }
        if (Aba == AbaOnline.Entrar) Entrar();
        else if (Foco == FocoOnline.Opcao) AbrirExistente();
        else CriarNova();
    }

    /// <summary>Botão CRIAR SALA NOVA: o servidor gera um código novo.</summary>
    public void CriarNova()
    {
        if (!Livre || !ServidorValido()) return;
        Aba = AbaOnline.Criar;
        Iniciar(Operacao.Abrir, "Criando a sala nova...", (id, ct) => OperacoesCampanha.AbrirAsync(_config.Servidor, null, id, ct));
    }

    /// <summary>Botão ABRIR: a sala (campanha) do código digitado.</summary>
    public void AbrirExistente()
    {
        if (!Livre || !ServidorValido()) return;
        Aba = AbaOnline.Criar;
        if (!CodigoSala.Valido(Codigo))
        {
            Foco = FocoOnline.Opcao;
            Mostrar($"Digite o código da sala: {CodigoSala.Tamanho} letras ou números.", true);
            return;
        }
        string codigo = Codigo;
        Iniciar(Operacao.Abrir, "Abrindo a sala...", (id, ct) => OperacoesCampanha.AbrirAsync(_config.Servidor, codigo, id, ct));
    }

    /// <summary>Botão CRIAR SALA na lista: abre a sala com o save escolhido e espera o outro jogador.</summary>
    public void CriarSala()
    {
        if (!Livre || Etapa != EtapaOnline.Campanha || Campanha == null || !ServidorValido()) return;
        string? save = Selecionado == 0 ? null : Campanha.Saves[Selecionado - 1].Id;
        Preparacao = PreparacaoOnline.Criar(_config.Servidor, Campanha.Codigo, save, _identidade);
    }

    /// <summary>A sala desta campanha já está aberta esperando: conecta nela (como quem entra).</summary>
    public void ConectarNaSalaAberta()
    {
        if (!Livre || Campanha == null) return;
        string codigo = Campanha.Codigo;
        Etapa = EtapaOnline.Inicio;
        Campanha = null;
        Aba = AbaOnline.Entrar;
        Codigo = codigo;
        Entrar();
    }

    /// <summary>Botão CONECTAR.</summary>
    public void Entrar()
    {
        if (!Livre || !ServidorValido()) return;
        Aba = AbaOnline.Entrar;
        if (!CodigoSala.Valido(Codigo))
        {
            Foco = FocoOnline.Opcao;
            Mostrar($"Digite o código de {CodigoSala.Tamanho} letras que o outro jogador passou.", true);
            return;
        }
        _config.UltimoCodigo = Codigo;
        Preparacao = PreparacaoOnline.Entrar(_config.Servidor, Codigo, _identidade);
    }

    /// <summary>Botão ENVIAR SAVE DESTE PC: o save do cartão 1 do perfil ativo vai para a campanha.</summary>
    public void EnviarSaveDestePc()
    {
        if (!Livre || Campanha == null || _local == null) return;
        string arquivo = _local.CaminhoSaveDoPc;
        if (!File.Exists(arquivo))
        {
            Mostrar($"Não há save no cartão 1 do perfil {_local.Saves.PerfilAtivo} (seção SAVES).", true);
            return;
        }
        byte[] dados;
        try { dados = File.ReadAllBytes(arquivo); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Mostrar($"Não foi possível ler o save: {ex.Message}", true); return; }
        if (ArquivoSave.Problema(dados) is string problema) { Mostrar(problema, true); return; }
        string codigo = Campanha.Codigo;
        Iniciar(Operacao.Enviar, "Enviando o save deste PC...", (id, ct) => OperacoesCampanha.EnviarSaveAsync(_config.Servidor, codigo, id, dados, ct));
    }

    /// <summary>Botão BAIXAR CÓPIA: o save escolhido vai para o perfil Online-CODIGO deste PC (reserva).</summary>
    public void BaixarCopia()
    {
        if (!Livre || Campanha == null || _local == null) return;
        if (Selecionado == 0) { Mostrar("Escolha um save da lista para baixar a cópia.", true); return; }
        string codigo = Campanha.Codigo, save = Campanha.Saves[Selecionado - 1].Id;
        Iniciar(Operacao.Baixar, "Baixando a cópia...", (id, ct) => OperacoesCampanha.BaixarSaveAsync(_config.Servidor, codigo, id, save, ct));
    }

    /// <summary>Botão TESTAR (pelo /saude do servidor).</summary>
    public void TestarServidor()
    {
        if (!Livre || _teste != null) return;
        _cancelarTeste = new CancellationTokenSource();
        _teste = EnderecoServidor.TestarAsync(_config.Servidor, TimeSpan.FromSeconds(5), _cancelarTeste.Token);
        Mostrar("Testando o servidor...", false);
    }

    /// <summary>ESC. Devolve true se é para voltar ao menu do launcher.</summary>
    public bool Voltar()
    {
        if (Preparacao != null)
        {
            Preparacao.Dispose();
            Preparacao = null;
            _pareadoEm = null;
            Mostrar("Sala cancelada.", false);
            return false;
        }
        if (_operacao != null) { _cancelarOperacao?.Cancel(); return false; }
        if (_teste != null) { _cancelarTeste?.Cancel(); return false; }
        if (Etapa == EtapaOnline.Campanha)
        {
            Etapa = EtapaOnline.Inicio;
            Campanha = null;
            Foco = FocoOnline.Opcao;
            Mostrar(Inicial, false);
            return false;
        }
        return true;
    }

    /// <summary>Uma vez por quadro. Devolve a sessão quando pareou (e a pausa da tela "pareado" passou).</summary>
    public SessaoOnline? Atualizar()
    {
        if (_teste?.IsCompleted == true)
        {
            ResultadoTesteServidor r = _teste.Result;
            Mostrar(r.Mensagem + (r.LatenciaMs is long ms ? $" ({ms} ms)" : ""), !r.Sucesso);
            _teste = null;
            _cancelarTeste?.Dispose();
            _cancelarTeste = null;
        }
        if (_operacao?.IsCompleted == true) TerminarOperacao();
        if (Preparacao == null) return null;
        switch (Preparacao.Estado)
        {
            case EstadoPreparacao.Falhou:
            case EstadoPreparacao.Cancelado:
                Mostrar(Preparacao.Mensagem, true);
                if (Preparacao.CodigoDoErro == CodigoErro.SalaOcupada && Campanha != null)
                    Campanha = Campanha with { SalaAberta = true };
                Preparacao.Dispose();
                Preparacao = null;
                return null;
            case EstadoPreparacao.Pareado:
                if (_pareadoEm == null && _local != null && Aba == AbaOnline.Entrar && Preparacao.Codigo != null)
                    RegistroSalas.Anotar(_local.ArquivoSalas, Preparacao.Codigo, "conectei", DateTime.Now);
                _pareadoEm ??= DateTime.UtcNow;
                if (DateTime.UtcNow - _pareadoEm < PausaAoParear) return null;
                SessaoOnline? sessao = Preparacao.TomarSessao();
                Preparacao.Dispose();
                Preparacao = null;
                _pareadoEm = null;
                return sessao;
            default:
                return null;
        }
    }

    /// <summary>Espera a operação com o servidor terminar e a aplica (testes).</summary>
    public bool EsperarOperacao(TimeSpan limite)
    {
        Task? operacao = _operacao;
        if (operacao == null) return true;
        try { if (!operacao.Wait(limite)) return false; } catch (AggregateException) { }
        Atualizar();
        return true;
    }

    private void Iniciar(Operacao tipo, string mensagem, Func<Identidade, CancellationToken, Task<ResultadoCampanha>> fazer)
    {
        Identidade identidade;
        try { identidade = _identidade(); }
        catch (Exception ex) when (ex is IOException or FF1.Psx.Cd.DiscoNaoSuportadoException or InvalidDataException or UnauthorizedAccessException or FormatException)
        {
            Mostrar(ex.Message, true);
            return;
        }
        _tipoOperacao = tipo;
        _cancelarOperacao = new CancellationTokenSource();
        CancellationToken ct = _cancelarOperacao.Token;
        _operacao = Task.Run(() => fazer(identidade, ct), ct);
        Mostrar(mensagem, false);
    }

    private void TerminarOperacao()
    {
        Task<ResultadoCampanha> operacao = _operacao!;
        _operacao = null;
        _cancelarOperacao?.Dispose();
        _cancelarOperacao = null;
        ResultadoCampanha r;
        try { r = operacao.Result; }
        catch (AggregateException ex) when (ex.InnerException is OperationCanceledException) { Mostrar("Cancelado.", false); return; }
        catch (AggregateException ex) { Mostrar($"Erro inesperado: {ex.InnerException?.Message}", true); return; }

        switch (_tipoOperacao)
        {
            case Operacao.Abrir when r.Campanha is Campanha aberta:
                Campanha = aberta;
                Etapa = EtapaOnline.Campanha;
                Codigo = aberta.Codigo;
                _config.UltimoCodigo = aberta.Codigo;
                Selecionado = aberta.Saves.Length > 0 ? 1 : 0;
                if (_local != null)
                {
                    RegistroSalas.Anotar(_local.ArquivoSalas, aberta.Codigo, aberta.Nova ? "criei" : "abri", DateTime.Now);
                    Recentes = RegistroSalas.Recentes(_local.ArquivoSalas, 4);
                }
                Mostrar(MensagemDaCampanha(aberta), aberta.SalaAberta || aberta.Expirou || AvisoExpiracao(aberta) != null);
                break;
            case Operacao.Enviar when r.Erro == null && r.Campanha is Campanha atualizada:
                Campanha = atualizada;
                Selecionado = 1;
                Mostrar("Save deste PC enviado para a sala. Ele já está na lista.", false);
                break;
            case Operacao.Baixar when r.Baixado is SaveBaixado baixado && _local != null:
                byte[]? dados = ArquivoSave.DeBase64(baixado.Dados, out string? problema);
                if (dados == null) { Mostrar(problema ?? "Save inválido.", true); break; }
                try
                {
                    string perfil = _local.GravarCopia(Campanha?.Codigo ?? Codigo, dados);
                    Mostrar($"Cópia gravada no perfil {perfil} (seção SAVES, cartão 1).", false);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Mostrar($"Não foi possível gravar a cópia: {ex.Message}", true); }
                break;
            default:
                Mostrar(r.Erro ?? "O servidor não respondeu.", true);
                break;
        }
    }

    private string MensagemDaCampanha(Campanha c)
    {
        if (c.SalaAberta) return "Esta sala já está aberta esperando o outro jogador. Use CONECTAR para entrar nela.";
        if (c.Expirou) return "Os saves desta sala foram apagados depois de 6 meses sem partidas. Dá para começar do início.";
        if (c.Nova) return $"Sala nova: {CodigoSala.Formatar(c.Codigo)}. Guarde o código (ele fica no salas.txt). Clique em CRIAR SALA.";
        if (AvisoExpiracao(c) is string aviso) return aviso;
        return c.Saves.Length == 0 ? "Esta sala ainda não tem saves. Comece do início e clique em CRIAR SALA."
            : "Escolha o save e clique em CRIAR SALA. Depois passe o código ao outro jogador.";
    }

    /// <summary>Aviso quando falta menos de um mês para os saves serem apagados.</summary>
    public string? AvisoExpiracao(Campanha c)
    {
        TimeSpan falta = c.ExpiraEm - Agora();
        if (c.Saves.Length == 0 || falta > TimeSpan.FromDays(30)) return null;
        int dias = Math.Max(0, (int)Math.Ceiling(falta.TotalDays));
        return $"Atenção: sem partidas, os saves desta sala serão apagados em {dias} dia(s). Jogar uma partida renova o prazo.";
    }

    /// <summary>Linhas da lista: "Começar do início" e cada save (fase, jogadores, data, origem).</summary>
    public string[] LinhasDaCampanha()
    {
        if (Campanha == null) return Array.Empty<string>();
        IReadOnlyList<string>? nomes = _local?.Nomes;
        var linhas = new List<string> { "COMEÇAR DO INÍCIO" };
        foreach (InfoSave s in Campanha.Saves)
        {
            string jogadores = s.Jogadores == 1 ? "COMEÇA COM 1 JOGADOR" : "2 JOGADORES";
            string origem = s.Origem == "partida" ? "salvo na partida" : "enviado de um PC";
            linhas.Add($"{NomesFases.Curto(nomes, s.Fase).ToUpperInvariant()}   ·   {jogadores}   ·   {s.Data.ToLocalTime():dd/MM/yyyy HH:mm}   ·   {origem}");
        }
        return linhas.ToArray();
    }

    private bool ServidorValido()
    {
        if (EnderecoServidor.Valido(_config.Servidor)) return true;
        Etapa = EtapaOnline.Inicio;
        Campanha = null;
        Foco = FocoOnline.Servidor;
        Mostrar("Endereço do servidor inválido: use wss://servidor/sala (DELETE volta ao padrão).", true);
        return false;
    }

    private void Mostrar(string texto, bool erro) { Estado = texto; EstadoErro = erro; }

    public void Dispose()
    {
        _cancelarTeste?.Cancel();
        _cancelarOperacao?.Cancel();
        Preparacao?.Dispose();
        Preparacao = null;
        _config.Normalizar();
    }
}

public static class EditorOnlineRaylib
{
    private static readonly Color Fundo = new(8, 10, 12, 255);
    private static readonly Color Coluna = new(19, 22, 25, 255);
    private static readonly Color Vermelho = new(191, 48, 31, 255);
    private static readonly Color VermelhoClaro = new(214, 64, 40, 255);
    private static readonly Color Laranja = new(242, 105, 47, 255);
    private static readonly Color Valor = new(255, 194, 117, 255);
    private static readonly Color Selecao = new(142, 36, 27, 235);
    private static readonly Color Caixa = new(25, 29, 32, 255);
    private static readonly Color CaixaClara = new(36, 41, 46, 255);
    private static readonly Color Cinza = new(170, 176, 182, 255);
    private static readonly Color Verde = new(70, 190, 90, 255);
    private static readonly Color Borda = new(70, 76, 82, 255);

    /// <summary>Abre a seção. Devolve a sessão pareada (o launcher inicia o jogo) ou null (voltar).</summary>
    public static SessaoOnline? Executar(ConfiguracaoOnline online, Func<Identidade> identidade, string? aviso = null, ContextoOnlineLocal? local = null)
    {
        using var fluxo = new FluxoOnline(online, identidade, aviso, local);
        while (!WindowShouldClose())
        {
            bool sair = false;
            if (IsKeyPressed(KeyboardKey.Down) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceDown)) fluxo.Mover(1);
            if (IsKeyPressed(KeyboardKey.Up) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceUp)) fluxo.Mover(-1);
            if (IsKeyPressed(KeyboardKey.Left) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceLeft)) fluxo.Alternar(-1);
            if (IsKeyPressed(KeyboardKey.Right) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceRight)) fluxo.Alternar(1);
            if (IsKeyPressed(KeyboardKey.Tab) || IsGamepadButtonPressed(0, GamepadButton.LeftTrigger1) || IsGamepadButtonPressed(0, GamepadButton.RightTrigger1))
                fluxo.TrocarAba(fluxo.Aba == AbaOnline.Criar ? AbaOnline.Entrar : AbaOnline.Criar);
            bool ctrl = IsKeyDown(KeyboardKey.LeftControl) || IsKeyDown(KeyboardKey.RightControl);
            string? codigoVisivel = fluxo.Preparacao?.Codigo ?? (fluxo.Etapa == EtapaOnline.Campanha ? fluxo.Campanha?.Codigo : null);
            if (ctrl && IsKeyPressed(KeyboardKey.V)) fluxo.Colar(GetClipboardText_());
            else if (ctrl && IsKeyPressed(KeyboardKey.C) && codigoVisivel != null) SetClipboardText(CodigoSala.Formatar(codigoVisivel));
            else
            {
                for (int c = GetCharPressed(); c > 0; c = GetCharPressed())
                {
                    // Com o código na tela (sala aberta ou lista), C copia; na lista, E envia e B baixa.
                    char letra = char.ToUpperInvariant((char)c);
                    bool naLista = fluxo.Etapa == EtapaOnline.Campanha && fluxo.Preparacao == null;
                    if (codigoVisivel != null && letra == 'C') SetClipboardText(CodigoSala.Formatar(codigoVisivel));
                    else if (naLista && letra == 'E') fluxo.EnviarSaveDestePc();
                    else if (naLista && letra == 'B') fluxo.BaixarCopia();
                    else fluxo.Teclar((char)c);
                }
            }
            if (IsKeyPressed(KeyboardKey.Backspace) || IsKeyPressedRepeat(KeyboardKey.Backspace)) fluxo.Apagar();
            if (IsKeyPressed(KeyboardKey.Delete)) fluxo.RestaurarServidor();
            if (IsKeyPressed(KeyboardKey.Enter) || IsKeyPressed(KeyboardKey.KpEnter) || IsGamepadButtonPressed(0, GamepadButton.RightFaceDown)) fluxo.Confirmar();
            if ((IsKeyPressed(KeyboardKey.Escape) || IsGamepadButtonPressed(0, GamepadButton.RightFaceRight)) && fluxo.Voltar()) sair = true;
            if (IsMouseButtonPressed(MouseButton.Left) && Clicar(fluxo, GetMousePosition())) sair = true;
            if (sair) break;
            if (fluxo.Atualizar() is SessaoOnline sessao) return sessao;
            Tela tela = Tela.De(fluxo);
            SetMouseCursor(Sobre(tela, GetMousePosition()) ? MouseCursor.PointingHand : MouseCursor.Default);
            Desenhar(tela);
        }
        SetMouseCursor(MouseCursor.Default);
        return null;
    }

    /// <summary>Clique do mouse. Devolve true se é para voltar ao menu do launcher.</summary>
    private static bool Clicar(FluxoOnline f, Vector2 m)
    {
        Layout l = Layout.Calcular(GetScreenWidth(), GetScreenHeight());
        if (f.Preparacao != null)
        {
            if (CheckCollisionPointRec(m, l.Cancelar)) f.Voltar();
            else if (CheckCollisionPointRec(m, l.Copiar) && f.Preparacao.Codigo is string codigo) SetClipboardText(CodigoSala.Formatar(codigo));
            return false;
        }
        if (CheckCollisionPointRec(m, l.Voltar)) return f.Voltar();
        if (f.Etapa == EtapaOnline.Campanha)
        {
            int linhas = (f.Campanha?.Saves.Length ?? -1) + 1;
            for (int i = 0; i < linhas; i++)
                if (CheckCollisionPointRec(m, l.Linha(i))) { f.Selecionar(i); return false; }
            if (CheckCollisionPointRec(m, l.BotaoCriarSala)) { if (f.Campanha?.SalaAberta == true) f.ConectarNaSalaAberta(); else f.CriarSala(); }
            else if (CheckCollisionPointRec(m, l.BotaoEnviar)) f.EnviarSaveDestePc();
            else if (CheckCollisionPointRec(m, l.BotaoBaixar)) f.BaixarCopia();
            else if (CheckCollisionPointRec(m, l.CopiarCampanha) && f.Campanha != null) SetClipboardText(CodigoSala.Formatar(f.Campanha.Codigo));
            return false;
        }
        if (CheckCollisionPointRec(m, l.AbaCriar)) { f.TrocarAba(AbaOnline.Criar); f.Focar(FocoOnline.Abas); }
        else if (CheckCollisionPointRec(m, l.AbaEntrar)) { f.TrocarAba(AbaOnline.Entrar); f.Focar(FocoOnline.Abas); }
        else if (f.Aba == AbaOnline.Criar && CheckCollisionPointRec(m, l.BotaoNova)) { f.Focar(FocoOnline.Botao); f.CriarNova(); }
        else if (f.Aba == AbaOnline.Criar && CheckCollisionPointRec(m, l.CodigoCriar)) f.Focar(FocoOnline.Opcao);
        else if (f.Aba == AbaOnline.Criar && CheckCollisionPointRec(m, l.BotaoAbrir)) { f.Focar(FocoOnline.Opcao); f.AbrirExistente(); }
        else if (f.Aba == AbaOnline.Entrar && CheckCollisionPointRec(m, l.CodigoEntrar)) f.Focar(FocoOnline.Opcao);
        else if (f.Aba == AbaOnline.Entrar && CheckCollisionPointRec(m, l.BotaoConectar)) { f.Focar(FocoOnline.Botao); f.Entrar(); }
        else if (CheckCollisionPointRec(m, l.CampoServidor)) f.Focar(FocoOnline.Servidor);
        else if (CheckCollisionPointRec(m, l.CampoNome)) f.Focar(FocoOnline.Nome);
        else if (CheckCollisionPointRec(m, l.Testar)) { f.Focar(FocoOnline.Testar); f.TestarServidor(); }
        else if (f.Aba == AbaOnline.Criar)
        {
            for (int i = 0; i < f.Recentes.Count; i++)
                if (CheckCollisionPointRec(m, l.Recente(i))) { f.UsarCodigo(f.Recentes[i].Codigo); break; }
        }
        return false;
    }

    private static bool Sobre(Tela t, Vector2 m)
    {
        Layout l = Layout.Calcular(GetScreenWidth(), GetScreenHeight());
        var alvos = new List<Rectangle>();
        if (t.Sala != null) alvos.AddRange(new[] { l.Cancelar, l.Copiar });
        else if (t.Campanha != null)
        {
            alvos.AddRange(new[] { l.Voltar, l.BotaoCriarSala, l.BotaoEnviar, l.BotaoBaixar, l.CopiarCampanha });
            for (int i = 0; i < t.Campanha.Linhas.Length; i++) alvos.Add(l.Linha(i));
        }
        else
        {
            alvos.AddRange(new[] { l.Voltar, l.AbaCriar, l.AbaEntrar, l.CampoServidor, l.Testar, l.CampoNome });
            if (t.Aba == AbaOnline.Criar)
            {
                alvos.AddRange(new[] { l.BotaoNova, l.CodigoCriar, l.BotaoAbrir });
                for (int i = 0; i < t.Recentes.Length; i++) alvos.Add(l.Recente(i));
            }
            else alvos.AddRange(new[] { l.CodigoEntrar, l.BotaoConectar });
        }
        return alvos.Any(r => r.Width > 0 && CheckCollisionPointRec(m, r));
    }

    /// <summary>Capturas (sem servidor): criar, entrar, campanha, ocupada, codigo, pareado, erro, fim.</summary>
    public static void Capturar(string cena, string caminho, int largura, int altura)
    {
        const string Inicial = "Crie uma sala nova ou abra a sua com o código. Quem vai entrar usa CONECTAR.";
        string padrao = Protocolo.EnderecoPadrao;
        string[] recentes = { "K7P2XM4Q", "H4ZN8TQR" };
        var linhas = new[]
        {
            "COMEÇAR DO INÍCIO",
            "HIGH STREET   ·   2 JOGADORES   ·   28/11/2026 21:40   ·   salvo na partida",
            "HIGH STREET   ·   COMEÇA COM 1 JOGADOR   ·   27/11/2026 23:10   ·   enviado de um PC",
        };
        var campanha = new VistaCampanha("K7P2XM4Q", linhas, 1, false, "Os saves ficam guardados até 30/05/2027 (6 meses depois da última partida).");
        Tela tela = cena switch
        {
            "menu" or "criar" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "", padrao, Inicial, false, null, null, recentes, "Alana"),
            "entrar" => new Tela(AbaOnline.Entrar, FocoOnline.Opcao, "K7P2X", padrao, Inicial, false, null, null, recentes),
            "campanha" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "K7P2XM4Q", padrao,
                "Escolha o save e clique em CRIAR SALA. Depois passe o código ao outro jogador.", false, null, campanha, recentes),
            "ocupada" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "K7P2XM4Q", padrao,
                "Esta sala já está aberta esperando o outro jogador. Use CONECTAR para entrar nela.", true, null,
                campanha with { SalaAberta = true }, recentes),
            "codigo" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "", padrao, "", false,
                new Sala(EstadoPreparacao.AguardandoSegundo, "Aguardando o segundo jogador...", "K7P2XM4Q", 38, TimeSpan.FromSeconds(521)), null, recentes),
            "pareado" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "", padrao, "", false,
                new Sala(EstadoPreparacao.Pareado, "Pareado! Você é o jogador 1.", "K7P2XM4Q", 41, null), null, recentes),
            "erro" => new Tela(AbaOnline.Entrar, FocoOnline.Botao, "K7P2XM4Q", padrao,
                "A sala K7P2-XM4Q ainda não foi aberta. Peça ao outro jogador para abrir a sala e escolher o save.", true, null, null, recentes),
            "fim" => new Tela(AbaOnline.Criar, FocoOnline.Botao, "", padrao,
                "O outro jogador não respondeu por 10 segundos. A partida foi encerrada.", true, null, null, recentes),
            _ => throw new ArgumentException($"Cena desconhecida: {cena} (criar, entrar, campanha, ocupada, codigo, pareado, erro, fim)."),
        };
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        string anterior = Directory.GetCurrentDirectory();
        // O Raylib grava a captura na pasta de trabalho do momento do InitWindow.
        Directory.SetCurrentDirectory(Path.GetDirectoryName(completo)!);
        SetConfigFlags(ConfigFlags.VSyncHint);
        InitWindow(largura, altura, "Fighting Force 1 - Online");
        try
        {
            for (int i = 0; i < 3; i++) Desenhar(tela);
            TakeScreenshot(Path.GetFileName(completo));
        }
        finally { Directory.SetCurrentDirectory(anterior); TextoLauncher.Descarregar(); EstadoJanela.LimparAntesDeFechar(); CloseWindow(); }
    }

    private sealed record Sala(EstadoPreparacao Estado, string Mensagem, string? Codigo, double? Ping, TimeSpan? Restante);

    private sealed record VistaCampanha(string Codigo, string[] Linhas, int Selecionado, bool SalaAberta, string Prazo);

    private sealed record Tela(AbaOnline Aba, FocoOnline Foco, string Codigo, string Servidor, string Estado, bool Erro,
        Sala? Sala, VistaCampanha? Campanha, string[] Recentes, string Nome = "")
    {
        public static Tela De(FluxoOnline f) => new(f.Aba, f.Foco, f.Codigo, f.Servidor, f.Estado, f.EstadoErro,
            f.Preparacao is PreparacaoOnline p ? new Sala(p.Estado, p.Mensagem, p.Codigo, p.PingMs, p.TempoRestante) : null,
            f.Campanha is Campanha c && f.Etapa == EtapaOnline.Campanha
                ? new VistaCampanha(c.Codigo, f.LinhasDaCampanha(), f.Selecionado, c.SalaAberta,
                    c.Saves.Length == 0 ? "Os saves gravados nas partidas desta sala aparecem aqui."
                        : $"Os saves ficam guardados até {c.ExpiraEm.ToLocalTime():dd/MM/yyyy} (6 meses depois da última partida).")
                : null,
            f.Recentes.Select(r => r.Codigo).ToArray(), f.Nome);
    }

    // Desenhado para 1280×720; em outras janelas tudo escala junto (o launcher aceita a partir de 960×540).
    private static float _escala = 1;
    private static int E(float valor) => (int)(valor * _escala);
    private static float Escala(int w, int h) => Math.Clamp(Math.Min(w / 1280f, h / 720f), 0.5f, 3f);

    /// <summary>Retângulos clicáveis, iguais para o desenho e para o mouse.</summary>
    private readonly record struct Layout(float X, float Largura, float Fator,
        Rectangle AbaCriar, Rectangle AbaEntrar, Rectangle Painel,
        Rectangle BotaoNova, Rectangle CodigoCriar, Rectangle BotaoAbrir,
        Rectangle CodigoEntrar, Rectangle BotaoConectar,
        Rectangle CampoServidor, Rectangle Testar, Rectangle Estado, Rectangle Voltar,
        Rectangle Copiar, Rectangle Cancelar,
        Rectangle CopiarCampanha, Rectangle BotaoCriarSala, Rectangle BotaoEnviar, Rectangle BotaoBaixar, Rectangle EstadoCampanha,
        Rectangle CampoNome)
    {
        public const int CaixaCodigo = 60, PassoCodigo = 68;

        public Rectangle Recente(int i) => new(X + 30 * Fator + i * 196 * Fator, 392 * Fator, 186 * Fator, 38 * Fator);
        public Rectangle Linha(int i) => new(X + 30 * Fator, (166 + i * 34) * Fator, Largura - 60 * Fator, 30 * Fator);

        public static Layout Calcular(int w, int h)
        {
            float e = Escala(w, h);
            float x = 430 * e, direita = w - 50 * e, largura = direita - x;
            float meia = (largura - 4 * e) / 2;
            float codigoL = (CodigoSala.Tamanho * PassoCodigo - (PassoCodigo - CaixaCodigo)) * e;
            return new Layout(x, largura, e,
                AbaCriar: new(x, 36 * e, meia, 56 * e),
                AbaEntrar: new(x + meia + 4 * e, 36 * e, meia, 56 * e),
                Painel: new(x, 92 * e, largura, 430 * e),
                BotaoNova: new(x + 30 * e, 148 * e, 340 * e, 64 * e),
                CodigoCriar: new(x + 30 * e, 270 * e, codigoL, 76 * e),
                BotaoAbrir: new(x + 30 * e + codigoL + 20 * e, 270 * e, 170 * e, 76 * e),
                CodigoEntrar: new(x + 30 * e, 156 * e, codigoL, 100 * e),
                BotaoConectar: new(x + 30 * e, 318 * e, 300 * e, 64 * e),
                CampoServidor: new(x + 150 * e, 446 * e, largura - 150 * e - 30 * e - 150 * e, 46 * e),
                Testar: new(direita - 30 * e - 136 * e, 446 * e, 136 * e, 46 * e),
                Estado: new(x, 546 * e, largura, 84 * e),
                Voltar: new(48 * e, 640 * e, 200 * e, 48 * e),
                Copiar: new(x + 40 * e, 268 * e, 300 * e, 44 * e),
                Cancelar: new(x + 40 * e, 520 * e, 260 * e, 56 * e),
                CopiarCampanha: new(direita - 30 * e - 210 * e, 54 * e, 210 * e, 40 * e),
                BotaoCriarSala: new(x + 30 * e, 552 * e, 230 * e, 52 * e),
                BotaoEnviar: new(x + 30 * e + 246 * e, 552 * e, 270 * e, 52 * e),
                BotaoBaixar: new(x + 30 * e + 532 * e, 552 * e, 210 * e, 52 * e),
                EstadoCampanha: new(x, 626 * e, largura, 62 * e),
                CampoNome: new(48 * e, 470 * e, 300 * e, 46 * e));
        }
    }

    private static void Desenhar(Tela t)
    {
        int w = GetScreenWidth(), h = GetScreenHeight();
        _escala = Escala(w, h);
        Layout l = Layout.Calcular(w, h);
        BeginDrawing();
        ClearBackground(Fundo);
        DrawRectangle(0, 0, E(390), h, Coluna);
        DrawRectangle(E(390), 0, Math.Max(3, E(7)), h, Vermelho);
        Texto("ONLINE", E(48), E(42), E(48), Color.White);
        Texto("SALAS PELO SERVIDOR", E(49), E(98), E(20), Laranja);
        string[] explicacao =
        {
            "Quem cria a sala escolhe o save", "e passa o código; a outra pessoa", "usa CONECTAR com o mesmo", "código.", "",
            "Os saves ficam no servidor: com", "o código, a sala abre de", "qualquer PC. O código também", "fica no salas.txt deste PC.",
        };
        for (int i = 0; i < explicacao.Length; i++) Texto(explicacao[i], E(49), E(150 + i * 26), E(18), Cinza);

        if (t.Sala != null) DesenharSala(t.Sala, l);
        else if (t.Campanha != null) DesenharCampanha(t, t.Campanha, l);
        else DesenharAbas(t, l);
        if (t.Sala == null && t.Campanha == null) DesenharNome(t, l);
        if (t.Sala == null) BotaoSecundario(l.Voltar, "VOLTAR", false);
        EndDrawing();
    }

    /// <summary>T18.8: SEU NOME, na coluna da esquerda (aparece no painel do servidor).</summary>
    private static void DesenharNome(Tela t, Layout l)
    {
        bool foco = t.Foco == FocoOnline.Nome;
        Texto("SEU NOME (APARECE NO PAINEL)", (int)l.CampoNome.X, (int)l.CampoNome.Y - E(26), E(16), Cinza);
        DrawRectangleRec(l.CampoNome, CaixaClara);
        DrawRectangleLinesEx(l.CampoNome, Math.Max(1, E(foco ? 3 : 1)), foco ? Laranja : Borda);
        string texto = t.Nome.Length > 0 ? t.Nome + (foco ? "_" : "") : (foco ? "_" : "Jogador");
        Texto(texto, (int)l.CampoNome.X + E(12), (int)l.CampoNome.Y + E(12), E(20), t.Nome.Length > 0 ? Valor : new Color(108, 115, 121, 255));
    }

    private static void DesenharCodigo(Rectangle campo, string codigo, bool foco, int tamanho)
    {
        for (int i = 0; i < CodigoSala.Tamanho; i++)
        {
            var caixa = new Rectangle(campo.X + i * E(Layout.PassoCodigo), campo.Y, E(Layout.CaixaCodigo), campo.Height);
            bool atual = foco && i == Math.Min(codigo.Length, CodigoSala.Tamanho - 1);
            DrawRectangleRec(caixa, CaixaClara);
            DrawRectangleLinesEx(caixa, Math.Max(2, E(atual ? 3 : 1)), atual ? Laranja : Borda);
            if (i < codigo.Length)
            {
                string letra = codigo[i].ToString();
                Texto(letra, (int)(caixa.X + (caixa.Width - TextoLauncher.Medir(letra, tamanho)) / 2), (int)(caixa.Y + (caixa.Height - tamanho * 0.8f) / 2) - E(2), tamanho, Color.White);
            }
        }
        // O traço do meio, como o código é ditado (K7P2-XM4Q).
        int meio = (int)(campo.X + 4 * E(Layout.PassoCodigo) - E(Layout.PassoCodigo - Layout.CaixaCodigo) / 2f);
        DrawRectangle(meio - E(3), (int)(campo.Y + campo.Height / 2), E(6), Math.Max(2, E(3)), Cinza);
    }

    private static void DesenharAbas(Tela t, Layout l)
    {
        Aba(l.AbaCriar, "CRIAR / ABRIR SALA", t.Aba == AbaOnline.Criar, t.Foco == FocoOnline.Abas && t.Aba == AbaOnline.Criar);
        Aba(l.AbaEntrar, "CONECTAR", t.Aba == AbaOnline.Entrar, t.Foco == FocoOnline.Abas && t.Aba == AbaOnline.Entrar);
        DrawRectangleRec(l.Painel, Caixa);
        DrawRectangle((int)l.Painel.X, (int)l.Painel.Y, (int)l.Painel.Width, Math.Max(2, E(3)), Vermelho);
        int x = (int)l.Painel.X + E(30);

        if (t.Aba == AbaOnline.Criar)
        {
            Texto("PRIMEIRA VEZ", x, E(118), E(18), Cinza);
            Botao(l.BotaoNova, "CRIAR SALA NOVA", t.Foco == FocoOnline.Botao);
            Texto("O servidor gera o código. Sala CLÁSSICA,", (int)(l.BotaoNova.X + l.BotaoNova.Width) + E(20), (int)l.BotaoNova.Y + E(12), E(16), Cinza);
            Texto("o jogo como no PlayStation.", (int)(l.BotaoNova.X + l.BotaoNova.Width) + E(20), (int)l.BotaoNova.Y + E(34), E(16), Cinza);
            Texto("JÁ TEM UMA SALA? DIGITE O CÓDIGO", x, E(240), E(18), Cinza);
            DesenharCodigo(l.CodigoCriar, t.Codigo, t.Foco == FocoOnline.Opcao, E(44));
            BotaoSecundario(l.BotaoAbrir, "ABRIR", t.Foco == FocoOnline.Opcao && t.Codigo.Length == CodigoSala.Tamanho);
            if (t.Recentes.Length > 0)
            {
                Texto("SALAS RECENTES", x, E(366), E(16), Cinza);
                for (int i = 0; i < t.Recentes.Length; i++)
                    BotaoSecundario(l.Recente(i), CodigoSala.Formatar(t.Recentes[i]), false);
            }
        }
        else
        {
            Texto("CÓDIGO DA SALA", x, E(122), E(18), Cinza);
            DesenharCodigo(l.CodigoEntrar, t.Codigo, t.Foco == FocoOnline.Opcao, E(56));
            Texto("Digite ou cole (CTRL+V) o código que o outro jogador passou.", x, E(276), E(17), Cinza);
            Botao(l.BotaoConectar, "CONECTAR", t.Foco == FocoOnline.Botao);
        }

        // Servidor (nas duas abas).
        Texto("SERVIDOR", x, (int)l.CampoServidor.Y + E(13), E(18), Cinza);
        DrawRectangleRec(l.CampoServidor, CaixaClara);
        DrawRectangleLinesEx(l.CampoServidor, Math.Max(1, E(t.Foco == FocoOnline.Servidor ? 3 : 1)), t.Foco == FocoOnline.Servidor ? Laranja : Borda);
        Texto(Encurtar(t.Servidor, (int)l.CampoServidor.Width - E(24), E(18)), (int)l.CampoServidor.X + E(12), (int)l.CampoServidor.Y + E(13), E(18), Valor);
        BotaoSecundario(l.Testar, "TESTAR", t.Foco == FocoOnline.Testar);

        DesenharEstado(t, l.Estado);
        Texto("TAB TROCA A ABA   CIMA/BAIXO NAVEGAR   ENTER CONFIRMAR   ESC VOLTAR", (int)l.Painel.X, E(672), E(16), Cinza);
    }

    private static void DesenharCampanha(Tela t, VistaCampanha c, Layout l)
    {
        int x = (int)l.X, largura = (int)l.Largura;
        DrawRectangle(x, E(36), largura, E(580), Caixa);
        DrawRectangle(x, E(36), Math.Max(3, E(6)), E(580), c.SalaAberta ? Vermelho : Laranja);
        Texto("SALA", x + E(30), E(46), E(18), Cinza);
        Texto(CodigoSala.Formatar(c.Codigo), x + E(30), E(66), E(54), Color.White);
        BotaoSecundario(l.CopiarCampanha, "COPIAR CÓDIGO (C)", false);
        Texto(c.Prazo, x + E(30), E(132), E(16), Cinza);

        for (int i = 0; i < c.Linhas.Length; i++)
        {
            Rectangle r = l.Linha(i);
            bool escolhida = i == c.Selecionado;
            DrawRectangleRec(r, escolhida ? Selecao : CaixaClara);
            if (escolhida) DrawRectangleLinesEx(r, Math.Max(2, E(2)), Laranja);
            Texto(Encurtar(c.Linhas[i], (int)r.Width - E(24), E(17)), (int)r.X + E(12), (int)r.Y + E(6), E(17), escolhida ? Color.White : (i == 0 ? Valor : Cinza));
        }

        Botao(l.BotaoCriarSala, c.SalaAberta ? "CONECTAR" : "CRIAR SALA", true);
        BotaoSecundario(l.BotaoEnviar, "ENVIAR SAVE DESTE PC (E)", false);
        BotaoSecundario(l.BotaoBaixar, "BAIXAR CÓPIA (B)", false);
        DesenharEstado(t, l.EstadoCampanha, compacto: true);
    }

    private static void DesenharEstado(Tela t, Rectangle r, bool compacto = false)
    {
        DrawRectangleRec(r, Caixa);
        DrawRectangle((int)r.X, (int)r.Y, Math.Max(3, E(5)), (int)r.Height, t.Erro ? Vermelho : Laranja);
        Color cor = t.Erro ? new Color(255, 130, 110, 255) : Color.White;
        int tamanho = E(compacto ? 17 : 20);
        if (!compacto) Texto("ESTADO", (int)r.X + E(22), (int)r.Y + E(12), E(16), Cinza);
        (string linha1, string linha2) = Quebrar(t.Estado, (int)r.Width - E(44), tamanho);
        int y = (int)r.Y + (compacto ? E(linha2.Length == 0 ? 20 : 8) : E(linha2.Length == 0 ? 42 : 34));
        Texto(linha1, (int)r.X + E(22), y, tamanho, cor);
        if (linha2.Length > 0) Texto(linha2, (int)r.X + E(22), y + tamanho + E(4), tamanho, cor);
    }

    private static void DesenharSala(Sala s, Layout l)
    {
        int x = (int)l.X, largura = (int)l.Largura;
        bool pareado = s.Estado == EstadoPreparacao.Pareado;
        DrawRectangle(x, E(36), largura, E(560), Caixa);
        DrawRectangle(x, E(36), Math.Max(3, E(6)), E(560), pareado ? Verde : Laranja);
        if (s.Codigo != null)
        {
            Texto("CÓDIGO DA SALA", x + E(40), E(66), E(22), Cinza);
            Texto(CodigoSala.Formatar(s.Codigo), x + E(40), E(102), E(110), Color.White);
            if (!pareado) BotaoSecundario(l.Copiar, "COPIAR CÓDIGO (C)", false);
            Texto(s.Mensagem, x + E(40), E(340), E(30), pareado ? new Color(120, 230, 140, 255) : Color.White);
            string detalhes = "MODO CLÁSSICO" + (s.Ping is double ping ? $"   PING {ping:0} MS" : "");
            Texto(detalhes, x + E(40), E(390), E(20), Cinza);
            if (!pareado && s.Restante is TimeSpan restante) DesenharContador(restante, x + E(40), E(438), largura - E(80));
        }
        else
        {
            Texto(s.Mensagem, x + E(40), E(100), E(30), Color.White);
        }
        if (pareado) Texto("ABRINDO O JOGO...", x + E(40), E(536), E(20), Cinza);
        else BotaoSecundario(l.Cancelar, "CANCELAR (ESC)", false);
    }

    /// <summary>Contador da sala aberta: tempo que falta e uma barra que esvazia (vermelha no último minuto).</summary>
    private static void DesenharContador(TimeSpan restante, int x, int y, int largura)
    {
        const double Total = 600;
        string texto = $"A SALA FECHA EM {(int)restante.TotalMinutes}:{restante.Seconds:00} SE NINGUÉM CONECTAR";
        bool fim = restante.TotalSeconds <= 60;
        Texto(texto, x, y, E(20), fim ? new Color(255, 130, 110, 255) : Valor);
        int barraY = y + E(34);
        DrawRectangle(x, barraY, largura, E(10), CaixaClara);
        double fracao = Math.Clamp(restante.TotalSeconds / Total, 0, 1);
        DrawRectangle(x, barraY, (int)(largura * fracao), E(10), fim ? Vermelho : Laranja);
    }

    private static void Aba(Rectangle r, string texto, bool ativa, bool foco)
    {
        DrawRectangleRec(r, ativa ? Selecao : Caixa);
        if (foco) DrawRectangleLinesEx(r, Math.Max(2, E(3)), Laranja);
        int tamanho = E(22);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)r.Y + E(18), tamanho, ativa ? Color.White : Cinza);
    }

    private static void Botao(Rectangle r, string texto, bool foco)
    {
        DrawRectangleRec(r, VermelhoClaro);
        if (foco) DrawRectangleLinesEx(r, Math.Max(2, E(3)), Valor);
        int tamanho = E(24);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)(r.Y + (r.Height - tamanho * 0.8f) / 2) - E(2), tamanho, Color.White);
    }

    private static void BotaoSecundario(Rectangle r, string texto, bool foco)
    {
        DrawRectangleRec(r, CaixaClara);
        DrawRectangleLinesEx(r, Math.Max(1, E(foco ? 3 : 1)), foco ? Laranja : new Color(90, 96, 102, 255));
        int tamanho = E(17);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)(r.Y + (r.Height - tamanho * 0.8f) / 2) - E(1), tamanho, Color.White);
    }

    /// <summary>Quebra em duas linhas no último espaço que cabe (mensagens de erro do servidor podem ser longas).</summary>
    private static (string, string) Quebrar(string texto, int largura, int tamanho)
    {
        if (TextoLauncher.Medir(texto, tamanho) <= largura) return (texto, "");
        int corte = texto.Length;
        while ((corte = texto.LastIndexOf(' ', corte - 1)) > 0)
            if (TextoLauncher.Medir(texto[..corte], tamanho) <= largura) return (texto[..corte], texto[(corte + 1)..]);
        return (texto, "");
    }

    private static string Encurtar(string texto, int largura, int tamanho)
    {
        if (TextoLauncher.Medir(texto, tamanho) <= largura) return texto;
        while (texto.Length > 4 && TextoLauncher.Medir(texto + "...", tamanho) > largura) texto = texto[..^1];
        return texto + "...";
    }

    /// <summary>Texto com a fonte do launcher (Barlow, com acentos).</summary>
    private static void Texto(string texto, int x, int y, int tamanho, Color cor) => TextoLauncher.Desenhar(texto, x, y, tamanho, cor);
}
