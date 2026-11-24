# Conferência Release da regra 6 da Fase 15 com o perfil FIEL explícito.
$ErrorActionPreference = 'Stop'
$raiz = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$comparador = Join-Path $PSScriptRoot 'comparar_nativo.ps1'
$solucao = Join-Path $raiz 'C#FF1\src\FF1.sln'
$pasta = Join-Path ([IO.Path]::GetTempPath()) ('ff1-validar-fase15-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $pasta | Out-Null
Write-Host "Resultados: $pasta"

dotnet build $solucao -c Release -warnaserror
if ($LASTEXITCODE -ne 0) { throw 'Falha no build Release.' }

$roteiros = [ordered]@{ fase1 = 41400; reset = 29000; demo = 20000 }
$tarefas = @(
    Start-Job -Name 'suíte' -ArgumentList $solucao,$pasta -ScriptBlock {
        param($solucao, $pasta)
        $log = Join-Path $pasta 'testes.log'
        dotnet test $solucao -c Release --no-build *> $log
        $codigo = $LASTEXITCODE
        Get-Content -LiteralPath $log -Tail 6
        [pscustomobject]@{ Verificacao = 'suíte'; Codigo = $codigo }
    }
    foreach ($nome in $roteiros.Keys) {
        Start-Job -Name $nome -ArgumentList $raiz,$comparador,$pasta,$nome,$roteiros[$nome] -ScriptBlock {
            param($raiz, $comparador, $pasta, $nome, $quadros)
            Set-Location -LiteralPath $raiz
            $dir = Join-Path $pasta $nome
            New-Item -ItemType Directory -Path $dir | Out-Null
            $env:TEMP = $dir
            $env:TMP = $dir
            Set-ExecutionPolicy -Scope Process Bypass -Force
            function Start-Process {
                param([string]$FilePath, [string[]]$ArgumentList, [switch]$NoNewWindow,
                    [switch]$PassThru, [string]$WorkingDirectory, [string]$RedirectStandardOutput,
                    [string]$RedirectStandardError)
                $PSBoundParameters.ArgumentList = $ArgumentList + @('"--perfil-grafico"', '"fiel"')
                Microsoft.PowerShell.Management\Start-Process @PSBoundParameters
            }
            $roteiro = Join-Path $raiz ("C#FF1\roteiros\$nome.txt")
            & $comparador -Roteiro $roteiro -Quadros $quadros
            [pscustomobject]@{ Verificacao = $nome; Codigo = $LASTEXITCODE }
        }
    }
)

$falhas = 0
try {
    foreach ($tarefa in $tarefas) {
        Wait-Job $tarefa | Out-Null
        $saida = @(Receive-Job $tarefa -ErrorAction Continue)
        $saida | Write-Output
        $resultado = @($saida | Where-Object { $_.PSObject.Properties['Codigo'] })
        if ($tarefa.State -ne 'Completed' -or $resultado.Count -ne 1 -or $resultado[0].Codigo -ne 0) { $falhas++ }
    }
}
finally { Remove-Job $tarefas -Force }
if ($falhas -ne 0) { throw "$falhas verificações falharam. Consulte $pasta." }
