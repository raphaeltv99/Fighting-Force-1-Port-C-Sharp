// T12.4 — ajustes da GPU depois de carregar um save state (ver EstadosSalvos.cs).
namespace FF1.Psx;

public static partial class Gpu
{
    /// <summary>A VRAM ampliada é reconstruída da canônica e o cache de texturas é invalidado.</summary>
    internal static void AposCarregarEstado()
    {
        RevisaoTransferenciasVram++;
        LimparTriangulosModernos();
        MarcarTudoAlterado();
        SincronizarRetanguloAlta(0, 0, 1024, 512);
    }
}
