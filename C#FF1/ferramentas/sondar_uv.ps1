# Registra as primitivas de uma página e CLUT numa cópia temporária do porte.
[CmdletBinding(DefaultParameterSetName = 'Pagina')]
param(
    [Parameter(Mandatory = $true, ParameterSetName = 'Pagina')][ValidateRange(0, 511)][int]$Texpage,
    [Parameter(Mandatory = $true, ParameterSetName = 'Pagina')][ValidateRange(0, 1008)][int]$ClutX,
    [Parameter(Mandatory = $true, ParameterSetName = 'Pagina')][ValidateRange(0, 511)][int]$ClutY,
    [Parameter(Mandatory = $true, ParameterSetName = 'Todas')][switch]$TodasPaginas,
    [Parameter(Mandatory = $true)][ValidateRange(1, 2147482647)][int]$Quadro,
    [ValidateRange(0, 100)][int]$Margem = 8,
    [string]$Roteiro,
    [string]$Dados,
    [string]$PacoteHd,
    [Parameter(ParameterSetName = 'Pagina')][string]$RecortesUv,
    [string]$ReferenciaPng,
    [string]$RegiaoProtegida
)

$ErrorActionPreference = 'Stop'
if ($ClutX % 16 -ne 0) { throw 'ClutX deve ser múltiplo de 16.' }
if (!$Roteiro) { $Roteiro = Join-Path $PSScriptRoot '..\roteiros\auditoria_grafica.txt' }
if (!$Dados) { $Dados = Join-Path $PSScriptRoot '..\dados' }
if ($RecortesUv -and !$PacoteHd) { throw 'RecortesUv exige PacoteHd.' }
if ([bool]$ReferenciaPng -ne [bool]$RegiaoProtegida) {
    throw 'Informe ReferenciaPng e RegiaoProtegida juntos.'
}

function Ler-Retangulo([string]$valor, [int]$maximo) {
    if ($valor -notmatch '^[0-9]{1,5},[0-9]{1,5},[0-9]{1,5},[0-9]{1,5}$') {
        throw "Retângulo inválido '$valor'. Use x0,y0,x1,y1 com limites inclusivos."
    }
    $r = [int[]]($valor -split ',')
    if ($r[0] -gt $r[2] -or $r[1] -gt $r[3] -or $r[2] -gt $maximo -or $r[3] -gt $maximo) {
        throw "Limites fora da faixa em '$valor'."
    }
    return $r
}

$testesUv = foreach ($recorte in ($RecortesUv -split ';')) {
    if ($RecortesUv) {
        $uv = @(Ler-Retangulo $recorte 255)
        'EmRecorteSonda(t, {0}, {1}, {2}, {3})' -f $uv
    }
}
if ($ReferenciaPng) {
    $ReferenciaPng = (Resolve-Path -LiteralPath $ReferenciaPng).Path
    $roi = @(Ler-Retangulo $RegiaoProtegida 32767)
}

$src = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\src')).Path
$roteiroCompleto = (Resolve-Path -LiteralPath $Roteiro).Path
$dadosCompletos = (Resolve-Path -LiteralPath $Dados).Path
if ($PacoteHd) { $PacoteHd = (Resolve-Path -LiteralPath $PacoteHd).Path }
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-sonda-uv-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Saída da sonda: $pasta"

function Inserir-Trecho([string]$arquivo, [string]$antes, [string]$depois) {
    $texto = [IO.File]::ReadAllText($arquivo).Replace("`r`n", "`n")
    if ([regex]::Matches($texto, [regex]::Escape($antes)).Count -ne 1) {
        throw "A âncora da sonda mudou em $arquivo."
    }
    [IO.File]::WriteAllText($arquivo, $texto.Replace($antes, $depois), [Text.UTF8Encoding]::new($false))
}

robocopy $src $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar as fontes ($LASTEXITCODE)." }
$gpu = Join-Path $copia 'FF1.Psx\Gpu\Gpu.cs'
Inserir-Trecho $gpu '    public static void ExecutarLista(uint enderecoOt)' @'
    private static uint _pacoteSondaUv;

    public static void ExecutarLista(uint enderecoOt)
'@
Inserir-Trecho $gpu (@'
            if (quantidade > 0)
                ExecutarGp0(palavras);
'@) @'
            if (quantidade > 0)
            {
                _pacoteSondaUv = endereco;
                try { ExecutarGp0(palavras); }
                finally { _pacoteSondaUv = 0; }
            }
'@

$inicio = [Math]::Max(0, $Quadro - $Margem - 1)
$fim = $Quadro + $Margem
$pagina = $Texpage -band 415 # ignora bits 5 e 6 (modo de semitransparência)
$clut = ($ClutY -shl 6) -bor ($ClutX -shr 4)
$trecho = @'
        if (texturizado && (__FILTRO__)
            && Plataforma.Quadros is >= __INICIO__ and <= __FIM__)
        {
            Log.Info(FormattableString.Invariant(
                $"SONDA_UV q={Plataforma.Quadros} pac={_pacoteSondaUv:X8} tp={t.Texpage} clut={(t.Clut & 63) * 16},{(t.Clut >> 6) & 511} 3d={t.TresD} semi={t.Semitransparente} janela={t.JanelaTextura:X} area={t.AreaX1},{t.AreaY1},{t.AreaX2},{t.AreaY2} xy={t.V0.X},{t.V0.Y}|{t.V1.X},{t.V1.Y}|{t.V2.X},{t.V2.Y} uv={t.V0.U},{t.V0.V}|{t.V1.U},{t.V1.V}|{t.V2.U},{t.V2.V}"));
        }
        placa.GpuDesenharTriangulo(t, Vram);
'@
$filtroPagina = if ($TodasPaginas) { 'true' } else { "(t.Texpage & 415) == $pagina && (t.Clut & 0x7FFF) == $clut" }
$trecho = $trecho.Replace('__FILTRO__', $filtroPagina).Replace('__INICIO__', $inicio).Replace('__FIM__', $fim)
Inserir-Trecho (Join-Path $copia 'FF1.Psx\Gpu\Gpu.Placa.cs') '        placa.GpuDesenharTriangulo(t, Vram);' $trecho

if ($RecortesUv) {
    $appGpu = Join-Path $copia 'FF1.App\JanelaRaylib.Gpu.cs'
    $filtro = @'
        bool selecionado = t.TresD && t.JanelaTextura == 0 && (t.Texpage & 415) == __PAGINA__
            && (t.Clut & 0x7FFF) == __CLUT__ && (__RECORTES__);
        uint hd = selecionado && t.Texturizado && _catalogoTexturas != null
'@
    $filtro = $filtro.Replace('__PAGINA__', $pagina).Replace('__CLUT__', $clut).Replace('__RECORTES__', ($testesUv -join ' || '))
    Inserir-Trecho $appGpu '        uint hd = t.Texturizado && _catalogoTexturas != null' $filtro
    Inserir-Trecho $appGpu '    public void GpuDesenharTriangulo(in TrianguloGpu t, ushort[] vram)' @'
    private static bool EmRecorteSonda(in TrianguloGpu t, int u0, int v0, int u1, int v1)
    {
        bool Dentro(VerticeGpuPc p) => p.U >= u0 && p.U <= u1 && p.V >= v0 && p.V <= v1;
        return Dentro(t.V0) && Dentro(t.V1) && Dentro(t.V2);
    }

    public void GpuDesenharTriangulo(in TrianguloGpu t, ushort[] vram)
'@
}

dotnet build (Join-Path $copia 'FF1.App\FF1.App.csproj') -c Release -v q
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação da cópia de diagnóstico.' }

$opcoes = @('--sem-launcher', '--perfil-grafico', 'fiel', '--quadros', ($fim + 1),
    '--entrada', $roteiroCompleto, '--dados', $dadosCompletos, '--escala-interna', '2',
    '--geometria-precisa', '--texturas-perspectiva', '--sem-limite-fps', '--relogio-por-quadro',
    '--capturar-em', $Quadro, '--capturar-interna', (Join-Path $pasta 'captura.png'))
if ($PacoteHd) { $opcoes += @('--texturas-hd', $PacoteHd) }
Push-Location -LiteralPath $pasta
try {
    & (Join-Path $copia 'FF1.App\bin\Release\net8.0\FF1.App.exe') @opcoes > (Join-Path $pasta 'execucao.log')
    if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath 'captura.png')) {
        throw "A execução falhou ou não salvou a captura. Veja $pasta\execucao.log."
    }
    $linhas = @(Select-String -LiteralPath 'ff1.log' -Pattern 'SONDA_UV ' -Encoding UTF8 |
        ForEach-Object { $_.Line.Substring($_.Line.IndexOf('SONDA_UV ') + 9) })
    [IO.File]::WriteAllLines((Join-Path $pasta 'uv.txt'), [string[]]$linhas)
    Write-Host "$($linhas.Count) primitivas registradas em $pasta\uv.txt."
    if ($ReferenciaPng) {
        Add-Type -AssemblyName System.Drawing
        $antes = [Drawing.Bitmap]::new($ReferenciaPng)
        try {
            $depois = [Drawing.Bitmap]::new((Join-Path $pasta 'captura.png'))
            try {
                if ($antes.Size -ne $depois.Size -or $roi[2] -ge $antes.Width -or $roi[3] -ge $antes.Height) {
                    throw 'As imagens têm dimensões incompatíveis com a região protegida.'
                }
                $total = 0
                $protegidos = 0
                for ($y = 0; $y -lt $antes.Height; $y++) {
                    for ($x = 0; $x -lt $antes.Width; $x++) {
                        if ($antes.GetPixel($x, $y).ToArgb() -eq $depois.GetPixel($x, $y).ToArgb()) { continue }
                        $total++
                        if ($x -ge $roi[0] -and $x -le $roi[2] -and $y -ge $roi[1] -and $y -le $roi[3]) {
                            $protegidos++
                        }
                    }
                }
                $resumo = "Imagem: $total pixels alterados. Região protegida: $protegidos pixels alterados."
                [IO.File]::WriteAllText((Join-Path $pasta 'comparacao.txt'), $resumo)
                Write-Host $resumo
                if ($protegidos -ne 0 -or $total -eq 0) { throw 'A sonda não passou no teste de isolamento.' }
            }
            finally { $depois.Dispose() }
        }
        finally { $antes.Dispose() }
    }
}
finally { Pop-Location }
