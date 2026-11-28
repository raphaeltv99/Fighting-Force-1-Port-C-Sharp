# Mede o cache geométrico numa cópia temporária do porte.
param(
    [ValidateRange(2, 8)][int]$Escala = 4,
    [string]$Roteiro,
    [ValidateRange(1, 2147483646)][int]$Quadros = 4401,
    [switch]$Widescreen,
    [switch]$Estado
)

$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
if (!$Roteiro) { $Roteiro = Join-Path $ff1 'roteiros\auditoria_grafica.txt' }
$roteiroAbsoluto = (Resolve-Path -LiteralPath $Roteiro).Path
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-geometria-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Resultados: $pasta"

function Inserir-Trecho([string]$arquivo, [string]$antes, [string]$depois) {
    $texto = [IO.File]::ReadAllText($arquivo).Replace([Environment]::NewLine, [string][char]10)
    if ([regex]::Matches($texto, [regex]::Escape($antes)).Count -ne 1) {
        throw "A âncora da sonda mudou em $arquivo."
    }
    [IO.File]::WriteAllText($arquivo, $texto.Replace($antes, $depois))
}

robocopy (Join-Path $ff1 'src') $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar as fontes ($LASTEXITCODE)." }
$cache = Join-Path $copia 'FF1.Runtime\GeometriaPrecisa.cs'
$fonteCache = [IO.File]::ReadAllText($cache)
$linhaValida = '        _vertices[sxy] = (new VerticePreciso(x, y, z, id), _vblank);'
$contadorAmbiguas = '0'
if ($fonteCache.Contains('public static long Ambiguas')) {
    $linhaValida = '        _vertices[sxy] = (novo, _vblank, ambiguo);'
    $contadorAmbiguas = 'Ambiguas'
}
$trecho = @'
    private static long _vblank;
    private static readonly HashSet<uint> _sondaRegistrados = new();
    private static readonly HashSet<uint> _sondaConflitos = new();
    private static readonly Dictionary<uint, long> _sondaGeracaoConflito = new();
    private static readonly Dictionary<uint, VerticePreciso> _sondaQuadro = new();
    private static long _sondaConflitosNovos, _sondaConsultasConflito, _sondaVencidos, _sondaInvalidos, _sondaSemRegistro;
    public static string SondaTotais => $"{Acertos},{Falhas},{_sondaConflitosNovos},{_sondaConsultasConflito},{_sondaVencidos},{_sondaInvalidos},{_sondaSemRegistro},{__AMBIGUAS__}";
'@
Inserir-Trecho $cache '    private static long _vblank;' ($trecho.Replace('__AMBIGUAS__', $contadorAmbiguas))
Inserir-Trecho $cache '        short sx = (short)sxy, sy = (short)(sxy >> 16);' @'
        _sondaRegistrados.Add(sxy);
        short sx = (short)sxy, sy = (short)(sxy >> 16);
'@
$trecho = @'
        var sondaVertice = new VerticePreciso(x, y, z, id);
        if (_sondaQuadro.TryGetValue(sxy, out var sondaAnterior)
            && (sondaAnterior.X != x || sondaAnterior.Y != y || sondaAnterior.Z != z)
            && _sondaConflitos.Add(sxy))
        {
            _sondaConflitosNovos++;
            _sondaGeracaoConflito[sxy] = _vblank;
            if (_vblank is >= 3980 and <= 4000 && _sondaConflitos.Count <= 3)
                Log.Info(FormattableString.Invariant($"SONDA_SXY q={_vblank} sxy={sxy:X8} anterior={sondaAnterior.X:R},{sondaAnterior.Y:R},{sondaAnterior.Z:R},{sondaAnterior.Id:X16} novo={x:R},{y:R},{z:R},{id:X16}"));
        }
        _sondaQuadro[sxy] = sondaVertice;
__GRAVAR__
'@
Inserir-Trecho $cache $linhaValida ($trecho.Replace('__GRAVAR__', $linhaValida))
Inserir-Trecho $cache '    public static bool TentarObter(uint xy, out VerticePreciso vertice)' @'
    private static void SondaConsulta(uint xy)
    {
        if (!_vertices.TryGetValue(xy, out var entrada))
        {
            if (_sondaRegistrados.Contains(xy)) _sondaVencidos++;
            else _sondaSemRegistro++;
        }
        else
        {
            if (_sondaGeracaoConflito.TryGetValue(xy, out long geracao) && geracao == entrada.VBlank)
                _sondaConsultasConflito++;
            if (double.IsNaN(entrada.Vertice.X)) _sondaInvalidos++;
        }
    }

    public static bool TentarObter(uint xy, out VerticePreciso vertice)
'@
Inserir-Trecho $cache '        if (Ativa && _vertices.TryGetValue(xy, out var entrada) && _vblank - entrada.VBlank < VBlanksMantidos' @'
        if (Ativa) SondaConsulta(xy);
        if (Ativa && _vertices.TryGetValue(xy, out var entrada) && _vblank - entrada.VBlank < VBlanksMantidos
'@
Inserir-Trecho $cache '        _vblank++;' @'
        _sondaQuadro.Clear();
        _sondaConflitos.Clear();
        _vblank++;
'@

$boot = Join-Path $copia 'FF1.App\Boot.cs'
Inserir-Trecho $boot '                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)' @'
                if (Plataforma.Quadros is 280 or 300 or 1860 or 1880 or 2380 or 2400 or 3980 or 4000 or 4380 or 4400)
                    Log.Info($"SONDA_GEO {Plataforma.Quadros},{GeometriaPrecisa.SondaTotais}");
                if (Plataforma.Quadros is 4000 or 4400)
                    janelaReal?.CapturarTela(Path.GetFullPath($"quadro-{Plataforma.Quadros}.png"));
                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)
'@
dotnet build (Join-Path $copia 'FF1.App\FF1.App.csproj') -c Release -v q
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação da cópia de diagnóstico.' }

$programa = Join-Path $copia 'FF1.App\bin\Release\net8.0\FF1.App.exe'
$opcoes = @('--sem-launcher','--perfil-grafico','fiel','--quadros',$Quadros,
    '--entrada',$roteiroAbsoluto,'--dados',(Join-Path $ff1 'dados'),'--escala-interna',$Escala,
    '--geometria-precisa','--texturas-perspectiva','--sem-limite-fps','--relogio-por-quadro')
if ($Widescreen) { $opcoes += '--widescreen' }
if ($Estado) { $opcoes += @('--hash-quadros',(Join-Path $pasta 'ram.tsv'),'--salvar-estado',('4000:'+(Join-Path $pasta 'estado.bin'))) }
Push-Location -LiteralPath $pasta
try {
    & $programa @opcoes > 'execucao.log'
    if ($LASTEXITCODE -ne 0) { throw "Falha na execução. Veja $pasta\execucao.log." }
    $totais = @('quadro,acertos,falhas,colisoes_observadas,consultas_colisao,sem_entrada_mas_registrados,invalidos,sem_registro,ambiguas_rejeitadas')
    $totais += @(Select-String -LiteralPath 'ff1.log' -Pattern 'SONDA_GEO ' -Encoding UTF8 |
        ForEach-Object { $_.Line.Substring($_.Line.IndexOf('SONDA_GEO ') + 10) })
    [IO.File]::WriteAllLines((Join-Path $pasta 'geometria.csv'), [string[]]$totais)
    $totais
    Select-String -LiteralPath 'ff1.log' -Pattern 'SONDA_SXY' -Encoding UTF8 | Select-Object -First 6 | ForEach-Object Line
}
finally { Pop-Location }
