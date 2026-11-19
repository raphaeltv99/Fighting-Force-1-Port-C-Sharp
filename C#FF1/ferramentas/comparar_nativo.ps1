# Comparação de quadros do modo nativo (T11.4): roda o roteiro com a referência MIPS pura
# (--modo hibrido --sem-csharp-do-jogo, idêntica à de comparar_quadros.ps1, inclusive o cache) e com
# --modo nativo, e compara o hash da RAM quadro a quadro. Informa o primeiro quadro divergente.
# Arquivo novo criado pela T11.4; comparar_quadros.ps1 continua inalterado (regra 7).
# Uso (na raiz do repositório):
#   powershell -File "C#FF1\ferramentas\comparar_nativo.ps1" [-Roteiro ARQ] [-Quadros N] [-SemCache]
#   powershell -File "C#FF1\ferramentas\comparar_nativo.ps1" -Quadros "300,3000,20000"
# Quadros marcados FORCADO na referência (VBlank forçado no meio de trabalho longo) não são comparados,
# como no comparador híbrido: não existe ponto equivalente sem o interpretador.
param([string]$Roteiro = "C#FF1\roteiros\fase1.txt", [string]$Quadros = "3000", [switch]$SemCache)

$ErrorActionPreference = "Stop"
$projeto = Join-Path $PSScriptRoot "..\src\FF1.App"
$saida = Join-Path ([System.IO.Path]::GetTempPath()) "ff1_comparar_quadros"
$cache = Join-Path $saida "cache"
New-Item -ItemType Directory -Force $cache | Out-Null

dotnet build $projeto -c Release --nologo -v q | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Falha na compilação de $projeto" }
$bin = (Resolve-Path (Join-Path $projeto "bin\Release\net8.0")).Path
$dll = Join-Path $bin "FF1.App.dll"
$gameExe = (Resolve-Path (Join-Path $PSScriptRoot "..\dados\iso\GAME.EXE")).Path
$roteiroCompleto = (Resolve-Path $Roteiro).Path
$casos = @($Quadros -split "," | ForEach-Object { @{ Roteiro = $roteiroCompleto; Quadros = [int]$_.Trim() } })

function Sha([byte[]]$bytes) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try { return ([System.BitConverter]::ToString($sha.ComputeHash($bytes))).Replace("-", "") }
    finally { $sha.Dispose() }
}

# Mesma chave de cache de comparar_quadros.ps1: binários (menos FF1.Game.dll), GAME.EXE, roteiro, quadros.
$partes = New-Object System.Text.StringBuilder
foreach ($f in (Get-ChildItem $bin -Filter *.dll | Where-Object { $_.Name -ne "FF1.Game.dll" } | Sort-Object Name)) {
    [void]$partes.AppendLine("$($f.Name) $(Sha ([System.IO.File]::ReadAllBytes($f.FullName)))")
}
[void]$partes.AppendLine("GAME.EXE $(Sha ([System.IO.File]::ReadAllBytes($gameExe)))")
$chaveBase = $partes.ToString()

function Iniciar([string]$nome, [hashtable]$caso, [string[]]$extras) {
    $pasta = Join-Path $saida $nome
    if (Test-Path $pasta) { Remove-Item $pasta -Recurse -Force }
    New-Item -ItemType Directory -Force $pasta | Out-Null
    $hash = Join-Path $pasta "hash.txt"
    $argumentos = @($dll, "--sem-janela", "--relogio-por-quadro", "--entrada", $caso.Roteiro,
        "--quadros", "$($caso.Quadros)", "--hash-quadros", $hash) + $extras
    $p = Start-Process dotnet -ArgumentList ($argumentos | ForEach-Object { '"' + $_ + '"' }) -NoNewWindow -PassThru `
        -WorkingDirectory $pasta -RedirectStandardOutput (Join-Path $pasta "saida.log") `
        -RedirectStandardError (Join-Path $pasta "erro.log")
    $null = $p.Handle   # PowerShell 5.1: sem ler o Handle logo, o ExitCode vem vazio no fim
    return @{ Processo = $p; Hash = $hash; Pasta = $pasta; Nome = $nome }
}

$execucoes = @()
$i = 0
foreach ($caso in $casos) {
    $i++
    $nomeRoteiro = [System.IO.Path]::GetFileName($caso.Roteiro)
    $chave = Sha ([System.Text.Encoding]::UTF8.GetBytes($chaveBase + "roteiro " +
        (Sha ([System.IO.File]::ReadAllBytes($caso.Roteiro))) + "`nquadros $($caso.Quadros)`n"))
    $caso.Cache = Join-Path $cache "ref_$chave.txt"
    $caso.Nome = "$nomeRoteiro, $($caso.Quadros) quadros"
    if ($SemCache -or -not (Test-Path $caso.Cache)) {
        Write-Host "$($caso.Nome): referência (MIPS puro) — rodando"
        $caso.Ref = Iniciar "nref$i" $caso @("--modo", "hibrido", "--sem-csharp-do-jogo")
        $execucoes += $caso.Ref
    } else {
        Write-Host "$($caso.Nome): referência do cache"
    }
    Write-Host "$($caso.Nome): modo nativo — rodando"
    $caso.Nat = Iniciar "nat$i" $caso @("--modo", "nativo")
    $execucoes += $caso.Nat
}

foreach ($e in $execucoes) { $e.Processo.WaitForExit() }
$falhou = $false
foreach ($e in $execucoes) {
    if ($e.Processo.ExitCode -ne 0) {
        Write-Host "Execução $($e.Nome) falhou (código $($e.Processo.ExitCode)); veja $($e.Pasta)"
        $falhou = $true
    }
}

$diferente = $false
foreach ($caso in $casos) {
    if ($caso.Ref -and $caso.Ref.Processo.ExitCode -eq 0) { Copy-Item $caso.Ref.Hash $caso.Cache -Force }
    if (-not (Test-Path $caso.Cache) -or -not (Test-Path $caso.Nat.Hash)) { $diferente = $true; continue }
    $a = [System.IO.File]::ReadAllLines($caso.Cache)
    $b = [System.IO.File]::ReadAllLines($caso.Nat.Hash)
    $n = [Math]::Min($a.Length, $b.Length)
    $achou = $false
    $ignorados = 0
    for ($k = 0; $k -lt $n; $k++) {
        if ($a[$k] -eq $b[$k]) { continue }
        if (($a[$k] -split "`t")[1] -eq "FORCADO") { $ignorados++; continue }
        $quadro = ($a[$k] -split "`t")[0]
        Write-Host "$($caso.Nome): DIFERENTE no quadro $quadro"
        Write-Host "  referência: $($a[$k])"
        Write-Host "  nativo:     $($b[$k])"
        $achou = $true
        break
    }
    if (-not $achou -and $a.Length -ne $b.Length) {
        Write-Host "$($caso.Nome): DIFERENTE: quantidade de quadros (referência $($a.Length), nativo $($b.Length))"
        $achou = $true
    }
    if ($achou) { $diferente = $true }
    else { Write-Host "$($caso.Nome): IGUAIS ($n quadros; $ignorados FORCADO na referência não comparados)" }
}
if ($diferente -or $falhou) { exit 1 }
exit 0
