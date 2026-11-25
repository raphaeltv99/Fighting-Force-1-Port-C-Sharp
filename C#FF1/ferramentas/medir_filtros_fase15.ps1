# Captura e mede os filtros com uma configuração isolada, sem gravar no launcher.
param(
    [ValidateSet('1080p','4K')][string]$Resolucao = '1080p',
    [ValidateSet('nearest','bilinear','bicubico','fxaa')][string[]]$Filtros = @('nearest','bilinear','bicubico','fxaa'),
    [ValidateRange(1, 2147483646)][int]$Quadro = 4000,
    [ValidateRange(2, 8)][int]$Escala = 4,
    [string]$Roteiro,
    [switch]$Sintetico,
    [switch]$SimularFalhaShader
)

$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
if (!$Roteiro) { $Roteiro = Join-Path $ff1 'roteiros\auditoria_grafica.txt' }
$roteiroAbsoluto = (Resolve-Path -LiteralPath $Roteiro).Path
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-medir-filtros-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Resultados: $pasta"
robocopy (Join-Path $ff1 'src') $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw 'Falha ao copiar as fontes.' }

$configCs = Join-Path $copia 'FF1.App\ArmazenamentoConfiguracao.cs'
$texto = [IO.File]::ReadAllText($configCs)
$ancora = '        string raiz = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);'
if ([regex]::Matches($texto, [regex]::Escape($ancora)).Count -ne 1) { throw 'Âncora da configuração mudou.' }
$texto = $texto.Replace($ancora, '        return Path.Combine(AppContext.BaseDirectory, "medicao.json");' + [Environment]::NewLine + $ancora)
[IO.File]::WriteAllText($configCs, $texto)
if ($SimularFalhaShader) {
    $janelaCs = Join-Path $copia 'FF1.App\JanelaRaylib.cs'
    $janela = [IO.File]::ReadAllText($janelaCs)
    $carga = 'Shader shader = LoadShaderFromMemory(null, fragmento);'
    if ([regex]::Matches($janela, [regex]::Escape($carga)).Count -ne 1) { throw 'Âncora de falha de shader mudou.' }
    [IO.File]::WriteAllText($janelaCs, $janela.Replace($carga,
        'Shader shader = LoadShaderFromMemory(null, "#version 330\n GLSL inválido.");'))
}
if ($Sintetico) {
    $programCs = Join-Path $copia 'FF1.App\Program.cs'
    $programaTexto = [IO.File]::ReadAllText($programCs)
    $posicao = $programaTexto.IndexOf('    private static int CapturarUpscale(', [StringComparison]::Ordinal)
    if ($posicao -lt 0) { throw 'Não encontrei a cena sintética no programa.' }
    $sufixo = $programaTexto.Substring($posicao)
    $sufixo = $sufixo.Replace('config.Video.Filtro = FiltroVideo.Bicubico;',
        'config.Video.Filtro = Enum.Parse<FiltroVideo>(Environment.GetEnvironmentVariable("FF1_SONDA_FILTRO")!, true);')
    $sufixo = $sufixo.Replace('config.Video.EscalaInterna = 4;', "config.Video.EscalaInterna = $Escala;")
    $sufixo = $sufixo.Replace('Gpu.ConfigurarEscalaInterna(4);', "Gpu.ConfigurarEscalaInterna($Escala);")
    $sufixo = $sufixo.Replace('i < 3; i++) Gpu.Apresentar();', 'i < 30; i++) Gpu.Apresentar();')
    $padrao = '(?s)Gpu\.ExecutarGp0\(new uint\[\]\s*\{.*?\}\);'
    if ([regex]::Matches($sufixo,$padrao).Count -ne 1) { throw 'A âncora dos comandos da cena mudou.' }
    $gp0 = @'
Gpu.ExecutarGp0(new uint[] {
                    0xE3000000u, 0xE407FFFFu, 0xE5000000u,
                    0x60404040u, 0u, (240u << 16) | 320u,
                    0x60A0A0A0u, 160u, (240u << 16) | 160u,
                    0x60FF00FFu, 320u, (240u << 16) | 320u
                });
'@
    $sufixo = [regex]::Replace($sufixo,$padrao,$gp0)
    [IO.File]::WriteAllText($programCs, $programaTexto.Substring(0,$posicao) + $sufixo)
}
dotnet build (Join-Path $copia 'FF1.App\FF1.App.csproj') -c Release -v q
if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação da cópia de medição.' }

$bin = Join-Path $copia 'FF1.App\bin\Release\net8.0'
$programa = Join-Path $bin 'FF1.App.exe'
$largura, $altura = if ($Resolucao -eq '4K') { 3840,2160 } else { 1920,1080 }
$video = @{ Modo = 0; Largura = $largura; Altura = $altura; VSync = $false }
$json = @{ Versao = 4; Video = $video } | ConvertTo-Json -Depth 3
[IO.File]::WriteAllText((Join-Path $bin 'medicao.json'),$json)

Add-Type -AssemblyName System.Drawing
foreach ($filtro in $Filtros) {
    $dir = Join-Path $pasta $filtro
    New-Item -ItemType Directory -Path $dir | Out-Null
    $png = Join-Path $dir 'tela.png'
    $opcoes = @('--sem-launcher','--perfil-grafico','fiel','--quadros',($Quadro+1),
        '--entrada',$roteiroAbsoluto,'--dados',(Join-Path $ff1 'dados'),'--escala-interna',$Escala,
        '--geometria-precisa','--texturas-perspectiva','--sem-limite-fps','--relogio-por-quadro',
        '--capturar-em',$Quadro,'--capturar-tela',$png,'--filtro-video',$filtro)
    if ($Sintetico) { $opcoes = @('--capturar-upscale',$png,$largura,$altura) }
    Push-Location -LiteralPath $dir
    $filtroAnterior = $env:FF1_SONDA_FILTRO
    try {
        if ($Sintetico) { $env:FF1_SONDA_FILTRO = $filtro }
        $sw = [Diagnostics.Stopwatch]::StartNew()
        & $programa @opcoes > 'execucao.log'
        $sw.Stop()
        if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $png)) { throw "Falha no filtro $filtro. Veja $dir." }
        $imagem = [Drawing.Bitmap]::new($png)
        try {
            if ($imagem.Width -ne $largura -or $imagem.Height -ne $altura) {
                throw "Captura real de $($imagem.Width)x$($imagem.Height), esperada $largura x $altura."
            }
            if ($Sintetico) {
                $centro = $imagem.GetPixel([int]($largura * 0.375), [int]($altura / 2))
                if ($centro.R -ne 64 -or $centro.G -ne 64 -or $centro.B -ne 64) {
                    throw "A captura sintética não contém a cor de referência em $filtro."
                }
                '{0} {1} {2}x, cena sintética: {3:N3}s' -f $Resolucao,$filtro,$Escala,$sw.Elapsed.TotalSeconds
            }
            else {
                '{0} {1} {2}x, quadro {3}: {4:N3}s ({5:N1} quadros/s)' -f $Resolucao, $filtro,
                    $Escala, $Quadro, $sw.Elapsed.TotalSeconds, (($Quadro+1) / $sw.Elapsed.TotalSeconds)
            }
        }
        finally { $imagem.Dispose() }
    }
    finally { $env:FF1_SONDA_FILTRO = $filtroAnterior; Pop-Location }
}
