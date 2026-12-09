# Fighting Force — porte para PC em C#

[![CI](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/actions/workflows/ci.yml/badge.svg)](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/actions/workflows/ci.yml)
[![Licença: MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue.svg)](LICENSE)

Porte para Windows do **Fighting Force** (PlayStation, Core Design, 1997), o beat 'em up 3D de Hawk, Mace,
Smasher e Alana. O código do jogo foi descompilado do `GAME.EXE` original e reescrito em C#, função por função,
e conferido contra o original rodando num interpretador MIPS. O resultado roda o jogo inteiro em C#, igual
ao PlayStation quadro a quadro, com melhorias opcionais de PC (até 8x de resolução, widescreen, 60 FPS, texturas
HD) e jogo online para dois jogadores.

> **English:** a C# port of the PlayStation game *Fighting Force* (1997). All 931 functions of the original
> `GAME.EXE` were decompiled with Ghidra and rewritten in C#, then verified against the original code running
> on a MIPS interpreter written for this project (function by function, and frame by frame over the whole game). The port is frame-for-frame identical to the PlayStation and
> adds optional PC features (up to 8x internal resolution, widescreen, 60 FPS, HD textures) and online co-op over
> a small ASP.NET Core server with deterministic lockstep. No game files are included: you need your own disc.

### ⬇️ [Baixar o jogo para Windows (FightingForce1-PC-win-x64.zip)](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/releases/latest/download/FightingForce1-PC-win-x64.zip)

Versão mais recente e notas em [Releases](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/releases/latest).

> **Nenhum arquivo do jogo vem neste repositório.** Para jogar você precisa da imagem do **seu** disco do
> Fighting Force (versão americana, SLUS-00433).

> [!NOTE]
> **Projeto de fãs, sem fins lucrativos.** Este porte não tem vínculo com a Core Design, a Eidos nem com os
> atuais donos dos direitos de *Fighting Force*, e não é endossado por eles. *Fighting Force* e seus personagens
> são marcas e obras dos respectivos donos. O repositório não contém arquivos do jogo, foi feito para estudo,
> preservação e interoperabilidade, e só funciona com uma cópia original do disco. A licença MIT cobre o código
> escrito para este projeto, não o jogo original. Se você é detentor dos direitos e tem alguma objeção,
> [abra uma issue](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/issues) para conversarmos.
>
> *English: unofficial, non-commercial fan project, not affiliated with or endorsed by the rights holders of
> Fighting Force. No game files are included; you need your own original disc. The MIT license covers only the
> code written for this project.*

## Imagens

| O jogo em 1080p, 16:9 | Seleção de personagem em 4x |
|---|---|
| ![Primeira fase em 1080p widescreen](C%23FF1/docs/imagens/jogo-1080p-widescreen.png) | ![Seleção de personagem](C%23FF1/docs/imagens/selecao-personagem.png) |

**Original do PlayStation × perfil MODERNO** (mesmo quadro, mesma RAM):

![Original à esquerda, moderno à direita](C%23FF1/docs/imagens/original-x-moderno.png)

| Launcher | Opções de vídeo | Jogo online: saves guardados na sala |
|---|---|---|
| ![Launcher](C%23FF1/docs/imagens/launcher.png) | ![Opções de vídeo](C%23FF1/docs/imagens/launcher-video.png) | ![Tela ONLINE](C%23FF1/docs/imagens/launcher-online.png) |

## Como jogar

**Você precisa de:**

- Windows 10 ou 11, 64 bits (o .NET já vem dentro do pacote, não precisa instalar nada);
- placa de vídeo com OpenGL 3.3;
- a imagem do seu disco em `.cue` + `.bin` (Redump com um `.bin` por faixa, `.bin`/`.img` único ou `.ecm`).

**Passos:**

1. [Baixe o `FightingForce1-PC-win-x64.zip`](https://github.com/raphaeltv99/Fighting-Force-1-Port-C-Sharp/releases/latest/download/FightingForce1-PC-win-x64.zip), descompacte em
   qualquer pasta e abra `FF1.App.exe`. Para compilar a partir do código, veja [`C#FF1/README.md`](C%23FF1/README.md).
2. No launcher, entre em **DISCO**, clique em **PROCURAR** e escolha o `.cue` do jogo (ou arraste o arquivo para
   a janela). A tela confirma se a imagem foi reconhecida.
3. Volte com `ESC` e escolha **JOGAR**.

Em **CONTROLES** você configura teclado e gamepad, em **VÍDEO** a resolução, o widescreen, os 60 FPS e os
filtros, e em **SAVES** os perfis e os save states (`F5` salva, `F8` carrega).

## Jogar online

O servidor já está pronto e no ar em **`ff1.raphaeldev.tech`**: não é preciso configurar IP, porta nem roteador.
Os dois jogadores só precisam do mesmo pacote do jogo e do mesmo disco.

1. **Quem cria:** launcher → **ONLINE** → aba **CRIAR / ABRIR SALA** → **CRIAR SALA NOVA**. O servidor gera um
   código de 8 letras (por exemplo `K7P2-XM4Q`). Escolha "Começar do início" ou um save e clique em
   **CRIAR SALA**. Passe o código ao outro jogador (`C` copia).
2. **Quem entra:** launcher → **ONLINE** → aba **CONECTAR**, digite ou cole o código e clique em **CONECTAR**.
3. O jogo abre nos dois PCs. Quem criou é o jogador 1 e quem conectou é o jogador 2.

O código é a chave da sala: os saves feitos na partida ficam guardados no servidor (os 10 últimos) e a sala
abre de qualquer PC com o mesmo código. Quer rodar o seu próprio servidor? Veja [`servidor/README.md`](servidor/README.md).

## Desafios técnicos

- **Descompilar sem errar:** as 931 funções do `GAME.EXE` vieram do C gerado pelo Ghidra. Para conferir cada
  tradução, o projeto tem um interpretador MIPS R3000 que roda o executável original: as funções em C# rodam
  lado a lado com as originais, a partir do mesmo estado, e a RAM das duas é comparada byte a byte.
- **RAM emulada:** o C# trabalha sobre os mesmos 2 MB de RAM do PlayStation, nos mesmos endereços. Isso deixou a
  tradução quase linha por linha e permite provar que o porte é idêntico ao original quadro a quadro, em roteiros
  de dezenas de milhares de quadros.
- **O hardware do PlayStation em C#:** GPU (com rasterizador por CPU e renderizador por placa de vídeo), GTE
  (geometria 3D), CD com faixas de música, SPU (som), controles e cartão de memória, com os nomes do SDK original.
- **Melhorias sem mudar o jogo:** resolução interna até 8x, geometria precisa, 60 FPS interpolados e texturas HD
  só mudam a imagem; a lógica e a RAM continuam iguais às do console.
- **Online determinístico:** como o jogo é determinístico, só os botões viajam pela rede (lockstep com atraso de
  entrada). Os dois PCs mandam ao servidor um hash da RAM, e qualquer dessincronia para a partida.

Os detalhes estão em [`C#FF1/README.md`](C%23FF1/README.md).

## Documentação

| Para quem | Onde |
|---|---|
| Quem quer compilar, entender a arquitetura ou contribuir | [`C#FF1/README.md`](C%23FF1/README.md) |
| Quem quer rodar ou publicar o servidor online | [`servidor/README.md`](servidor/README.md) |
| O texto que vai junto do pacote do jogador | [`C#FF1/distribuicao/LEIA-ME_JOGADOR.txt`](C%23FF1/distribuicao/LEIA-ME_JOGADOR.txt) |

## Licença e créditos

O código, as ferramentas e a documentação deste porte estão sob a [licença MIT](LICENSE). Ela permite usar,
modificar e redistribuir, desde que o aviso de copyright com o nome do autor seja mantido. Se você usar este
projeto ou partes dele, dê o crédito a **Raphael ([@raphaeltv99](https://github.com/raphaeltv99))** com um link
para este repositório.

Fighting Force é marca e propriedade dos seus detentores. A licença não cobre o jogo: nenhum arquivo dele está
neste repositório, e para jogar é preciso uma cópia própria do disco original.
