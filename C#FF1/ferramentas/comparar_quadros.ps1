# Comparação de quadros (T8.9): roda o mesmo roteiro com todo o C# do jogo desligado (referência,
# MIPS puro) e ligado, e compara o hash da RAM quadro a quadro.
# Uso (na raiz do repositório):
#   powershell -File "C#FF1\ferramentas\comparar_quadros.ps1" [-Roteiro ARQ] [-Quadros N] [-Ligar "8001...,8002..."]
# Sem -Ligar: liga todas as funções C# do jogo. Com -Ligar: liga só as da lista (usado na bisseção).
param([string]$Roteiro = "C#FF1\roteiros\fase1.txt", [int]$Quadros = 3000, [string]$Ligar = "")

$ErrorActionPreference = "Stop"
$projeto = Join-Path $PSScriptRoot "..\src\FF1.App"
$roteiroCompleto = (Resolve-Path $Roteiro).Path
$saida = Join-Path ([System.IO.Path]::GetTempPath()) "ff1_comparar_quadros"
New-Item -ItemType Directory -Force $saida | Out-Null
$hRef = Join-Path $saida "h_ref.txt"
$hCs = Join-Path $saida "h_cs.txt"

dotnet build $projeto -c Release --nologo -v q | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Falha na compilação de $projeto" }

function Rodar([string]$arquivoHash, [string[]]$extras) {
    if (Test-Path $arquivoHash) { Remove-Item $arquivoHash -Force }
    $argumentos = @("run", "--project", $projeto, "-c", "Release", "--no-build", "--",
        "--sem-janela", "--relogio-por-quadro", "--entrada", $roteiroCompleto,
        "--quadros", "$Quadros", "--hash-quadros", $arquivoHash) + $extras
    $log = "$arquivoHash.log"
    $processo = Start-Process dotnet -ArgumentList ($argumentos | ForEach-Object { '"' + $_ + '"' }) `
        -NoNewWindow -Wait -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
    if ($processo.ExitCode -ne 0) { throw "Execução falhou (código $($processo.ExitCode)); veja $log" }
}

Write-Host "1) referência (sem C# do jogo)..."
Rodar $hRef @("--sem-csharp-do-jogo")

if ($Ligar -eq "") {
    Write-Host "2) com C# (todas as funções do jogo)..."
    Rodar $hCs @()
} else {
    Write-Host "2) com C# (só: $Ligar)..."
    Rodar $hCs @("--ligar-somente", $Ligar)
}

$a = [System.IO.File]::ReadAllLines($hRef)
$b = [System.IO.File]::ReadAllLines($hCs)
$n = [Math]::Min($a.Length, $b.Length)
for ($i = 0; $i -lt $n; $i++) {
    if ($a[$i] -ne $b[$i]) {
        $quadro = ($a[$i] -split "`t")[0]
        Write-Host "DIFERENTE no quadro $quadro"
        Write-Host "  referência: $($a[$i])"
        Write-Host "  com C#:     $($b[$i])"
        exit 1
    }
}
if ($a.Length -ne $b.Length) {
    Write-Host "DIFERENTE: quantidade de quadros (referência $($a.Length), com C# $($b.Length))"
    exit 1
}
Write-Host "IGUAIS ($n quadros)"
exit 0
