// Marca um método C# como a implementação de uma função do PS1 no endereço dado.
//   [Ps1(0x80014498)] public static void reset_game_vars() { ... }
namespace FF1.Runtime;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class Ps1Attribute : Attribute
{
    public uint Endereco { get; }
    public Ps1Attribute(uint endereco) { Endereco = endereco; }
}
