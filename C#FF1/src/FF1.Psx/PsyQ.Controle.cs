namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006D110)]
    public static void InitPAD(uint buffer1, int tamanho1, uint buffer2, int tamanho2) =>
        Controles.Inicializar(buffer1, tamanho1, buffer2, tamanho2);

    [Ps1(0x8006D178)]
    public static void StartPAD() => Controles.Iniciar();

    [Ps1(0x8006CE70)]
    public static void StopPAD2() => Controles.Parar();

    [Ps1(0x8006CF20)]
    public static void ChangeClearPAD(int x)
    {
    }
}
