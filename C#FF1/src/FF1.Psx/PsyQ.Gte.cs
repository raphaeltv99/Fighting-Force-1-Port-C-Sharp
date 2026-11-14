using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8007236C)]
    public static void InitGeom()
    {
        Gte.Reiniciar();
        Gte.EscreverControle(61, 0x155);
        Gte.EscreverControle(62, 0x100);
        Gte.EscreverControle(58, 1000);
        Gte.EscreverControle(59, 0xFFFFEF9E);
        Gte.EscreverControle(60, 0x01400000);
        Gte.EscreverControle(56, 0);
        Gte.EscreverControle(57, 0);
    }
}
