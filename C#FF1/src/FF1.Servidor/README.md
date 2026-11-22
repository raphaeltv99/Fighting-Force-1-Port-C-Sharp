# FF1.Servidor: servidor de salas do jogo online

Servidor do modo online do porte de Fighting Force 1. Ele junta dois jogadores numa **sala** identificada por um
código curto, repassa os botões de um para o outro e confere se os dois jogos continuam iguais. Está publicado em
**https://ff1.signa-app.net** (WebSocket em `wss://ff1.signa-app.net/sala`).

- ASP.NET Core (.NET 8), Kestrel em HTTP simples na porta 8080. O TLS fica no proxy (Coolify/Traefik).
- Só depende de [`FF1.Rede`](../FF1.Rede), a biblioteca do protocolo que o jogo também usa. **Nada do jogo entra
  no servidor**: ele só vê códigos de sala, botões, hashes de 32 bits da RAM e a identidade da versão.
- Tudo fica em memória. Nada é gravado em disco além do log.

Visão geral do online e do determinismo no [README da raiz](../../../README.md#jogo-online); plano completo em
[`docs/fases/FASE_14_ONLINE.md`](../../docs/fases/FASE_14_ONLINE.md).

## Como funciona uma partida

1. O jogador 1 conecta em `/sala` e manda `criar` com o modo (`classico` ou `modificado`) e a sua identidade.
   O servidor responde `criada` com um código de 5 caracteres (sem `0`, `O`, `1`, `I`, `L`).
2. O jogador 2 conecta e manda `entrar` com o código (minúsculas viram maiúsculas; espaços e hífens são ignorados).
   O servidor confere a identidade dele contra a do criador (versão do protocolo, versão do programa e SHA-256
   do `GAME.EXE`).
3. Se bater, os dois recebem `pareado` (jogador 1 e 2, com o mesmo atraso de entrada e o mesmo modo).
4. Durante o jogo, cada lado manda lotes de `entradas` (os quadros ainda não confirmados pelo outro) e `hash`
   da RAM. O servidor repassa as entradas ao outro e compara os hashes do mesmo quadro.
5. A sala acaba quando alguém sai ou cai (o outro recebe `erro` `outroSaiu`), quando os hashes divergem
   (`dessincronia`, com o número do quadro, para os dois) ou quando ninguém entra a tempo (`expirada`).

## Endpoints

### `GET /saude`

Healthcheck (Docker e Coolify). Resposta:

```json
{ "servico": "ff1-servidor", "versao": "1.0.0", "protocolo": 1, "salas": 3, "emJogo": 1 }
```

### `/sala` (WebSocket)

Só aceita WebSocket; um GET comum recebe `400` com "Use WebSocket (wss://.../sala).". As mensagens são JSON de
texto com o campo `tipo` (definidas em `FF1.Rede/Mensagens.cs`), até 8192 bytes e até 512 quadros por lote.

| Tipo | Sentido | Campos | Quando |
|---|---|---|---|
| `criar` | cliente → servidor | `modo`, `identidade` | fora de sala |
| `criada` | servidor → cliente | `codigo`, `modo` | resposta ao `criar` |
| `entrar` | cliente → servidor | `codigo`, `identidade` | fora de sala |
| `pareado` | servidor → os dois | `jogador`, `atraso`, `modo` | quando o segundo entra |
| `entradas` | cliente → servidor → outro | `inicio`, `botoes[]`, `recebido` | em sala pareada |
| `hash` | cliente → servidor | `quadro`, `valor` | em sala pareada |
| `ping` / `pong` | ida e volta | `marca` | a qualquer momento |
| `saida` | cliente → servidor | `motivo` | ao sair |
| `erro` | servidor → cliente | `codigo`, `texto` | ver abaixo |

`identidade` é `{"protocolo":1,"programa":"<versão>","jogo":"<SHA-256 do GAME.EXE>"}`.

Códigos de `erro`: `protocolo` (mensagem malformada ou fora de hora; a conexão fecha), `salaNaoExiste`,
`salaCheia`, `incompativel`, `dessincronia`, `limite`, `expirada`, `outroSaiu`, `servidorCheio`. O `texto` vem
em português, pronto para mostrar ao jogador.

O IP do cliente (para o limite por IP e o log) vem de `X-Forwarded-For` quando há proxy na frente.

## Configuração (variáveis `Servidor__*`)

Todos os limites têm padrão e podem ser trocados por variável de ambiente (o `__` separa a seção, padrão do
ASP.NET Core) ou por `appsettings.json` na seção `Servidor`. Código em `ConfiguracaoServidor.cs`.

| Variável | Padrão | O que limita |
|---|---|---|
| `Servidor__MaxSalas` | `500` | salas abertas no servidor inteiro |
| `Servidor__MaxSalasPorIp` | `4` | salas abertas por um mesmo IP |
| `Servidor__MensagensPorSegundo` | `240` | mensagens por segundo por conexão (o jogo manda ~60 lotes + hashes + pings) |
| `Servidor__AtrasoEntrada` | `4` | atraso de entrada, em quadros de 60 Hz, mandado no `pareado` |
| `Servidor__ExpiracaoSalaSemPar` | `00:10:00` | tempo até uma sala sem o segundo jogador fechar |
| `Servidor__Inatividade` | `00:00:30` | conexão sem nenhuma mensagem cai depois disto |

A porta vem do ASP.NET Core: `ASPNETCORE_HTTP_PORTS` (no contêiner já é `8080`) ou `--urls`.

## Rodar localmente

Precisa do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Na raiz do repositório:

```powershell
dotnet run --project "C#FF1\src\FF1.Servidor" -c Release -- --urls http://127.0.0.1:18080
```

Depois abra `http://127.0.0.1:18080/saude` no navegador. Sem `--urls`, o Kestrel usa a porta padrão dele
(`http://localhost:5000`).

## Testar uma sala: `testar_sala.ps1`

Script PowerShell que abre dois clientes WebSocket, cria uma sala com o primeiro, entra com o segundo, confere o
pareamento e manda um lote de entradas do jogador 1 para o 2. Sem parâmetro ele usa
`ws://127.0.0.1:18080/sala` (o servidor local acima).

```powershell
# servidor local
powershell -ExecutionPolicy Bypass -File "C#FF1\src\FF1.Servidor\testar_sala.ps1"
# servidor publicado
powershell -ExecutionPolicy Bypass -File "C#FF1\src\FF1.Servidor\testar_sala.ps1" -Url wss://ff1.signa-app.net/sala
```

Resultado esperado (o código muda a cada vez):

```text
A recebeu: {"tipo":"criada","codigo":"Y58WD","modo":"classico"}
A recebeu: {"tipo":"pareado","jogador":1,"atraso":4,"modo":"classico"}
B recebeu: {"tipo":"pareado","jogador":2,"atraso":4,"modo":"classico"}
B recebeu: {"tipo":"entradas","inicio":4,"botoes":[1,2,3],"recebido":3}
```

## Testes automatizados

Os testes de integração (`C#FF1/src/FF1.Tests/ServidorTests.cs`) sobem o servidor real numa porta local, com o
mesmo `ServidorFf1.Criar` do programa, e cobrem: `/saude`; criar, entrar, parear e repasse nos dois sentidos;
ping; código inexistente, sala cheia, programa e protocolo diferentes; dessincronia; saída do outro; expiração e
inatividade; limite por IP, inundação de mensagens, entradas antes de parear e JSON inválido.

```powershell
dotnet test "C#FF1\src\FF1.Tests" -c Release --filter "FullyQualifiedName~ServidorTests|FullyQualifiedName~RedeTests"
```

## Docker

Há dois Dockerfiles com o mesmo resultado (build em `sdk:8.0`, execução em `aspnet:8.0`, usuário sem
privilégios, `curl` para o healthcheck, porta 8080, `HEALTHCHECK` em `/saude`). Só `FF1.Rede`, `FF1.Servidor` e
o `Directory.Build.props` entram na imagem.

| Dockerfile | Contexto | Uso |
|---|---|---|
| `servidor/Dockerfile` (raiz do repositório) | raiz do repositório (o `.dockerignore` da raiz libera só o necessário) | Coolify e build pela raiz |
| `C#FF1/src/FF1.Servidor/Dockerfile` | `C#FF1/src` | build local a partir de `src` |

Pela raiz do repositório:

```bash
docker build -f servidor/Dockerfile -t ff1-servidor .
docker run --rm -p 8080:8080 ff1-servidor
# com outros limites:
docker run --rm -p 8080:8080 -e Servidor__MaxSalas=300 -e Servidor__AtrasoEntrada=3 ff1-servidor
```

Ou de dentro de `C#FF1/src`:

```bash
docker build -f FF1.Servidor/Dockerfile -t ff1-servidor .
```

Depois: `http://127.0.0.1:8080/saude` e `testar_sala.ps1 -Url ws://127.0.0.1:8080/sala`.

## Publicar no Coolify

O servidor de produção roda numa VPS com Coolify, no domínio `ff1.signa-app.net`.

1. **DNS:** registro A de `ff1.signa-app.net` para o IP da VPS (ou CNAME para o nome dela).
2. **Coolify → Projects → (projeto) → + New → Application**, repositório
   `raphaeltv99/Fighting-Force-1-Port-C-Sharp`, branch `main` (se o repositório for privado, pela GitHub App do
   Coolify).
3. **Build Pack:** Dockerfile.
4. **Configuration → General:**

| Campo | Valor |
|---|---|
| Base Directory | `/` |
| Dockerfile Location | `/servidor/Dockerfile` |
| Ports Exposes | `8080` |
| Domains | `https://ff1.signa-app.net` (certificado automático) |
| Watch Paths | `C#FF1/src/FF1.Servidor/**` e, em outra linha, `C#FF1/src/FF1.Rede/**` |

5. **Healthcheck:** ligado, caminho `/saude`, porta 8080.
6. **Variáveis de ambiente:** opcionais, os padrões servem (ver [Configuração](#configuração-variáveis-servidor__)).
7. **Deploy.** Para conferir: `https://ff1.signa-app.net/saude` no navegador e `testar_sala.ps1` com
   `-Url wss://ff1.signa-app.net/sala`.

**Por que o Dockerfile fica em `servidor/` na raiz:** o Coolify não aceita `#` no Base Directory ("The base
directory field format is invalid"), então não dá para usar `/C#FF1/src`. O `servidor/Dockerfile` usa a raiz
como contexto e copia de `C#FF1/src`; o `.dockerignore` da raiz deixa todo o resto (jogo, testes, docs) de fora.
Os Watch Paths evitam republicar o servidor a cada mudança no jogo.

## Arquivos

| Arquivo | Conteúdo |
|---|---|
| `Program.cs` | `ServidorFf1.Criar`: monta o app, `/saude`, `/sala` e a máquina de estados de cada conexão; `FaxinaSalas` (expira salas sem par) |
| `Salas.cs` | `Conexao`, `Sala` e `GerenciadorSalas`: criar, entrar, parear, repassar, conferir hashes, encerrar |
| `ConfiguracaoServidor.cs` | limites e tempos (variáveis `Servidor__*`) |
| `Dockerfile` | imagem com contexto em `C#FF1/src` |
| `testar_sala.ps1` | teste manual de criar e entrar numa sala |
