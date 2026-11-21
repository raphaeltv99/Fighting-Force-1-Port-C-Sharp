# T13.5 — Gera o pacote do jogador: Windows x64 com o .NET embutido (não precisa instalar nada).
# Uso (PowerShell 5.1):  powershell -ExecutionPolicy Bypass -File "C#FF1\distribuicao\gerar_pacote.ps1"
# Saída: C#FF1\distribuicao\saida\FightingForce1-PC-win-x64\ e FightingForce1-PC-win-x64.zip (fora do Git).
# O pacote é recusado se qualquer arquivo do jogo entrar nele (extensão de arquivo de disco, nome conhecido ou
# MD5 igual a um arquivo do CD listado em C#FF1\dados\MANIFESTO.tsv).
# -ApenasConferir: não publica; só confere a pasta já gerada (usado para testar a própria conferência).
param([string]$Saida = "", [switch]$ApenasConferir)
$ErrorActionPreference = "Stop"

$raiz = Split-Path -Parent $PSScriptRoot                      # C#FF1
$projeto = Join-Path $raiz "src\FF1.App\FF1.App.csproj"
if (-not $Saida) { $Saida = Join-Path $PSScriptRoot "saida" }
$nome = "FightingForce1-PC-win-x64"
$pasta = Join-Path $Saida $nome
$zip = Join-Path $Saida "$nome.zip"

if (-not $ApenasConferir) {
if (Test-Path $pasta) { Remove-Item $pasta -Recurse -Force }
if (Test-Path $zip) { Remove-Item $zip -Force }
New-Item -ItemType Directory -Force $Saida | Out-Null

Write-Host "Publicando (Release, win-x64, .NET embutido)..."
dotnet publish $projeto -c Release -r win-x64 --self-contained true -p:DebugType=none -p:DebugSymbols=false -o $pasta --nologo -v q
if ($LASTEXITCODE -ne 0) { throw "dotnet publish falhou (código $LASTEXITCODE)." }

Copy-Item (Join-Path $PSScriptRoot "LEIA-ME_JOGADOR.txt") (Join-Path $pasta "LEIA-ME.txt")
$versao = (git -C $raiz rev-parse --short HEAD 2>$null)
$sujo = (git -C $raiz status --porcelain --untracked-files=no 2>$null)
if ($sujo) { $versao = "$versao (com alterações locais)" }
Set-Content -Path (Join-Path $pasta "VERSAO.txt") -Encoding UTF8 -Value @(
    "Fighting Force 1 - porte para PC em C#",
    "Versão do código: $versao",
    "Gerado em: $(Get-Date -Format 'yyyy-MM-dd HH:mm')",
    "Requer a imagem do disco do próprio jogador: Fighting Force (EUA, SLUS-00433), .cue/.bin.")
}

# ------------------------------------------------------------------ nada do jogo no pacote
Write-Host "Conferindo que nenhum arquivo do jogo entrou no pacote..."
$extensoesProibidas = @(".bin", ".cue", ".raw", ".iso", ".img", ".ccd", ".sub", ".chd", ".pbp", ".ecm",
    ".wad", ".mvs", ".int", ".dem", ".fmv", ".str", ".xa", ".vag", ".vh", ".vb", ".tim", ".key", ".cd", ".c")
$nomesProibidos = @("GAME.EXE", "SLUS_004.33", "SYSTEM.CNF", "FF.EXE", "MAIN.EXE", "PSX.EXE", "LAUNCH.EXE", "data.key")
$md5Jogo = New-Object 'System.Collections.Generic.HashSet[string]'
[void]$md5Jogo.Add("710d16162394c279cc45496a09bf8523")      # GAME.EXE (01_FATOS_VERIFICADOS.md)
$manifesto = Join-Path $raiz "dados\MANIFESTO.tsv"
if (Test-Path $manifesto) {
    Get-Content $manifesto | Select-Object -Skip 1 | ForEach-Object { $c = $_ -split "`t"; if ($c.Length -ge 4) { [void]$md5Jogo.Add($c[3].ToLowerInvariant()) } }
} else {
    Write-Warning "Sem C#FF1\dados\MANIFESTO.tsv: a conferência por MD5 usa só o GAME.EXE."
}
$md5 = [System.Security.Cryptography.MD5]::Create()
$problemas = @()
$arquivos = Get-ChildItem $pasta -Recurse -File
foreach ($a in $arquivos) {
    $relativo = $a.FullName.Substring($pasta.Length + 1)
    if ($extensoesProibidas -contains $a.Extension.ToLowerInvariant()) { $problemas += "extensão de arquivo do jogo: $relativo" }
    if ($nomesProibidos -contains $a.Name) { $problemas += "nome de arquivo do jogo: $relativo" }
    if ($relativo -match "(^|\\)(dados|referencia|iso|audio)(\\|$)") { $problemas += "pasta de dados do jogo: $relativo" }
    $fluxo = [System.IO.File]::OpenRead($a.FullName)
    try { $h = ([System.BitConverter]::ToString($md5.ComputeHash($fluxo)) -replace "-", "").ToLowerInvariant() } finally { $fluxo.Dispose() }
    if ($md5Jogo.Contains($h)) { $problemas += "conteúdo igual a um arquivo do CD (MD5 $h): $relativo" }
}
if ($problemas.Count -gt 0) {
    $problemas | ForEach-Object { Write-Host "  PROIBIDO: $_" -ForegroundColor Red }
    throw "O pacote tem arquivos do jogo. Nada foi compactado."
}
Write-Host "  OK: $($arquivos.Count) arquivos conferidos ($($md5Jogo.Count) MD5 do jogo comparados), nenhum do jogo."
if ($ApenasConferir) { return }

foreach ($necessario in @("FF1.App.exe", "raylib.dll", "hostfxr.dll", "coreclr.dll", "Assets\launcher-fundo.png", "LEIA-ME.txt")) {
    if (-not (Test-Path (Join-Path $pasta $necessario))) { throw "Falta no pacote: $necessario" }
}

Compress-Archive -Path (Join-Path $pasta "*") -DestinationPath $zip -CompressionLevel Optimal
$tamanhoPasta = ($arquivos | Measure-Object Length -Sum).Sum + (Get-Item (Join-Path $pasta "LEIA-ME.txt")).Length
Write-Host ("Pacote pronto: {0}" -f $zip)
Write-Host ("  pasta: {0:N1} MB em {1} arquivos; zip: {2:N1} MB" -f ($tamanhoPasta / 1MB), $arquivos.Count, ((Get-Item $zip).Length / 1MB))
