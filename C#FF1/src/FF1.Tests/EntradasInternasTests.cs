using FF1.Game;
using FF1.Runtime;

namespace FF1.Tests;

// T11.4: cada entrada interna que o jogo grava como callback (rótulos fora das 931 funções da fila) é
// comparada com o MIPS original em estados pseudoaleatórios (valores pequenos para atravessar os
// desvios e valores quaisquer), incluindo a estrutura em a0, as globais lidas e os personagens 0–3.
[NonParallelizable]
public class EntradasInternasTests
{
    private const uint Estrutura = 0x80100000;
    private const uint Margem = 0x40;
    private const int Tamanho = 0x24;
    private const uint Personagens = 0x800B4318;
    private const int TamanhoPersonagens = 4 * 0xF4;

    private static readonly uint[] Entradas =
    {
        // FUN_8003bb1c
        0x8002A974, 0x8002AC8C, 0x8002AE10, 0x8002AE64, 0x8002AEB8, 0x8002AEE8, 0x8002AF18,
        0x8002AF48, 0x8002B120, 0x8002B1E4, 0x8002B28C, 0x8002B2B4, 0x8002BEC0, 0x8002C060,
        0x8002C154, 0x8002C1F4, 0x8002CBA0, 0x8002CCBC, 0x8002CDE0, 0x8002CE6C, 0x8002D218,
        0x8002D8FC, 0x8002DA0C, 0x8002DF00, 0x8002DFA4, 0x8002E038, 0x8002E7C4, 0x8002E870,
        0x8002EB58, 0x80041974, 0x80041B4C, 0x80046E1C, 0x8005C654, 0x8005C65C, 0x8005C664,
        0x8005D150, 0x8005D158, 0x8005DACC,
        // FUN_8003d370, FUN_8003ef78, FUN_80046244, FUN_80045be4
        0x8001F510, 0x80030A14, 0x80030C50, 0x80030CA8, 0x80030D04, 0x80030D60, 0x80032ED8,
        0x8003F388, 0x8003F410, 0x800415F4, 0x80041600, 0x800417EC, 0x800419A4, 0x8004483C,
        0x800455DC, 0x8004EF64, 0x8004EFB8
    };

    // Entradas cujo a0 é o índice do personagem (as demais recebem a estrutura em a0 e o índice em a1).
    private static readonly HashSet<uint> IndiceEmA0 = new() { 0x8004EFB8 };

    private static IEnumerable<uint> Casos() => Entradas;

    [TestCaseSource(nameof(Casos))]
    public void Entrada_interna_reproduz_MIPS(uint endereco)
    {
        bool interceptarAnterior = Mips.InterceptarCSharp;
        try
        {
            Mem.Zerar();
            Cpu.Reiniciar();
            CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
            Despacho.Limpar();
            Despacho.Registrar(typeof(Jogo).Assembly);
            Assert.That(Despacho.Tem(endereco), Is.True, $"0x{endereco:X8} sem versão C#");
            bool retornaValor = Despacho.RetornaValor(endereco);

            var aleatorio = new Random(unchecked((int)endereco));
            for (int caso = 0; caso < 400; caso++)
            {
                byte[] inicial = GerarEstado(aleatorio, caso, endereco);
                uint indice = (uint)aleatorio.Next(4);
                uint[] argumentos = IndiceEmA0.Contains(endereco)
                    ? new[] { indice }
                    : new[] { Estrutura, indice };

                Aplicar(inicial);
                Cpu.R[Cpu.SP] = 0x801FFFF0;
                Mips.InterceptarCSharp = false;
                uint retornoMips = Mips.Chamar(endereco, argumentos);
                Mips.InterceptarCSharp = interceptarAnterior;
                byte[] esperado = Capturar();

                Aplicar(inicial);
                uint retornoCSharp = Despacho.ChamarCSharp(endereco, argumentos);
                byte[] atual = Capturar();

                string contexto = $"0x{endereco:X8}, caso {caso}, índice {indice}";
                Assert.That(atual, Is.EqualTo(esperado), contexto + Diferencas(esperado, atual));
                if (retornaValor)
                    Assert.That(retornoCSharp, Is.EqualTo(retornoMips), "retorno: " + contexto);
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptarAnterior;
            Despacho.Limpar();
        }
    }

    // Estrutura, globais lidas (0x80093DB0, 0x80093DD0) e os quatro primeiros personagens.
    private static byte[] GerarEstado(Random aleatorio, int caso, uint endereco)
    {
        var estado = new byte[Tamanho + 8 + TamanhoPersonagens];
        for (int i = 0; i < estado.Length; i += 2)
        {
            int valor = aleatorio.Next(5) switch
            {
                0 => aleatorio.Next(-2, 3),
                1 => aleatorio.Next(-8, 9),
                2 => aleatorio.Next(-300, 301),
                3 => aleatorio.Next(-0x4100, 0x4101),
                _ => aleatorio.Next(0x10000)
            };
            estado[i] = (byte)valor;
            estado[i + 1] = (byte)(valor >> 8);
        }
        if (caso % 3 == 0)
        {
            // +0 == 0x48 é o caso especial de 8002D8FC.
            estado[0] = 0x48;
            estado[1] = estado[2] = estado[3] = 0;
        }
        if (caso % 4 == 1)
        {
            // +4 == -1 é o caso especial de 8004EFB8 (personagem 0..3, campo +4).
            for (int p = 0; p < 4; p++)
                for (int b = 0; b < 4; b++)
                    estado[Tamanho + 8 + p * 0xF4 + 4 + b] = 0xFF;
        }
        if (endereco == 0x8002B1E4)
        {
            // +0x16 é um contador de 0 a 0x28 (índice x64 nas tabelas); fora disso o MIPS sai da RAM.
            int contador = aleatorio.Next(-4, 0x2C);
            estado[0x16] = (byte)contador;
            estado[0x17] = (byte)(contador >> 8);
        }
        return estado;
    }

    private static void Aplicar(byte[] estado)
    {
        Mem.Preencher(Estrutura - Margem, 0xA5, (int)(Tamanho + 2 * Margem));
        for (int i = 0; i < Tamanho; i++)
            Mem.W8(Estrutura + (uint)i, estado[i]);
        for (int i = 0; i < 4; i++)
        {
            Mem.W8(0x80093DB0 + (uint)i, estado[Tamanho + i]);
            Mem.W8(0x80093DD0 + (uint)i, estado[Tamanho + 4 + i]);
        }
        for (int i = 0; i < TamanhoPersonagens; i++)
            Mem.W8(Personagens + (uint)i, estado[Tamanho + 8 + i]);
    }

    private static byte[] Capturar()
    {
        var bytes = new List<byte>();
        for (uint a = Estrutura - Margem; a < Estrutura + Tamanho + Margem; a++)
            bytes.Add(Mem.U8(a));
        for (uint a = Personagens; a < Personagens + TamanhoPersonagens; a++)
            bytes.Add(Mem.U8(a));
        return bytes.ToArray();
    }

    private static string Diferencas(byte[] esperado, byte[] atual)
    {
        int estrutura = (int)(Tamanho + 2 * Margem);
        return Environment.NewLine + string.Join(Environment.NewLine, Enumerable.Range(0, esperado.Length)
            .Where(i => esperado[i] != atual[i])
            .Take(8)
            .Select(i => i < estrutura
                ? $"0x{Estrutura - Margem + (uint)i:X8}: {esperado[i]:X2} != {atual[i]:X2}"
                : $"0x{Personagens + (uint)(i - estrutura):X8}: {esperado[i]:X2} != {atual[i]:X2}"));
    }
}
