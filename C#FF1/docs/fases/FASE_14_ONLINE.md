# Fase 14 — Jogo online com salas (servidor próprio)

Pedida pelo usuário em 2026-11-21. Objetivo: duas pessoas jogarem Fighting Force juntas pela internet, de forma
**extremamente fácil**. Uma cria a sala e recebe um código curto; a outra digita o código; o jogo começa. Não há
IP, porta nem configuração de roteador.

## Decisões do usuário (2026-11-21)

| Tema | Decisão |
|---|---|
| Servidor | VPS Ubuntu gerenciada pelo **Coolify**, no domínio **`ff1.signa-app.net`** |
| Repositório | **O mesmo** deste projeto. O Coolify publica a partir da subpasta (ver T14.3) |
| Transporte | **WebSocket com TLS** (`wss://ff1.signa-app.net/...`), pelo proxy do Coolify |
| Modos de sala | **Clássico**: nenhuma opção que altera a RAM. **Modificado**: as opções que alteram a RAM ligadas iguais nos dois (hoje só o widescreen; outras virão) |
| Opções de apresentação | Livres para cada jogador em qualquer modo: resolução, GPU, 60 FPS, filtros, texturas HD, geometria precisa, perspectiva. Elas não mudam a RAM (comprovado nas T12.1–T12.10) |

## Por que funciona: determinismo já provado

Com as mesmas entradas, o jogo produz exatamente a mesma RAM a cada quadro. É o que as comparações das fases
9–13 verificam em dezenas de milhares de quadros. Então só os **botões** viajam pela rede: cada jogo roda a
simulação inteira, e o servidor só repassa entradas e confere hashes. Isso usa pouquíssima banda (alguns bytes
por quadro), então até uma VPS barata aguenta muitas salas.

Modelo da versão 1: **lockstep com atraso de entrada**. O quadro N só roda quando as entradas dos dois
jogadores para N chegaram; cada entrada local vale para N + atraso (2 a 4 quadros, ajustado pelo ping). A
lógica do jogo roda a 30 quadros/s (`VSync(2)`), o que dá folga.

## Arquitetura

```text
 Jogador 1 (FF1.App)                    VPS (Coolify + Traefik, TLS)                  Jogador 2 (FF1.App)
 ┌──────────────────┐   wss://ff1.signa-app.net/sala   ┌─────────────────┐   wss    ┌──────────────────┐
 │ jogo determinístico│ ───── entradas, hashes ──────▶ │  FF1.Servidor   │ ───────▶ │ jogo determinístico│
 │ lockstep (FF1.Rede)│ ◀──── entradas do outro ────── │  salas + repasse│ ◀─────── │ lockstep (FF1.Rede)│
 └──────────────────┘                                   └─────────────────┘          └──────────────────┘
```

**Projetos novos** (em `C#FF1/src/`):

| Projeto | Conteúdo |
|---|---|
| `FF1.Rede` | Biblioteca sem Raylib e sem jogo: mensagens do protocolo, identidade da versão, modos de sala, códigos de sala, buffer de lockstep. É usada pelo jogo e pelo servidor, então os dois sempre falam a mesma língua |
| `FF1.Servidor` | ASP.NET Core (.NET 8): salas em memória, repasse, conferência de hash, limites, `/saude` e Dockerfile |

O protótipo de `FF1.App/Netplay.cs` (fase 10: protocolo UDP ponto a ponto e `BufferLockstep`) é aproveitado
e migrado para `FF1.Rede`. O transporte UDP direto sai.

## Regras da fase

1. **Nada do jogo no servidor.** O servidor não recebe nem guarda RAM, imagem, `GAME.EXE` ou arquivos de
   save: só códigos de sala, entradas (botões), hashes de 32 bits e a identidade da versão. Nada é gravado
   em disco além de log.
2. **Jogo local intacto.** Fora de uma sessão online, o jogo é exatamente o da Fase 13. A regra 2 da Fase 12
   (fase1 41400, reset 29000 e demo 20000 IGUAIS) vale ao fim de cada tarefa.
3. **Determinismo antes de tudo.** Numa sessão, os dois lados partem do mesmo estado:
   - mesmo programa (versão do protocolo e do código);
   - mesmo `GAME.EXE` (SHA-256);
   - mesmo modo de sala;
   - relógio por quadro;
   - cartões de memória vazios e virtuais na sessão;
   - save states desligados.
   Qualquer diferença é recusada **antes** de começar, com mensagem clara.
4. **Dessincronia nunca passa em silêncio.** Os hashes de RAM são trocados periodicamente. Se diferirem, a
   sessão para e os dois veem o quadro e o motivo.
5. **Cada opção que altera a RAM é registrada** num catálogo único (`OpcoesDaSala`). O modo Modificado as
   liga iguais nos dois lados e o Clássico as desliga. Uma opção nova que mexa na RAM só pode existir depois
   de entrar nesse catálogo, e um teste garante isso.

---

## T14.1 — `FF1.Rede`: protocolo, identidade, modos e lockstep

**Passos:**
1. Criar `FF1.Rede` (net8.0, sem dependências de jogo nem de Raylib) e incluir na solução.
2. **Mensagens** em JSON pequeno sobre WebSocket, com campo de versão do protocolo:
   - **Sala:** `CriarSala{modo, identidade}`, `SalaCriada{codigo}`, `EntrarSala{codigo, identidade}`,
     `Pareado{jogador, atraso, semente}`.
   - **Jogo:** `Entrada{quadro, botoes}`, `Hash{quadro, valor}`, `Ping`/`Pong`, `Saida`.
   - **Erros:** `Erro{codigo, mensagem}`.
   - As entradas viajam em lote (os quadros ainda não confirmados) para resistir a atraso.
3. **Identidade:** versão do protocolo, versão do programa (commit), SHA-256 do `GAME.EXE` e modo.
   `Incompatibilidade()` diz em português o que difere.
4. **Códigos de sala:** 4 a 6 caracteres sem ambiguidade (sem 0/O, 1/I/L), aleatórios.
5. **Modos e catálogo:** `ModoSala { Classico, Modificado }` e `OpcoesDaSala`. O catálogo lista as opções que
   alteram a RAM (hoje: widescreen, com RAM extra e buffers) e como aplicá-las.
6. **Lockstep:** migrar e completar o `BufferLockstep`.
   - agenda a entrada local em N + atraso;
   - recebe as remotas;
   - consome o quadro N só com as duas;
   - mantém a janela de reenvio;
   - recalcula o atraso pelo ping.

**Verificação:**
- Testes do codec (ida e volta de todas as mensagens; versão incompatível recusada).
- Testes da identidade, das mensagens de incompatibilidade e dos códigos (alfabeto e colisão).
- Testes do lockstep: ordem, atraso, perda e reenvio, duplicadas, janela.
- Teste do catálogo: todo campo de `CamadaPc` está no catálogo ou marcado como "só apresentação".
- Regra 2.

**Resultado:**
- **Projeto:** `C#FF1/src/FF1.Rede` (net8.0, `Nullable` ligado, sem referência ao jogo), incluído na solução e
  referenciado pelo `FF1.App` e pelos testes.
- **`Mensagens.cs`:**
  - `Protocolo`: versão 1, `/sala`, `/saude`, endereço padrão `wss://ff1.signa-app.net/sala`, limites de
    8192 bytes e 512 quadros por lote.
  - Mensagens em JSON polimórfico (campo `tipo`).
  - `CodecMensagens`: qualquer entrada malformada vira `InvalidDataException`.
- **`Identidade.cs`:**
  - `Identidade` (protocolo, programa e SHA-256 do `GAME.EXE`), com `Incompatibilidade` em português.
  - `CodigoSala`: 5 caracteres de um alfabeto sem 0/O/1/I/L, com normalização do que foi digitado.
  - `OpcoesDaSala`: catálogo das opções que alteram a RAM (hoje o widescreen, que cobre
    `CamadaPc.Widescreen` e `BuffersPacotesNaRamExtra`) e das que são só apresentação (`Interpolar60`).
- **`Lockstep.cs`:**
  - `Lockstep`: a entrada local vale para o quadro atual + atraso. Os primeiros quadros não têm botão nos dois
    lados. O lote é reenviado até o outro confirmar (`Recebido`). Repetidas são ignoradas, e o mesmo quadro
    com valor trocado dá erro.
  - `AtrasoPeloPing`, de 2 a 8 quadros de 60 Hz.
  - `ConferenciaHash`: o primeiro quadro divergente.
- **Protótipo antigo:** o `FF1.App/Netplay.cs` (UDP ponto a ponto) fica até a T14.5, quando o launcher
  passa para o servidor.
- **Testes (`RedeTests`, 11):**
  - todas as mensagens vão e voltam pelo codec;
  - malformadas, grandes ou com lote negativo são recusadas;
  - incompatibilidades de identidade;
  - códigos (alfabeto, normalização, 1000 gerados com mais de 990 distintos);
  - lockstep de duas máquinas com atraso de rede, repetição e reordenação simulados, em quatro combinações:
    as duas consomem a mesma sequência e cada quadro tem os botões certos com o atraso;
  - espera pela entrada do outro e valor trocado recusado;
  - conferência de hash;
  - catálogo: toda propriedade de `CamadaPc` está catalogada e nenhuma inexistente é citada.
- **Verificação:** build Release com 0 avisos; suíte 8633/8633.

## T14.2 — `FF1.Servidor`: salas e repasse

**Passos:**
1. Criar o projeto ASP.NET Core mínimo (Kestrel na porta 8080, sem TLS próprio, porque o TLS fica no proxy
   do Coolify) com:
   - `GET /saude`, que devolve versão e número de salas, para o healthcheck do Coolify;
   - WebSocket em `/sala`.
2. **Salas em memória:**
   - criar (o criador é o jogador 1) e entrar pelo código (o segundo é o jogador 2);
   - conferir a identidade do segundo contra a do criador;
   - parear e mandar `Pareado` aos dois com o mesmo atraso inicial e a mesma semente;
   - repassar `Entrada` e `Hash` de um para o outro;
   - medir o ping;
   - fechar a sala quando alguém sai ou cai.
3. **Conferência de hash:** quando os dois hashes do mesmo quadro chegam e diferem, mandar
   `Erro{dessincronia}` aos dois e fechar a sala.
4. **Limites, configuráveis por variável de ambiente no Coolify:**
   - total de salas;
   - salas abertas por IP;
   - mensagens por segundo por conexão;
   - tamanho máximo de mensagem;
   - sala sem par expira em 10 min;
   - conexão sem tráfego cai em 30 s.
5. **Log** estruturado de criação, pareamento, encerramento e erros, sem dados pessoais além do IP já visto
   pelo proxy.

**Verificação:**
- Testes de integração do servidor real em porta local, com dois clientes de teste:
  - criar e entrar, repasse nos dois sentidos;
  - código inexistente;
  - sala cheia;
  - versão ou modo diferente recusados;
  - dessincronia detectada;
  - expiração;
  - limites.
- Regra 2.

**Resultado:**
- **Projeto:** `C#FF1/src/FF1.Servidor` (ASP.NET Core .NET 8, `Nullable` ligado, só referencia `FF1.Rede`).
- **`Program.cs`:**
  - `ServidorFf1.Criar(args, ajustar)` monta o app, e os testes usam o mesmo código do servidor real.
  - `GET /saude` devolve serviço, versão, protocolo, salas e salas em jogo.
  - `/sala` aceita só WebSocket. O IP real vem de `X-Forwarded-For`, atrás do proxy do Coolify.
  - Na conexão: lê a mensagem inteira até o limite, aplica o limite de mensagens por segundo e trata a
    inatividade.
  - Máquina de estados: `Ping`→`Pong`; `CriarSala`/`EntrarSala` só fora de sala; `Entradas`/`HashQuadro` só
    em sala pareada; `Saida`; qualquer outra coisa dá `Erro{Protocolo}` e fecha.
- **`Salas.cs` (`GerenciadorSalas`):**
  - Cria a sala com código único, conferindo a versão do protocolo, o total de salas e as salas por IP.
  - Entrar normaliza o código e confere sala inexistente, cheia ou incompatível (`Identidade`).
  - Pareia mandando `Pareado` 1 e 2 com o mesmo atraso e modo, e repassa `Entradas`.
  - A conferência de hash encerra os dois com `Dessincronia`, citando o quadro.
  - Quem fica recebe `OutroSaiu`, e a faxina expira as salas sem par (`FaxinaSalas`).
- **`ConfiguracaoServidor`:** limites trocáveis por variável de ambiente no Coolify (`Servidor__MaxSalas`,
  `Servidor__MaxSalasPorIp`, `Servidor__MensagensPorSegundo`, `Servidor__AtrasoEntrada`,
  `Servidor__ExpiracaoSalaSemPar`, `Servidor__Inatividade`).

| Limite | Padrão |
|---|---|
| Salas no servidor | 500 |
| Salas por IP | 4 |
| Mensagens por segundo | 240 |
| Atraso de entrada | 4 quadros |
| Sala sem par expira em | 10 min |
| Inatividade derruba a conexão em | 30 s |

- **Testes (`ServidorTests`, 7, servidor real em porta local):**
  - `/saude`;
  - criar, entrar (código em minúsculas), parear (mesmo atraso e modo), repasse nos dois sentidos e ping;
  - código inexistente, sala cheia, programa diferente e protocolo diferente;
  - dessincronia avisada aos dois com o quadro;
  - quem sai, e o outro recebe `OutroSaiu`;
  - expiração da sala sem par e queda por inatividade;
  - limite por IP, inundação de mensagens, entradas antes de parear e JSON inválido.
- **Verificação:** build Release com 0 avisos; suíte 8640/8640.

## T14.3 — Publicação no Coolify (`ff1.signa-app.net`)

**Passos:**
1. `C#FF1/src/FF1.Servidor/Dockerfile` em múltiplas etapas: `sdk:8.0` para publicar, `aspnet:8.0` para rodar,
   usuário sem privilégios, porta 8080 e `HEALTHCHECK` em `/saude`. `.dockerignore` deixa de fora o jogo, os
   testes, `bin/` e `obj/`.
2. Configuração no Coolify, que o usuário aplica no painel; aqui fica o passo a passo:

| Campo | Valor |
|---|---|
| Recurso | Aplicação do repositório GitHub `raphaeltv99/Fighting-Force-1-Port-C-Sharp`, branch `main`, build pack **Dockerfile** |
| Base Directory | `/C#FF1/src` (contexto com `FF1.Rede` e `FF1.Servidor`) |
| Dockerfile Location | `FF1.Servidor/Dockerfile` |
| Watch Paths | `C#FF1/src/FF1.Servidor/**` e `C#FF1/src/FF1.Rede/**` (só republica quando o servidor ou o protocolo mudam) |
| Domínio | `https://ff1.signa-app.net`, porta 8080 (certificado automático pelo Coolify) |
| Healthcheck | caminho `/saude` |

   - O DNS de `ff1.signa-app.net` precisa apontar para a VPS (registro A ou CNAME).
   - O caractere `#` no nome da pasta `C#FF1` precisa ser testado no Base Directory do Coolify. Se ele
     atrapalhar, a alternativa é Base Directory `/` com Dockerfile em `C#FF1/src/FF1.Servidor/Dockerfile`.
3. Teste: `https://ff1.signa-app.net/saude` responde de fora, e um cliente de teste cria uma sala por
   `wss://ff1.signa-app.net/sala`.

**Verificação:**
- Imagem Docker construída e rodada localmente, com `/saude` OK.
- Depois da publicação (feita pelo usuário no painel do Coolify), `/saude` externo e criar/entrar numa sala
  pelo cliente de teste.

**Preparado (2026-11-21):**
- **Imagem:** `C#FF1/src/FF1.Servidor/Dockerfile` em duas etapas (`sdk:8.0` para `aspnet:8.0`), com `curl`
  para o healthcheck do Docker e do Coolify (a imagem `aspnet` não traz `curl` nem `wget`), porta 8080,
  usuário sem privilégios (`$APP_UID`) e `HEALTHCHECK` em `/saude`.
- **`.dockerignore`:** em `C#FF1/src`, deixa de fora `FF1.App`, `FF1.Game`, `FF1.Psx`, `FF1.Runtime`,
  `FF1.Tests`, `bin/` e `obj/`. Nada do jogo entra na imagem.
- **Teste local (Docker Desktop):**
  - Imagem construída (331 MB) e contêiner `healthy`.
  - `/saude` responde `{"servico":"ff1-servidor","protocolo":1,...}`.
  - `FF1.Servidor/testar_sala.ps1` contra o contêiner: criou a sala `Y58WD`, o segundo cliente entrou, os dois
    receberam `pareado` (1 e 2, atraso 4, clássico) e as entradas foram repassadas.

### Passo a passo no Coolify (feito pelo usuário)

1. **DNS:** `ff1.signa-app.net` com registro **A** para o IP da VPS (ou CNAME para o nome dela).
2. **Coolify → Projects → (seu projeto) → + New → Application → repositório do GitHub**
   `raphaeltv99/Fighting-Force-1-Port-C-Sharp`, branch **`main`**. Se o repositório for privado, use a
   GitHub App do Coolify.
3. **Build Pack:** **Dockerfile**.
4. **Configuration → General:**

| Campo | Valor |
|---|---|
| Base Directory | `/` (o Coolify recusa `#` no Base Directory: "The base directory field format is invalid") |
| Dockerfile Location | `/servidor/Dockerfile` |
| Ports Exposes | `8080` |
| Domains | `https://ff1.signa-app.net` |
| Watch Paths | `C#FF1/src/FF1.Servidor/**` e, em outra linha, `C#FF1/src/FF1.Rede/**` |

   - Sem Watch Paths, o Coolify republicaria a cada push do jogo, o que é inofensivo mas desnecessário.
   - `servidor/Dockerfile` (na raiz) usa a raiz do repositório como contexto e o `.dockerignore` da raiz deixa
     entrar só `FF1.Rede`, `FF1.Servidor` e o `Directory.Build.props`. O `C#FF1/src/FF1.Servidor/Dockerfile`
     continua servindo para o build local com contexto em `C#FF1/src`.
5. **Healthcheck:** ligado, caminho `/saude`, porta 8080.
6. **Variáveis de ambiente:** opcionais; os padrões servem. Por exemplo `Servidor__MaxSalas=500`,
   `Servidor__AtrasoEntrada=4`, `Servidor__ExpiracaoSalaSemPar=00:10:00`.
7. **Deploy.** Depois, no PC:
   `powershell -ExecutionPolicy Bypass -File "C#FF1\src\FF1.Servidor\testar_sala.ps1" -Url wss://ff1.signa-app.net/sala`
   deve mostrar `criada`, os dois `pareado` e `entradas`. E `https://ff1.signa-app.net/saude` deve abrir no
   navegador.

## T14.4 — Sessão online no jogo

**Passos:**
1. **Sessão (`SessaoOnline` em `FF1.App`):**
   - conecta, cria ou entra na sala, recebe `Pareado`;
   - aplica o modo (catálogo da T14.1);
   - prepara o determinismo: relógio por quadro, cartões de memória vazios e virtuais, save states
     desligados, mesmo boot.
2. **Entradas:**
   - o jogador 1 é o controle da porta 0 e o jogador 2 o da porta 1, em cada máquina (a entrada local é lida
     do teclado ou gamepad do próprio PC);
   - a cada VBlank, `JanelaComRoteiro.LerBotoes` passa a vir do lockstep;
   - o quadro só avança com as duas entradas;
   - enquanto espera, a janela continua viva e mostra "Aguardando o outro jogador... (ping X ms)";
   - depois de 10 s sem resposta, a sessão encerra com mensagem.
3. **Hash da RAM a cada 30 quadros** (o mesmo de `--hash-quadros`), enviado ao servidor.
4. **Encerramento limpo:** ESC/START continuam sendo o menu do jogo. Fechar a janela avisa o outro, e quem
   fica volta ao launcher com a mensagem.

**Verificação:**
- Teste de ponta a ponta sem janela: servidor local e duas instâncias do jogo.
  - Cada uma recebe um roteiro de entrada diferente para o seu jogador (dois jogadores locais simulados).
  - Os hashes de RAM das duas instâncias devem ser idênticos em todos os quadros, por 20000 quadros.
- Teste com atraso e perda artificiais no cliente de teste.
- Mesma verificação nos modos Clássico e Modificado (widescreen ligado nos dois).
- Regra 2.

**Feito (2026-11-22), falta a verificação com o disco:**
- **`FF1.Rede/ClienteSala.cs`:**
  - `ClienteSala`: WebSocket com uma tarefa que lê para um canal e outra que envia o que o jogo enfileira, então o
    laço do jogo nunca espera a rede para enviar. Falhas viram mensagens em português.
  - `EnderecoServidor`: valida `ws://`/`wss://`, deriva o `/saude` (`wss://.../sala` → `https://.../saude`) e testa.
- **`FF1.App/SessaoOnline.cs`:**
  - `PreparacaoOnline`: em segundo plano, lê o `GAME.EXE` do disco escolhido para a identidade, conecta, cria ou
    entra, manda `Ping` a cada 5 s enquanto espera e entrega a `SessaoOnline` no `Pareado`.
  - `SessaoOnline` (implementa `IEntradasSincronizadas`, nova em `FF1.Psx`): a cada VBlank agenda os botões
    locais, envia o lote (no mínimo 6 ms entre lotes, para a velocidade máxima sem janela não estourar o limite
    de mensagens do servidor) e espera as duas entradas. Depois de 300 ms de espera a janela mostra "Aguardando
    o outro jogador... (ping X ms)". Sem resposta por 10 s (30 s antes da primeira entrada do outro), encerra.
  - `OutroSaiu` só encerra quando falta uma entrada: os quadros que o outro já tinha mandado são usados.
  - Hash da RAM (o mesmo de `--hash-quadros`) a cada 30 quadros, menos nos quadros forçados.
- **`JanelaComRoteiro.Sincronizadas`:** no jogo online, `ProcessarEventos` chama o lockstep e `LerBotoes(0/1)` vem
  dele; as duas portas contam como conectadas nos dois PCs. A entrada local é a porta 0 deste PC (ou o roteiro).
- **Boot com sessão:** exige o modo nativo e recusa save states; relógio por quadro; cartões numa pasta
  temporária vazia (apagada no fim); save states desligados; widescreen pelo modo da sala. Numa sala
  Modificada sem a GPU, o widescreen fica ligado na RAM (para igualar ao outro) e a imagem sai esticada, com
  aviso no log. Fechar a janela manda `Saida`; quem fica recebe o motivo.
- **Linha de comando:** `--online-criar classico|modificado`, `--online-entrar CODIGO`, `--online-servidor URL`,
  `--online-codigo-arquivo ARQ` (grava o código, para o roteiro de teste).
- **`ferramentas/testar_online.ps1`:** sobe o servidor local, roda duas instâncias sem janela (jogador 1 com
  `fase1.txt`, jogador 2 com `roteiros/online_jogador2.txt`) e compara os hashes de RAM quadro a quadro.
- **Protótipo da fase 10 removido:** `Netplay.cs`, `NetplayTests` e o teste de TCP do `ConfiguracaoTests`.
- **Testes (`OnlineTests`, com o servidor real em porta local):**
  - lockstep de 900 quadros: os dois veem as mesmas entradas, com o atraso certo;
  - dessincronia avisada aos dois com o quadro; saída do outro; tempo limite;
  - erros em português (sala inexistente, código inválido, disco ou versão diferentes, sem disco, servidor fora);
  - a janela lê as duas portas do lockstep.
- **Falta (precisa do disco, que este ambiente não tem):** `testar_online.ps1` com 20000 quadros nos dois modos
  e a regra 2.

## T14.5 — Launcher: seção ONLINE

**Passos:**
1. Telas e fluxo:
   - **CRIAR SALA:** escolher Clássico ou Modificado; mostra o código grande, com botão de copiar, e
     "Aguardando o segundo jogador".
   - **ENTRAR NA SALA:** digitar ou colar o código.
   - **Estado:** conectando, pareado, ping, ou o erro em português (versão diferente, disco diferente,
     sala não existe, servidor fora do ar).
2. **Endereço do servidor:** `wss://ff1.signa-app.net/sala` vem como padrão, configurável em
   `ConfiguracaoOnline`, com teste de conexão (`/saude`) na tela.
3. Tirar o "EXP." da seção quando a T14.6 passar.

**Verificação:**
- Testes de configuração e do fluxo, com servidor local.
- Capturas das telas: criar, código, aguardando, pareado e erro.
- Regra 2.

**Feito (2026-11-22):**
- **`EditorOnlineRaylib.cs`** (substitui a tela EXPERIMENTAL de IP e porta):
  - **CRIAR SALA:** esquerda/direita escolhe Clássico ou Modificado; ENTER cria. A tela mostra o código grande,
    "C copia o código", o modo e o ping, com ESC para cancelar (a sala fecha no servidor).
  - **ENTRAR NA SALA:** digitar ou colar (CTRL+V) o código; letras fora do alfabeto são ignoradas.
  - **SERVIDOR:** padrão `wss://ff1.signa-app.net/sala`; digitar ou colar outro, DELETE volta ao padrão e ENTER
    testa pelo `/saude`.
  - **ESTADO:** conectando, aguardando, pareado ou o erro do servidor em português.
  - Tudo escala com a janela (de 960×540 a 4K).
- **`FluxoOnline`:** o estado da tela sem Raylib, testado sem janela.
- **Launcher:** ao parear, devolve `JogarOnline` e o jogo abre com a sessão. Quando a partida acaba, a seção ONLINE
  reabre com o motivo (o outro saiu, dessincronia, tempo esgotado).
- **`ConfiguracaoOnline`:** `Servidor`, `UltimoModo` e `UltimoCodigo`. Uma configuração antiga do protótipo carrega
  sem erro.
- **Capturas:** `FF1.App --capturar-online menu|entrar|codigo|pareado|erro|fim ARQUIVO LARGURA ALTURA`.
- **Testes:** fluxo da tela (código digitado e colado, modo, servidor inválido e padrão), criar, entrar e cancelar com
  o servidor local, configuração antiga.
- O "EXP." do menu continua até a T14.6.

## Correções depois do primeiro teste com o jogo (2026-11-23)

O usuário testou com o jogo de verdade, numa sala Modificada: "Os dois jogos se desencontraram no quadro 30".

- **Causa encontrada:** o estado estático da máquina emulada passava de uma partida para a outra no mesmo
  launcher. O `Boot` zerava a RAM, a CPU e o GTE, mas não a tabela de eventos da PsyQ (sem `CloseEvent`, a
  segunda partida recebe outros números de evento, que o jogo guarda na RAM), nem os contadores, a SPU, o
  DMA, a música do CD e o resto do que os save states guardam. Quem já tinha aberto uma partida antes
  começava com a RAM diferente do outro, e o primeiro hash comparado (quadro 30) já divergia. Os roteiros de
  regressão nunca viram isso porque cada um roda num processo novo.
- **Correção:** `EstadosSalvos.ReiniciarMaquina()`, chamado no começo do `Boot`. Na primeira partida do
  processo, fotografa todo o estado de `CamposSalvos`; nas seguintes, restaura a foto. Também evita a
  "tabela de 16 eventos cheia" depois de várias partidas locais seguidas.
- **Identidade com o sumário do CD:** o campo `Jogo` passou a ser o SHA-256 do `GAME.EXE` junto com as faixas
  da imagem (número, início e tamanho). Imagens com faixas diferentes, por exemplo uma sem as músicas, são
  recusadas antes de parear ("Discos diferentes").
- **Diagnóstico, se acontecer de novo:**
  - cada PC guarda a RAM dos últimos 8 quadros com hash;
  - numa dessincronia, grava a do quadro citado em
    `%LOCALAPPDATA%\FightingForce1\dessincronias\dessincronia-SALA-quadroN-jogadorJ.ram` (nada vai ao servidor);
  - `ferramentas/comparar_ram.py` lista as faixas de endereços diferentes entre os dois arquivos.
- **Tela ONLINE em abas,** a pedido do usuário:
  - **CRIAR SALA:** modo em dois cartões e o botão CRIAR SALA;
  - **ENTRAR NA SALA:** código em cinco caixas e o botão ENTRAR;
  - servidor com o botão TESTAR e o botão VOLTAR;
  - tudo clicável com o mouse; TAB troca de aba.
- **Contador da expiração:**
  - `SalaCriada` ganhou `ExpiraEm` (segundos, opcional: com um servidor antigo o cliente conta 10 min);
  - a tela da sala mostra "A sala expira em M:SS" e uma barra que esvazia (vermelha no último minuto).
  - O servidor precisa ser republicado para mandar o valor dele. O Coolify republica sozinho, porque
    `FF1.Rede` e `FF1.Servidor` mudaram.
- **Tela DISCO:** o botão PROCURAR... (ou CTRL+O) abre a janela "Abrir arquivo" do Windows (`comdlg32`, sem
  WinForms). No Linux usa o `zenity`, se estiver instalado.

## T14.6 — Teste real pela internet

**Passos:**
1. Duas máquinas em redes diferentes (por exemplo, o PC do usuário e o notebook em outra rede ou no 4G),
   usando o pacote do jogador (T13.5) e o servidor publicado.
2. Jogar uma fase inteira em cada modo, registrando ping, atraso usado, quadros de espera e se houve
   dessincronia.
3. Ajustar o atraso padrão e os tempos limite com os números medidos.

**Verificação:**
- Relatório do teste em `docs/` (ping, atraso, esperas, dessincronias: zero esperado).
- Ajustes aplicados.
- Pacote do jogador regenerado.

## Futuro (fora da Fase 14)

- **Rollback** (prever a entrada do outro e corrigir), para sensação de jogo local mesmo com ping alto. A base
  são os save states da T12.4, mas hoje eles só funcionam no ponto seguro do quadro de jogo e precisariam
  salvar e carregar a cada quadro.
- **Lista pública de salas** ("procurar partida"), além do código.
- **Transporte UDP** como alternativa ao WebSocket, se o ping justificar.
