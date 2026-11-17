namespace FF1.Runtime;

public static class Mips
{
    public const uint Sentinela = 0xFFFFFFF0;
    public const long InstrucoesPorQuadro = 564480;
    private const int TamanhoRastroPc = 64;
    private const int TamanhoRastroChamadas = 32;

    private readonly record struct ChamadaRastro(string Instrucao, uint Destino, uint Ra);
    private static readonly uint[] RastroPcs = new uint[TamanhoRastroPc];
    private static readonly ChamadaRastro[] RastroChamadas = new ChamadaRastro[TamanhoRastroChamadas];
    private static int ProximoRastroPc;
    private static int QuantidadeRastroPcs;
    private static int ProximaRastroChamada;
    private static int QuantidadeRastroChamadas;

    public static long Instrucoes;
    public static long InstrucoesNoQuadro;
    /// <summary>Instruções sem VSync até disparar <see cref="QuadroSemVSync"/>.
    /// Normal: um quadro (564480). Com --relogio-por-quadro: 1 bilhão (T8.9, ajustado em 2026-11-17).</summary>
    public static long LimiteInstrucoesSemVSync = InstrucoesPorQuadro;
    /// <summary>Com --relogio-por-quadro o VBlank forçado só serve para não travar num laço sem VSync.
    /// Ficava em 50 milhões, mas o carregamento da fase passa desse valor em MIPS puro: a quantidade de
    /// VBlanks artificiais dependia de quantas instruções o C# economizava, e cada um incrementa
    /// 0x8008CAE8 e roda o callback de VSync — o contador do jogo divergia conforme a cobertura do porte
    /// (o lote 2 da T9.2 mostrou exatamente isso: 149 ou 144 funções ligadas ainda forçavam o quadro,
    /// todas as 293 não). Com 1 bilhão o carregamento cabe num quadro só e nos dois lados (referência MIPS
    /// e C#) os VBlanks passam a vir só do jogo. Continua finito para um laço sem VSync não travar.</summary>
    public const long LimiteRelogioPorQuadro = 1_000_000_000;
    /// <summary>True quando o último VBlank foi forçado por <see cref="LimiteInstrucoesSemVSync"/> (o jogo
    /// estava no meio de um trabalho longo sem VSync). Usado pelo --hash-quadros (T8.9).</summary>
    public static bool QuadroForcado;
    public static bool InterceptarCSharp = true;
    public static Func<uint, uint[], uint> ChamarCSharp = Despacho.ChamarCSharp;
    public static Func<char, uint, uint> ChamarBios;
    public static Action QuadroSemVSync;
    public static uint[] Cop0 = new uint[32];

    /// <summary>Endereço do longjmp ORIGINAL (MIPS): restaura os registradores salvos pelo setjmp.</summary>
    public const uint EnderecoLongjmp = 0x8006DD8C;
    private static int profundidade;

    public static void Executar(uint inicio)
    {
        uint pc = inicio;
        uint proximo = inicio + 4;
        uint alvoPendente = 0xFFFFFFFF;

        // Nível desta chamada. O filtro do catch usa o nível LOCAL: no .NET os filtros rodam antes dos
        // finally das chamadas internas, então o campo ainda teria a profundidade delas.
        int nivel = ++profundidade;
        try
        {
            while (true)
            {
                try
                {
                    while (pc != Sentinela)
                    {
                        if (pc == alvoPendente)
                        {
                            alvoPendente = 0xFFFFFFFF;
                            if (InterceptarCSharp && Despacho.Tem(pc))
                            {
                                int quantidade = Despacho.QuantidadeDeParametros(pc);
                                uint[] argumentos = new uint[quantidade];
                                for (int i = 0; i < quantidade; i++)
                                {
                                    argumentos[i] = i < 4
                                        ? Cpu.R[Cpu.A0 + i]
                                        : Mem.U32(Cpu.R[Cpu.SP] + 0x10u + (uint)(4 * (i - 4)));
                                }

                                uint[] preservados =
                                {
                                    Cpu.R[16], Cpu.R[17], Cpu.R[18], Cpu.R[19],
                                    Cpu.R[20], Cpu.R[21], Cpu.R[22], Cpu.R[23],
                                    Cpu.R[28], Cpu.R[29], Cpu.R[30], Cpu.R[31]
                                };
                                uint resultado = 0;
                                try
                                {
                                    resultado = ChamarCSharp(pc, argumentos);
                                }
                                finally
                                {
                                    for (int i = 0; i < 8; i++)
                                        Cpu.R[16 + i] = preservados[i];
                                    Cpu.R[28] = preservados[8];
                                    Cpu.R[29] = preservados[9];
                                    Cpu.R[30] = preservados[10];
                                    Cpu.R[31] = preservados[11];
                                }

                                Cpu.R[Cpu.V0] = resultado;
                                pc = Cpu.R[Cpu.RA];
                                proximo = unchecked(pc + 4);
                                continue;
                            }
                        }

                        if (ExecutarBios(ref pc, ref proximo))
                            continue;

                        uint atual = pc;
                        uint instrucao = Mem.U32(pc);
                        Cpu.Pc = pc;
                        RegistrarPc(pc);
                        pc = proximo;
                        proximo += 4;

                        ExecutarInstrucao(instrucao, atual, ref proximo, ref alvoPendente);

                        Cpu.R[Cpu.ZERO] = 0;
                        Instrucoes++;
                        InstrucoesNoQuadro++;
                        if (InstrucoesNoQuadro >= LimiteInstrucoesSemVSync)
                        {
                            InstrucoesNoQuadro = 0;
                            QuadroForcado = true;
                            QuadroSemVSync?.Invoke();
                        }
                    }
                    return;
                }
                catch (SaltoLongoException e) when (nivel == 1)
                {
                    // T9.0: um longjmp lançado pelo C# chegou ao nível mais externo do interpretador.
                    // Continua no longjmp original, que restaura os registradores do setjmp (main em MIPS).
                    // Níveis internos não capturam: a exceção desfaz as chamadas C# e MIPS do meio.
                    Log.Info($"longjmp(0x{e.Buffer:X8}, {e.Valor}) do C# capturado; continua no longjmp original");
                    Cpu.R[Cpu.A0] = e.Buffer;
                    Cpu.R[Cpu.A1] = (uint)e.Valor;
                    pc = EnderecoLongjmp;
                    proximo = pc + 4;
                    alvoPendente = 0xFFFFFFFF;
                }
            }
        }
        finally
        {
            profundidade--;
        }
    }

    private static void ExecutarInstrucao(uint w, uint pc, ref uint proximo, ref uint alvoPendente)
    {
        int op = (int)(w >> 26);
        int rs = (int)((w >> 21) & 31);
        int rt = (int)((w >> 16) & 31);
        int rd = (int)((w >> 11) & 31);
        int sa = (int)((w >> 6) & 31);
        int funct = (int)(w & 63);
        int imm = (short)(w & 0xFFFF);
        uint immSemSinal = w & 0xFFFF;

        if (op == 0)
        {
            switch (funct)
            {
                case 0x00: Cpu.R[rd] = Cpu.R[rt] << sa; break;
                case 0x02: Cpu.R[rd] = Cpu.R[rt] >> sa; break;
                case 0x03: Cpu.R[rd] = (uint)((int)Cpu.R[rt] >> sa); break;
                case 0x04: Cpu.R[rd] = Cpu.R[rt] << (int)(Cpu.R[rs] & 31); break;
                case 0x06: Cpu.R[rd] = Cpu.R[rt] >> (int)(Cpu.R[rs] & 31); break;
                case 0x07: Cpu.R[rd] = (uint)((int)Cpu.R[rt] >> (int)(Cpu.R[rs] & 31)); break;
                case 0x08:
                    proximo = Cpu.R[rs];
                    alvoPendente = proximo;
                    break;
                case 0x0C:
                    Log.AvisoUmaVez("syscall" + Cpu.R[Cpu.A0],
                        $"SYSCALL a0={Cpu.R[Cpu.A0]} em 0x{pc:X8}");
                    break;
                case 0x0D:
                    Log.Erro($"BREAK em 0x{pc:X8}");
                    break;
                case 0x09:
                {
                    uint destino = Cpu.R[rs];
                    uint ra = unchecked(pc + 8);
                    RegistrarChamada("JALR", destino, ra);
                    Cpu.R[rd] = ra;
                    proximo = destino;
                    alvoPendente = destino;
                    break;
                }
                case 0x10: Cpu.R[rd] = Cpu.Hi; break;
                case 0x11: Cpu.Hi = Cpu.R[rs]; break;
                case 0x12: Cpu.R[rd] = Cpu.Lo; break;
                case 0x13: Cpu.Lo = Cpu.R[rs]; break;
                case 0x18:
                {
                    long produto = (long)(int)Cpu.R[rs] * (int)Cpu.R[rt];
                    Cpu.Hi = (uint)(produto >> 32);
                    Cpu.Lo = (uint)produto;
                    break;
                }
                case 0x19:
                {
                    ulong produto = (ulong)Cpu.R[rs] * Cpu.R[rt];
                    Cpu.Hi = (uint)(produto >> 32);
                    Cpu.Lo = (uint)produto;
                    break;
                }
                case 0x1A:
                {
                    int numerador = (int)Cpu.R[rs];
                    int denominador = (int)Cpu.R[rt];
                    if (denominador == 0)
                    {
                        Cpu.Lo = numerador >= 0 ? 0xFFFFFFFF : 1;
                        Cpu.Hi = (uint)numerador;
                    }
                    else if (numerador == int.MinValue && denominador == -1)
                    {
                        Cpu.Lo = 0x80000000;
                        Cpu.Hi = 0;
                    }
                    else
                    {
                        Cpu.Lo = (uint)(numerador / denominador);
                        Cpu.Hi = (uint)(numerador % denominador);
                    }
                    break;
                }
                case 0x1B:
                {
                    uint numerador = Cpu.R[rs];
                    uint denominador = Cpu.R[rt];
                    if (denominador == 0)
                    {
                        Cpu.Lo = 0xFFFFFFFF;
                        Cpu.Hi = numerador;
                    }
                    else
                    {
                        Cpu.Lo = numerador / denominador;
                        Cpu.Hi = numerador % denominador;
                    }
                    break;
                }
                case 0x20:
                case 0x21: Cpu.R[rd] = unchecked(Cpu.R[rs] + Cpu.R[rt]); break;
                case 0x22:
                case 0x23: Cpu.R[rd] = unchecked(Cpu.R[rs] - Cpu.R[rt]); break;
                case 0x24: Cpu.R[rd] = Cpu.R[rs] & Cpu.R[rt]; break;
                case 0x25: Cpu.R[rd] = Cpu.R[rs] | Cpu.R[rt]; break;
                case 0x26: Cpu.R[rd] = Cpu.R[rs] ^ Cpu.R[rt]; break;
                case 0x27: Cpu.R[rd] = ~(Cpu.R[rs] | Cpu.R[rt]); break;
                case 0x2A: Cpu.R[rd] = (int)Cpu.R[rs] < (int)Cpu.R[rt] ? 1u : 0u; break;
                case 0x2B: Cpu.R[rd] = Cpu.R[rs] < Cpu.R[rt] ? 1u : 0u; break;
                default: throw InstrucaoDesconhecida(w, pc);
            }
            return;
        }

        switch (op)
        {
            case 0x01:
            {
                bool link = (rt & 0x1E) == 0x10;
                bool condicao = (rt & 1) == 0
                    ? (int)Cpu.R[rs] < 0
                    : (int)Cpu.R[rs] >= 0;
                if (link)
                    Cpu.R[Cpu.RA] = unchecked(pc + 8);
                if (condicao)
                    proximo = unchecked(pc + 4 + (uint)(imm << 2));
                break;
            }
            case 0x02:
            case 0x03:
            {
                uint destino = (unchecked(pc + 4) & 0xF0000000) | ((w & 0x03FFFFFF) << 2);
                if (op == 0x03)
                {
                    uint ra = unchecked(pc + 8);
                    RegistrarChamada("JAL", destino, ra);
                    Cpu.R[Cpu.RA] = ra;
                }
                proximo = destino;
                alvoPendente = destino;
                break;
            }
            case 0x04:
                if (Cpu.R[rs] == Cpu.R[rt])
                    proximo = unchecked(pc + 4 + (uint)(imm << 2));
                break;
            case 0x05:
                if (Cpu.R[rs] != Cpu.R[rt])
                    proximo = unchecked(pc + 4 + (uint)(imm << 2));
                break;
            case 0x06:
                if ((int)Cpu.R[rs] <= 0)
                    proximo = unchecked(pc + 4 + (uint)(imm << 2));
                break;
            case 0x07:
                if ((int)Cpu.R[rs] > 0)
                    proximo = unchecked(pc + 4 + (uint)(imm << 2));
                break;
            case 0x20:
            case 0x21:
            case 0x23:
            case 0x24:
            case 0x25:
            case 0x22:
            case 0x26:
            {
                uint endereco = unchecked(Cpu.R[rs] + (uint)imm);
                switch (op)
                {
                    case 0x20: Cpu.R[rt] = (uint)Mem.S8(endereco); break;
                    case 0x21: Cpu.R[rt] = (uint)Mem.S16(endereco); break;
                    case 0x23: Cpu.R[rt] = Mem.U32(endereco); break;
                    case 0x24: Cpu.R[rt] = Mem.U8(endereco); break;
                    case 0x25: Cpu.R[rt] = Mem.U16(endereco); break;
                    case 0x22:
                    {
                        int deslocamento = (int)(endereco & 3);
                        uint palavra = Mem.U32(endereco & ~3u);
                        Cpu.R[rt] = (Cpu.R[rt] & (0x00FFFFFFu >> (deslocamento * 8)))
                            | (palavra << (24 - deslocamento * 8));
                        break;
                    }
                    case 0x26:
                    {
                        int deslocamento = (int)(endereco & 3);
                        uint palavra = Mem.U32(endereco & ~3u);
                        Cpu.R[rt] = (Cpu.R[rt] & ~(0xFFFFFFFFu >> (deslocamento * 8)))
                            | (palavra >> (deslocamento * 8));
                        break;
                    }
                }
                break;
            }
            case 0x28:
            case 0x29:
            case 0x2B:
            case 0x2A:
            case 0x2E:
            {
                uint endereco = unchecked(Cpu.R[rs] + (uint)imm);
                switch (op)
                {
                    case 0x28: Mem.W8(endereco, Cpu.R[rt]); break;
                    case 0x29: Mem.W16(endereco, Cpu.R[rt]); break;
                    case 0x2B: Mem.W32(endereco, Cpu.R[rt]); break;
                    case 0x2A:
                    {
                        int deslocamento = (int)(endereco & 3);
                        uint alinhado = endereco & ~3u;
                        uint palavra = Mem.U32(alinhado);
                        int bits = 24 - deslocamento * 8;
                        Mem.W32(alinhado, (palavra & ~(0xFFFFFFFFu >> bits)) | (Cpu.R[rt] >> bits));
                        break;
                    }
                    case 0x2E:
                    {
                        int deslocamento = (int)(endereco & 3);
                        uint alinhado = endereco & ~3u;
                        uint palavra = Mem.U32(alinhado);
                        Mem.W32(alinhado, (palavra & ~(0xFFFFFFFFu << (deslocamento * 8)))
                            | (Cpu.R[rt] << (deslocamento * 8)));
                        break;
                    }
                }
                break;
            }
            case 0x08:
            case 0x09: Cpu.R[rt] = unchecked(Cpu.R[rs] + (uint)imm); break;
            case 0x0A: Cpu.R[rt] = (int)Cpu.R[rs] < imm ? 1u : 0u; break;
            case 0x0B: Cpu.R[rt] = Cpu.R[rs] < unchecked((uint)imm) ? 1u : 0u; break;
            case 0x0C: Cpu.R[rt] = Cpu.R[rs] & immSemSinal; break;
            case 0x0D: Cpu.R[rt] = Cpu.R[rs] | immSemSinal; break;
            case 0x0E: Cpu.R[rt] = Cpu.R[rs] ^ immSemSinal; break;
            case 0x0F: Cpu.R[rt] = immSemSinal << 16; break;
            case 0x10:
                switch (rs)
                {
                    case 0x00: Cpu.R[rt] = Cop0[rd]; break;
                    case 0x04: Cop0[rd] = Cpu.R[rt]; break;
                    case 0x10 when funct == 0x10: break;
                    default: throw InstrucaoDesconhecida(w, pc);
                }
                break;
            case 0x12:
                if ((w & (1u << 25)) != 0)
                    Gte.Comando(w & 0x1FFFFFF);
                else
                {
                    switch (rs)
                    {
                        case 0x00: Cpu.R[rt] = Gte.LerDado(rd); break;
                        case 0x02: Cpu.R[rt] = Gte.LerControle(rd + 32); break;
                        case 0x04: Gte.EscreverDado(rd, Cpu.R[rt]); break;
                        case 0x06: Gte.EscreverControle(rd + 32, Cpu.R[rt]); break;
                        default: throw InstrucaoDesconhecida(w, pc);
                    }
                }
                break;
            case 0x32:
                Gte.EscreverDado(rt, Mem.U32(unchecked(Cpu.R[rs] + (uint)imm)));
                break;
            case 0x3A:
                Mem.W32(unchecked(Cpu.R[rs] + (uint)imm), Gte.LerDado(rt));
                break;
            default: throw InstrucaoDesconhecida(w, pc);
        }
    }

    private static bool ExecutarBios(ref uint pc, ref uint proximo)
    {
        char tabela = (pc & 0x1FFFFFFF) switch
        {
            0xA0 => 'A',
            0xB0 => 'B',
            0xC0 => 'C',
            _ => '\0'
        };
        if (tabela == '\0')
            return false;

        uint numero = Cpu.R[9];
        if (ChamarBios != null)
            Cpu.R[Cpu.V0] = ChamarBios(tabela, numero);
        else
        {
            Cpu.R[Cpu.V0] = 0;
            Log.AvisoUmaVez($"bios{tabela}{numero}",
                $"BIOS {tabela}({numero:X2}) chamada por ra=0x{Cpu.R[Cpu.RA]:X8}");
        }

        pc = Cpu.R[Cpu.RA];
        proximo = unchecked(pc + 4);
        return true;
    }

    private static InvalidOperationException InstrucaoDesconhecida(uint w, uint pc) =>
        new($"Instrução MIPS desconhecida 0x{w:X8} em 0x{pc:X8}");

    public static uint Chamar(uint endereco, params uint[] argumentos)
    {
        uint sp = Cpu.R[Cpu.SP];
        uint ra = Cpu.R[Cpu.RA];
        int extras = Math.Max(0, argumentos.Length - 4);
        Cpu.R[Cpu.SP] = unchecked(sp - (uint)(0x20 + 4 * extras));

        int registradores = Math.Min(argumentos.Length, 4);
        for (int i = 0; i < registradores; i++)
            Cpu.R[Cpu.A0 + i] = argumentos[i];
        for (int i = 4; i < argumentos.Length; i++)
            Mem.W32(Cpu.R[Cpu.SP] + 0x10u + (uint)(4 * (i - 4)), argumentos[i]);

        Cpu.R[Cpu.RA] = Sentinela;
        try
        {
            Executar(endereco);
            return Cpu.R[Cpu.V0];
        }
        finally
        {
            Cpu.R[Cpu.SP] = sp;
            Cpu.R[Cpu.RA] = ra;
        }
    }

    public static void Instalar()
    {
        LimparRastro();
        Despacho.ChamarOriginal = Chamar;
    }

    public static void ZerarQuadro() => InstrucoesNoQuadro = 0;

    public static void LimparRastro()
    {
        Array.Clear(RastroPcs);
        Array.Clear(RastroChamadas);
        ProximoRastroPc = 0;
        QuantidadeRastroPcs = 0;
        ProximaRastroChamada = 0;
        QuantidadeRastroChamadas = 0;
    }

    public static string Rastro()
    {
        List<string> linhas = new(QuantidadeRastroPcs + QuantidadeRastroChamadas);
        int primeiroPc = (ProximoRastroPc - QuantidadeRastroPcs + TamanhoRastroPc) % TamanhoRastroPc;
        for (int i = 0; i < QuantidadeRastroPcs; i++)
        {
            uint pc = RastroPcs[(primeiroPc + i) % TamanhoRastroPc];
            linhas.Add($"PC 0x{pc:X8}{NomeRastro(pc)}");
        }

        int primeiraChamada = (ProximaRastroChamada - QuantidadeRastroChamadas + TamanhoRastroChamadas)
            % TamanhoRastroChamadas;
        for (int i = 0; i < QuantidadeRastroChamadas; i++)
        {
            ChamadaRastro chamada = RastroChamadas[(primeiraChamada + i) % TamanhoRastroChamadas];
            linhas.Add($"{chamada.Instrucao} destino=0x{chamada.Destino:X8}{NomeRastro(chamada.Destino)} ra=0x{chamada.Ra:X8}");
        }

        return string.Join(Environment.NewLine, linhas);
    }

    private static void RegistrarPc(uint pc)
    {
        RastroPcs[ProximoRastroPc] = pc;
        ProximoRastroPc = (ProximoRastroPc + 1) % TamanhoRastroPc;
        QuantidadeRastroPcs = Math.Min(QuantidadeRastroPcs + 1, TamanhoRastroPc);
    }

    private static void RegistrarChamada(string instrucao, uint destino, uint ra)
    {
        RastroChamadas[ProximaRastroChamada] = new ChamadaRastro(instrucao, destino, ra);
        ProximaRastroChamada = (ProximaRastroChamada + 1) % TamanhoRastroChamadas;
        QuantidadeRastroChamadas = Math.Min(QuantidadeRastroChamadas + 1, TamanhoRastroChamadas);
    }

    private static string NomeRastro(uint endereco)
    {
        string nome = Despacho.Nome(endereco);
        return nome == $"0x{endereco:X8}" ? "" : $" {nome}";
    }
}
