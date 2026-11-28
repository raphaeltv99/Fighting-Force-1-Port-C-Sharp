#nullable enable
using System.Globalization;
using System.Reflection;
using System.Text;
using FF1.Game;
using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Psx.Hardware;
using FF1.Rede;
using FF1.Runtime;

namespace FF1.App;

public static class Boot
{
    public static int Rodar(Opcoes o)
    {
        ArgumentNullException.ThrowIfNull(o);
        Log.Info($"Linha de comando: {Environment.CommandLine}");
        UltimoErro = null;
        SessaoOnline? online = o.Online;
        string? pastaCartoesOnline = null;

        try
        {
            bool nativo = o.Modo == "nativo";
            if (nativo)
                ValidarOpcoesNativas(o);
            else if (o.PedidosEstado.Count > 0)
                throw new ArgumentException("Save states (--salvar-estado/--carregar-estado) exigem o modo nativo.");
            if (online != null && (!nativo || o.PedidosEstado.Count > 0))
                throw new ArgumentException("O jogo online exige o modo nativo e não aceita save states.");

            // A máquina emulada começa igual em toda partida, mesmo a segunda aberta pelo mesmo launcher.
            EstadosSalvos.ReiniciarMaquina();
            Mem.Zerar();
            Cpu.Reiniciar();
            Gte.Reiniciar();
            Plataforma.Quadros = 0;
            // T14.4: online, o relógio é sempre por quadro (regra 3 da Fase 14: os dois lados veem os mesmos tempos).
            bool relogioPorQuadro = o.RelogioPorQuadro || online != null;
            Plataforma.RelogioPorQuadro = relogioPorQuadro;
            Mips.LimiteInstrucoesSemVSync = relogioPorQuadro ? Mips.LimiteRelogioPorQuadro : Mips.InstrucoesPorQuadro;

            // A segunda partida aberta pelo mesmo launcher registrava tudo de novo e parava com
            // "endereço registrado duas vezes": a tabela recomeça vazia em cada partida.
            Despacho.Limpar();
            int psyQRegistradas = Despacho.Registrar(typeof(PsyQ).Assembly);
            Log.Info($"Funções PsyQ registradas: {psyQRegistradas}");
            int jogoRegistradas = Despacho.Registrar(typeof(Jogo).Assembly);
            Log.Info($"Funções do jogo registradas: {jogoRegistradas}");

            if (nativo)
            {
                Despacho.DesativarOriginal();
            }
            else
            {
                AplicarFuncoesDoJogo(o);
                Mips.Instalar();
                ConfigurarVerificador(o);
            }
            Roteador.Instalar();
            Roteador.LogHardware = o.LogHardware;
            PsyQ.Instalar();
            Gpu.ConfigurarEscalaInterna(o.Configuracao?.Video.EscalaInterna ?? 1);
            GeometriaPrecisa.Limpar();
            GeometriaPrecisa.Ativa = o.Configuracao?.Video.GeometriaPrecisa == true && Gpu.EscalaInterna > 1;
            GeometriaPrecisa.PerspectivaAtiva = GeometriaPrecisa.Ativa && o.Configuracao?.Video.TexturasPerspectiva == true;
            if (GeometriaPrecisa.Ativa) Log.Info("Geometria precisa ligada (T12.1, só apresentação).");
            if (GeometriaPrecisa.PerspectivaAtiva) Log.Info("Texturas em perspectiva ligadas (T12.2, só apresentação).");
            if (online != null)
            {
                // T14.4: cartões de memória vazios e virtuais na sessão (os saves de cada um dariam RAMs diferentes).
                pastaCartoesOnline = Path.Combine(Path.GetTempPath(), $"ff1-online-{Guid.NewGuid():N}");
                Directory.CreateDirectory(pastaCartoesOnline);
                // Fase 18: o save da campanha escolhido por quem abriu a sala, igual nos dois PCs, no cartão 1.
                if (online.Cartao != null)
                {
                    Directory.CreateDirectory(Path.Combine(pastaCartoesOnline, "bu00"));
                    File.WriteAllBytes(Path.Combine(pastaCartoesOnline, "bu00", ArquivoSave.Nome), online.Cartao);
                }
                // O que o jogo gravar no cartão volta para a campanha (o servidor confere os dois lados).
                PsyQ.AoGravarArquivoCartao = (dispositivo, nome, caminho) =>
                {
                    if (dispositivo == "bu00" && nome == ArquivoSave.Nome)
                        online.CartaoGravado(File.ReadAllBytes(caminho));
                };
                Log.Info($"Online: sala {online.Codigo}, jogador {online.Jogador}, modo {online.Modo}, atraso {online.Atraso} quadros, "
                    + (online.Cartao == null ? "começando do início." : $"save da fase {ArquivoSave.Fase(online.Cartao)}."));
            }
            PsyQ.ConfigurarPastaCartoes(pastaCartoesOnline ?? o.Configuracao?.Saves.PastaPerfilAtivo);

            // T13.2: a imagem do jogador (--disco/launcher) ou, em desenvolvimento, a pasta extraída C#FF1/dados.
            if (!o.TemFonteDoJogo)
                throw new DiscoNaoSuportadoException(
                    "Nenhuma imagem do disco escolhida. Abra o launcher, seção DISCO, e escolha o .cue do Fighting Force (ou use --disco).");
            using var imagem = o.Disco != null ? ImagemCd.AbrirImagem(o.Disco) : new ImagemCd(Path.Combine(o.PastaDados, "DISC01.bin"));
            if (imagem.FaixasDeAudio == 0) Log.Aviso("A imagem do disco não tem as faixas de música; o jogo vai rodar sem música.");
            // T13.1: o GAME.EXE vem de dentro da imagem (não da pasta extraída dados/iso).
            byte[] gameExe = DiscoJogo.LerGameExe(imagem);
            PsyQ.ConfigurarCd(imagem);

            using var janelaReal = o.SemJanela ? null : new JanelaRaylib(o.Configuracao, o.CatalogarTexturas);
            using var janela = new JanelaComRoteiro(
                (IJanela?)janelaReal ?? new JanelaNula(), o.ArquivoEntrada, o.GravarEntrada);
            using var hashQuadros = AbrirArquivoSaida(o.HashQuadros);
            if (online != null)
            {
                janela.Sincronizadas = online;
                online.PastaDessincronia = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FightingForce1", "dessincronias");
                online.MostrarEspera = janelaReal == null ? null : janelaReal.DesenharEspera;
                online.AoGuardarSave = save =>
                {
                    Log.Info($"Online: save guardado na sala {online.Codigo} ({save.Id}, fase {save.Fase}).");
                    janelaReal?.MostrarMensagem($"Save guardado na sala {CodigoSala.Formatar(online.Codigo)}");
                };
                online.DeveFechar = janelaReal == null ? null : () => janelaReal.DeveFechar;
            }
            Plataforma.Janela = janela;
            Plataforma.VelocidadeMaxima = o.VelocidadeMaxima;
            var pedidosEstado = o.PedidosEstado.Select(x => (x.Tipo, x.Quadro, x.Caminho, Feito: false)).ToList();
            Plataforma.AoCompletarQuadro = () =>
            {
                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)
                    janelaReal?.CapturarTela(o.CapturarTela);
                if (o.CapturarInterna != null && Plataforma.Quadros == o.CapturarNoQuadro)
                    janelaReal?.CapturarInterna(o.CapturarInterna);
                if (hashQuadros != null)
                {
                    // Num VBlank forçado (trabalho longo sem VSync, ex.: carregamento da fase) a RAM está no
                    // meio de uma função, num ponto que depende de quantas instruções MIPS rodaram. Com
                    // funções em C# esse ponto muda sem que o resultado mude; o hash desse quadro não
                    // compara nada útil. Os quadros seguintes continuam comparados. (T9.1, 01_FATOS)
                    string valor = Mips.QuadroForcado ? "FORCADO" : CalcularHashRam().ToString("X8");
                    hashQuadros.WriteLine(
                        $"{Plataforma.Quadros.ToString(CultureInfo.InvariantCulture)}\t{valor}");
                }
                online?.QuadroCompleto(Plataforma.Quadros, Mips.QuadroForcado, CalcularHashRam,
                    Mem.Ram.AsSpan(0, FimRamVerificada));
                Mips.QuadroForcado = false;
                for (int p = 0; p < pedidosEstado.Count; p++)
                {
                    if (pedidosEstado[p].Feito || Plataforma.Quadros != pedidosEstado[p].Quadro) continue;
                    pedidosEstado[p] = pedidosEstado[p] with { Feito = true };
                    EstadosSalvos.Pedir(pedidosEstado[p].Tipo, pedidosEstado[p].Caminho);
                }
                if (o.Quadros > 0 && Plataforma.Quadros >= o.Quadros)
                    throw new FimDaExecucaoException();
            };

            var info = CarregadorExe.Carregar(gameExe, "GAME.EXE");
            ConfigurarWidescreen(o, nativo, janelaReal);
            ConfigurarEstadosSalvos(o, nativo, janela, janelaReal, gameExe);

            try
            {
                if (nativo)
                {
                    InicializarStartupNativo();
                    Jogo.main();
                }
                else
                {
                    Cpu.R[Cpu.SP] = 0x801FFFF0;
                    Cpu.R[Cpu.RA] = Mips.Sentinela;
                    Mips.Executar(info.Pc0);
                }
                return 0;
            }
            catch (FimDaExecucaoException)
            {
                Log.Info($"Fim: {Plataforma.Quadros} quadros");
                if (GeometriaPrecisa.Ativa)
                    Log.Info($"Geometria precisa: {GeometriaPrecisa.Acertos} vértices precisos, {GeometriaPrecisa.Falhas} sem correspondência.");
                return 0;
            }
            catch (JanelaFechadaException)
            {
                Log.Info("Janela do jogo fechada; retornando ao launcher.");
                return 0;
            }
            catch (SessaoOnlineEncerradaException ex)
            {
                Log.Aviso($"Partida online encerrada no quadro {Plataforma.Quadros}: {ex.Message}");
                if (online?.ArquivoDessincronia != null)
                    Log.Aviso($"RAM do quadro dessincronizado gravada em {online.ArquivoDessincronia} (compare com a do outro PC: ferramentas/comparar_ram.py).");
                return 2;
            }
            catch (Exception ex)
            {
                RegistrarErro(ex);
                if (!nativo)
                    Log.Erro(Mips.Rastro());
                return 1;
            }
        }
        catch (Exception ex)
        {
            RegistrarErro(ex);
            return 1;
        }
        finally
        {
            if (online != null)
            {
                Log.Info($"Online: {online.Quadro} quadros, {online.QuadrosComEspera} com espera, ping {online.PingMs:0} ms.");
                online.Dispose();
                try { if (pastaCartoesOnline != null) Directory.Delete(pastaCartoesOnline, true); }
                catch (IOException) { }
            }
            Verificador.Desinstalar();
            CamadaPc.Desligar();
            EstadosSalvos.Habilitado = false;
            EstadosSalvos.Cancelar();
            EstadosSalvos.Notificar = null;
            EstadosSalvos.AoCarregar = null;
            EstadosSalvos.ImpedimentoCarregar = null;
            Plataforma.RelogioPorQuadro = false;
            Mips.LimiteInstrucoesSemVSync = Mips.InstrucoesPorQuadro;
            Plataforma.AoCompletarQuadro = null;
            Plataforma.Janela = new JanelaNula();
            Roteador.LogHardware = false;
            Gpu.ConfigurarEscalaInterna(1);
            GeometriaPrecisa.Ativa = false;
            GeometriaPrecisa.PerspectivaAtiva = false;
            GeometriaPrecisa.Limpar();
            PsyQ.ConfigurarPastaCartoes(null);
            PsyQ.AoGravarArquivoCartao = null;
        }
    }

    public static void InicializarStartupNativo()
    {
        // 8006CD64_start zera a BSS; 8006CD88_stup1 configura a pilha, GP e FP antes de main.
        const uint inicioBss = 0x80093F40;
        const uint fimBss = 0x800C0D68;
        Mem.Preencher(inicioBss, 0, checked((int)(fimBss - inicioBss)));

        Cpu.R[Cpu.SP] = 0x80200000;
        Cpu.R[Cpu.GP] = 0x8008D48C;
        Cpu.R[Cpu.FP] = Cpu.R[Cpu.SP];
        Cpu.R[Cpu.RA] = Mips.Sentinela;
        Cpu.Pc = 0x80015C6C;
        Mem.W32(0x80093FB0, Cpu.R[Cpu.RA]);
    }

    private static void ConfigurarWidescreen(Opcoes o, bool nativo, JanelaRaylib? janelaReal)
    {
        CamadaPc.Desligar();
        // T12.8: 60 FPS por interpolação — só apresentação, na placa de vídeo.
        if (o.Configuracao?.Video.Interpolar60 == true && nativo && janelaReal?.RenderizadorGpuAtivo == true && Gpu.EscalaInterna > 1)
        {
            CamadaPc.Interpolar60 = true;
            GeometriaPrecisa.Ativa = true;
            Log.Info("60 FPS por interpolação ligado (T12.8, só apresentação).");
        }
        // T14.4: online, quem manda é o modo da sala (catálogo OpcoesDaSala): Clássico desliga e Modificado liga nos dois.
        bool querWidescreen = o.Online != null
            ? OpcoesDaSala.Ligadas(o.Online.Modo)
            : o.Configuracao?.Video.Widescreen == true;
        if (!querWidescreen) return;
        bool placa = janelaReal?.RenderizadorGpuAtivo == true;
        if (!nativo || (!placa && !o.SemJanela))
        {
            if (o.Online == null)
            {
                Log.Aviso("Widescreen desligado: exige o modo nativo e o renderizador GPU.");
                return;
            }
            // A RAM precisa ficar igual à do outro jogador; só a imagem sai esticada sem a placa de vídeo.
            Log.Aviso("Sala Modificada sem o renderizador GPU: o widescreen fica ligado na RAM, mas a imagem sai esticada. Ligue a GPU na seção VIDEO.");
        }
        Mem.RamExtraAtiva = true;
        CamadaPc.BuffersPacotesNaRamExtra = true;
        CamadaPc.Widescreen = true;
        GeometriaPrecisa.Ativa = Gpu.EscalaInterna > 1;
        Log.Info("Widescreen 16:9 ligado (T12.7): projeção Hor+, HUD em 4:3, buffers de pacotes na RAM extra.");
    }

    private static void ConfigurarEstadosSalvos(Opcoes o, bool nativo, JanelaComRoteiro janela, JanelaRaylib? janelaReal, byte[] gameExe)
    {
        EstadosSalvos.Cancelar();
        EstadosSalvos.Habilitado = nativo && o.Online == null && (o.Configuracao?.Saves.EstadosAtivos == true || o.PedidosEstado.Count > 0);
        if (!EstadosSalvos.Habilitado) return;
        EstadosSalvos.HashJogo = System.Security.Cryptography.SHA256.HashData(gameExe);
        EstadosSalvos.AoCarregar = janela.ReposicionarRoteiro;
        EstadosSalvos.ImpedimentoCarregar = () => janela.GravandoRoteiro
            ? "Save state: carregar fica bloqueado enquanto um roteiro de entrada é gravado." : null;
        EstadosSalvos.Notificar = janelaReal == null ? null : janelaReal.MostrarMensagem;
        if (janelaReal != null && o.Configuracao != null)
            janelaReal.ConfigurarEstados(o.Configuracao.Saves);
        Log.Info("Save states ligados (T12.4, só durante as fases).");
    }

    private static void ValidarOpcoesNativas(Opcoes o)
    {
        if (o.SemCSharpDoJogo || o.LigarSomente != null || o.Verificar != null || o.VerificarFeitas)
            throw new ArgumentException(
                "O modo nativo (padrão) não aceita --sem-csharp-do-jogo, --ligar-somente, --verificar ou --verificar-feitas; " +
                "use --modo hibrido para diagnóstico.");
    }

    private static void AplicarFuncoesDoJogo(Opcoes opcoes)
    {
        uint[] enderecos = typeof(Jogo).Assembly.GetTypes()
            .SelectMany(tipo => tipo.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Select(metodo => metodo.GetCustomAttribute<Ps1Attribute>()?.Endereco)
            .OfType<uint>()
            .Select(Despacho.Normalizar)
            .ToArray();

        if (opcoes.SemCSharpDoJogo)
        {
            foreach (uint endereco in enderecos)
                Despacho.Desligar(endereco);
            return;
        }

        if (opcoes.LigarSomente == null)
            return;

        HashSet<uint> ligar = new();
        foreach (string item in opcoes.LigarSomente.Split(',', StringSplitOptions.TrimEntries))
        {
            string hexadecimal = item.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? item[2..]
                : item;
            if (!uint.TryParse(hexadecimal, NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture, out uint endereco))
                throw new ArgumentException($"Endereço inválido em --ligar-somente: {item}");
            ligar.Add(Despacho.Normalizar(endereco));
        }

        foreach (uint endereco in enderecos)
        {
            if (!ligar.Contains(endereco))
                Despacho.Desligar(endereco);
        }

        foreach (uint endereco in ligar)
        {
            if (!enderecos.Contains(endereco))
                Log.Aviso($"--ligar-somente: endereço 0x{endereco:X8} não registrado em FF1.Game.");
        }
    }

    private static void ConfigurarVerificador(Opcoes o)
    {
        if (o.Verificar == null && !o.VerificarFeitas)
            return;

        string pastaPorte = Path.GetDirectoryName(Path.GetFullPath(o.PastaDados))!;
        var enderecos = new List<uint>();
        if (o.Verificar != null)
        {
            foreach (string item in o.Verificar.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                enderecos.Add(LerEnderecoHex(item, "--verificar"));
        }
        if (o.VerificarFeitas)
        {
            // FILA_DE_FUNCOES.tsv: ordem, endereco, nome, ..., status (coluna 9)
            foreach (string linha in File.ReadLines(Path.Combine(pastaPorte, "FILA_DE_FUNCOES.tsv")).Skip(1))
            {
                string[] c = linha.Split('\t');
                if (c.Length > 8 && c[8].Trim() == "FEITO")
                    enderecos.Add(LerEnderecoHex(c[1], "FILA_DE_FUNCOES.tsv"));
            }
        }

        Verificador.Configurar(enderecos.Distinct(), o.MaxVerificacoes, Path.Combine(pastaPorte, "PUREZA.tsv"));
    }

    private static uint LerEnderecoHex(string item, string origem)
    {
        string hexadecimal = item.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? item[2..] : item;
        if (!uint.TryParse(hexadecimal, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint endereco))
            throw new ArgumentException($"Endereço inválido em {origem}: {item}");
        return Despacho.Normalizar(endereco);
    }

    private static StreamWriter? AbrirArquivoSaida(string? caminho)
    {
        if (caminho == null)
            return null;

        string caminhoCompleto = Path.GetFullPath(caminho);
        string? pasta = Path.GetDirectoryName(caminhoCompleto);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);
        return new StreamWriter(caminhoCompleto, false, new UTF8Encoding(false));
    }

    private const int FimRamVerificada = 0x1E0000;

    /// <summary>Mensagem do erro que encerrou a última partida (null se terminou normalmente). O launcher mostra.</summary>
    public static string? UltimoErro { get; private set; }

    private static void RegistrarErro(Exception ex)
    {
        UltimoErro = ex.Message;
        Log.Erro($"{ex.Message}; PC=0x{Cpu.Pc:X8}");
        // A pilha completa: sem ela não dá para saber, do ff1.log de outro PC, onde o jogo parou.
        Log.Erro(ex.ToString());
    }

    private static uint CalcularHashRam()
    {
        unchecked
        {
            uint hash = 2166136261;
            for (int i = 0; i < FimRamVerificada; i++)
                hash = (hash ^ Mem.Ram[i]) * 16777619;
            return hash;
        }
    }
}

public sealed class FimDaExecucaoException : Exception
{
}
