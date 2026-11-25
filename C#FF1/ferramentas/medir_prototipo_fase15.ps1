# Valida e documenta o perfil moderno com configurações isoladas do launcher.
param(
    [ValidateSet('galeria','desempenho','fallback','shaders')][string[]]$Etapas = @('galeria','desempenho','fallback','shaders')
)
$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-t15-integracao-' + [guid]::NewGuid().ToString('N'))
$copia = Join-Path $pasta 'src'
New-Item -ItemType Directory -Path $copia | Out-Null
Write-Host "Resultados: $pasta"

function Inserir-Trecho([string]$arquivo, [string]$antes, [string]$depois) {
    $texto = [IO.File]::ReadAllText($arquivo)
    if ([regex]::Matches($texto,[regex]::Escape($antes)).Count -ne 1) { throw "Âncora alterada em $arquivo." }
    [IO.File]::WriteAllText($arquivo,$texto.Replace($antes,$depois))
}

robocopy (Join-Path $ff1 'src') $copia /E /XD bin obj .vs FF1.Tests FF1.Servidor /XF FF1.sln /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Falha ao copiar as fontes ($LASTEXITCODE)." }

$configCs = Join-Path $copia 'FF1.App\ArmazenamentoConfiguracao.cs'
Inserir-Trecho $configCs 'string raiz = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);' 'string raiz = AppContext.BaseDirectory;'
$boot = Join-Path $copia 'FF1.App\Boot.cs'
$nl = [Environment]::NewLine
$init = '        ArgumentNullException.ThrowIfNull(o);'
Inserir-Trecho $boot $init ($init + $nl + '        var sondaTempo = System.Diagnostics.Stopwatch.StartNew();')
$ancora = '                if (o.CapturarTela != null && Plataforma.Quadros == o.CapturarNoQuadro)'
$sonda = @(
    '                if (Plataforma.Quadros == 1)',
    '                    Log.Info($"T15_INICIO_MS {sondaTempo.ElapsedMilliseconds}");',
    '                if (Environment.GetEnvironmentVariable("FF1_SONDA_GALERIA") == "1"',
    '                    && Plataforma.Quadros is 300 or 1880 or 2400 or 4000 or 4400)',
    '                    janelaReal?.CapturarTela(Path.GetFullPath($"q{Plataforma.Quadros}.png"));',
    $ancora
) -join $nl
Inserir-Trecho $boot $ancora $sonda

$projeto = Join-Path $copia 'FF1.App\FF1.App.csproj'
dotnet build $projeto -c Release -v q -warnaserror
if ($LASTEXITCODE) { throw 'Falha no build da sonda.' }
$bin = Join-Path $copia 'FF1.App\bin\Release\net8.0'
$programa = Join-Path $bin 'FF1.App.exe'
$config = New-Item -ItemType Directory -Path (Join-Path $bin 'FightingForce1')
$pacote = Join-Path $pasta 'pacote'
& (Join-Path $PSScriptRoot 'gerar_piloto_hd.ps1') -Saida $pacote

$roteiro = Join-Path $ff1 'roteiros\auditoria_grafica.txt'
$dados = Join-Path $ff1 'dados'
$linhas = @()
Add-Type -AssemblyName System.Drawing

function Executar([string]$nome, [int]$largura, [int]$altura, [int]$quadros, [string[]]$extras,
    [switch]$Galeria, [switch]$Memoria, [switch]$SalvarQuadro) {
    $dir = New-Item -ItemType Directory -Path (Join-Path $pasta $nome)
    $json = @{ Versao = 4; Video = @{ Modo = 0; Largura = $largura; Altura = $altura; VSync = $false } } | ConvertTo-Json -Depth 3
    [IO.File]::WriteAllText((Join-Path $config.FullName 'configuracao.json'),$json)
    $opcoes = @('--sem-launcher','--quadros',$quadros,'--entrada',$roteiro,'--dados',$dados,
        '--sem-limite-fps','--velocidade-maxima','--relogio-por-quadro') + $extras
    if ($SalvarQuadro) {
        $opcoes += @('--capturar-em',4000,'--capturar-interna',(Join-Path $dir.FullName 'q4000.png'),
            '--hash-quadros',(Join-Path $dir.FullName 'ram.tsv'))
    }
    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.FileName = $programa
    $info.WorkingDirectory = $dir.FullName
    $info.Arguments = ($opcoes | ForEach-Object { '"' + $_ + '"' }) -join ' '
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    if ($Galeria) { $info.EnvironmentVariables['FF1_SONDA_GALERIA'] = '1' }
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $processo = [Diagnostics.Process]::Start($info)
    $stdout = $processo.StandardOutput.ReadToEndAsync()
    $stderr = $processo.StandardError.ReadToEndAsync()
    $dedicada = 0L
    $memoriaPico = 0L
    try {
        while (!$processo.WaitForExit(500)) {
            if (!$Memoria) { continue }
            $processo.Refresh()
            if ($processo.HasExited) { break }
            $memoriaPico = [Math]::Max($memoriaPico, $processo.PeakWorkingSet64)
            $usos = Get-CimInstance 'Win32_PerfFormattedData_GPUPerformanceCounters_GPUProcessMemory' -ErrorAction SilentlyContinue |
                Where-Object Name -like "pid_$($processo.Id)_*"
            $soma = ($usos | Measure-Object -Property DedicatedUsage -Sum).Sum
            if ($null -ne $soma) { $dedicada = [Math]::Max($dedicada, [long]$soma) }
        }
        $processo.WaitForExit()
        $sw.Stop()
        [IO.File]::WriteAllText((Join-Path $dir.FullName 'execucao.log'),$stdout.Result + $stderr.Result)
        if ($processo.ExitCode) { throw "$nome falhou, saída $($processo.ExitCode). Veja $dir." }
        $log = Join-Path $dir.FullName 'ff1.log'
        $primeiro = Select-String -LiteralPath $log -Encoding UTF8 -Pattern 'T15_INICIO_MS (\d+)'
        if ($null -eq $primeiro -or !(Select-String -LiteralPath $log -Encoding UTF8 -SimpleMatch "Fim: $quadros quadros")) {
            throw "$nome não registrou os $quadros quadros. Veja $dir."
        }
        if ($Galeria) {
            $img = [Drawing.Bitmap]::new((Join-Path $dir.FullName 'q4000.png'))
            try {
                if ($img.Width -ne $largura -or $img.Height -ne $altura) { throw "Janela fora da resolução $largura × $altura." }
            } finally { $img.Dispose() }
        }
        $resultado = [pscustomobject]@{
            Cena = $nome; PrimeiroVBlankMs = [int]$primeiro.Matches[0].Groups[1].Value
            Segundos = [Math]::Round($sw.Elapsed.TotalSeconds,3); VBlanksPorSegundo = [Math]::Round($quadros / $sw.Elapsed.TotalSeconds,2)
            PicoMemoriaProcessoMiB = [Math]::Round($memoriaPico / 1MB,1)
            VramDedicadaAmostradaMiB = [Math]::Round($dedicada / 1MB,1)
            TexturasHd = @(Select-String -LiteralPath $log -Encoding UTF8 -SimpleMatch 'Textura HD carregada').Count
        }
        $script:linhas += $resultado
        $resultado | Format-List | Out-Host
    } finally { $processo.Dispose() }
}

$moderno = @('--perfil-grafico','moderno')
$comPacote = $moderno + @('--texturas-hd',$pacote)
if ('galeria' -in $Etapas) {
    $galeria = New-Item -ItemType Directory -Path (Join-Path $pasta 'galeria')
    foreach ($aspecto in @('4por3','16por9')) {
        $largura = if ($aspecto -eq '4por3') { 1440 } else { 1920 }
        $largo = if ($aspecto -eq '16por9') { @('--widescreen') } else { @() }
        Executar "$aspecto-fiel" $largura 1080 4402 @('--perfil-grafico','fiel') -Galeria
        Executar "$aspecto-moderno" $largura 1080 4402 ($comPacote + $largo) -Galeria
        foreach ($q in @(300,1880,2400,4000,4400)) {
            & $programa --comparar-capturas (Join-Path $pasta "$aspecto-fiel\q$q.png") (Join-Path $pasta "$aspecto-moderno\q$q.png") (Join-Path $galeria.FullName "$aspecto-q$q.png") |
                Select-Object -Last 1 | ForEach-Object { "$aspecto q$q $_" } | Tee-Object -FilePath (Join-Path $galeria.FullName 'metricas.txt') -Append
            if ($LASTEXITCODE) { throw "Falha ao comparar $aspecto no quadro $q." }
        }
    }
}
if ('desempenho' -in $Etapas) {
    Executar 'medicao-1080p' 1920 1080 6000 $comPacote -Memoria
    Executar 'medicao-4k' 3840 2160 6000 $comPacote -Memoria
}
if ('fallback' -in $Etapas) {
    $ausente = Join-Path $pasta 'ausente'
    $arquivo = Join-Path $pasta 'ocupado'
    [IO.File]::WriteAllText($arquivo,'arquivo no lugar da pasta HD')
    $invalido = New-Item -ItemType Directory -Path (Join-Path $pasta 'invalido')
    [IO.File]::WriteAllText((Join-Path $invalido.FullName 'recortes.json'),'{ manifesto invalido')
    Executar 'fallback-controle' 1920 1080 4003 $moderno -SalvarQuadro
    foreach ($caso in @('ausente','ocupado','invalido','png-invalido')) {
        $origem = Join-Path $pasta $caso
        if ($caso -eq 'png-invalido') {
            New-Item -ItemType Directory -Path $origem | Out-Null
            Copy-Item -LiteralPath (Join-Path $pacote 'recortes.json') -Destination $origem
            foreach ($png in (Get-ChildItem -LiteralPath $pacote -Filter '*.png')) {
                [IO.File]::WriteAllText((Join-Path $origem $png.Name),'PNG invalido')
            }
        }
        Executar "fallback-$caso" 1920 1080 4003 ($moderno + @('--texturas-hd',$origem)) -SalvarQuadro
        foreach ($f in @('q4000.png','ram.tsv')) {
            $a = (Get-FileHash -LiteralPath (Join-Path $pasta "fallback-controle\$f")).Hash
            $b = (Get-FileHash -LiteralPath (Join-Path $pasta "fallback-$caso\$f")).Hash
            if ($a -ne $b) { throw "Fallback $caso divergiu em $f." }
        }
        "Fallback $caso com imagem e RAM iguais."
    }
    if (Test-Path -LiteralPath $ausente) { throw 'O leitor de texturas criou a pasta ausente.' }

}
if ('shaders' -in $Etapas) {
    $perfilShader = $moderno + @('--escala-interna',2)
    Executar 'shader-controle-cpu' 1920 1080 4003 ($perfilShader + @('--renderizador-cpu','--filtro-video','bilinear')) -SalvarQuadro
    Inserir-Trecho (Join-Path $copia 'FF1.App\JanelaRaylib.Gpu.cs') 'LoadShaderFromMemory(VerticeGpuPs1, FragmentoGpuPs1)' 'LoadShaderFromMemory(VerticeGpuPs1, "#version 330\n erro intencional")'
    Inserir-Trecho (Join-Path $copia 'FF1.App\JanelaRaylib.cs') 'LoadShaderFromMemory(null, fragmento)' 'LoadShaderFromMemory(null, "#version 330\n erro intencional")'
    dotnet build $projeto -c Release -v q -warnaserror
    if ($LASTEXITCODE) { throw 'Falha no build da sonda de shaders.' }
    Executar 'shader-invalido' 1920 1080 4003 $perfilShader -SalvarQuadro
    foreach ($f in @('q4000.png','ram.tsv')) {
        $a = (Get-FileHash -LiteralPath (Join-Path $pasta "shader-controle-cpu\$f")).Hash
        $b = (Get-FileHash -LiteralPath (Join-Path $pasta "shader-invalido\$f")).Hash
        if ($a -ne $b) { throw "Fallback dos shaders divergiu em $f." }
    }
    $log = Join-Path $pasta 'shader-invalido\ff1.log'
    foreach ($palavra in @('desenho ampliado na CPU','bilinear')) {
        if (!(Select-String -LiteralPath $log -Encoding UTF8 -SimpleMatch $palavra)) { throw "Caminho de shader ausente: $palavra." }
    }
    'Shaders inválidos com imagem e RAM iguais ao controle CPU/bilinear.'
}
$linhas | Export-Csv -LiteralPath (Join-Path $pasta 'desempenho.csv') -Encoding UTF8 -NoTypeInformation
