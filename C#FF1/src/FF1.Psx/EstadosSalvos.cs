#nullable enable
// T12.4 — Save states (opcional, modo nativo).
//
// No modo nativo parte do estado vive na pilha do .NET (a cadeia de chamadas C# entre main e o VSync).
// Salvar só a RAM não basta, e a pilha não pode ser serializada. Por isso salvar e carregar só acontecem
// num PONTO SEGURO: a entrada do VSync do quadro de jogo, com a cadeia exatamente
//     main > FUN_80014a34 (laço da fase) > FUN_80058634 (fim do quadro, chama VSync(2)).
// Nesse ponto (medido em fase1: 572 de 828 amostras de VSync), as variáveis locais de FUN_80014a34 já não
// guardam nada que será lido depois (todas são reatribuídas antes de usar na volta seguinte do laço), as de
// FUN_80058634 ainda não foram calculadas e as da main são as mesmas em qualquer fase (savedS1..S5
// constantes; savedS0/iVar1 recebem o retorno de FUN_80014a34 antes de serem usados). Como salvar e carregar
// acontecem com a MESMA cadeia viva, restaurar o estado estático abaixo reconstrói o estado inteiro.
// Consequência: os estados funcionam durante as fases; no título, menus e cenas o pedido é recusado.
//
// O estado salvo é a lista explícita CamposSalvos. Todo outro campo estático dos assemblies de emulação
// tem de estar em CamposIgnorados, com o motivo (EstadosSalvosTests verifica por reflexão).
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using FF1.Psx.Cd;
using FF1.Psx.Hardware;

namespace FF1.Psx;

public enum TipoPedidoEstado { Salvar, Carregar }

public static class EstadosSalvos
{
    public const int Versao = 2; // 2: RAM extra do widescreen (T12.7)
    /// <summary>Quantos VBlanks um pedido espera pelo ponto seguro antes de ser recusado.</summary>
    public const int VBlanksDeEspera = 120;
    private static readonly byte[] Magica = Encoding.ASCII.GetBytes("FF1ESTAD");
    private static readonly string[] CadeiaSegura = { "main", "FUN_80014a34", "FUN_80058634" };

    /// <summary>Campos salvos, por tipo. "*" = todos os campos estáticos do tipo, menos os ignorados.</summary>
    public static readonly (Type Tipo, string[] Campos)[] CamposSalvos =
    {
        (typeof(Cpu), new[] { "R", "Hi", "Lo", "Pc" }),
        (typeof(Gte), new[] { "*" }),
        (typeof(Mem), new[] { "Ram", "Scratch", "RamExtra" }),
        (typeof(Mips), new[] { "Instrucoes", "InstrucoesNoQuadro", "QuadroForcado" }),
        (typeof(Controles), new[] { "*" }),
        (typeof(Gpu), new[] { "*" }),
        (typeof(Plataforma), new[] { "Quadros" }),
        (typeof(PsyQ), new[]
        {
            "_modoCd", "_nivelDebugCd", "_posicaoCdDados", "<VolumesCd>k__BackingField", "_graphDebug",
            "Eventos", "ContadoresRCnt", "<CallbackVSync>k__BackingField", "<CallbackDrawSync>k__BackingField",
            "UltimoQuadroVSync", "UltimoCicloVSync", "VSyncInicializado",
        }),
        (typeof(Hardware.Spu), new[] { "*" }),
        (typeof(Dma4), new[] { "*" }),
        (typeof(Roteador), new[] { "Valores" }),
        (typeof(MusicaCd), new[] { "_lbaAtual", "_quadroNoSetor", "_tocando", "_pausado", "_mudo" }),
    };

    /// <summary>Campos estáticos que NÃO entram no estado, com o motivo.</summary>
    public static readonly Dictionary<string, string> CamposIgnorados = new()
    {
        ["FF1.Runtime.Gte.Unr"] = "tabela constante do GTE",
        ["FF1.Runtime.Gte.CamposDeEstado"] = "metadados de reflexão",
        ["FF1.Runtime.Despacho.Metodos"] = "tabela de funções registradas no início",
        ["FF1.Runtime.Despacho.Desligados"] = "configuração do modo híbrido",
        ["FF1.Runtime.Despacho.ChamarOriginal"] = "ponte do modo híbrido",
        ["FF1.Runtime.GeometriaPrecisa.*"] = "só apresentação; o cache é limpo ao carregar",
        ["FF1.Runtime.Log.*"] = "registro em arquivo",
        ["FF1.Runtime.Mem.LerHardware"] = "ponte para o roteador de hardware",
        ["FF1.Runtime.Mem.<RamExtraAtiva>k__BackingField"] = "configuração do widescreen (T12.7)",
        ["FF1.Runtime.CamadaPc.*"] = "configuração da camada de PC (T12.7)",
        ["FF1.Runtime.Mem.EscreverHardware"] = "ponte para o roteador de hardware",
        ["FF1.Runtime.Mips.RastroPcs"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.RastroChamadas"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.ProximoRastroPc"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.QuantidadeRastroPcs"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.ProximaRastroChamada"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.QuantidadeRastroChamadas"] = "diagnóstico do interpretador",
        ["FF1.Runtime.Mips.LimiteInstrucoesSemVSync"] = "configuração da execução",
        ["FF1.Runtime.Mips.InterceptarCSharp"] = "configuração do modo híbrido",
        ["FF1.Runtime.Mips.ChamarCSharp"] = "ponte do modo híbrido",
        ["FF1.Runtime.Mips.ChamarBios"] = "ponte do modo híbrido",
        ["FF1.Runtime.Mips.QuadroSemVSync"] = "ponte para o VBlank",
        ["FF1.Runtime.Mips.Cop0"] = "só o interpretador MIPS (os estados exigem o modo nativo)",
        ["FF1.Runtime.Mips.profundidade"] = "só o interpretador MIPS (os estados exigem o modo nativo)",
        ["FF1.Runtime.Verificador.*"] = "verificador do modo híbrido",
        ["FF1.Psx.Gpu._escalaInterna"] = "configuração de vídeo do PC",
        ["FF1.Psx.Gpu._vramAlta"] = "apresentação; reconstruída da VRAM canônica ao carregar",
        ["FF1.Psx.Gpu._triangulosModernos"] = "apresentação; esvaziada ao carregar",
        ["FF1.Psx.Gpu._blocosAlterados"] = "controle de envio à placa de vídeo; tudo é reenviado ao carregar",
        ["FF1.Psx.Gpu.<RevisaoTransferenciasVram>k__BackingField"] = "contador de cache de texturas; avança ao carregar",
        ["FF1.Psx.Plataforma.Janela"] = "janela do PC",
        ["FF1.Psx.Plataforma.VelocidadeMaxima"] = "configuração da execução",
        ["FF1.Psx.Plataforma.AoCompletarQuadro"] = "ponte do programa",
        ["FF1.Psx.Plataforma.RelogioPorQuadro"] = "configuração da execução",
        ["FF1.Psx.PsyQ.ArquivosAbertos"] = "arquivos do cartão: o ponto seguro exige nenhum aberto",
        ["FF1.Psx.PsyQ.BuscasArquivos"] = "buscas do cartão: o ponto seguro exige nenhuma ativa",
        ["FF1.Psx.PsyQ.NomesAbertos"] = "nomes dos arquivos do cartão abertos: o ponto seguro exige nenhum aberto",
        ["FF1.Psx.PsyQ.DescritoresEscritos"] = "arquivos do cartão gravados e ainda abertos: o ponto seguro exige nenhum aberto",
        ["FF1.Psx.PsyQ.<AoGravarArquivoCartao>k__BackingField"] = "ponte do programa (online, Fase 18)",
        ["FF1.Psx.PsyQ._pastaCartoes"] = "configuração do perfil",
        ["FF1.Psx.PsyQ._imagemCd"] = "imagem do disco aberta no início",
        ["FF1.Psx.PsyQ._iso9660"] = "índice do disco aberto no início",
        ["FF1.Psx.PsyQ.RelogioVBlank"] = "relógio de parede do PC",
        ["FF1.Psx.PsyQ.UltimoVBlankTicks"] = "relógio de parede do PC; reiniciado ao carregar",
        ["FF1.Psx.Spu.Voz.F0"] = "tabela constante do ADPCM",
        ["FF1.Psx.Spu.Voz.F1"] = "tabela constante do ADPCM",
        ["FF1.Psx.Hardware.Roteador.LogHardware"] = "diagnóstico",
        ["FF1.Psx.Cd.MusicaCd._imagem"] = "imagem do disco aberta no início",
        ["FF1.Psx.Cd.MusicaCd._stream"] = "cache do arquivo da trilha; reaberto quando preciso",
        ["FF1.Psx.Cd.MusicaCd._trilhaAberta"] = "cache do arquivo da trilha; reaberto quando preciso",
        ["FF1.Psx.Cd.IndiceEcm.*"] = "índice de leitura do arquivo .ecm da imagem; montado ao abrir",
        ["FF1.Psx.Cd.EccEdc.*"] = "tabelas constantes do EDC/ECC dos setores de CD",
        ["FF1.Psx.EstadosSalvos.*"] = "o próprio mecanismo de estados",
    };

    private static FieldInfo[]? _campos;
    private static (TipoPedidoEstado Tipo, string Caminho, long Quadro)? _pedido;

    /// <summary>Ligado pelo programa só no modo nativo com a opção SAVE STATES.</summary>
    public static bool Habilitado { get; set; }
    /// <summary>SHA-256 do GAME.EXE: um estado só carrega no mesmo executável.</summary>
    public static byte[] HashJogo { get; set; } = Array.Empty<byte>();
    /// <summary>Mensagem para o jogador (salvo, carregado, recusado).</summary>
    public static Action<string>? Notificar { get; set; }
    /// <summary>Executado depois de um carregamento (por exemplo, reposicionar o roteiro de entrada).</summary>
    public static Action? AoCarregar { get; set; }
    /// <summary>Se devolver uma mensagem, o carregamento é recusado com ela (por exemplo, gravando roteiro).</summary>
    public static Func<string?>? ImpedimentoCarregar { get; set; }

    public static bool Pendente => _pedido != null;

    public static void Pedir(TipoPedidoEstado tipo, string caminho)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        if (!Habilitado) return;
        _pedido = (tipo, Path.GetFullPath(caminho), Plataforma.Quadros);
    }

    public static void Cancelar() => _pedido = null;

    /// <summary>Chamado na entrada do VSync. Atende o pedido pendente se a pilha estiver no ponto seguro.</summary>
    public static void NoVSync()
    {
        if (_pedido is not { } pedido) return;
        if (!NoPontoSeguro())
        {
            if (Plataforma.Quadros - pedido.Quadro > VBlanksDeEspera)
            {
                _pedido = null;
                Avisar("Save state: só durante a fase (não no título, menus ou cenas).");
            }
            return;
        }
        _pedido = null;
        try
        {
            if (pedido.Tipo == TipoPedidoEstado.Salvar)
            {
                string? pasta = Path.GetDirectoryName(pedido.Caminho);
                if (!string.IsNullOrEmpty(pasta)) Directory.CreateDirectory(pasta);
                string temporario = pedido.Caminho + ".tmp";
                File.WriteAllBytes(temporario, Capturar());
                File.Move(temporario, pedido.Caminho, true);
                Avisar($"Estado salvo: {Path.GetFileNameWithoutExtension(pedido.Caminho)} (quadro {Plataforma.Quadros}).");
            }
            else
            {
                if (ImpedimentoCarregar?.Invoke() is string impedimento) { Avisar(impedimento); return; }
                if (!File.Exists(pedido.Caminho)) { Avisar($"Estado vazio: {Path.GetFileNameWithoutExtension(pedido.Caminho)}."); return; }
                Restaurar(File.ReadAllBytes(pedido.Caminho));
                Avisar($"Estado carregado: {Path.GetFileNameWithoutExtension(pedido.Caminho)} (quadro {Plataforma.Quadros}).");
            }
        }
        catch (InvalidDataException ex)
        {
            Avisar($"Save state recusado: {ex.Message}");
        }
    }

    /// <summary>true quando a pilha C# do jogo é exatamente a cadeia segura (ver o topo do arquivo).</summary>
    public static bool NoPontoSeguro() => PsyQ.CartaoOcioso && NaCadeiaDoQuadroJogavel();

    /// <summary>Identifica a apresentação do laço de jogo, distinta do título, menus e cenas.</summary>
    public static bool NaCadeiaDoQuadroJogavel()
    {
        var nomes = new List<string>(4);
        foreach (StackFrame quadro in new StackTrace(false).GetFrames())
        {
            MethodBase? metodo = quadro.GetMethod();
            if (metodo?.DeclaringType?.Namespace == "FF1.Game")
                nomes.Add(metodo.Name);
        }
        nomes.Reverse();
        return nomes.SequenceEqual(CadeiaSegura);
    }

    // ---------------------------------------------------------------- máquina limpa a cada jogo

    private static byte[]? _maquinaInicial;

    /// <summary>
    /// Deixa a máquina emulada (todo o estado de <see cref="CamposSalvos"/>) como na primeira partida deste
    /// processo. Na primeira chamada só fotografa; nas seguintes, restaura a foto.
    /// </summary>
    /// <remarks>Sem isto, uma segunda partida aberta pelo launcher herdava o estado da anterior (por exemplo
    /// a tabela de eventos da PsyQ, cujos números vão para a RAM do jogo). No jogo local isso passava
    /// despercebido; online, quem já tinha jogado uma vez começava com a RAM diferente do outro (T14.4).</remarks>
    public static void ReiniciarMaquina()
    {
        byte[] hash = HashJogo;
        Action? aoCarregar = AoCarregar;
        HashJogo = Array.Empty<byte>();
        AoCarregar = null;
        try
        {
            if (_maquinaInicial == null) _maquinaInicial = Capturar();
            else Restaurar(_maquinaInicial);
        }
        finally
        {
            HashJogo = hash;
            AoCarregar = aoCarregar;
        }
    }

    // ---------------------------------------------------------------- formato

    /// <summary>Serializa o estado inteiro: cabeçalho + conteúdo comprimido.</summary>
    public static byte[] Capturar()
    {
        using var conteudo = new MemoryStream();
        using (var gz = new GZipStream(conteudo, CompressionLevel.Fastest, true))
        using (var w = new BinaryWriter(gz, Encoding.UTF8, true))
        {
            foreach (FieldInfo campo in Campos())
            {
                w.Write(Nome(campo));
                Escrever(w, campo.GetValue(null), campo.FieldType);
            }
        }

        using var saida = new MemoryStream();
        using (var w = new BinaryWriter(saida, Encoding.UTF8, true))
        {
            w.Write(Magica);
            w.Write(Versao);
            w.Write(HashJogo.Length);
            w.Write(HashJogo);
            w.Write(Plataforma.Quadros);
            byte[] dados = conteudo.ToArray();
            w.Write(SHA256.HashData(dados));
            w.Write(dados.Length);
            w.Write(dados);
        }
        return saida.ToArray();
    }

    /// <summary>Restaura um estado produzido por <see cref="Capturar"/>. Valida tudo antes de alterar.</summary>
    public static void Restaurar(byte[] arquivo)
    {
        ArgumentNullException.ThrowIfNull(arquivo);
        byte[] dados;
        try
        {
            using var r = new BinaryReader(new MemoryStream(arquivo), Encoding.UTF8);
            if (!r.ReadBytes(Magica.Length).AsSpan().SequenceEqual(Magica))
                throw new InvalidDataException("não é um arquivo de estado do FF1.");
            int versao = r.ReadInt32();
            if (versao != Versao)
                throw new InvalidDataException($"versão {versao} (esperada {Versao}).");
            byte[] hashJogo = r.ReadBytes(r.ReadInt32());
            if (!hashJogo.AsSpan().SequenceEqual(HashJogo))
                throw new InvalidDataException("foi salvo com outro GAME.EXE.");
            _ = r.ReadInt64();
            byte[] hashDados = r.ReadBytes(32);
            dados = r.ReadBytes(r.ReadInt32());
            if (!SHA256.HashData(dados).AsSpan().SequenceEqual(hashDados))
                throw new InvalidDataException("arquivo corrompido.");
        }
        catch (EndOfStreamException)
        {
            throw new InvalidDataException("arquivo incompleto.");
        }

        // Lê tudo para valores temporários antes de tocar no estado vivo.
        var valores = new List<(FieldInfo Campo, object? Valor)>();
        using (var gz = new GZipStream(new MemoryStream(dados), CompressionMode.Decompress))
        using (var r = new BinaryReader(gz, Encoding.UTF8))
        {
            foreach (FieldInfo campo in Campos())
            {
                string nome = r.ReadString();
                if (nome != Nome(campo))
                    throw new InvalidDataException($"campo {nome} fora de ordem (esperado {Nome(campo)}).");
                valores.Add((campo, Ler(r, campo.FieldType, null)));
            }
        }

        foreach (var (campo, valor) in valores)
        {
            object? atual = campo.GetValue(null);
            object? novo = Copiar(valor, atual, campo.FieldType);
            if (!ReferenceEquals(novo, atual) || campo.FieldType.IsValueType)
                campo.SetValue(null, novo);
        }

        Gpu.AposCarregarEstado();
        PsyQ.AposCarregarEstado();
        GeometriaPrecisa.Limpar();
        AoCarregar?.Invoke();
    }

    public static IReadOnlyList<FieldInfo> Campos() => _campos ??= MontarCampos();

    public static string Nome(FieldInfo campo) => $"{campo.DeclaringType!.FullName}.{campo.Name}";

    private static FieldInfo[] MontarCampos()
    {
        const BindingFlags estaticos = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var lista = new List<FieldInfo>();
        foreach (var (tipo, nomes) in CamposSalvos)
        {
            if (nomes is ["*"])
            {
                lista.AddRange(tipo.GetFields(estaticos)
                    .Where(c => !c.IsLiteral && !Ignorado(c))
                    .OrderBy(c => c.Name, StringComparer.Ordinal));
                continue;
            }
            foreach (string nome in nomes)
                lista.Add(tipo.GetField(nome, estaticos)
                    ?? throw new InvalidOperationException($"Campo de estado inexistente: {tipo.FullName}.{nome}"));
        }
        return lista.ToArray();
    }

    public static bool Ignorado(FieldInfo campo) =>
        CamposIgnorados.ContainsKey(Nome(campo)) || CamposIgnorados.ContainsKey($"{campo.DeclaringType!.FullName}.*");

    private static void Avisar(string mensagem)
    {
        Log.Info(mensagem);
        Notificar?.Invoke(mensagem);
    }

    // ---------------------------------------------------------------- serialização por reflexão

    private static bool Primitivo(Type t) => t.IsPrimitive || t.IsEnum;

    private static void Escrever(BinaryWriter w, object? valor, Type tipo)
    {
        if (Primitivo(tipo)) { EscreverPrimitivo(w, valor!, tipo.IsEnum ? Enum.GetUnderlyingType(tipo) : tipo); return; }
        if (tipo == typeof(string)) { w.Write(valor != null); if (valor != null) w.Write((string)valor); return; }
        if (!tipo.IsValueType) { w.Write(valor != null); if (valor == null) return; }

        if (tipo.IsArray)
        {
            var array = (Array)valor!;
            Type elemento = tipo.GetElementType()!;
            w.Write(array.Rank);
            for (int d = 0; d < array.Rank; d++) w.Write(array.GetLength(d));
            if (Primitivo(elemento))
            {
                byte[] bytes = new byte[Buffer.ByteLength(array)];
                Buffer.BlockCopy(array, 0, bytes, 0, bytes.Length);
                w.Write(bytes);
            }
            else
                foreach (object? item in array) Escrever(w, item, elemento);
            return;
        }
        if (tipo.IsGenericType && tipo.GetGenericTypeDefinition() == typeof(Dictionary<,>))
        {
            var dicionario = (System.Collections.IDictionary)valor!;
            Type[] args = tipo.GetGenericArguments();
            var pares = new List<(object Chave, object? Valor)>();
            foreach (System.Collections.DictionaryEntry par in dicionario) pares.Add((par.Key, par.Value));
            pares.Sort((a, b) => Comparer<object>.Default.Compare(a.Chave, b.Chave));
            w.Write(pares.Count);
            foreach (var (chave, item) in pares) { Escrever(w, chave, args[0]); Escrever(w, item, args[1]); }
            return;
        }
        foreach (FieldInfo campo in CamposInstancia(tipo))
            Escrever(w, campo.GetValue(valor), campo.FieldType);
    }

    private static object? Ler(BinaryReader r, Type tipo, object? _)
    {
        if (Primitivo(tipo))
        {
            object bruto = LerPrimitivo(r, tipo.IsEnum ? Enum.GetUnderlyingType(tipo) : tipo);
            return tipo.IsEnum ? Enum.ToObject(tipo, bruto) : bruto;
        }
        if (tipo == typeof(string)) return r.ReadBoolean() ? r.ReadString() : null;
        if (!tipo.IsValueType && !r.ReadBoolean()) return null;

        if (tipo.IsArray)
        {
            Type elemento = tipo.GetElementType()!;
            int rank = r.ReadInt32();
            int[] tamanhos = new int[rank];
            for (int d = 0; d < rank; d++) tamanhos[d] = r.ReadInt32();
            Array array = Array.CreateInstance(elemento, tamanhos);
            if (Primitivo(elemento))
            {
                int total = Buffer.ByteLength(array);
                byte[] bytes = r.ReadBytes(total);
                if (bytes.Length != total) throw new InvalidDataException("array incompleto.");
                Buffer.BlockCopy(bytes, 0, array, 0, total);
            }
            else
            {
                if (rank != 1) throw new InvalidDataException("array de objetos com mais de uma dimensão.");
                for (int i = 0; i < tamanhos[0]; i++) array.SetValue(Ler(r, elemento, null), i);
            }
            return array;
        }
        if (tipo.IsGenericType && tipo.GetGenericTypeDefinition() == typeof(Dictionary<,>))
        {
            var dicionario = (System.Collections.IDictionary)Activator.CreateInstance(tipo)!;
            Type[] args = tipo.GetGenericArguments();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++) { object chave = Ler(r, args[0], null)!; dicionario[chave] = Ler(r, args[1], null); }
            return dicionario;
        }
        object objeto = RuntimeHelpers.GetUninitializedObject(tipo);
        foreach (FieldInfo campo in CamposInstancia(tipo))
            campo.SetValue(objeto, Ler(r, campo.FieldType, null));
        return objeto;
    }

    /// <summary>Copia 'origem' para dentro de 'destino' quando possível (mantém referências readonly).</summary>
    private static object? Copiar(object? origem, object? destino, Type tipo)
    {
        if (origem == null || destino == null || Primitivo(tipo) || tipo == typeof(string) || tipo.IsValueType)
            return origem;
        if (origem is Array a && destino is Array b)
        {
            if (a.Rank != b.Rank || Enumerable.Range(0, a.Rank).Any(d => a.GetLength(d) != b.GetLength(d)))
                return origem;
            Type elemento = tipo.GetElementType()!;
            if (Primitivo(elemento)) { Buffer.BlockCopy(a, 0, b, 0, Buffer.ByteLength(a)); return b; }
            for (int i = 0; i < a.Length; i++) b.SetValue(Copiar(a.GetValue(i), b.GetValue(i), elemento), i);
            return b;
        }
        if (origem is System.Collections.IDictionary od && destino is System.Collections.IDictionary dd)
        {
            dd.Clear();
            foreach (System.Collections.DictionaryEntry par in od) dd[par.Key] = par.Value;
            return dd;
        }
        foreach (FieldInfo campo in CamposInstancia(tipo))
        {
            object? atual = campo.GetValue(destino);
            object? novo = Copiar(campo.GetValue(origem), atual, campo.FieldType);
            if (!ReferenceEquals(novo, atual) || campo.FieldType.IsValueType) campo.SetValue(destino, novo);
        }
        return destino;
    }

    private static IEnumerable<FieldInfo> CamposInstancia(Type tipo)
    {
        if (typeof(Delegate).IsAssignableFrom(tipo) || typeof(Stream).IsAssignableFrom(tipo))
            throw new InvalidOperationException($"Tipo não serializável no estado: {tipo.FullName}");
        var campos = new List<FieldInfo>();
        for (Type? t = tipo; t != null && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
            campos.AddRange(t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
        return campos.OrderBy(c => c.DeclaringType!.FullName, StringComparer.Ordinal).ThenBy(c => c.Name, StringComparer.Ordinal);
    }

    private static void EscreverPrimitivo(BinaryWriter w, object valor, Type t)
    {
        switch (Type.GetTypeCode(t))
        {
            case TypeCode.Boolean: w.Write((bool)valor); break;
            case TypeCode.Byte: w.Write((byte)valor); break;
            case TypeCode.SByte: w.Write((sbyte)valor); break;
            case TypeCode.Int16: w.Write((short)valor); break;
            case TypeCode.UInt16: w.Write((ushort)valor); break;
            case TypeCode.Int32: w.Write((int)valor); break;
            case TypeCode.UInt32: w.Write((uint)valor); break;
            case TypeCode.Int64: w.Write((long)valor); break;
            case TypeCode.UInt64: w.Write((ulong)valor); break;
            case TypeCode.Char: w.Write((ushort)(char)valor); break;
            default: throw new InvalidOperationException($"Primitivo não suportado no estado: {t}");
        }
    }

    private static object LerPrimitivo(BinaryReader r, Type t) => Type.GetTypeCode(t) switch
    {
        TypeCode.Boolean => r.ReadBoolean(),
        TypeCode.Byte => r.ReadByte(),
        TypeCode.SByte => r.ReadSByte(),
        TypeCode.Int16 => r.ReadInt16(),
        TypeCode.UInt16 => r.ReadUInt16(),
        TypeCode.Int32 => r.ReadInt32(),
        TypeCode.UInt32 => r.ReadUInt32(),
        TypeCode.Int64 => r.ReadInt64(),
        TypeCode.UInt64 => r.ReadUInt64(),
        TypeCode.Char => (char)r.ReadUInt16(),
        _ => throw new InvalidOperationException($"Primitivo não suportado no estado: {t}"),
    };
}
