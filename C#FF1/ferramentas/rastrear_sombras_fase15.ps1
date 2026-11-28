# Compara, em cópia temporária, a emissão e o consumo GP0 da sombra e do jogador.
param(
    [ValidateRange(1,2147483640)][int]$Quadro = 3998
)

$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-sombras-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Resultados: $pasta"

function Inserir-Trecho([string]$arquivo, [string]$antes, [string]$depois) {
    $texto = [IO.File]::ReadAllText($arquivo).Replace([Environment]::NewLine,[string][char]10)
    if ([regex]::Matches($texto,[regex]::Escape($antes)).Count -ne 1) { throw "Âncora alterada em $arquivo." }
    [IO.File]::WriteAllText($arquivo, $texto.Replace($antes,$depois))
}

robocopy (Join-Path $ff1 'src') $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar as fontes ($LASTEXITCODE)." }
$sonda = @'
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace FF1.Runtime;

public static class SondaSombras
{
    public static long Quadro;
    public static uint VoltaMips;
    private const int PrimeiroQuadro = __QUADRO__;
    private const uint Cursor = 0x8008D4B0, Tabela = 0x80081720, Sombra = 0x80082490;
    private static readonly Dictionary<uint, (string Tipo, bool Exibir)> Pacotes = new();

    public static Registro Iniciar(uint rotina, uint modelo, uint pose)
    {
        if (Quadro < PrimeiroQuadro || Quadro >= PrimeiroQuadro + 4) return default;
        string tipo;
        if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Sombra))
            tipo = "sombra";
        else if (rotina == 0x8001060C && pose == 0x800BA210 && modelo == Mem.U32(Tabela + 4u * Mem.U16(0x800B434C)))
            tipo = "jogador";
        else
            return default;
        uint inicio = Mem.U32(Cursor);
        uint mat = Mem.U32(0x8008D494);
        string matriz = string.Join(",", Enumerable.Range(0, 8).Select(i => Mem.U32(mat + (uint)i * 4).ToString("X8")));
        Log.Info($"SONDA_MODELO {Quadro},{tipo},modelo={modelo:X8},pose={pose:X8},matriz={matriz},"
            + $"cor={Mem.U32(0x8008D4BC):X8},modo={Mem.U32(0x8008D4C0):X8},inicio={inicio:X8}");
        return new Registro(tipo, inicio);
    }

    public readonly record struct Registro(string Tipo, uint Inicio) : IDisposable
    {
        public void Dispose()
        {
            if (Inicio == 0) return;
            uint fim = Mem.U32(Cursor);
            int total = 0;
            for (uint p = Inicio; p < fim; total++)
            {
                int n = (int)(Mem.U32(p) >> 24);
                if (n is not (3 or 9)) throw new InvalidDataException($"Tamanho {n} no pacote {p:X8}.");
                Pacotes[p & 0x00ffffff] = (Tipo, total < 2);
                p += (uint)(n + 1) * 4;
            }
            Log.Info($"SONDA_EMITE {Quadro},{Tipo},{Inicio:X8},{fim:X8},{total}");
        }
    }

    private static Registro _registroMips;

    public static void NoMips(uint pc)
    {
        if (pc == VoltaMips)
        {
            _registroMips.Dispose();
            VoltaMips = 0;
            return;
        }
        var atual = Iniciar(pc, Cpu.R[Cpu.A0], pc == 0x8001060C ? Cpu.R[Cpu.A0 + 1] : 0);
        if (atual.Inicio == 0) return;
        _registroMips = atual;
        VoltaMips = Cpu.R[Cpu.RA];
    }

    public static void NoGp0(uint endereco, uint[] comandos)
    {
        if (!Pacotes.Remove(endereco & 0x00ffffff, out var origem)) return;
        string resumo = origem.Exibir ? string.Join(",", comandos.Take(6).Select(x => x.ToString("X8"))) : string.Empty;
        string hash = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(comandos.AsSpan())));
        Log.Info($"SONDA_GP0 {Quadro},{origem.Tipo},{endereco & 0x00ffffff:X6},{comandos.Length},{comandos[0]:X8},{hash},{resumo}");
    }
}
'@
[IO.File]::WriteAllText((Join-Path $copia 'FF1.Runtime\SondaSombras.cs'),$sonda.Replace('__QUADRO__',[string]$Quadro))
$mips = Join-Path $copia 'FF1.Runtime\Mips.cs'
Inserir-Trecho $mips '                        uint atual = pc;' @'
                        if (pc == 0x80010B18 || pc == 0x8001060C || pc == SondaSombras.VoltaMips)
                            SondaSombras.NoMips(pc);
                        uint atual = pc;
'@
$vblank = Join-Path $copia 'FF1.Psx\PsyQ.Sistema.cs'
Inserir-Trecho $vblank '        Plataforma.Quadros++;' @'
        Plataforma.Quadros++;
        SondaSombras.Quadro = Plataforma.Quadros;
'@
$gpu = Join-Path $copia 'FF1.Psx\Gpu\Gpu.cs'
Inserir-Trecho $gpu '                ExecutarGp0(palavras);' @'
            {
                SondaSombras.NoGp0(endereco, palavras);
                ExecutarGp0(palavras);
            }
'@
$diretorioJogo = Join-Path $copia 'FF1.Game\Funcoes'
$sombra = (Get-ChildItem $diretorioJogo -Recurse -Filter 'F_80010B18_*.cs').FullName
$jogador = (Get-ChildItem $diretorioJogo -Recurse -Filter 'F_8001060C_*.cs').FullName
Inserir-Trecho $sombra "    {\n        bool bVar1;".Replace('\n',"`n") @'
    {
        using var sondaSombras = FF1.Runtime.SondaSombras.Iniciar(0x80010B18, param_1, 0);
        bool bVar1;
'@
Inserir-Trecho $jogador "    {\n        short sVar1;".Replace('\n',"`n") @'
    {
        using var sondaSombras = FF1.Runtime.SondaSombras.Iniciar(0x8001060C, param_1, param_2);
        short sVar1;
'@

dotnet build (Join-Path $copia 'FF1.App\FF1.App.csproj') -c Release -v q -warnaserror
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação da sonda.' }
$app = Join-Path $copia 'FF1.App\bin\Release\net8.0\FF1.App.exe'
$opcoes = @('--perfil-grafico','fiel','--sem-janela','--quadros',($Quadro+6),
    '--entrada',(Join-Path $ff1 'roteiros\auditoria_grafica.txt'),'--dados',(Join-Path $ff1 'dados'),
    '--relogio-por-quadro','--hash-quadros','ram.tsv')
foreach ($modo in @('nativo','mips')) {
    $dir = New-Item -ItemType Directory -Path (Join-Path $pasta $modo)
    $argsModo = if ($modo -eq 'mips') { @('--modo','hibrido','--sem-csharp-do-jogo') } else { @('--modo','nativo') }
    Push-Location -LiteralPath $dir.FullName
    try {
        & $app @opcoes @argsModo > 'execucao.log'
        if ($LASTEXITCODE -ne 0) { throw "Falha de execução. Veja $dir." }
        $linhas = @(Select-String -LiteralPath 'ff1.log' -Encoding UTF8 -Pattern 'SONDA_' |
            ForEach-Object { $_.Line.Substring($_.Line.IndexOf('SONDA_', [StringComparison]::Ordinal)) })
        if ($linhas.Count -eq 0) { throw "Nenhuma amostra em $dir." }
        [IO.File]::WriteAllLines((Join-Path $dir.FullName 'sonda.tsv'),[string[]]$linhas)
    }
    finally { Pop-Location }
}
foreach ($arquivo in @('ram.tsv','sonda.tsv')) {
    $a = (Get-FileHash -LiteralPath (Join-Path $pasta "nativo\$arquivo")).Hash
    $b = (Get-FileHash -LiteralPath (Join-Path $pasta "mips\$arquivo")).Hash
    if ($a -ne $b) { throw "$arquivo divergiu entre nativo e MIPS. Veja $pasta." }
    "$arquivo idêntico: $a"
}
Get-Content -Encoding UTF8 (Join-Path $pasta 'nativo\sonda.tsv') -TotalCount 16
