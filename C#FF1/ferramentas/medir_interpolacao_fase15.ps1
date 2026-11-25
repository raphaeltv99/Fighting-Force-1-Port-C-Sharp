# Captura apresentações consecutivas e mede o pareamento numa cópia temporária.
param(
    [ValidateRange(2,8)][int]$Escala = 8,
    [switch]$Widescreen,
    [switch]$SemInterpolacao
)

$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-interpolacao-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Resultados: $pasta"

function Inserir-Trecho([string]$arquivo, [string]$antes, [string]$depois) {
    $texto = [IO.File]::ReadAllText($arquivo)
    if ([regex]::Matches($texto,[regex]::Escape($antes)).Count -ne 1) {
        throw "A âncora da sonda mudou em $arquivo."
    }
    [IO.File]::WriteAllText($arquivo, $texto.Replace($antes,$depois))
}

robocopy (Join-Path $ff1 'src') $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar as fontes ($LASTEXITCODE)." }
$gpu = Join-Path $copia 'FF1.App\JanelaRaylib.Gpu.cs'
Inserir-Trecho $gpu '    private bool _fonteIntermediaria;' @'
    private bool _fonteIntermediaria;
    public bool SondaFonteIntermediaria => _fonteIntermediaria;
    public string SondaFonte => _fonteGpu.ToString();
'@
$fonte = [IO.File]::ReadAllText($gpu)
if ($fonte.Contains('bool corte = casados == 0')) {
    Inserir-Trecho $gpu '        _destinoInterp = true;' @'
        if (_vblankGpu is >= 280 and <= 301 or >= 1860 and <= 1881 or >= 2380 and <= 2401
            or >= 3979 and <= 4002 or >= 4379 and <= 4401)
        {
            int total = 0, verticesCasados = 0, parciais = 0, completos = 0;
            foreach (var c in novo)
            {
                if (c.Tipo != TipoComando.Triangulo || !c.T.TresD) continue;
                total++;
                int n = (Par(c.T.V0, origemNovo, out _, out _) ? 1 : 0)
                    + (Par(c.T.V1, origemNovo, out _, out _) ? 1 : 0)
                    + (Par(c.T.V2, origemNovo, out _, out _) ? 1 : 0);
                verticesCasados += n;
                if (n == 3) completos++;
                if (n is 1 or 2) parciais++;
            }
            FF1.Runtime.Log.Info($"SONDA_PAR {_vblankGpu},{total},{verticesCasados},{parciais},{completos},{corte}");
        }
        _destinoInterp = true;
'@
}
else {
    Inserir-Trecho $gpu '        if (medida.Corte)' @'
        if (_vblankGpu is >= 280 and <= 301 or >= 1860 and <= 1881 or >= 2380 and <= 2401
            or >= 3979 and <= 4002 or >= 4379 and <= 4401)
            FF1.Runtime.Log.Info($"SONDA_PAR {_vblankGpu},{novo.Count(c => c.Tipo == TipoComando.Triangulo && c.T.TresD)},{medida.Unicos},{medida.Pares},{medida.Corte}");
        if (medida.Corte)
'@
    Inserir-Trecho $gpu '        if (_triangulosInterpolados.Count == 0) return false;' @'
        if (_vblankGpu is >= 3979 and <= 4002 or >= 4379 and <= 4401)
            FF1.Runtime.Log.Info($"SONDA_MOV {_vblankGpu},{_triangulosInterpolados.Count}");
        if (_triangulosInterpolados.Count == 0) return false;
'@
}
$boot = Join-Path $copia 'FF1.App\Boot.cs'
Inserir-Trecho $boot '                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)' @'
                if (Plataforma.Quadros is 300 or 1880 or 2399 or 2400 or 2401 or 3999 or 4000 or 4001 or 4002 or 4003 or 4400
                    && janelaReal is { } janelaSondada)
                {
                    string sufixo = janelaSondada.SondaFonteIntermediaria ? "meio" : "original";
                    janelaSondada.CapturarTela(Path.GetFullPath($"q{Plataforma.Quadros}-{sufixo}.png"));
                    if (Plataforma.Quadros is >= 3999 and <= 4003)
                    {
                        janelaSondada.CapturarInterna(Path.GetFullPath($"fonte-q{Plataforma.Quadros}-{sufixo}.png"));
                        Log.Info($"SONDA_EXIBE {Plataforma.Quadros},{sufixo}, janela={janelaSondada.SondaFonte}, jogo={Gpu.ExibicaoX},{Gpu.ExibicaoY}");
                    }
                }
                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)
'@

dotnet build (Join-Path $copia 'FF1.App\FF1.App.csproj') -c Release -v q
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação da cópia de diagnóstico.' }
$app = Join-Path $copia 'FF1.App\bin\Release\net8.0\FF1.App.exe'
$opcoes = @('--sem-launcher','--perfil-grafico','moderno','--quadros',4403,
    '--entrada',(Join-Path $ff1 'roteiros\auditoria_grafica.txt'),'--dados',(Join-Path $ff1 'dados'),
    '--escala-interna',$Escala,'--sem-limite-fps','--relogio-por-quadro','--hash-quadros',(Join-Path $pasta 'ram.tsv'),
    '--salvar-estado',('4000:' + (Join-Path $pasta 'estado.bin')))
if ($Widescreen) { $opcoes += '--widescreen' }
if (!$SemInterpolacao) { $opcoes += '--60fps' }
Push-Location -LiteralPath $pasta
try {
    $tempo = [Diagnostics.Stopwatch]::StartNew()
    & $app @opcoes > 'execucao.log'
    $tempo.Stop()
    if ($LASTEXITCODE -ne 0) { throw "Falha na execução. Veja $pasta\execucao.log." }
    '{0:F2} s, {1:F2} VBlanks/s' -f $tempo.Elapsed.TotalSeconds,(4403/$tempo.Elapsed.TotalSeconds)
    Select-String -LiteralPath 'ff1.log' -Pattern 'SONDA_PAR |SONDA_MOV |SONDA_EXIBE |60 FPS:' -Encoding UTF8 | ForEach-Object Line
}
finally { Pop-Location }
