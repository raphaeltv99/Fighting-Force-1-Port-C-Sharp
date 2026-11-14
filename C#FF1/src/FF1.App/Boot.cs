#nullable enable
using System.Globalization;
using System.Reflection;
using FF1.Game;
using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Psx.Hardware;
using FF1.Runtime;

namespace FF1.App;

public static class Boot
{
    public static int Rodar(Opcoes o)
    {
        ArgumentNullException.ThrowIfNull(o);
        Log.Info($"Linha de comando: {Environment.CommandLine}");

        try
        {
            if (o.Modo == "nativo")
                throw new NotSupportedException("O modo nativo será implementado na fase 10.");

            Mem.Zerar();
            Cpu.Reiniciar();
            Gte.Reiniciar();
            Plataforma.Quadros = 0;

            int psyQRegistradas = Despacho.Registrar(typeof(PsyQ).Assembly);
            Log.Info($"Funções PsyQ registradas: {psyQRegistradas}");
            int jogoRegistradas = Despacho.Registrar(typeof(Jogo).Assembly);
            Log.Info($"Funções do jogo registradas: {jogoRegistradas}");

            AplicarFuncoesDoJogo(o);

            Mips.Instalar();
            Roteador.Instalar();
            Roteador.LogHardware = o.LogHardware;
            PsyQ.Instalar();

            using var imagem = new ImagemCd(Path.Combine(o.PastaDados, "DISC01.bin"));
            PsyQ.ConfigurarCd(imagem);

            using var janela = o.SemJanela ? null : new JanelaRaylib();
            Plataforma.Janela = janela is null ? new JanelaNula() : janela;
            Plataforma.VelocidadeMaxima = o.VelocidadeMaxima;
            Plataforma.AoCompletarQuadro = () =>
            {
                if (o.Quadros > 0 && Plataforma.Quadros >= o.Quadros)
                    throw new FimDaExecucaoException();
            };

            var info = CarregadorExe.Carregar(Path.Combine(o.PastaDados, "iso", "GAME.EXE"));
            Cpu.R[Cpu.SP] = 0x801FFFF0;
            Cpu.R[Cpu.RA] = Mips.Sentinela;

            try
            {
                Mips.Executar(info.Pc0);
                return 0;
            }
            catch (FimDaExecucaoException)
            {
                Log.Info($"Fim: {Plataforma.Quadros} quadros");
                return 0;
            }
            catch (Exception ex)
            {
                Log.Erro($"{ex.Message}; PC=0x{Cpu.Pc:X8}");
                Log.Erro(Mips.Rastro());
                return 1;
            }
        }
        catch (Exception ex)
        {
            Log.Erro($"{ex.Message}; PC=0x{Cpu.Pc:X8}");
            return 1;
        }
        finally
        {
            Plataforma.AoCompletarQuadro = null;
            Plataforma.Janela = new JanelaNula();
            Roteador.LogHardware = false;
        }
    }

    private static void AplicarFuncoesDoJogo(Opcoes opcoes)
    {
        uint[] enderecos = typeof(Jogo).Assembly.GetTypes()
            .SelectMany(tipo => tipo.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Select(metodo => metodo.GetCustomAttribute<Ps1Attribute>()?.Endereco)
            .OfType<uint>()
            .Select(Despacho.Normalizar)
            .ToArray();

        if (opcoes.SemCSharpDoJogo)
        {
            foreach (uint endereco in enderecos)
                Despacho.Desligar(endereco);
            return;
        }

        if (opcoes.LigarSomente == null)
            return;

        HashSet<uint> ligar = new();
        foreach (string item in opcoes.LigarSomente.Split(',', StringSplitOptions.TrimEntries))
        {
            string hexadecimal = item.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? item[2..]
                : item;
            if (!uint.TryParse(hexadecimal, NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture, out uint endereco))
                throw new ArgumentException($"Endereço inválido em --ligar-somente: {item}");
            ligar.Add(Despacho.Normalizar(endereco));
        }

        foreach (uint endereco in enderecos)
        {
            if (!ligar.Contains(endereco))
                Despacho.Desligar(endereco);
        }

        foreach (uint endereco in ligar)
        {
            if (!enderecos.Contains(endereco))
                Log.Aviso($"--ligar-somente: endereço 0x{endereco:X8} não registrado em FF1.Game.");
        }
    }
}

public sealed class FimDaExecucaoException : Exception
{
}
