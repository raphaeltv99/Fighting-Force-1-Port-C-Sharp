# Cena de referência do pacote HD. Rode depois de compilar a solução em Release.
param(
    [Parameter(Mandatory = $true)][string]$PacoteHd,
    [ValidateSet('gpu','gpu-base','cpu','cpu-base','largo','largo-base')]
    [string[]]$Modos = @('gpu-base','gpu','cpu-base','cpu','largo-base','largo'),
    [ValidateRange(1, 2147483597)][int]$Quadro = 4000,
    [ValidateRange(2, 8)][int]$Escala = 2,
    [switch]$Estado
)

$ErrorActionPreference = 'Stop'
if ($Escala -gt 4 -and ($Modos -like 'cpu*')) { throw 'O renderizador CPU aceita escala interna até 4×.' }
$pacote = (Resolve-Path -LiteralPath $PacoteHd).Path
$raiz = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$roteiro = Join-Path $raiz 'roteiros\auditoria_grafica.txt'
$dados = Join-Path $raiz 'dados'
$bin = Join-Path $raiz 'src\FF1.App\bin\Release\net8.0'
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-testar-piloto-hd-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $pasta | Out-Null
$copia = Join-Path $pasta 'bin'
Copy-Item -LiteralPath $bin -Destination $copia -Recurse
$programa = Join-Path $copia 'FF1.App.exe'
Write-Host "Resultados: $pasta"

foreach ($modo in $Modos) {
    $dir = Join-Path $pasta $modo
    New-Item -ItemType Directory -Path $dir | Out-Null
    $quantidadeQuadros = if ($Estado) { $Quadro + 50 } else { $Quadro + 1 }
    $opcoes = @('--sem-launcher','--perfil-grafico','fiel','--quadros',$quantidadeQuadros,
        '--entrada',$roteiro,'--dados',$dados,'--escala-interna',$Escala,'--geometria-precisa',
        '--texturas-perspectiva','--sem-limite-fps','--relogio-por-quadro','--capturar-em',$Quadro)
    if ($modo -notlike '*-base') { $opcoes += @('--texturas-hd',$pacote) }
    if ($modo -like 'cpu*') { $opcoes += '--renderizador-cpu' }
    $png = Join-Path $dir 'captura.png'
    if ($modo -like 'largo*') { $opcoes += @('--widescreen','--capturar-tela',$png) }
    else { $opcoes += @('--capturar-interna',$png) }
    if ($Estado) {
        $opcoes += @('--hash-quadros',(Join-Path $dir 'ram.tsv'),'--salvar-estado',("$Quadro"+':'+(Join-Path $dir 'estado.bin')))
    }
    Push-Location -LiteralPath $dir
    try {
        $tempo = [Diagnostics.Stopwatch]::StartNew()
        & $programa @opcoes > 'execucao.log'
        $tempo.Stop()
        if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $png)) { throw "Falha no modo $modo. Veja $dir\execucao.log." }
        $cargas = @(Select-String -LiteralPath 'ff1.log' -Pattern 'Textura HD carregada' -Encoding UTF8)
        [pscustomobject]@{
            Modo = $modo; Segundos = [Math]::Round($tempo.Elapsed.TotalSeconds,3)
            QuadrosPorSegundo = [Math]::Round($quantidadeQuadros / $tempo.Elapsed.TotalSeconds,1)
            TexturasCarregadas = $cargas.Count; Captura = $png
        } | Format-List
    } finally { Pop-Location }
}

foreach ($modo in 'gpu','cpu','largo') {
    if ($modo -notin $Modos -or "$modo-base" -notin $Modos) { continue }
    $base = Join-Path $pasta "$modo-base\captura.png"
    $com = Join-Path $pasta "$modo\captura.png"
    & $programa --comparar-capturas $base $com (Join-Path $pasta "comparacao-$modo.png")
    if ($LASTEXITCODE -ne 0) { throw "Falha ao comparar as capturas do modo $modo." }
    if ($Estado) {
        foreach ($arquivo in 'ram.tsv','estado.bin') {
            $a = Get-FileHash -LiteralPath (Join-Path $pasta "$modo-base\$arquivo")
            $b = Get-FileHash -LiteralPath (Join-Path $pasta "$modo\$arquivo")
            if ($a.Hash -ne $b.Hash) { throw "O modo $modo apresentou divergência em $arquivo." }
            Write-Host ('{0} {1}: hashes iguais.' -f $modo,$arquivo)
        }
    }
}
