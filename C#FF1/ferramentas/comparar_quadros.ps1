# Comparação de quadros (T8.9): roda o mesmo roteiro com todo o C# do jogo desligado (referência,
# MIPS puro) e ligado, e compara o hash da RAM quadro a quadro.
# Uso (na raiz do repositório):
#   powershell -File "C#FF1\ferramentas\comparar_quadros.ps1" [-Roteiro ARQ] [-Quadros N] [-Ligar "8001...,8002..."]
#   powershell -File "C#FF1\ferramentas\comparar_quadros.ps1" -Lote      (fim de lote: fase1.txt 41400 + reset.txt 29000)
# Sem -Ligar: liga todas as funções C# do jogo. Com -Ligar: liga só as da lista (usado na bisseção).
#
# Desde 2026-11-14 (pedido do usuário):
# - CACHE DA REFERÊNCIA: a execução sem C# não depende do FF1.Game.dll (com --sem-csharp-do-jogo todas as
#   funções do jogo ficam desligadas e o FF1.Game só tem essas funções e Enderecos.cs). Os hashes dela são
#   guardados com uma chave = SHA-256 de: todas as DLL da pasta de saída menos FF1.Game.dll, GAME.EXE,
#   conteúdo do roteiro e quantidade de quadros. Mudou o interpretador/plataforma/roteiro → chave nova →
#   roda de novo. -SemCache força rodar a referência.
# - PARALELO: todas as execuções (referências que faltam e as com C#) rodam ao mesmo tempo, cada uma na sua
#   pasta de trabalho (o ff1.log é gravado na pasta atual).
# - -Lote substitui as três comparações do fim de lote: os 3000 quadros de fase1.txt são o começo dos 41400.
# Desde 2026-11-19 (T11.6, autorizado pelo usuário): o padrão do FF1.App passou a ser o modo nativo; as duas
# execuções passam --modo hibrido explicitamente. O cache da referência não muda (a chave não inclui argumentos).
param([string]$Roteiro = "C#FF1\roteiros\fase1.txt", [int]$Quadros = 3000, [string]$Ligar = "",
      [switch]$Lote, [switch]$SemCache)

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

if ($Lote) {
    $casos = @(
        @{ Roteiro = (Resolve-Path "C#FF1\roteiros\fase1.txt").Path; Quadros = 41400 },
        @{ Roteiro = (Resolve-Path "C#FF1\roteiros\reset.txt").Path; Quadros = 29000 })
} else {
    $casos = @(@{ Roteiro = (Resolve-Path $Roteiro).Path; Quadros = $Quadros })
}

function Sha([byte[]]$bytes) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try { return ([System.BitConverter]::ToString($sha.ComputeHash($bytes))).Replace("-", "") }
    finally { $sha.Dispose() }
}

# parte da chave que vale para todos os casos: binários (menos FF1.Game.dll) e GAME.EXE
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
    $argumentos = @($dll, "--modo", "hibrido", "--sem-janela", "--relogio-por-quadro", "--entrada", $caso.Roteiro,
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
        Write-Host "$($caso.Nome): referência (sem C# do jogo) — rodando"
        $caso.Ref = Iniciar "ref$i" $caso @("--sem-csharp-do-jogo")
        $execucoes += $caso.Ref
    } else {
        Write-Host "$($caso.Nome): referência do cache"
    }
    if ($Ligar -eq "") {
        Write-Host "$($caso.Nome): com C# (todas as funções do jogo) — rodando"
        $caso.Cs = Iniciar "cs$i" $caso @()
    } else {
        Write-Host "$($caso.Nome): com C# (só: $Ligar) — rodando"
        $caso.Cs = Iniciar "cs$i" $caso @("--ligar-somente", $Ligar)
    }
    $execucoes += $caso.Cs
}

foreach ($e in $execucoes) {
    $e.Processo.WaitForExit()
    if ($e.Processo.ExitCode -ne 0) { throw "Execução $($e.Nome) falhou (código $($e.Processo.ExitCode)); veja $($e.Pasta)" }
}

$diferente = $false
foreach ($caso in $casos) {
    if ($caso.Ref) { Copy-Item $caso.Ref.Hash $caso.Cache -Force }
    $a = [System.IO.File]::ReadAllLines($caso.Cache)
    $b = [System.IO.File]::ReadAllLines($caso.Cs.Hash)
    $n = [Math]::Min($a.Length, $b.Length)
    $achou = $false
    for ($k = 0; $k -lt $n; $k++) {
        if ($a[$k] -ne $b[$k]) {
            $quadro = ($a[$k] -split "`t")[0]
            Write-Host "$($caso.Nome): DIFERENTE no quadro $quadro"
            Write-Host "  referência: $($a[$k])"
            Write-Host "  com C#:     $($b[$k])"
            $achou = $true
            break
        }
    }
    if (-not $achou -and $a.Length -ne $b.Length) {
        Write-Host "$($caso.Nome): DIFERENTE: quantidade de quadros (referência $($a.Length), com C# $($b.Length))"
        $achou = $true
    }
    if ($achou) { $diferente = $true } else { Write-Host "$($caso.Nome): IGUAIS ($n quadros)" }
}
if ($diferente) { exit 1 }
exit 0
