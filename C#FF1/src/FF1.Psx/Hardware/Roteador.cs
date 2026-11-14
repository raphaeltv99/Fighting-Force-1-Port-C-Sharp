using FF1.Runtime;

namespace FF1.Psx.Hardware;

public static class Roteador
{
    private static readonly Dictionary<uint, uint> Valores = new();

    public static bool LogHardware;

    public static void Instalar()
    {
        Mem.LerHardware = LerHardware;
        Mem.EscreverHardware = EscreverHardware;
    }

    private static uint LerHardware(uint end, int tamanho)
    {
        uint endereco = end & 0x1FFFFFFF;
        if (LogHardware)
            Log.Info($"Leitura hardware em 0x{end:X8} ({tamanho} bytes), PC=0x{Cpu.Pc:X8}");
        if (endereco >= 0x1F801C00 && endereco < 0x1F802000)
            return Spu.Ler(endereco, tamanho);
        if (endereco >= 0x1F8010C0 && endereco < 0x1F8010D0)
            return Dma4.Ler(endereco, tamanho);
        if (EhRegistradorEmulado(endereco))
            return Valores.TryGetValue(endereco, out uint valor) ? valor : 0;

        Log.AvisoUmaVez("lerhw" + end.ToString("X8"),
            $"Leitura de hardware não tratada em 0x{end:X8} ({tamanho} bytes), PC=0x{Cpu.Pc:X8}");
        return 0;
    }

    private static void EscreverHardware(uint end, int tamanho, uint valor)
    {
        uint endereco = end & 0x1FFFFFFF;
        if (LogHardware)
            Log.Info($"Escrita hardware em 0x{end:X8} ({tamanho} bytes) = 0x{valor:X8}, PC=0x{Cpu.Pc:X8}");
        if (endereco >= 0x1F801C00 && endereco < 0x1F802000)
        {
            Spu.Escrever(endereco, tamanho, valor);
            return;
        }
        if (endereco >= 0x1F8010C0 && endereco < 0x1F8010D0)
        {
            Dma4.Escrever(endereco, tamanho, valor);
            return;
        }
        if (EhRegistradorEmulado(endereco))
        {
            Valores[endereco] = valor;
            return;
        }

        Log.AvisoUmaVez("escrhw" + end.ToString("X8"),
            $"Escrita de hardware não tratada em 0x{end:X8} ({tamanho} bytes) = 0x{valor:X}, PC=0x{Cpu.Pc:X8}");
    }

    private static bool EhRegistradorEmulado(uint endereco) =>
        endereco == 0x1F8010F0
        || endereco == 0x1F8010F4
        || endereco == 0x1F801070
        || endereco == 0x1F801074;
}
