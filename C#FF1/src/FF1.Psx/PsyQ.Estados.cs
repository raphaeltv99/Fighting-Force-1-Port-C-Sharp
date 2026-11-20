// T12.4 — ajustes do PsyQ depois de carregar um save state (ver EstadosSalvos.cs).
namespace FF1.Psx;

public static partial class PsyQ
{
    /// <summary>Nenhum arquivo nem busca do cartão de memória em andamento.</summary>
    internal static bool CartaoOcioso => ArquivosAbertos.Count == 0 && BuscasArquivos.Count == 0;

    /// <summary>O relógio de parede recomeça do carregamento (o primeiro VBlank não "recupera" atraso).</summary>
    internal static void AposCarregarEstado() => UltimoVBlankTicks = RelogioVBlank.ElapsedTicks;
}
