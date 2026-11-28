# Gera materiais procedurais próprios para o pacote experimental da T15.4.
param([Parameter(Mandatory = $true)][string]$Saida)

$ErrorActionPreference = 'Stop'
$saidaCompleta = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Saida)
if (Test-Path -LiteralPath $saidaCompleta) { throw 'Escolha uma pasta nova para o pacote.' }
$raiz = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
if ($saidaCompleta.Equals($raiz, [StringComparison]::OrdinalIgnoreCase) -or
    $saidaCompleta.StartsWith($raiz + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Gere o pacote em uma pasta fora da coleção.'
}

Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Path $saidaCompleta | Out-Null

$carro = '4c75ec03c3c2f7669b99aec81909305dc7b9d072437ba89ae06693b2e57b5aaf'
$dados = @(
    ,@('terreno', '365c8d26eaa14d555473dad822d021e024898210fda117a0e47f4f5b8ba5d7f7',
        140, 0, 497, 160, 160, 191, 191, 64, 62, 52, 'grao')
    ,@('parede', '470cf4bd8df64bb0e8a3c5825be684c9acebb93ae9b5a367fbfb1d90eb4befea',
        254, 0, 500, 64, 0, 95, 31, 119, 108, 89, 'grao')
    ,@('carro-1', $carro, 254, 0, 501, 32, 72, 63, 103, 96, 111, 130, 'metal')
    ,@('carro-2', $carro, 254, 0, 501, 96, 80, 127, 111, 157, 171, 186, 'metal')
    ,@('carro-3', $carro, 254, 0, 501, 152, 72, 183, 103, 63, 91, 143, 'metal')
    ,@('carro-4', $carro, 254, 0, 501, 224, 72, 255, 103, 62, 73, 91, 'metal')
    ,@('personagem', '3ff43821c601d89c5b8db22ebdc587256a54d8f36dfe8c94c6be85ea253b1b82',
        120, 192, 294, 96, 32, 111, 47, 121, 126, 123, 'trama')
    ,@('efeito', '13a63c08f39ef1b6be8418e2af89d8b576b0fd26f1d79f73c4cd6c40f20160b6',
        75, 64, 257, 192, 128, 223, 159, 28, 25, 29, 'sombra')
)

function Canal([double]$valor) { return [int][Math]::Max(0, [Math]::Min(255, [Math]::Round($valor))) }
$entradas = foreach ($d in $dados) {
    $nome, $hash, $pagina, $cx, $cy, $u0, $v0, $u1, $v1, $r, $g, $b, $padrao = $d
    $largura = ($u1 - $u0 + 1) * 4
    $altura = ($v1 - $v0 + 1) * 4
    $arquivo = $nome + '.png'
    $aleatorio = [Random]::new(154)
    $bmp = [Drawing.Bitmap]::new($largura, $altura, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
    try {
        for ($y = 0; $y -lt $altura; $y++) {
            for ($x = 0; $x -lt $largura; $x++) {
                $delta = switch ($padrao) {
                    'grao' { $aleatorio.Next(-16, 17) }
                    'metal' { [Math]::Sin(2 * [Math]::PI * $y / $altura) * 18 + $aleatorio.Next(-3, 4) }
                    'trama' { 11 * [Math]::Cos([Math]::PI * $x / 2) * [Math]::Cos([Math]::PI * $y / 2) }
                    'sombra' { 11 * [Math]::Sin([Math]::PI * $x / $largura) * [Math]::Sin([Math]::PI * $y / $altura) }
                }
                $bordaX = [Math]::Min($x, $largura - 1 - $x)
                $bordaY = [Math]::Min($y, $altura - 1 - $y)
                $borda = [Math]::Min($bordaX, $bordaY)
                $rampa = [Math]::Min(1, [Math]::Max(0, $borda - 3) / ([Math]::Min($largura, $altura) / 4))
                $alfa = Canal (64 * $rampa * $rampa * (3 - 2 * $rampa))
                $bmp.SetPixel($x, $y, [Drawing.Color]::FromArgb($alfa, (Canal ($r + $delta)),
                    (Canal ($g + $delta)), (Canal ($b + $delta))))
            }
        }
        $bmp.Save((Join-Path $saidaCompleta $arquivo), [Drawing.Imaging.ImageFormat]::Png)
    }
    finally { $bmp.Dispose() }
    [ordered]@{
        hash = $hash; texpage = $pagina; clutX = $cx; clutY = $cy
        recorte = @{ u0 = $u0; v0 = $v0; u1 = $u1; v1 = $v1 }
        arquivo = $arquivo; largura = $largura; altura = $altura; material = $nome
        autor = 'Codex'; licenca = 'CC0-1.0'; origem = 'Material procedural próprio de demonstração'
        modo = 'detalhe'
    }
}
[IO.File]::WriteAllText((Join-Path $saidaCompleta 'recortes.json'), (ConvertTo-Json -Depth 4 -InputObject @($entradas)))
Write-Host "$($entradas.Count) texturas geradas em $saidaCompleta."
