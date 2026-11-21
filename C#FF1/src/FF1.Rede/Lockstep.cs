// T14.1 — Lockstep com atraso de entrada.
//
// Cada jogo lê os botões locais a cada VBlank (60 por segundo) e os agenda para o quadro atual + atraso. O quadro
// N só é consumido quando os botões dos dois jogadores para N chegaram. Os primeiros 'atraso' quadros valem
// "nenhum botão" para os dois (os dois lados fazem o mesmo, então começam iguais). As entradas locais ficam
// guardadas e são reenviadas em lote até o outro confirmar que recebeu (campo Recebido), o que resiste a atraso e
// a mensagens repetidas.
namespace FF1.Rede;

public sealed class Lockstep
{
    private readonly Dictionary<long, ushort> _locais = new();
    private readonly Dictionary<long, ushort> _remotas = new();
    private long _proximoLocal;            // próximo quadro ainda não agendado localmente
    private long _confirmadoPeloOutro = -1;

    /// <summary>1 ou 2: qual porta do PS1 é o jogador desta máquina.</summary>
    public int JogadorLocal { get; }
    public int Atraso { get; }
    /// <summary>Próximo quadro a consumir.</summary>
    public long Quadro { get; private set; }
    /// <summary>Até onde (inclusive) chegaram, sem buracos, as entradas do outro jogador.</summary>
    public long RecebidoAte { get; private set; } = -1;

    public Lockstep(int jogadorLocal, int atraso)
    {
        if (jogadorLocal is not (1 or 2)) throw new ArgumentOutOfRangeException(nameof(jogadorLocal));
        JogadorLocal = jogadorLocal;
        Atraso = Math.Clamp(atraso, 0, 30);
        for (long q = 0; q < Atraso; q++) { _locais[q] = 0; _remotas[q] = 0; }
        _proximoLocal = Atraso;
        RecebidoAte = Atraso - 1;
    }

    /// <summary>Agenda os botões lidos agora para o quadro Quadro + Atraso (um por quadro consumido).</summary>
    public void RegistrarLocal(ushort botoes)
    {
        long alvo = Quadro + Atraso;
        if (alvo < _proximoLocal) return;   // este VBlank já agendou (ex.: chamado duas vezes)
        _locais[alvo] = botoes;
        _proximoLocal = alvo + 1;
    }

    /// <summary>O lote a enviar: todas as entradas locais que o outro ainda não confirmou.</summary>
    public Entradas? Lote()
    {
        long inicio = Math.Max(_confirmadoPeloOutro + 1, Atraso);
        if (inicio >= _proximoLocal) return new Entradas(_proximoLocal, Array.Empty<ushort>(), RecebidoAte);
        int quantidade = (int)Math.Min(_proximoLocal - inicio, Protocolo.MaximoQuadrosPorLote);
        var botoes = new ushort[quantidade];
        for (int i = 0; i < quantidade; i++) botoes[i] = _locais[inicio + i];
        return new Entradas(inicio, botoes, RecebidoAte);
    }

    /// <summary>Recebe um lote do outro jogador. Repetidos são ignorados; um quadro com valor diferente do já
    /// recebido é erro de protocolo (InvalidDataException).</summary>
    public void Receber(Entradas lote)
    {
        ArgumentNullException.ThrowIfNull(lote);
        _confirmadoPeloOutro = Math.Max(_confirmadoPeloOutro, lote.Recebido);
        foreach (long q in _locais.Keys.Where(q => q <= _confirmadoPeloOutro && q < Quadro).ToList()) _locais.Remove(q);
        for (int i = 0; i < lote.Botoes.Length; i++)
        {
            long q = lote.Inicio + i;
            if (q < Quadro) continue;                                  // já consumido
            if (_remotas.TryGetValue(q, out ushort existente))
            {
                if (existente != lote.Botoes[i])
                    throw new InvalidDataException($"Entrada do quadro {q} chegou com dois valores diferentes.");
                continue;
            }
            _remotas[q] = lote.Botoes[i];
        }
        while (_remotas.ContainsKey(RecebidoAte + 1)) RecebidoAte++;
    }

    /// <summary>Consome o quadro atual se as duas entradas já existem. p1/p2 são as portas 0 e 1 do PS1.</summary>
    public bool TentarConsumir(out ushort p1, out ushort p2)
    {
        p1 = p2 = 0;
        if (!_locais.TryGetValue(Quadro, out ushort local) || !_remotas.TryGetValue(Quadro, out ushort remota)) return false;
        (p1, p2) = JogadorLocal == 1 ? (local, remota) : (remota, local);
        _remotas.Remove(Quadro);
        if (Quadro <= _confirmadoPeloOutro) _locais.Remove(Quadro);
        Quadro++;
        return true;
    }

    /// <summary>Atraso sugerido pelo ping (ida e volta, ms): o tempo de ida em quadros de 60 Hz, mais um de folga,
    /// entre 2 e 8 quadros.</summary>
    public static int AtrasoPeloPing(double pingMs) =>
        Math.Clamp((int)Math.Ceiling(pingMs / 2 / (1000.0 / 60)) + 1, 2, 8);
}

/// <summary>Compara os hashes de RAM dos dois jogadores (no servidor). Devolve o quadro da primeira divergência.</summary>
public sealed class ConferenciaHash
{
    private readonly Dictionary<long, uint>[] _pendentes = { new(), new() };
    public long? Divergencia { get; private set; }

    public long? Receber(int jogador, long quadro, uint valor)
    {
        if (jogador is not (1 or 2)) throw new ArgumentOutOfRangeException(nameof(jogador));
        var meus = _pendentes[jogador - 1];
        var outros = _pendentes[2 - jogador];
        if (outros.Remove(quadro, out uint doOutro))
        {
            if (doOutro != valor && Divergencia is null) Divergencia = quadro;
        }
        else
        {
            meus[quadro] = valor;
            if (meus.Count > 512) meus.Remove(meus.Keys.Min());   // o outro ficou muito para trás ou caiu
        }
        return Divergencia;
    }
}
