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

    [Ps1(0x8006D4A4)]
    public static int sprintf(uint destino, uint formato, uint a1 = 0, uint a2 = 0, uint a3 = 0,
                              uint a4 = 0, uint a5 = 0, uint a6 = 0)
    {
        string textoFormato = Mem.LerTexto(formato);
        uint[] argumentos = { a1, a2, a3, a4, a5, a6 };
        int proximoArgumento = 0;
        var saida = new System.Text.StringBuilder();

        for (int i = 0; i < textoFormato.Length;)
        {
            if (textoFormato[i] != '%')
            {
                saida.Append(textoFormato[i]);
                i++;
                continue;
            }

            int inicio = i++;
            if (i < textoFormato.Length && textoFormato[i] == '%')
            {
                saida.Append('%');
                i++;
                continue;
            }

            if (i == textoFormato.Length)
            {
                AvisarFormatoDesconhecido(textoFormato.Substring(inicio));
                break;
            }

            bool esquerda = false;
            bool zero = false;
            while (i < textoFormato.Length)
            {
                if (textoFormato[i] == '-')
                    esquerda = true;
                else if (textoFormato[i] == '0')
                    zero = true;
                else
                    break;
                i++;
            }

            int largura = LerNumeroFormato(textoFormato, ref i);
            int precisao = -1;
            if (i < textoFormato.Length && textoFormato[i] == '.')
            {
                i++;
                precisao = LerNumeroFormato(textoFormato, ref i);
            }

            if (i == textoFormato.Length)
            {
                AvisarFormatoDesconhecido(textoFormato.Substring(inicio));
                break;
            }

            char especificador = textoFormato[i++];
            if (especificador != 'd' && especificador != 'u' && especificador != 'x'
                && especificador != 'c' && especificador != 's' && especificador != 'p')
            {
                AvisarFormatoDesconhecido(textoFormato.Substring(inicio, i - inicio));
                break;
            }

            uint argumento = proximoArgumento < argumentos.Length ? argumentos[proximoArgumento] : 0;
            proximoArgumento++;

            if (especificador == 's')
            {
                AcrescentarComLargura(saida, LerTextoFormato(argumento, precisao), largura, esquerda);
            }
            else if (especificador == 'c')
            {
                AcrescentarComLargura(saida, ((char)(byte)argumento).ToString(), largura, esquerda);
            }
            else
            {
                bool negativo = especificador == 'd' && (int)argumento < 0;
                string sinal = negativo ? "-" : "";
                string digitos = especificador switch
                {
                    'd' => negativo
                        ? unchecked((uint)-(long)(int)argumento).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        : argumento.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    'u' => argumento.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    'x' => argumento.ToString("x", System.Globalization.CultureInfo.InvariantCulture),
                    'p' => argumento.ToString("X8", System.Globalization.CultureInfo.InvariantCulture),
                    _ => ""
                };
                int precisaoNumero = especificador == 'p' ? 8 : precisao;
                AcrescentarNumero(saida, digitos, sinal, largura, precisaoNumero, esquerda, zero);
            }
        }

        string texto = saida.ToString();
        for (int i = 0; i < texto.Length; i++)
            Mem.W8(unchecked(destino + (uint)i), (byte)texto[i]);
        Mem.W8(unchecked(destino + (uint)texto.Length), 0);
        return texto.Length;
    }

    private static int LerNumeroFormato(string formato, ref int indice)
    {
        int valor = 0;
        while (indice < formato.Length && formato[indice] >= '0' && formato[indice] <= '9')
        {
            valor = unchecked(valor * 10 + formato[indice] - '0');
            indice++;
        }
        return valor;
    }

    private static string LerTextoFormato(uint endereco, int precisao)
    {
        if (endereco == 0)
            return "";

        var texto = new System.Text.StringBuilder();
        for (int i = 0; precisao < 0 || i < precisao; i++)
        {
            byte caractere = Mem.U8(unchecked(endereco + (uint)i));
            if (caractere == 0)
                break;
            texto.Append((char)caractere);
        }
        return texto.ToString();
    }

    private static void AcrescentarComLargura(System.Text.StringBuilder saida, string valor, int largura, bool esquerda)
    {
        int espacos = Math.Max(0, largura - valor.Length);
        if (!esquerda)
            saida.Append(' ', espacos);
        saida.Append(valor);
        if (esquerda)
            saida.Append(' ', espacos);
    }

    private static void AcrescentarNumero(System.Text.StringBuilder saida, string digitos, string sinal,
                                          int largura, int precisao, bool esquerda, bool zero)
    {
        if (precisao == 0 && digitos == "0")
            digitos = "";
        int zerosPrecisao = precisao > digitos.Length ? precisao - digitos.Length : 0;
        int espacosOuZeros = Math.Max(0, largura - sinal.Length - zerosPrecisao - digitos.Length);
        bool preencherComZero = zero && !esquerda && precisao < 0;

        if (!esquerda && !preencherComZero)
            saida.Append(' ', espacosOuZeros);
        saida.Append(sinal);
        if (preencherComZero)
            saida.Append('0', espacosOuZeros);
        saida.Append('0', zerosPrecisao);
        saida.Append(digitos);
        if (esquerda)
            saida.Append(' ', espacosOuZeros);
    }

    private static void AvisarFormatoDesconhecido(string formato)
    {
        Log.AvisoUmaVez("sprintf-" + formato, $"Formato sprintf não suportado: {formato}");
    }
}
