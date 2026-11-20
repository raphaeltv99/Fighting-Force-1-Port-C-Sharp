using System.Diagnostics;

namespace FF1.Psx;

public static partial class PsyQ
{
    private sealed class Evento
    {
        public uint Classe;
        public int Spec;
        public int Modo;
        public uint Funcao;
        public int Estado;
    }

    private sealed class Contador
    {
        public ushort Alvo;
        public int Modo;
        public bool Ligado = true;
        public long Inicio;
        public long Congelado;
    }

    private static readonly Evento[] Eventos = new Evento[16];
    private static readonly Contador[] ContadoresRCnt =
    {
        new(), new(), new(), new()
    };
    private static uint CallbackVSync { get; set; }
    private static uint CallbackDrawSync { get; set; }
    private static readonly Stopwatch RelogioVBlank = Stopwatch.StartNew();
    private static long UltimoVBlankTicks;
    private static uint UltimoQuadroVSync;
    private static long UltimoCicloVSync;
    private static bool VSyncInicializado;

    [Ps1(0x8006CE80)]
    public static int EnterCriticalSection() => 1;

    [Ps1(0x8006CE90)]
    public static void ExitCriticalSection()
    {
    }

    [Ps1(0x8006CE40)]
    public static uint OpenEvent(uint classe, int spec, int modo, uint funcao)
    {
        for (int i = 0; i < Eventos.Length; i++)
        {
            if (Eventos[i] != null)
                continue;

            Eventos[i] = new Evento
            {
                Classe = classe,
                Spec = spec,
                Modo = modo,
                Funcao = funcao,
                Estado = 0
            };
            Log.Info($"OpenEvent classe=0x{classe:X8} spec=0x{spec:X} modo=0x{modo:X} func=0x{funcao:X8}");
            return 0xF1000000u | (uint)i;
        }

        Log.Erro("OpenEvent: tabela de 16 eventos cheia.");
        throw new InvalidOperationException("A tabela de eventos PsyQ está cheia.");
    }

    [Ps1(0x8006CE60)]
    public static int EnableEvent(uint ev)
    {
        ObterEvento(ev).Estado = 1;
        return 1;
    }

    [Ps1(0x8006CE50)]
    public static int TestEvent(uint ev)
    {
        Evento evento = ObterEvento(ev);
        if (evento.Estado != 2)
            return 0;
        evento.Estado = 1;
        return 1;
    }

    public static void DispararEvento(uint classe, int spec)
    {
        foreach (Evento evento in Eventos)
        {
            if (evento == null || evento.Estado != 1 || evento.Classe != classe || evento.Spec != spec)
                continue;

            evento.Estado = 2;
            if (evento.Modo == 0x1000 && evento.Funcao != 0)
                Despacho.Chamar(evento.Funcao);
        }
    }

    [Ps1(0x80075C14)]
    public static void ResetCallback()
    {
        CallbackVSync = 0;
        CallbackDrawSync = 0;
    }

    /// <summary>Esvazia a tabela HLE de eventos; usado pelos testes diferenciais.</summary>
    public static void ReiniciarEventos() => Array.Clear(Eventos);

    public static void InterrupcaoVBlank()
    {
        if (!Plataforma.VelocidadeMaxima)
        {
            long proximoVBlank = UltimoVBlankTicks + Stopwatch.Frequency / 60;
            while (RelogioVBlank.ElapsedTicks < proximoVBlank)
                Thread.Sleep(1);
        }
        UltimoVBlankTicks = RelogioVBlank.ElapsedTicks;

        Plataforma.Janela.ProcessarEventos();
        if (Plataforma.Janela.DeveFechar)
            throw new JanelaFechadaException();

        Gpu.Apresentar();
        GeometriaPrecisa.NovoQuadro();
        Controles.AtualizarBuffers();
        Audio.ProduzirQuadro();
        Plataforma.Quadros++;
        W32(0x8008CAE8, unchecked(U32(0x8008CAE8) + 1u));
        Mips.ZerarQuadro();

        if (CallbackVSync != 0)
            Despacho.Chamar(CallbackVSync);

        Plataforma.AoCompletarQuadro?.Invoke();
    }

    [Ps1(0x80075A20)]
    public static uint VSync(int modo)
    {
        EstadosSalvos.NoVSync(); // T12.4: save states só no ponto seguro (entrada do VSync do quadro de jogo)
        InicializarVSync();
        if (modo < 0)
        {
            uint total = U32(0x8008CAE8);
            AtualizarMarcadoresVSync();
            return total;
        }

        if (modo == 1)
        {
            long ciclos = Plataforma.Ciclos - UltimoCicloVSync;
            uint linhas = unchecked((uint)(ciclos * 263 / 564480));
            AtualizarMarcadoresVSync();
            return linhas;
        }

        if (modo == 0)
        {
            InterrupcaoVBlank();
        }
        else
        {
            uint quadroInicial = UltimoQuadroVSync;
            while (unchecked(U32(0x8008CAE8) - quadroInicial) < (uint)modo)
                InterrupcaoVBlank();
        }

        AtualizarMarcadoresVSync();
        return 263u;
    }

    [Ps1(0x80075CA4)]
    public static void VSyncCallback(uint funcao)
    {
        CallbackVSync = funcao;
    }

    public static void Esperar() => InterrupcaoVBlank();

    public static void Instalar()
    {
        Mips.QuadroSemVSync = InterrupcaoVBlank;
        UltimoVBlankTicks = RelogioVBlank.ElapsedTicks;
        UltimoQuadroVSync = U32(0x8008CAE8);
        UltimoCicloVSync = Plataforma.Ciclos;
        VSyncInicializado = true;
    }

    [Ps1(0x8006CF30)]
    public static uint SetRCnt(uint spec, ushort alvo, int modo)
    {
        int indice = IndiceRCnt(spec);
        Contador contador = ContadoresRCnt[indice];
        contador.Alvo = alvo;
        contador.Modo = modo;
        contador.Inicio = ValorBrutoRCnt(indice, contador);
        contador.Congelado = 0;
        Log.Info($"SetRCnt spec=0x{spec:X8} alvo=0x{alvo:X4} modo=0x{modo:X}");
        return 1;
    }

    [Ps1(0x8006CFD0)]
    public static ushort GetRCnt(uint spec)
    {
        int indice = IndiceRCnt(spec);
        Contador contador = ContadoresRCnt[indice];
        long valor = contador.Ligado
            ? ValorBrutoRCnt(indice, contador) - contador.Inicio
            : contador.Congelado;
        long modulo = contador.Alvo == 0 ? 0x10000L : contador.Alvo + 1L;
        return unchecked((ushort)(valor % modulo));
    }

    [Ps1(0x8006D008)]
    public static bool StartRCnt(uint spec)
    {
        int indice = IndiceRCnt(spec);
        Contador contador = ContadoresRCnt[indice];
        if (!contador.Ligado)
        {
            contador.Inicio = ValorBrutoRCnt(indice, contador) - contador.Congelado;
            contador.Ligado = true;
        }
        return true;
    }

    [Ps1(0x8006D03C)]
    public static uint StopRCnt(uint spec)
    {
        int indice = IndiceRCnt(spec);
        Contador contador = ContadoresRCnt[indice];
        if (contador.Ligado)
        {
            contador.Congelado = ValorBrutoRCnt(indice, contador) - contador.Inicio;
            contador.Ligado = false;
        }
        return 1;
    }

    [Ps1(0x8006D070)]
    public static bool ResetRCnt(uint spec)
    {
        int indice = IndiceRCnt(spec);
        Contador contador = ContadoresRCnt[indice];
        contador.Inicio = ValorBrutoRCnt(indice, contador);
        contador.Congelado = 0;
        return true;
    }

    [Ps1(0x80079FD4)]
    public static int PCcreat() => -1;

    [Ps1(0x80079FF4)]
    public static int PCwrite(uint param_1, int param_2, uint param_3) => -1;

    [Ps1(0x80079FC4)]
    public static int PCclose() => -1;

    [Ps1(0x80071B88)]
    public static void printf(uint formato, uint a1 = 0, uint a2 = 0, uint a3 = 0,
                              uint a4 = 0, uint a5 = 0, uint a6 = 0)
    {
        using var quadro = new Quadro(0x1000);
        sprintf(quadro.Endereco, formato, a1, a2, a3, a4, a5, a6);
        Log.Info("[PS1] " + Mem.LerTexto(quadro.Endereco));
    }

    [Ps1(0x80074938)]
    public static void puts(uint texto)
    {
        if (texto == 0)
            texto = 0x800134A0;
        Log.Info("[PS1] " + Mem.LerTexto(texto));
    }

    [Ps1(0x8006D220)]
    public static void FlushCache()
    {
    }

    private static Evento ObterEvento(uint ev)
    {
        if ((ev & 0xFFFFFFF0u) != 0xF1000000u)
            throw new ArgumentOutOfRangeException(nameof(ev), $"Identificador de evento inválido: 0x{ev:X8}");

        Evento evento = Eventos[(int)(ev & 0xFu)];
        return evento ?? throw new ArgumentOutOfRangeException(nameof(ev), $"Evento não aberto: 0x{ev:X8}");
    }

    private static void InicializarVSync()
    {
        if (VSyncInicializado)
            return;

        UltimoVBlankTicks = RelogioVBlank.ElapsedTicks;
        UltimoQuadroVSync = U32(0x8008CAE8);
        UltimoCicloVSync = Plataforma.Ciclos;
        VSyncInicializado = true;
    }

    private static void AtualizarMarcadoresVSync()
    {
        UltimoQuadroVSync = U32(0x8008CAE8);
        UltimoCicloVSync = Plataforma.Ciclos;
    }

    private static int IndiceRCnt(uint spec)
    {
        const uint baseSpec = 0xF2000000;
        if ((spec & 0xFFFFFFFCu) != baseSpec)
            throw new ArgumentOutOfRangeException(nameof(spec), $"Especificação RCnt inválida: 0x{spec:X8}");
        return (int)(spec & 3);
    }

    private static long ValorBrutoRCnt(int indice, Contador contador) => indice switch
    {
        0 => Plataforma.Ciclos,
        1 => Plataforma.Ciclos / 2152,
        2 => (contador.Modo & 0x200) != 0 ? Plataforma.Ciclos / 8 : Plataforma.Ciclos,
        3 => Plataforma.Quadros,
        _ => throw new ArgumentOutOfRangeException(nameof(indice))
    };
}
