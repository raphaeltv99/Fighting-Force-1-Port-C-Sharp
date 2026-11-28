# Reusa a sonda GP0 para rastrear a parede, a viatura e a pose do piloto.
param(
    [ValidateRange(1,2147483640)][int]$Quadro = 3998
)

$ErrorActionPreference = 'Stop'
$ff1 = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$arquivo = Join-Path $PSScriptRoot 'rastrear_sombras_fase15.ps1'
$codigo = [IO.File]::ReadAllText($arquivo).Replace([Environment]::NewLine,[string][char]10)
$sonda = Join-Path ([IO.Path]::GetTempPath()) ('ff1-rastrear-malha-' + [guid]::NewGuid().ToString('N') + '.ps1')

function Inserir-Trecho([string]$antes, [string]$depois) {
    if ([regex]::Matches($script:codigo,[regex]::Escape($antes)).Count -ne 1) { throw "Âncora alterada em $arquivo." }
    $script:codigo = $script:codigo.Replace($antes,$depois)
}

$raiz = ($codigo -split '\n' | Where-Object { $_.StartsWith('$ff1 =') })
if ($raiz.Count -ne 1) { throw 'Raiz da sonda não encontrada.' }
Inserir-Trecho $raiz ('$ff1 = ' + "'" + $ff1.Replace("'","''") + "'")
Inserir-Trecho '        if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Sombra))' @'
        if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Tabela + 4u * 0x266))
            tipo = "poste";
        else if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Tabela + 4u * 0x3C))
            tipo = "parede";
        else if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Tabela + 4u * 0x53))
            tipo = "viatura";
        else if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Tabela + 4u * 0x6C))
            tipo = "carroceria";
        else if (rotina == 0x80010B18 && modelo != 0 && modelo == Mem.U32(Sombra))
'@
Inserir-Trecho '        VoltaMips = Cpu.R[Cpu.RA];' @'
        VoltaMips = Cpu.R[Cpu.RA];
        Log.Info($"ORIGEM_CHAMADA {Quadro},{atual.Tipo},{VoltaMips:X8}");
'@
Inserir-Trecho '        return new Registro(tipo, inicio);' @'
        if (tipo == "jogador")
            Log.Info($"SONDA_POSE {Quadro},{Convert.ToHexString(SHA256.HashData(Enumerable.Range(0, 120).Select(i => Mem.U8(pose + 0xD8 + (uint)i)).ToArray()))}");
        return new Registro(tipo, inicio);
'@

[IO.File]::WriteAllText($sonda,$codigo,[Text.UTF8Encoding]::new($true))
& $sonda -Quadro $Quadro
