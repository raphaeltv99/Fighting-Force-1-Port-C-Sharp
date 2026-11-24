# Lista triângulos candidatos de uv.txt, na ordem inversa do desenho.
param(
    [Parameter(Mandatory = $true)][string]$Rastro,
    [Parameter(Mandatory = $true)][int]$Quadro,
    [Parameter(Mandatory = $true)][string[]]$Pontos,
    [ValidateRange(1, 8)][int]$Escala = 2,
    [int]$OrigemX = 0,
    [int]$OrigemY = 0
)

$ErrorActionPreference = 'Stop'
function Ler-Vertices([string]$texto) {
    foreach ($vertice in $texto.Split('|')) {
        $coords = $vertice.Split(',')
        [pscustomobject]@{
            X = [double]::Parse($coords[0], [Globalization.CultureInfo]::InvariantCulture)
            Y = [double]::Parse($coords[1], [Globalization.CultureInfo]::InvariantCulture)
        }
    }
}

function Lado($a, $b, [double]$x, [double]$y) {
    return ($b.X - $a.X) * ($y - $a.Y) - ($b.Y - $a.Y) * ($x - $a.X)
}

$padrao = '^q=(?<q>\d+) pac=(?<pac>[0-9A-F]+) tp=(?<tp>\d+) clut=(?<clut>\S+) 3d=(?<tresD>\S+) semi=(?<semi>\S+) janela=(?<janela>\S+) area=(?<area>\S+) xy=(?<xy>\S+) uv=(?<uv>\S+)$'
$triangulos = @(Get-Content -LiteralPath $Rastro -Encoding UTF8 | ForEach-Object {
    if ($_ -match $padrao -and [int]$Matches.q -eq $Quadro - 1) {
        $m = $Matches
        [pscustomobject]@{
            Pacote = $m.pac; Texpage = [int]$m.tp; Clut = $m.clut
            TresD = $m.tresD -eq 'True'; Semi = $m.semi -eq 'True'; Janela = $m.janela
            Area = [int[]]$m.area.Split(','); XY = @(Ler-Vertices $m.xy); UV = @(Ler-Vertices $m.uv)
        }
    }
})
if ($triangulos.Count -eq 0) { throw "Nenhum triangulo no desenho que precede o quadro $Quadro." }

foreach ($ponto in $Pontos) {
    if ($ponto -notmatch '^[0-9]{1,5},[0-9]{1,5}$') { throw "Ponto invalido '$ponto'. Use x,y." }
    $coords = [int[]]$ponto.Split(',')
    $x = $OrigemX + ($coords[0] + 0.5) / $Escala
    $y = $OrigemY + ($coords[1] + 0.5) / $Escala
    for ($i = $triangulos.Count - 1; $i -ge 0; $i--) {
        $t = $triangulos[$i]
        if ($x -lt $t.Area[0] -or $x -ge $t.Area[2] + 1 -or $y -lt $t.Area[1] -or $y -ge $t.Area[3] + 1) { continue }
        $a, $b, $c = $t.XY
        if ((Lado $a $b $c.X $c.Y) -eq 0) { continue }
        $lados = @((Lado $a $b $x $y), (Lado $b $c $x $y), (Lado $c $a $x $y))
        if (($lados | Where-Object { $_ -lt 0 }) -and ($lados | Where-Object { $_ -gt 0 })) { continue }
        $u = $t.UV.X | Sort-Object
        $v = $t.UV.Y | Sort-Object
        [pscustomobject]@{
            Ponto = $ponto; Pacote = $t.Pacote; Texpage = $t.Texpage; Clut = $t.Clut
            TresD = $t.TresD; Semi = $t.Semi; Janela = $t.Janela
            Recorte = '{0},{1},{2},{3}' -f $u[0], $v[0], $u[2], $v[2]
        }
    }
}
