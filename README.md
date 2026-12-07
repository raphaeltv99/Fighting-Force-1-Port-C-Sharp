# Fighting Force — porte para PC em C#

Porte para Windows do **Fighting Force** (PlayStation, Core Design, 1997), o beat 'em up 3D de Hawk, Mace,
Smasher e Alana. O código do jogo foi descompilado do `GAME.EXE` original e reescrito em C#, função por função,
comparando cada uma com o original rodando num interpretador MIPS. O resultado roda o jogo inteiro em C#, igual
ao PlayStation quadro a quadro, com melhorias opcionais de PC (até 8x de resolução, widescreen, 60 FPS, texturas
HD) e jogo online para dois jogadores.

> **Nenhum arquivo do jogo vem neste repositório.** Para jogar você precisa da imagem do **seu** disco do
> Fighting Force (versão americana, SLUS-00433).

## Imagens

| O jogo em 1080p, 16:9 | Seleção de personagem em 4x |
|---|---|
| ![Primeira fase em 1080p widescreen](C%23FF1/docs/capturas/t15-3-jogo-hud-hd-4x-16por9.png) | ![Seleção de personagem](C%23FF1/docs/capturas/t15-1-selecao-moderno-4x-4por3.png) |

| Launcher | Jogo online: sala com os saves guardados no servidor |
|---|---|
| ![Launcher](C%23FF1/docs/capturas/launcher-fonte-barlow-1280x720.png) | ![Tela ONLINE do launcher](C%23FF1/docs/capturas/t18-online-campanha.png) |

## Como jogar

**Você precisa de:**

- Windows 10 ou 11, 64 bits (o .NET já vem dentro do pacote, não precisa instalar nada);
- placa de vídeo com OpenGL 3.3;
- a imagem do seu disco em `.cue` + `.bin` (Redump com um `.bin` por faixa, `.bin`/`.img` único ou `.ecm`).
  Uma `.iso` não serve, porque não guarda as faixas de música.

**Passos:**

1. Descompacte o pacote do jogo (`FightingForce1-PC-win-x64`) em qualquer pasta e abra `FF1.App.exe`.
   Para gerar o pacote ou compilar a partir do código, veja [`C#FF1/README.md`](C%23FF1/README.md).
2. No launcher, entre em **DISCO**, clique em **PROCURAR** e escolha o `.cue` do jogo (ou arraste o arquivo para
   a janela). A tela confirma se a imagem foi reconhecida.
3. Volte com `ESC` e escolha **JOGAR**.

Em **CONTROLES** você configura teclado e gamepad, em **VIDEO** a resolução, o widescreen, os 60 FPS e os
filtros, e em **SAVES** os perfis e os save states (`F5` salva, `F8` carrega).

## Jogar online

O servidor já está pronto e no ar em **`ff1.signa-app.net`**: não é preciso configurar IP, porta nem roteador.
Os dois jogadores só precisam do mesmo pacote do jogo e do mesmo disco.

1. **Quem cria:** launcher → **ONLINE EXP.** → aba **CRIAR / ABRIR SALA** → **CRIAR SALA NOVA**. O servidor gera um
   código de 8 letras (por exemplo `K7P2-XM4Q`). Escolha "Começar do início" ou um save e clique em
   **CRIAR SALA**. Passe o código ao outro jogador (`C` copia).
2. **Quem entra:** launcher → **ONLINE EXP.** → aba **CONECTAR**, digite ou cole o código e clique em **CONECTAR**.
3. O jogo abre nos dois PCs. Quem criou é o jogador 1 e quem conectou é o jogador 2.

O código é a chave da sala: os saves feitos na partida ficam guardados no servidor (os 10 últimos) e a sala
abre de qualquer PC com o mesmo código. Quer rodar o seu próprio servidor? Veja [`servidor/README.md`](servidor/README.md).

## Documentação

| Para quem | Onde |
|---|---|
| Quem quer compilar, entender a arquitetura ou contribuir | [`C#FF1/README.md`](C%23FF1/README.md) |
| Quem quer rodar ou publicar o servidor online | [`servidor/README.md`](servidor/README.md) |
| O texto que vai junto do pacote do jogador | [`C#FF1/distribuicao/LEIA-ME_JOGADOR.txt`](C%23FF1/distribuicao/LEIA-ME_JOGADOR.txt) |

## Aviso legal

Fighting Force é marca e propriedade dos seus detentores. Este projeto não distribui nenhum arquivo do jogo e
exige uma cópia própria do disco original.
