#nullable enable
// Cópia completa do estado do GTE (usada pelo verificador da T8.8).
// Copia os campos diretamente, sem passar pelos registradores MTC2/CTC2, que têm efeitos colaterais
// (SXYP empurra a fila, IRGB recalcula IR1–IR3, LZCS recalcula LZCR).
using System.Reflection;

namespace FF1.Runtime;

public static partial class Gte
{
    private static readonly FieldInfo[] CamposDeEstado = typeof(Gte)
        .GetFields(BindingFlags.NonPublic | BindingFlags.Static)
        .Where(c => c.Name.StartsWith('_') && !c.IsInitOnly && !c.IsLiteral)
        .OrderBy(c => c.Name, StringComparer.Ordinal)
        .ToArray();

    /// <summary>Estado salvo do GTE. Os valores são opacos para quem chama.</summary>
    public sealed class Estado
    {
        internal readonly object?[] Valores;
        internal Estado(object?[] valores) => Valores = valores;

        /// <summary>Compara dois estados campo a campo; devolve os nomes dos campos diferentes.</summary>
        public IEnumerable<string> Diferencas(Estado outro)
        {
            for (int i = 0; i < CamposDeEstado.Length; i++)
            {
                if (!Iguais(Valores[i], outro.Valores[i]))
                    yield return CamposDeEstado[i].Name;
            }
        }
    }

    public static Estado Salvar()
    {
        var valores = new object?[CamposDeEstado.Length];
        for (int i = 0; i < CamposDeEstado.Length; i++)
            valores[i] = Copiar(CamposDeEstado[i].GetValue(null));
        return new Estado(valores);
    }

    public static void Restaurar(Estado estado)
    {
        for (int i = 0; i < CamposDeEstado.Length; i++)
        {
            object? valor = estado.Valores[i];
            if (valor is Array origem && CamposDeEstado[i].GetValue(null) is Array destino)
                Array.Copy(origem, destino, origem.Length);
            else
                CamposDeEstado[i].SetValue(null, valor);
        }
    }

    private static object? Copiar(object? valor) => valor is Array a ? a.Clone() : valor;

    private static bool Iguais(object? a, object? b)
    {
        if (a is Array x && b is Array y)
        {
            if (x.Length != y.Length) return false;
            var ex = x.GetEnumerator();
            var ey = y.GetEnumerator();
            while (ex.MoveNext() && ey.MoveNext())
            {
                if (!Equals(ex.Current, ey.Current)) return false;
            }
            return true;
        }
        return Equals(a, b);
    }
}
