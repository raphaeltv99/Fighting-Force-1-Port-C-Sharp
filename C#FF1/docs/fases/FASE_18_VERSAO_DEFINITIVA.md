# Fase 18 — Versão definitiva

Pedido do usuário em 2026-11-28: fechar uma versão com tudo funcionando na `main`, executada **antes da T14.6**.
Branch `feature/fase-18-versao-definitiva`, criada a partir da `main` (Fase 14). Entram:
- a Fase 15 inteira;
- a correção do save no cartão de memória;
- o online só com sala CLÁSSICA;
- as correções do launcher pedidas pelo usuário;
- as campanhas online com os saves guardados no servidor.

Ficam **fora** desta fase:
- a Fase 17 (remaster da rua inicial), que continua na branch `feature/fase-17-remaster-rua-inicial`, já no GitHub;
- o protótipo da Godot (Fase 16), descartado pelo usuário e guardado em `_backup/fase16_godot_2026-11-28.zip`.

## Decisões do usuário (2026-11-28)

**Modo das salas**
- Só salas CLÁSSICAS nesta versão.
- O launcher não oferece mais a escolha, e o widescreen não aparece no online.
- O protocolo e o servidor continuam com o campo "modo", porque o MODIFICADO volta numa versão futura.

**Verificação**
- A regressão longa FIEL×MIPS (regra 2: fase1 + reset + demo, horas) **não** é rodada: o usuário considera ineficaz.
- No lugar dela: build Release, a suíte `dotnet test` e execuções curtas do jogo.

**Publicação do servidor**
- O servidor tem CI/CD no Coolify: subir para a `main` publica o servidor novo.
- O merge na `main` só acontece com a confirmação do usuário.
- Cliente e servidor saem juntos. Versões de protocolo diferentes são recusadas com mensagem clara.

**Campanhas online**, desenho aprovado na conversa:
- **Código da sala:** é a chave da campanha, com 8 caracteres sem letras ambíguas, em dois grupos (`K7P2-XM4Q`).
  - Um código nunca é reaproveitado, nem depois de expirar.
  - O servidor limita as tentativas de código errado por IP.
- **Criar:** "Criar sala nova" (o servidor gera o código) ou "Abrir sala existente" (digitar o código).
  - Quem abre vê os saves da campanha e "Começar do início", escolhe um e clica em CRIAR. A sala fica aberta esperando o outro.
- **Entrar:** quem entra digita o mesmo código e só vê CONECTAR, sem lista de saves.
- **Sala ocupada:** se a sala daquele código já estiver aberta esperando, quem tenta criar é avisado e convidado a conectar.
- **Saves no servidor:** guardados por sala, os **10 últimos**, cada um com data e fase.
  - Quem joga de qualquer PC, com o código, acessa os saves.
- **Gravação:** quando o jogo salva no cartão, os dois PCs mandam a impressão digital (hash) do cartão. Quem criou a sala manda o arquivo.
  - O servidor só guarda se as impressões baterem.
- **Começo da partida:** os dois começam com o mesmo cartão, que o servidor repassa, e conferem o hash antes de jogar.
- **Botões da lista:**
  - "Enviar save deste PC" coloca um save local na campanha.
  - "Baixar cópia" grava um save da campanha no PC, como reserva.
- **Expiração:**
  - Os saves são apagados 6 meses depois da **última partida** naquela sala.
  - Uma rotina diária do servidor faz a limpeza.
  - O launcher avisa quando falta menos de um mês.
- **`salas.txt`:**
  - Fica em `%LOCALAPPDATA%\FightingForce1\salas.txt`, nos dois PCs.
  - Tem uma linha por sala criada ou conectada: data, código, modo, papel e apelido opcional.
  - Nunca é apagado pelo jogo. Também alimenta "Salas recentes" no launcher.

## Tarefas

### T18.0 Planejar, criar a branch e juntar a Fase 15 e a correção do save
Merge de `feature/fase-15-modernizacao-grafica` e cherry-pick da correção `open` só com FCREAT, já na branch 17.
**Verificação:**
- build Release sem avisos;
- suíte completa (8.680 testes).

### T18.1 Online só com sala CLÁSSICA
Feito na tela ONLINE, em `ConfiguracaoOnline`, em `--online-criar` e no resumo do menu.
**Verificação:** testes `OnlineTests`, `RedeTests` e `ServidorTests`.

### T18.2 Correções do launcher pedidas pelo usuário
- Segunda partida pelo mesmo launcher não abria: `Despacho.Registrar` acusava endereço duplicado. Agora `Boot` limpa a tabela.
- Opções de vídeo "voltavam ao padrão": o ENTER que abre a seção era lido de novo no primeiro quadro dela e reaplicava o perfil MODERNO. Havia o mesmo defeito em DISCO, que fechava, e em ONLINE, que confirmava. O launcher passou a descartar esse toque.
- O resumo do menu principal era texto fixo. Agora é montado da configuração.

**Verificação:**
- `NativeBootTests.Duas_partidas_seguidas_no_mesmo_processo_rodam`;
- `LauncherResumoTests`;
- ciclo launcher→jogo→launcher→jogo com janela, com prints iguais nas duas partidas.

### T18.3 Protocolo e servidor das campanhas
Mensagens novas e versão nova do protocolo. O servidor guarda as campanhas em SQLite num volume persistente e cuida de:
- códigos únicos para sempre;
- os 10 últimos saves por sala;
- limite de tamanho dos saves;
- limite de tentativas por IP;
- a limpeza diária das salas paradas há 6 meses;
- o repasse do cartão escolhido.

**Verificação:** `ServidorTests` com campanhas (criar, abrir, código ocupado, salvar com hashes iguais e diferentes, histórico, expiração com relógio simulado, código nunca reaproveitado, versão antiga recusada) e `RedeTests` do codec.

### T18.4 Jogo: cartão da campanha na partida online
- A partida começa com o cartão escolhido, igual nos dois PCs, num cartão temporário.
- Ao salvar, os dois mandam o hash e quem criou manda o arquivo.

**Verificação:** `OnlineTests` com dois clientes, servidor local e um save carregado, de ponta a ponta.

### T18.5 Launcher: campanhas
Telas:
- criar sala nova ou abrir sala existente;
- lista de saves, com "Começar do início", "Enviar save deste PC" e "Baixar cópia";
- CONECTAR para quem entra.

Também: aviso de expiração, `salas.txt` e "Salas recentes".

**Verificação:**
- testes do fluxo sem Raylib;
- capturas das telas em 1280×720.

### T18.6 Save de 1 jogador em partida de 2
Investigar em `referencia/GAME` como o save restaura a quantidade de jogadores (byte +1 do save) e se o 2º jogador pode entrar depois. A lista avisa o que acontece.
**Verificação:** fatos com a função e o endereço anotados em `01_FATOS_VERIFICADOS.md`.

### T18.7 Pacote final e publicação
- Pacote para o jogador.
- Merge na `main`, com confirmação do usuário, o que publica o servidor pelo CI/CD.
- Conferência do `/saude` publicado.

**Verificação:**
- `gerar_pacote.ps1 -ApenasConferir`;
- `/saude` com o protocolo novo.

### T18.8 Painel do servidor (pedido do usuário, antes da T18.7)
`/painel` com senha (variável `Servidor__SenhaPainel` no Coolify, definida pelo usuário): salas de agora, histórico de partidas, campanhas e números, com o visual do jogo. "Quem jogou" vem do campo SEU NOME do launcher; nenhum IP é guardado; o histórico é apagado depois de 6 meses.
**Verificação:** `ServidorTests` do painel e o painel aberto no navegador com um servidor local e uma partida real.

### Depois desta fase
- Tela preta numa fase, informada pelo usuário: fica para depois, com uma gravação dele.
- T14.6: teste real pela internet.
