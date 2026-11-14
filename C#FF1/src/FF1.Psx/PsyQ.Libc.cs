namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006D31C)]
    public static uint memset(uint dst, int valor, int n)
    {
        if (dst == 0)
            return 0;

        for (int i = 0; i < n; i++)
            Mem.W8(unchecked(dst + (uint)i), unchecked((uint)valor));
        return dst;
    }

    [Ps1(0x80071B4C)]
    public static void memset_80071B4C(uint dst, int valor, int n)
    {
        for (int i = 0; i < n; i++)
            Mem.W8(unchecked(dst + (uint)i), unchecked((uint)valor));
    }

    [Ps1(0x8006D27C)]
    public static uint memcpy(uint dst, uint src, int n)
    {
        if (dst == 0)
            return 0;

        for (int i = 0; i < n; i++)
            Mem.W8(unchecked(dst + (uint)i), Mem.U8(unchecked(src + (uint)i)));
        return dst;
    }

    [Ps1(0x80075320)]
    public static void memcpy_80075320(uint dst, uint src, int n)
    {
        for (int i = 0; i < n; i++)
            Mem.W8(unchecked(dst + (uint)i), Mem.U8(unchecked(src + (uint)i)));
    }

    [Ps1(0x8006D2B0)]
    public static uint memmove(uint dst, uint src, int n)
    {
        if (n > 0)
        {
            if (dst < src)
            {
                for (int i = 0; i < n; i++)
                    Mem.W8(unchecked(dst + (uint)i), Mem.U8(unchecked(src + (uint)i)));
            }
            else
            {
                for (int i = n - 1; i >= 0; i--)
                    Mem.W8(unchecked(dst + (uint)i), Mem.U8(unchecked(src + (uint)i)));
            }
        }
        return dst;
    }

    [Ps1(0x8006D230)]
    public static int memcmp(uint a, uint b, int n)
    {
        int i = 0;
        while (true)
        {
            byte esquerdo = Mem.U8(unchecked(a + (uint)i));
            byte direito = Mem.U8(unchecked(b + (uint)i));
            if (esquerdo != direito)
                return esquerdo - direito;
            if (i >= n - 1)
                return 0;
            i++;
        }
    }

    [Ps1(0x8006D430)]
    public static uint strcpy(uint dst, uint src)
    {
        if (dst == 0 || src == 0)
            return 0;

        int i = 0;
        byte valor;
        do
        {
            valor = Mem.U8(unchecked(src + (uint)i));
            Mem.W8(unchecked(dst + (uint)i), valor);
            i++;
        } while (valor != 0);
        return dst;
    }

    [Ps1(0x8006D388)]
    public static uint strcat(uint dst, uint src)
    {
        if (dst == 0 || src == 0)
            return 0;

        int tamanhoDst = strlen(dst);
        int tamanhoSrc = strlen(src);
        if (unchecked(dst + (uint)tamanhoDst) == unchecked(src + (uint)tamanhoSrc))
            return 0;

        int i = tamanhoDst;
        int j = 0;
        byte valor;
        do
        {
            valor = Mem.U8(unchecked(src + (uint)j));
            Mem.W8(unchecked(dst + (uint)i), valor);
            i++;
            j++;
        } while (valor != 0);
        return dst;
    }

    [Ps1(0x8006D474)]
    public static int strlen(uint s)
    {
        if (s == 0)
            return 0;

        int tamanho = 0;
        while (Mem.U8(unchecked(s + (uint)tamanho)) != 0)
            tamanho++;
        return tamanho;
    }

    [Ps1(0x8006DD00)]
    public static uint memchr(uint s, int valor, int n)
    {
        if (s == 0 || n <= 0)
            return 0;

        byte procurado = unchecked((byte)valor);
        for (int i = 0; i < n; i++)
        {
            uint endereco = unchecked(s + (uint)i);
            if (Mem.U8(endereco) == procurado)
                return endereco;
        }
        return 0;
    }

    [Ps1(0x80075354)]
    public static int strcmp(uint a, uint b)
    {
        if (a == 0 || b == 0)
            return a == b ? 0 : a == 0 ? -1 : 1;

        int i = 0;
        while (true)
        {
            byte esquerdo = Mem.U8(unchecked(a + (uint)i));
            byte direito = Mem.U8(unchecked(b + (uint)i));
            if (esquerdo != direito)
                return esquerdo - direito;
            if (esquerdo == 0)
                return 0;
            i++;
        }
    }

    [Ps1(0x800753B8)]
    public static int strncmp(uint a, uint b, int n)
    {
        if (a == 0 || b == 0)
            return a == b ? 0 : a == 0 ? -1 : 1;

        for (int i = 0; i < n; i++)
        {
            byte esquerdo = Mem.U8(unchecked(a + (uint)i));
            byte direito = Mem.U8(unchecked(b + (uint)i));
            if (esquerdo != direito)
                return esquerdo - direito;
            if (esquerdo == 0)
                return 0;
        }
        return 0;
    }
}
