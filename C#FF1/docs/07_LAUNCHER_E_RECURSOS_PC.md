# Launcher e recursos de PC — decisões de produto

Decisão do usuário em 2026-11-16: pausar o porte sequencial das funções e construir uma tela de opções
antes do jogo. O porte continua disponível sob demanda, sem bloquear esta frente.

## 1. Princípios

- O jogo original permanece fiel; o launcher é uma camada de PC em `FF1.App`/`FF1.Psx`.
- O modo híbrido é suportado oficialmente e foi o modo padrão desta etapa. Desde a T11.6 o launcher
  inicia o jogo no modo nativo; o híbrido segue disponível pela linha de comando (`--modo hibrido`).
- Testes automatizados e `--sem-janela` nunca dependem de interação com o launcher.
- Configuração tem versão, valores padrão seguros e recuperação de corrupção.
- Nenhuma opção pode destruir saves ou esconder dessincronização online.
- Usar Raylib e bibliotecas do .NET já disponíveis. Dependências novas exigem autorização.

## 2. Experiência visual

O launcher deve comunicar Fighting Force 1 antes mesmo de o jogo iniciar: cidade hostil, metal, concreto,
faixas de alerta, vermelho escuro e âmbar sobre fundos frios. A composição usa painéis largos, cortes
diagonais, ruído/grão discreto e movimentos rápidos, sem sacrificar legibilidade.

Estrutura sugerida:

```text
┌──────────────────────────────────────────────────────────────┐
│ FIGHTING FORCE                         perfil • controle • ● │
├───────────────────┬──────────────────────────────────────────┤
│ JOGAR             │                                          │
│ CONTROLES         │  painel da opção atual                   │
│ VÍDEO             │  prévia / valores / ajuda contextual     │
│ SAVES             │                                          │
│ ONLINE       EXP. │                                          │
│ SAIR              │                            A confirmar    │
└───────────────────┴──────────────────────────────────────────┘
```

O visual final será produzido e aprovado durante a fase 10 na `main`. Ativos novos precisam ter origem e
licença registradas; formas, fundos e efeitos gerados em código são preferíveis no primeiro incremento.

## 3. Configuração e precedência

Ordem de decisão:

1. argumentos explícitos de linha de comando;
2. escolha feita na sessão atual do launcher;
3. arquivo persistente do usuário;
4. padrões seguros do projeto.

O arquivo não guarda estado do jogo, apenas preferências da plataforma. Deve incluir versão de esquema
para migração futura.

## 4. Controles

- Um perfil para cada jogador.
- Teclado e gamepad podem coexistir.
- O resultado final continua sendo a máscara digital de 16 botões que o PS1 espera.
- A tela mostra o botão físico pressionado e a ação PS1 correspondente.
- Conflitos são destacados antes de salvar.

## 5. Vídeo

Há duas metas diferentes:

- **apresentação:** resolução da janela, fullscreen, proporção, escala e filtro; viável imediatamente;
- **renderização interna em alta resolução:** altera o rasterizador do PS1 e pode criar costuras,
  mudanças de precisão e divergências visuais; somente depois, como opção experimental e reversível.

O padrão continua 4:3 e fiel ao PS1.

Implementado em T10.9: o filtro **Bicúbico** faz upscale por shader na GPU e é a opção recomendada para
1080p e 4K. `Nearest` preserva pixels duros e `Bilinear` permanece como alternativa mais leve. O filtro
bicúbico melhora gradientes, diagonais e contornos sem modificar a VRAM ou o estado emulado.

T10.10 iniciou a resolução geométrica interna experimental em `1x`, `2x`, `3x` ou `4x`. O rasterizador
mantém duas representações: a VRAM canônica de 1024×512 que o jogo endereça e uma VRAM de apresentação
ampliada, com até 4096×2048 pixels. Triângulos, Gouraud, texturas, retângulos, linhas, limpezas e
transferências são refletidos na representação ampliada; a janela apresenta esta última.

Não é seguro apenas trocar as dimensões da VRAM canônica: coordenadas, páginas de textura, CLUTs,
uploads, cópias e efeitos de framebuffer do jogo usam diretamente o espaço fixo do PS1. A representação
paralela oferece mais memória e subpixels sem reinterpretar esses endereços. Efeitos que usam o próprio
framebuffer como textura ainda recorrem à cópia nativa ampliada e podem perder detalhe; por isso o modo
continua marcado como experimental. `2x` é o ponto inicial recomendado; `4x` aumenta bastante o custo do
rasterizador em CPU.

T12.1 acrescentou **GEOMETRIA PRECISA** (desligada por padrão; `--geometria-precisa`): o rasterizador
ampliado usa a posição de tela com fração que o GTE calcula antes de arredondar, o que tira o "tremido" dos
polígonos. Exige escala interna ≥ 2 (ligar em 1x sobe para 2x; voltar a 1x desliga a opção). Só a
apresentação muda: RAM e VRAM canônicas ficam iguais à referência.

T12.2 acrescentou **TEXTURAS EM PERSPECTIVA** (desligadas por padrão; `--texturas-perspectiva`): no
rasterizador ampliado, UV e cor são interpolados com correção de perspectiva usando a profundidade (SZ) que a
geometria precisa guarda; chão e paredes deixam de entortar. Ligar a opção liga a geometria precisa (e 2x);
desligar a geometria ou voltar a 1x desliga a perspectiva. Triângulos com algum vértice sem profundidade
conhecida (por exemplo, 2D/HUD) usam a interpolação linear de sempre. Também só apresentação.

**Renderizador (T12.6).** Com resolução interna de 2x ou mais, a imagem ampliada é desenhada pela placa
de vídeo (`JanelaRaylib.Gpu.cs`, OpenGL 3.3). Esse é o padrão, e configurações antigas migram para ele na
versão 3 do arquivo. A opção RENDERIZADOR na tela Vídeo escolhe entre GPU e CPU.
- **Fidelidade:** a VRAM do jogo (1x) continua desenhada pela CPU. A placa lê as texturas de uma cópia dela
  e reproduz texturas de 4, 8 e 15 bits com CLUT, janela de textura, modulação de cor e os quatro modos de
  semitransparência (em dois passes), além da geometria precisa e da perspectiva.
- **Desenhado a partir da cópia em 1x:** envios para a VRAM, preenchimentos, cópias, linhas e primitivas
  com bit de máscara.
- **Texturas HD (T12.10):** valem também na placa. Só o modo de catálogo (`--catalogar-texturas`) usa o
  caminho antigo.
- **Escala (T12.9):** até 8x com a placa (até 4x na CPU). Quando a imagem interna é maior que a tela, ela é
  reduzida com mipmaps.

**Perfis gráficos (T15.2).** A primeira opção da tela Vídeo agrupa os controles existentes sem ocultá-los:
- **FIEL:** 4:3, resolução interna 1x, filtro `Nearest`, sem geometria precisa, perspectiva, widescreen,
  texturas HD ou interpolação. Não altera modo de tela, resolução da janela, VSync nem pasta HD.
- **MODERNO:** 4:3, GPU, resolução interna 4x, geometria precisa, texturas em perspectiva e filtro `Fxaa`.
  Texturas HD dependem de pacote externo e continuam independentes. Widescreen altera a projeção e os
  pacotes na RAM, por isso continua como ajuste individual; 60 FPS fica fora do perfil até a T15.7.
- Alterar um controle do conjunto faz a tela mostrar **PERSONALIZADO**. Esse nome é calculado pelos campos,
  não um terceiro conjunto salvo; a migração da configuração v3 para v4 preserva todas as escolhas.
- **Linha de comando:** `--perfil-grafico fiel` ou `--perfil-grafico moderno`. Opções específicas no
  mesmo comando têm precedência, independentemente da ordem dos argumentos.
- **Capturas pareadas:** `--comparar-capturas FIEL.png MODERNO.png SAIDA.png` grava um painel com a primeira
  imagem, a segunda e a diferença RGB ampliada, e imprime porcentagem, média, máxima e pixels acima de 24.

**Widescreen 16:9 (T12.7).** Opção WIDESCREEN 16:9 na tela Vídeo, ou `--widescreen`.
- **Efeito:** a cena 3D mostra mais nas laterais sem esticar (projeção Hor+ no GTE), e HUD, textos e menus
  ficam em 4:3, centralizados.
- **Requisitos:** exige o renderizador GPU e liga a geometria precisa.
- **Segurança:** os polígonos a mais vão para buffers de desenho numa RAM extra do PC (512 KB), então nunca
  transbordam sobre os dados da fase, seja qual for o hardware.

**60 FPS por interpolação (T12.8).** Opção 60 FPS (INTERPOLADO) na tela Vídeo, ou `--60fps`.
- **Efeito:** o jogo continua calculando a 30 quadros/s. A placa de vídeo desenha um quadro intermediário,
  com os modelos 3D na posição média entre dois quadros do jogo, e o movimento fica a 60.
- **Só apresentação:** a RAM do jogo fica idêntica.
- **Requisitos:** exige o renderizador GPU e liga a geometria precisa.
- **Imagem:** em 18000 quadros da fase1, a imagem da placa difere da CPU em 0,13% dos pixels.
- **Medição:** 3000 quadros com janela, sem limite de FPS:

| Escala | CPU | Placa de vídeo |
|---|---|---|
| 2x | 68 quadros/s | 377 quadros/s |
| 4x | 20 quadros/s | 347 quadros/s |

- **Opções de teste:** `--renderizador-gpu` e `--renderizador-cpu` escolhem o renderizador.
  `--capturar-interna arquivo` salva a imagem interna do quadro `--capturar-em`. `--sem-limite-fps` tira o
  VSync e o limite de FPS, para medição.

A tela Vídeo mostra no topo o que faz cada opção (T12.5).

## 5b. Disco (T13.3)

O jogo roda a partir da imagem do disco do próprio jogador (Fighting Force, EUA, SLUS-00433). Nenhum arquivo
do jogo vem com o programa.
- **Escolher a imagem:** na seção DISCO do launcher, arraste o `.cue` (ou o `.bin`) para a janela ou cole o
  caminho com CTRL+V. O estado aparece na hora: reconhecido, sem música ou incompatível, com o motivo.
- **Formatos aceitos:** `.cue` com um ou vários `.bin` (Redump), e `.bin` sozinho (sem música).
- **Formato recusado:** `.iso`, porque não guarda os setores completos do PS1 nem as faixas de música.
- **JOGAR:** fica bloqueado até haver uma imagem válida.
- **Linha de comando:** `--disco CAMINHO`. Em desenvolvimento, sem imagem escolhida, vale a pasta
  `C#FF1/dados`.

## 6. Saves

Os cartões atuais ficam em `saves/bu00` e `saves/bu10` junto ao executável. O launcher passará a escolher
uma raiz gravável por usuário, mantendo o conteúdo e os nomes usados pela plataforma atual. Perfis são
pastas/conjuntos de cartões, não alterações no formato interno do jogo.

Toda operação destrutiva exige confirmação e backup recuperável.

**Save states (T12.4)**:
- **Ativação:** opção `SAVE STATES` na tela Saves, desligada por padrão (`Saves.EstadosAtivos`).
- **Teclas:** F5 salva, F8 carrega, F6 e F7 trocam o espaço (1 a 9). As teclas podem ser trocadas no
  arquivo de configuração (`Saves.TeclaSalvarEstado`, `TeclaCarregarEstado`, `TeclaEspacoAnterior`,
  `TeclaProximoEspaco`, com nomes de `KeyboardKey` do Raylib).
- **Arquivos:** `<perfil>/estados/estadoN.ff1estado`. O formato é o de `FF1.Psx/EstadosSalvos.cs`: versão,
  hash SHA-256 do `GAME.EXE` e conteúdo comprimido com seu próprio SHA-256.
- **Limitações:**
  - Só no modo nativo e só durante as fases. Salvar e carregar acontecem no ponto seguro, a entrada do
    `VSync` com a pilha `main > FUN_80014a34 > FUN_80058634`.
  - No título, nos menus e nas cenas, o pedido é recusado com uma mensagem.
  - Carregar fica bloqueado enquanto um roteiro é gravado (`--gravar-entrada`).
- **Testes:** `--salvar-estado Q:arquivo` e `--carregar-estado Q:arquivo` fazem o pedido no quadro Q.

## 7. Online

Fighting Force 1 já possui dois jogadores locais. O primeiro online deve transportar as entradas desses
dois jogadores entre duas instâncias, sem inventar lógica de multiplayer dentro do jogo.

O caminho de menor risco é lockstep com atraso de entrada:

```text
entrada local ─┐
               ├─ quadro N só avança quando as duas entradas chegam ─ jogo híbrido
entrada remota ┘                                      │
                                                     hash
                                                      │
                                         detectar dessincronização
```

Rollback não é a primeira versão: restaurar com segurança RAM, CPU, GTE, GPU, SPU, CD e estados da
plataforma é um projeto maior. Matchmaking e conexão através de NAT também exigem serviço externo ou
relay e não devem ser prometidos pelo protótipo ponto a ponto.

## 8. Porte sob demanda

Se qualquer módulo precisar conhecer ou interceptar lógica interna:

1. registrar qual comportamento depende da função;
2. localizar a função no C/assembly, sem adivinhar;
3. portar apenas a menor cadeia necessária na branch exclusiva de porte de funções;
4. executar toda a verificação da fase 9;
5. integrar somente depois de provar equivalência offline.

Configurações puramente de plataforma não justificam portar funções do jogo.

## 9. Estado entregue na fase 10

- O launcher abre antes do jogo e retorna quando a janela do jogo é fechada.
- A configuração fica em `%LOCALAPPDATA%\FightingForce1\configuracao.json` e recupera padrões seguros
  caso seja corrompida.
- Controles P1/P2, vídeo, perfis de saves e preferências online são persistentes.
- `F7` alterna alto contraste, `F8` reduz movimento e `+`/`-` ajustam a escala da interface.
- O teste de rede só conecta quando o usuário o aciona explicitamente.
- O online entregue é um protótipo técnico ponto a ponto: UDP, compatibilidade, lockstep, atraso,
  confirmação e detecção de dessincronização foram validados localmente. A ativação dentro de uma
  partida completa e a conexão pela internet continuam experimentais; não há matchmaking, relay,
  travessia automática de NAT ou rollback.

Para automação, `--sem-launcher` ignora a interface. `--sem-janela`, roteiros e comparações de hash
também continuam sem abrir o launcher.
