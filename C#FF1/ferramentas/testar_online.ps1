# T14.4 — Teste de ponta a ponta do jogo online, sem janela: sobe o servidor de salas local, roda duas
# instâncias do jogo (cada uma com o roteiro do seu jogador) e confere que o hash da RAM das duas é
# idêntico em todos os quadros. Não usa a internet.
# Uso (na raiz do repositório):
#   powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\testar_online.ps1" [-Quadros 20000] [-Modo classico|modificado]
#   -Servidor wss://ff1.raphaeldev.tech/sala usa o servidor publicado em vez do local.
param([int]$Quadros = 20000, [string]$Modo = "classico", [string]$Servidor = "",
      [string]$RoteiroJogador1 = "C#FF1\roteiros\fase1.txt", [string]$RoteiroJogador2 = "C#FF1\roteiros\online_jogador2.txt")

$ErrorActionPreference = "Stop"
$src = Join-Path $PSScriptRoot "..\src"
$saida = Join-Path ([System.IO.Path]::GetTempPath()) "ff1_testar_online"
if (Test-Path $saida) { Remove-Item $saida -Recurse -Force }
New-Item -ItemType Directory -Force $saida | Out-Null

dotnet build (Join-Path $src "FF1.App") -c Release --nologo -v q | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Falha na compilação do FF1.App" }
$dll = (Resolve-Path (Join-Path $src "FF1.App\bin\Release\net8.0\FF1.App.dll")).Path
$r1 = (Resolve-Path $RoteiroJogador1).Path
$r2 = (Resolve-Path $RoteiroJogador2).Path

$servidorLocal = $null
if ($Servidor -eq "") {
    dotnet build (Join-Path $src "FF1.Servidor") -c Release --nologo -v q | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Falha na compilação do FF1.Servidor" }
    $dllServidor = (Resolve-Path (Join-Path $src "FF1.Servidor\bin\Release\net8.0\FF1.Servidor.dll")).Path
    # Sem janela o jogo roda na velocidade máxima; o limite de mensagens por segundo sobe só aqui.
    $env:Servidor__MensagensPorSegundo = "100000"
    $servidorLocal = Start-Process dotnet -ArgumentList "`"$dllServidor`"", "--urls", "http://127.0.0.1:18080" -NoNewWindow -PassThru `
        -RedirectStandardOutput (Join-Path $saida "servidor.log") -RedirectStandardError (Join-Path $saida "servidor.erro.log")
    $Servidor = "ws://127.0.0.1:18080/sala"
    Start-Sleep -Seconds 3
}

function Iniciar([string]$nome, [string[]]$extras, [string]$roteiro) {
    $pasta = Join-Path $saida $nome
    New-Item -ItemType Directory -Force $pasta | Out-Null
    $argumentos = @($dll, "--sem-janela", "--entrada", $roteiro, "--quadros", "$Quadros",
        "--hash-quadros", (Join-Path $pasta "hash.txt"), "--online-servidor", $Servidor) + $extras
    $p = Start-Process dotnet -ArgumentList ($argumentos | ForEach-Object { '"' + $_ + '"' }) -NoNewWindow -PassThru `
        -WorkingDirectory $pasta -RedirectStandardOutput (Join-Path $pasta "saida.log") -RedirectStandardError (Join-Path $pasta "erro.log")
    $null = $p.Handle
    return $p
}

try {
    $arquivoCodigo = Join-Path $saida "codigo.txt"
    $a = Iniciar "jogador1" @("--online-criar", $Modo, "--online-codigo-arquivo", $arquivoCodigo) $r1
    for ($i = 0; $i -lt 300 -and -not (Test-Path $arquivoCodigo); $i++) { Start-Sleep -Milliseconds 100 }
    if (-not (Test-Path $arquivoCodigo)) { throw "O jogador 1 não criou a sala. Veja $saida\jogador1\saida.log" }
    $codigo = (Get-Content $arquivoCodigo -Raw).Trim()
    "Sala $codigo ($Modo) em $Servidor; $Quadros quadros..."
    $b = Iniciar "jogador2" @("--online-entrar", $codigo) $r2
    $a.WaitForExit(); $b.WaitForExit()
    "Jogador 1 saiu com $($a.ExitCode); jogador 2 com $($b.ExitCode)."

    $h1 = Get-Content (Join-Path $saida "jogador1\hash.txt")
    $h2 = Get-Content (Join-Path $saida "jogador2\hash.txt")
    $n = [Math]::Min($h1.Count, $h2.Count)
    $comparados = 0
    for ($i = 0; $i -lt $n; $i++) {
        if ($h1[$i] -match "FORCADO" -or $h2[$i] -match "FORCADO") { continue }
        if ($h1[$i] -ne $h2[$i]) { throw "DIFERENTE no quadro: jogador 1 '$($h1[$i])', jogador 2 '$($h2[$i])'" }
        $comparados++
    }
    if ($h1.Count -lt $Quadros -or $h2.Count -lt $Quadros) {
        throw "Faltaram quadros: jogador 1 $($h1.Count), jogador 2 $($h2.Count) de $Quadros. Veja os logs em $saida."
    }
    "IGUAIS: $comparados quadros comparados (registros em $saida)."
}
finally {
    if ($servidorLocal -ne $null -and -not $servidorLocal.HasExited) { Stop-Process -Id $servidorLocal.Id -Force }
}
