# descompilar.ps1 — Gera o código C de referência do GAME.EXE (e opcionalmente FF.EXE) com o Ghidra.
#
# Uso (PowerShell, a partir de qualquer pasta):
#   powershell -ExecutionPolicy Bypass -File "D:\Games\Fighting Force Collection\C#FF1\ferramentas\descompilar.ps1"
#   powershell -ExecutionPolicy Bypass -File "...\descompilar.ps1" -Alvo FF
#
# Pré-requisito: fase 1 concluída (C#FF1\dados\elf\GAME.elf existe).
# Leva de 2 a 6 minutos. Saída: C#FF1\referencia\GAME\ (um .c por função + _INDEX.tsv)
param(
    [ValidateSet("GAME", "FF")] [string] $Alvo = "GAME",
    [string] $Ghidra = "C:\Tools\ghidra_12.1.4_PUBLIC"
)
$ErrorActionPreference = "Stop"
$raiz = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$ff1 = Join-Path $raiz "C#FF1"
$elf = Join-Path $ff1 "dados\elf\$Alvo.elf"
$saida = Join-Path $ff1 "referencia\$Alvo"
# O Ghidra NÃO aceita "#" no caminho do projeto (C#FF1 tem "#"), por isso o projeto fica no TEMP.
$projeto = Join-Path $env:TEMP "ff1_ghidra_projeto"
$log = Join-Path $ff1 "referencia\ghidra_$Alvo.log"
$headless = Join-Path $Ghidra "support\analyzeHeadless.bat"

if (-not (Test-Path $elf)) { throw "Não achei $elf. Rode a fase 1 (extrair_disco.py) primeiro." }
if (-not (Test-Path $headless)) { throw "Não achei o Ghidra em $Ghidra. Passe -Ghidra <pasta>." }

if ($Alvo -eq "GAME") {
    $gp = "8008D48C"
    $simbolos = @((Join-Path $raiz "game\ff1_v3\GAME.EXE.hle"), (Join-Path $PSScriptRoot "simbolos_jogo.txt"))
} else {
    $gp = "800302F0"
    $simbolos = @((Join-Path $raiz "game\ff1_v3\FF.EXE.hle"))
}

# Apaga só o conteúdo (apagar a pasta falha se algum terminal estiver aberto dentro dela).
if (Test-Path $saida) { Get-ChildItem $saida | Remove-Item -Recurse -Force }
New-Item -ItemType Directory -Force $projeto | Out-Null

Write-Host "Rodando Ghidra headless para $Alvo (gp=0x$gp). Isto leva alguns minutos..."
$argumentos = @($projeto, "FF1_$Alvo", "-import", $elf, "-overwrite",
    "-scriptPath", (Join-Path $PSScriptRoot "ghidra"),
    "-preScript", "SetGP.java", $gp,
    "-postScript", "ExportFF1.java", $saida) + $simbolos
& $headless @argumentos *> $log

$linhas = Get-Content $log
$linhas | Select-String -Pattern "GP SET|SIMBOLOS|SEM FUNCAO|FALHA NA LINHA|EXPORTED|Import succeeded" | ForEach-Object { Write-Host $_.Line }

$indice = Join-Path $saida "_INDEX.tsv"
if (-not (Test-Path $indice)) { throw "FALHOU: $indice não foi criado. Veja o log: $log" }
$n = (Get-Content $indice).Count - 1
Write-Host ""
Write-Host "Funções exportadas: $n  (GAME esperado: 1250)"
Write-Host "Saída: $saida"
Write-Host "Log completo: $log"
