# Servidor do jogo online

Servidor de salas do modo online do porte de Fighting Force 1. Ele junta dois jogadores numa **sala**
identificada por um código, repassa os botões de um para o outro, confere se os dois jogos continuam iguais e
guarda os saves de cada sala (as **campanhas**).

**Já existe um servidor pronto e no ar em `https://ff1.raphaeldev.tech`** (WebSocket em
`wss://ff1.raphaeldev.tech/sala`), e o jogo já vem apontando para ele. Este documento é para quem quer entender o
servidor, rodá-lo localmente ou publicar um próprio.

- ASP.NET Core (.NET 8), Kestrel em HTTP simples na porta 8080. O TLS fica no proxy (Coolify/Traefik).
- O código fica em [`C#FF1/src/FF1.Servidor`](../C%23FF1/src/FF1.Servidor) e só depende de
  [`FF1.Rede`](../C%23FF1/src/FF1.Rede), a biblioteca do protocolo que o jogo também usa. **Nada do jogo entra no
  servidor**: ele só vê códigos de sala, botões, hashes de 32 bits da RAM, a identidade da versão e os arquivos de
  save do cartão de memória.
- Salas e partidas em andamento ficam em memória. Campanhas, saves e o histórico de partidas ficam numa pasta de
  dados (`/data` no contêiner).

Visão geral do online e do determinismo em [`C#FF1/README.md`](../C%23FF1/README.md#jogo-online); planos completos
em [`FASE_14_ONLINE.md`](../C%23FF1/docs/fases/FASE_14_ONLINE.md) e
[`FASE_18_VERSAO_DEFINITIVA.md`](../C%23FF1/docs/fases/FASE_18_VERSAO_DEFINITIVA.md).

## Como funciona uma partida

1. Quem cria conecta em `/sala` e manda `abrirCampanha`: sem código, o servidor gera uma campanha nova; com
   código, abre a existente. A resposta `campanha` traz o código (8 caracteres, sem `0`, `O`, `1`, `I`, `L`,
   mostrado como `K7P2-XM4Q`), a lista de saves e a data em que eles expiram.
2. Ainda na campanha, o cliente pode mandar um save do PC (`enviarSave`) ou baixar um (`baixarSave`).
3. Quem cria manda `criar` com o código e, se quiser, o save inicial. O servidor responde `criada`, com os
   segundos até a sala expirar sem o segundo jogador.
4. Quem entra conecta e manda `entrar` com o mesmo código (minúsculas viram maiúsculas; espaços e hífens são
   ignorados). O servidor confere a identidade contra a do criador (versão do protocolo, versão do programa e
   SHA-256 do `GAME.EXE`).
5. Se bater, os dois recebem `pareado` (jogador 1 e 2, o mesmo atraso de entrada e o cartão inicial, se houver).
6. Durante o jogo, cada lado manda lotes de `entradas` e `hash` da RAM. O servidor repassa as entradas ao outro
   e compara os hashes do mesmo quadro. Quando o jogo salva no cartão, os dois mandam `saveFeito` com o hash do
   cartão e o jogador 1 manda o arquivo; o servidor só guarda se os hashes baterem e responde `saveGuardado`.
7. A sala acaba quando alguém sai ou cai (o outro recebe `erro` `outroSaiu`), quando os hashes divergem
   (`dessincronia`, com o número do quadro) ou quando ninguém entra a tempo (`expirada`).

## Campanhas e dados guardados

- Cada código é a chave de uma campanha e **nunca é reaproveitado**, nem depois de expirar.
- Ficam os **10 saves mais recentes** de cada campanha, cada um com data, fase, número de jogadores e origem
  (gravado na partida ou enviado de um PC).
- Os saves são apagados **6 meses depois da última partida** daquela sala. Uma limpeza roda a cada 24 horas.
- Tentativas de código errado e criação de campanhas são limitadas por IP.
- Nenhum IP é gravado em disco. "Quem jogou", no histórico, é o nome que cada jogador escreveu no launcher.

Na pasta de dados (`Servidor__PastaDados`):

```text
codigos.txt                         todo código já gerado (nunca é apagado)
campanhas/<CODIGO>/campanha.json    datas e lista dos saves
campanhas/<CODIGO>/<id>.sav         o arquivo do save (0x2000 bytes)
partidas.jsonl                      histórico de partidas do painel (apagado depois de 6 meses)
```

## Endpoints

### `GET /saude`

Healthcheck (Docker e Coolify). Resposta:

```json
{ "servico": "ff1-servidor", "versao": "1.0.0+<commit>", "protocolo": 2, "salas": 3, "emJogo": 1, "campanhas": 42 }
```

### `GET /painel`

Painel do administrador, com o visual do launcher: salas abertas agora, histórico de partidas, campanhas e
números. Protegido por senha (autenticação HTTP Basic; o usuário é ignorado) definida em
`Servidor__SenhaPainel`. **Sem senha configurada, o painel não existe** (404). Depois de 10 senhas erradas, o IP
espera 10 minutos. Os dados do painel vêm de `GET /painel-dados` (JSON, mesma senha).

### `/sala` (WebSocket)

Só aceita WebSocket; um GET comum recebe `400` com "Use WebSocket (wss://.../sala).". As mensagens são JSON de
texto com o campo `tipo` (definidas em [`FF1.Rede/Mensagens.cs`](../C%23FF1/src/FF1.Rede/Mensagens.cs)), até
16384 bytes e até 512 quadros por lote.

| Tipo | Sentido | Campos | Quando |
|---|---|---|---|
| `abrirCampanha` | cliente → servidor | `codigo` (ou `null` para uma nova), `identidade` | fora de sala |
| `campanha` | servidor → cliente | `codigo`, `saves[]`, `expiraEm`, `nova`, `salaAberta`, `expirou` | resposta ao `abrirCampanha` |
| `enviarSave` | cliente → servidor | `dados` (base64) | com a campanha aberta |
| `baixarSave` / `saveBaixado` | ida e volta | `save` / `save`, `dados` | com a campanha aberta |
| `criar` | cliente → servidor | `modo`, `identidade`, `codigo`, `save` (opcional) | com a campanha aberta |
| `criada` | servidor → cliente | `codigo`, `modo`, `expiraEm` (segundos) | resposta ao `criar` |
| `entrar` | cliente → servidor | `codigo`, `identidade` | fora de sala |
| `pareado` | servidor → os dois | `jogador`, `atraso`, `modo`, `cartao` | quando o segundo entra |
| `entradas` | cliente → servidor → outro | `inicio`, `botoes[]`, `recebido` | em sala pareada |
| `hash` | cliente → servidor | `quadro`, `valor` | em sala pareada |
| `saveFeito` / `saveGuardado` | cliente → servidor / servidor → os dois | `hash`, `dados` / `save` | quando o jogo salva |
| `ping` / `pong` | ida e volta | `marca` | a qualquer momento |
| `saida` | cliente → servidor | `motivo` | ao sair |
| `erro` | servidor → cliente | `codigo`, `texto` | ver abaixo |

`identidade` é `{"protocolo":2,"programa":"<versão>","jogo":"<SHA-256 do GAME.EXE>","nome":"<opcional>"}`.
Nesta versão só o modo `classico` é aceito; o campo continua no protocolo para o modo modificado voltar.

Códigos de `erro`: `protocolo` (mensagem malformada ou fora de hora), `salaNaoExiste`, `salaCheia`,
`salaOcupada`, `incompativel`, `saveInvalido`, `dessincronia`, `limite`, `expirada`, `outroSaiu`,
`servidorCheio`. O `texto` vem em português, pronto para mostrar ao jogador.

O IP do cliente (para os limites por IP) vem de `X-Forwarded-For`, posto pelo proxy do Coolify. Quando a conexão
chega de um IP do Cloudflare, vale o `CF-Connecting-IP`; vindo de qualquer outro IP, esse cabeçalho é ignorado, para
que ninguém invente um IP conectando direto na VPS (código em `IpCliente.cs`).

## Configuração (variáveis `Servidor__*`)

Todos os valores têm padrão e podem ser trocados por variável de ambiente (o `__` separa a seção, padrão do
ASP.NET Core) ou por `appsettings.json` na seção `Servidor`. Código em
[`ConfiguracaoServidor.cs`](../C%23FF1/src/FF1.Servidor/ConfiguracaoServidor.cs).

| Variável | Padrão | O que controla |
|---|---|---|
| `Servidor__SenhaPainel` | vazio | senha do `/painel`; vazio desliga o painel |
| `Servidor__PastaDados` | `dados` ao lado do programa (`/data` no contêiner) | onde ficam campanhas, saves e histórico |
| `Servidor__MaxSalas` | `500` | salas abertas no servidor inteiro |
| `Servidor__MaxSalasPorIp` | `4` | salas abertas por um mesmo IP |
| `Servidor__MaxConexoesPorIp` | `8` | conexões WebSocket abertas ao mesmo tempo por um mesmo IP (a mais recebe `429`) |
| `Servidor__MensagensPorSegundo` | `240` | mensagens por segundo por conexão |
| `Servidor__AtrasoEntrada` | `4` | atraso de entrada, em quadros de 60 Hz, mandado no `pareado` |
| `Servidor__ExpiracaoSalaSemPar` | `00:10:00` | tempo até uma sala sem o segundo jogador fechar |
| `Servidor__Inatividade` | `00:00:30` | conexão sem nenhuma mensagem cai depois disto |
| `Servidor__VidaSaves` | `183.00:00:00` | tempo sem partidas até os saves de uma campanha serem apagados |
| `Servidor__SavesPorCampanha` | `10` | saves guardados por campanha |
| `Servidor__TentativasErradasPorIp` | `10` | códigos errados por IP dentro de `JanelaTentativas` |
| `Servidor__JanelaTentativas` | `00:10:00` | janela das tentativas erradas |
| `Servidor__CampanhasNovasPorIpPorDia` | `20` | campanhas novas por IP em 24 horas |
| `Servidor__IntervaloLimpeza` | `1.00:00:00` | de quanto em quanto tempo a limpeza dos saves vencidos roda |

A porta vem do ASP.NET Core: `ASPNETCORE_HTTP_PORTS` (no contêiner já é `8080`) ou `--urls`.

## Rodar localmente

Precisa do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Na raiz do repositório:

```powershell
dotnet run --project "C#FF1\src\FF1.Servidor" -c Release -- --urls http://127.0.0.1:18080
```

Depois abra `http://127.0.0.1:18080/saude` no navegador. Para o jogo usar esse servidor, rode-o com
`--online-servidor ws://127.0.0.1:18080/sala`.

## Testar uma sala: `testar_sala.ps1`

Script PowerShell que abre dois clientes WebSocket, cria uma campanha e uma sala com o primeiro, entra com o
segundo, confere o pareamento e manda um lote de entradas do jogador 1 para o 2. Sem parâmetro ele usa
`ws://127.0.0.1:18080/sala` (o servidor local acima). Cada execução cria uma campanha nova no servidor testado.

```powershell
# servidor local
powershell -ExecutionPolicy Bypass -File "C#FF1\src\FF1.Servidor\testar_sala.ps1"
# servidor publicado
powershell -ExecutionPolicy Bypass -File "C#FF1\src\FF1.Servidor\testar_sala.ps1" -Url wss://ff1.raphaeldev.tech/sala
```

Resultado esperado (o código muda a cada vez):

```text
A recebeu: {"tipo":"campanha","codigo":"ACPH3XT6","saves":[],"expiraEm":"...","nova":true,"salaAberta":false,"expirou":false}
A recebeu: {"tipo":"criada","codigo":"ACPH3XT6","modo":"classico","expiraEm":600}
A recebeu: {"tipo":"pareado","jogador":1,"atraso":4,"modo":"classico","cartao":null}
B recebeu: {"tipo":"pareado","jogador":2,"atraso":4,"modo":"classico","cartao":null}
B recebeu: {"tipo":"entradas","inicio":4,"botoes":[1,2,3],"recebido":3}
```

## Testes automatizados

Os testes de integração ([`ServidorTests.cs`](../C%23FF1/src/FF1.Tests/ServidorTests.cs)) sobem o servidor real
numa porta local, com o mesmo `ServidorFf1.Criar` do programa, e cobrem salas, pareamento, repasse, erros,
limites, campanhas (criar, abrir, sala ocupada, saves com hashes iguais e diferentes, expiração com relógio
simulado, código nunca reaproveitado) e o painel.

```powershell
dotnet test "C#FF1\src\FF1.Tests" -c Release --filter "FullyQualifiedName~ServidorTests|FullyQualifiedName~RedeTests"
```

## Docker

O [`Dockerfile`](Dockerfile) desta pasta usa a **raiz do repositório** como contexto: build em `sdk:8.0`,
execução em `aspnet:8.0`, usuário sem privilégios, `curl` para o healthcheck, porta 8080, `HEALTHCHECK` em
`/saude` e volume em `/data`. O `.dockerignore` da raiz deixa entrar só `FF1.Rede`, `FF1.Servidor` e o
`Directory.Build.props`.

```bash
docker build -f servidor/Dockerfile -t ff1-servidor .
docker run --rm -p 8080:8080 -v ff1-dados:/data -e Servidor__SenhaPainel=troque-isto ff1-servidor
```

Depois: `http://127.0.0.1:8080/saude`, `http://127.0.0.1:8080/painel` e
`testar_sala.ps1 -Url ws://127.0.0.1:8080/sala`.

## Publicar no Coolify

O servidor de produção roda numa VPS com Coolify, no domínio `ff1.raphaeldev.tech`, e é publicado de novo a cada
push na `main` que mexa nos caminhos dele.

1. **DNS:** no Cloudflare, registro A do domínio para o IP da VPS, com o proxy ligado (nuvem laranja). O
   Cloudflare esconde o IP da VPS e segura ataques, e o WebSocket passa normalmente pela porta 443. Em
   **SSL/TLS**, use o modo **Full**.
2. **Coolify → Projects → (projeto) → + New → Application**, repositório
   `raphaeltv99/Fighting-Force-1-Port-C-Sharp`, branch `main` (se o repositório for privado, pela GitHub App do
   Coolify). **Build Pack:** Dockerfile.
3. **Configuration → General:**

| Campo | Valor |
|---|---|
| Base Directory | `/` |
| Dockerfile Location | `/servidor/Dockerfile` |
| Ports Exposes | `8080` |
| Domains | `https://ff1.raphaeldev.tech` (certificado automático) |
| Watch Paths | `C#FF1/src/FF1.Servidor/**` e, em outra linha, `C#FF1/src/FF1.Rede/**` |

4. **Storages:** um volume persistente montado em `/data`. Sem ele, campanhas e saves somem a cada deploy.
5. **Healthcheck:** ligado, caminho `/saude`, porta 8080.
6. **Variáveis de ambiente:** `Servidor__SenhaPainel` para ligar o painel; as outras são opcionais.
7. **Deploy.** Para conferir: `/saude` no navegador e `testar_sala.ps1` com `-Url wss://<domínio>/sala`.

**Por que o Dockerfile fica em `servidor/` na raiz:** o Coolify não aceita `#` no Base Directory ("The base
directory field format is invalid"), então não dá para usar `/C#FF1/src`. Os Watch Paths evitam republicar o
servidor a cada mudança no jogo.

## Arquivos do código

| Arquivo (em `C#FF1/src/FF1.Servidor`) | Conteúdo |
|---|---|
| `Program.cs` | `ServidorFf1.Criar`: monta o app, `/saude`, `/sala` e a máquina de estados de cada conexão; `FaxinaSalas` |
| `Salas.cs` | `Conexao`, `Sala` e `GerenciadorSalas`: campanhas abertas, criar, entrar, parear, repassar, conferir hashes, encerrar |
| `Campanhas.cs` | `ArmazemCampanhas`: códigos, saves e limpeza na pasta de dados |
| `Painel.cs`, `Painel/` | o `/painel`, a senha e o histórico de partidas |
| `ConfiguracaoServidor.cs` | limites e tempos (variáveis `Servidor__*`) |
| `testar_sala.ps1` | teste manual de criar e entrar numa sala |
