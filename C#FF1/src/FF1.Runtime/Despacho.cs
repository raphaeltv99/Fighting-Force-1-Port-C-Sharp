// Tabela "endereço PS1 -> método C#". Permite:
//  - o interpretador MIPS chamar uma função já portada (fase 6);
//  - o código C# chamar um PONTEIRO de função (Despacho.Chamar).
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace FF1.Runtime;

public static class Despacho
{
    private static readonly Dictionary<uint, MethodInfo> Metodos = new();
    private static readonly HashSet<uint> Desligados = new();

    /// <summary>Executa a função ORIGINAL (MIPS) no endereço. Definido pelo interpretador na fase 6.
    /// Parâmetros: endereço, argumentos. Retorna v0.</summary>
    public static Func<uint, uint[], uint> ChamarOriginal;

    /// <summary>Desativa o fallback MIPS. No modo nativo, endereços sem C# devem falhar explicitamente.</summary>
    public static void DesativarOriginal() => ChamarOriginal = null;

    /// <summary>Normaliza para KSEG0 (0x80000000 | endereço físico).</summary>
    public static uint Normalizar(uint endereco) => 0x80000000u | (endereco & 0x1FFFFFFF);

    /// <summary>Procura todos os métodos public static com [Ps1] no assembly e registra.
    /// Retorna quantos registrou.</summary>
    public static int Registrar(Assembly assembly)
    {
        int n = 0;
        foreach (var tipo in assembly.GetTypes())
        {
            foreach (var m in tipo.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                var a = m.GetCustomAttribute<Ps1Attribute>();
                if (a == null) continue;
                uint e = Normalizar(a.Endereco);
                if (Metodos.TryGetValue(e, out var outro))
                    throw new InvalidOperationException(
                        $"Endereço 0x{e:X8} registrado duas vezes: {outro.DeclaringType?.Name}.{outro.Name} e {tipo.Name}.{m.Name}");
                Metodos[e] = m;
                n++;
            }
        }
        return n;
    }

    /// <summary>Remove todos os registros (usado em testes).</summary>
    public static void Limpar()
    {
        Metodos.Clear();
        Desligados.Clear();
    }

    /// <summary>Existe versão C# LIGADA para este endereço?</summary>
    public static bool Tem(uint endereco)
    {
        uint e = Normalizar(endereco);
        return Metodos.ContainsKey(e) && !Desligados.Contains(e);
    }

    /// <summary>Faz o Despacho ignorar a versão C# (usado pelo verificador).</summary>
    public static void Desligar(uint endereco) => Desligados.Add(Normalizar(endereco));
    public static void Ligar(uint endereco) => Desligados.Remove(Normalizar(endereco));

    public static string Nome(uint endereco) =>
        Metodos.TryGetValue(Normalizar(endereco), out var m) ? m.Name : $"0x{endereco:X8}";

    public static int QuantidadeDeParametros(uint endereco) =>
        Metodos.TryGetValue(Normalizar(endereco), out var m) ? m.GetParameters().Length : 0;

    /// <summary>A versão C# devolve valor (não é void)?</summary>
    public static bool RetornaValor(uint endereco) =>
        Metodos.TryGetValue(Normalizar(endereco), out var m) && m.ReturnType != typeof(void);

    public static IEnumerable<uint> Enderecos => Metodos.Keys;

    /// <summary>Chama a função no endereço: C# se existir e estiver ligada; senão a original (MIPS).</summary>
    public static uint Chamar(uint endereco, params uint[] argumentos)
    {
        uint e = Normalizar(endereco);
        if (Tem(e)) return ChamarCSharp(e, argumentos);
        if (ChamarOriginal != null) return ChamarOriginal(e, argumentos);
        throw new InvalidOperationException(
            $"Não existe versão C# para 0x{e:X8} e o interpretador MIPS não está ativo.");
    }

    /// <summary>Chama a versão C#, convertendo os argumentos para os tipos dos parâmetros.</summary>
    public static uint ChamarCSharp(uint endereco, uint[] argumentos)
    {
        var m = Metodos[Normalizar(endereco)];
        var ps = m.GetParameters();
        var valores = new object[ps.Length];
        for (int i = 0; i < ps.Length; i++)
        {
            uint v = i < argumentos.Length ? argumentos[i] : 0;
            valores[i] = ParaTipo(v, ps[i].ParameterType);
        }
        object r;
        try
        {
            r = m.Invoke(null, valores);
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw; // nunca chega aqui
        }
        return r == null ? 0 : ParaUint(r);
    }

    private static object ParaTipo(uint v, Type t)
    {
        if (t == typeof(uint)) return v;
        if (t == typeof(int)) return (int)v;
        if (t == typeof(short)) return (short)v;
        if (t == typeof(ushort)) return (ushort)v;
        if (t == typeof(byte)) return (byte)v;
        if (t == typeof(sbyte)) return (sbyte)v;
        if (t == typeof(bool)) return v != 0;
        throw new NotSupportedException($"Tipo de parâmetro não suportado no Despacho: {t.Name}");
    }

    private static uint ParaUint(object r) => r switch
    {
        uint u => u,
        int i => (uint)i,
        short s => (uint)(int)s,
        ushort us => us,
        byte b => b,
        sbyte sb => (uint)(int)sb,
        bool bo => bo ? 1u : 0u,
        _ => throw new NotSupportedException($"Tipo de retorno não suportado no Despacho: {r.GetType().Name}")
    };
}
