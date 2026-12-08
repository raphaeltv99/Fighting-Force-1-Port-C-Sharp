# T14.3 (protocolo 2 desde a fase 18) — Testa um servidor de salas do FF1 (local ou publicado): cria uma sala, entra com outro cliente e confere o pareamento e o repasse.
#   powershell -ExecutionPolicy Bypass -File testar_sala.ps1 -Url wss://ff1.raphaeldev.tech/sala
param([string]$Url = "ws://127.0.0.1:18080/sala")
$ErrorActionPreference = "Stop"

function Conectar() {
    $ws = New-Object System.Net.WebSockets.ClientWebSocket
    $ws.ConnectAsync([Uri]$Url, [Threading.CancellationToken]::None).Wait()
    return $ws
}
function Enviar($ws, [string]$json) {
    $b = [Text.Encoding]::UTF8.GetBytes($json)
    $ws.SendAsync([ArraySegment[byte]]::new($b), [Net.WebSockets.WebSocketMessageType]::Text, $true, [Threading.CancellationToken]::None).Wait()
}
function Receber($ws) {
    $buf = New-Object byte[] 8192
    $r = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), [Threading.CancellationToken]::None)
    if (-not $r.Wait(5000)) { return "(nada em 5 s)" }
    return [Text.Encoding]::UTF8.GetString($buf, 0, $r.Result.Count)
}

$id = '{"protocolo":2,"programa":"teste","jogo":"AA11"}'
$a = Conectar; $b = Conectar
# Fase 18: a sala nasce de uma campanha. Cada execução cria uma campanha nova (o código fica reservado no servidor).
Enviar $a "{`"tipo`":`"abrirCampanha`",`"codigo`":null,`"identidade`":$id}"
$campanha = Receber $a; "A recebeu: $campanha"
$codigo = ($campanha | ConvertFrom-Json).codigo
Enviar $a "{`"tipo`":`"criar`",`"modo`":`"classico`",`"identidade`":$id,`"codigo`":`"$codigo`"}"
"A recebeu: $(Receber $a)"
Enviar $b "{`"tipo`":`"entrar`",`"codigo`":`"$codigo`",`"identidade`":$id}"
"A recebeu: $(Receber $a)"
"B recebeu: $(Receber $b)"
Enviar $a '{"tipo":"entradas","inicio":4,"botoes":[1,2,3],"recebido":3}'
"B recebeu: $(Receber $b)"
