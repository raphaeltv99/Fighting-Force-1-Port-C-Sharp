# Fase 12 — Melhorias de qualidade (opcionais no launcher)

Autorizada pelo usuário em 2026-11-20, depois da Fase 11 (jogo 100% em C#, modo nativo padrão).
Ordem escolhida pelo usuário: geometria estável → carregamento rápido → save states → widescreen →
60 FPS. A distribuição exigindo a imagem do PS1 continua adiada (ver `PROGRESSO.md`).

## Regras desta fase (valem para todas as tarefas)

1. **Toda melhoria é opcional no launcher**, desligada por padrão, persistida na configuração
   (`ConfiguracaoUsuario`, com migração de versão) e também disponível por opção de linha de comando para
   testes. Desligada, o jogo é exatamente o da Fase 11.
2. **Com tudo desligado**, `comparar_nativo.ps1` tem de dar `IGUAIS` em `fase1.txt` 41400, `reset.txt`
   29000 e `demo.txt` 20000 ao fim de cada tarefa. Nenhuma tarefa pode enfraquecer essa referência.
3. Melhorias são camada de PC. Regras do jogo (dano, IA, física, pontuação, tempo de jogo) não mudam.
   Quando uma melhoria precisar de um valor ou estrutura do jogo, ele vem do C de referência ou de
   `01_FATOS_VERIFICADOS.md`, com endereço citado — nunca adivinhado (regra 1).
4. Preferir melhorias que fiquem **só na apresentação** (VRAM paralela de alta resolução, saída da janela):
   assim a RAM e a VRAM canônicas não mudam e a comparação de quadros continua válida **com a opção
   ligada**. Quando a melhoria alterar a RAM, a tarefa diz isso e define outra verificação.
5. Cada tarefa registra capturas antes/depois em `docs/capturas/` e o custo medido (FPS em 600 quadros).
6. Se uma tarefa provar que a melhoria não é viável com fidelidade, registre a prova em `BLOQUEIOS.md`,
   pare e pergunte ao usuário — não entregue uma versão que quebre o jogo.

---

## T12.1 — Geometria precisa (vértices sem tremido)

**Problema:** o GTE calcula a posição de tela com fração (`mx`/`my` em `Gte.cs`, RTPS/RTPT) mas grava
`SXY` em inteiros de 16 bits; os polígonos "pulam" de pixel em pixel e tremem com a câmera.

**Abordagem (cache de vértices, só apresentação):**
1. No GTE, a cada `SXY` produzido por RTPS/RTPT, guardar num cache paralelo (fora da RAM emulada) a
   posição precisa (x, y com fração) e a profundidade (`SZ`), indexado pelo valor empacotado de `SXY`.
   O cache só é preenchido com a opção ligada e é zerado a cada quadro.
2. No rasterizador ampliado (`RasterizarTrianguloAlta`), ao desenhar um triângulo, procurar cada vértice
   no cache pelo seu (x, y) inteiro; se achar, usar a posição precisa. Sem correspondência, usar o inteiro
   (comportamento atual). Não mexer no rasterizador canônico de 1024×512.
3. Opção no launcher (tela Vídeo): `GEOMETRIA PRECISA`; linha de comando `--geometria-precisa`. Exige
   escala interna ≥ 2 (como as texturas HD, ligar a opção ajusta a escala para 2x se estiver em 1x).

**Verificação:** testes do cache (preenchimento por RTPS/RTPT, consulta, zerar por quadro, desligado não
preenche); teste do rasterizador ampliado com vértice fracionário; build 0 avisos; suíte; comparação
nativa dos três roteiros `IGUAIS` com a opção **desligada e ligada** (a RAM não muda); capturas 2x antes/
depois na mesma cena 3D; FPS em 600 quadros.

**Resultado:** `FF1.Runtime/GeometriaPrecisa.cs` + `Gte.RegistrarVerticePreciso` (recalcula em ponto
flutuante `OFX + H·IR1/SZ`, sem tocar registradores/flags) + `Gpu.CriarVertice`/`RasterizarTrianguloAlta`.
Achado: o jogo espera mais de um VBlank entre montar e desenhar o pacote; com duas gerações trocadas a cada
VBlank o cache estava sempre vazio na hora do desenho (0 acertos). Solução: cada entrada vale por até 4
VBlanks e, para a mesma palavra, vale a mais recente. No jogo real ~98,6% dos vértices desenhados acham a
posição precisa (fase1: 71,9 milhões × 1,08 milhão). Nativo × referência: fase1 41400, reset 29000 e demo
20000 IGUAIS com a opção desligada, e os mesmos hashes de RAM com a opção ligada em 2x. Custo: fase1 20000
quadros 2x sem janela 248,1 s → 283,4 s (+14%). Capturas: `capturas/t12-1-*.png`.

## T12.2 — Texturas com perspectiva correta

**Problema:** o PS1 interpola UV linearmente na tela; texturas de chão e paredes entortam.

**Abordagem:** usar a profundidade do cache da T12.1 para interpolar UV (e cor) com correção de
perspectiva no rasterizador ampliado. Vértices sem profundidade conhecida usam a interpolação atual.
Opção `TEXTURAS EM PERSPECTIVA` (depende de `GEOMETRIA PRECISA`); `--texturas-perspectiva`.

**Verificação:** teste dirigido com triângulo de profundidades diferentes (UV no centro corrigido);
mesma verificação de comparação, capturas e FPS da T12.1.

**Resultado:** `GeometriaPrecisa.PerspectivaAtiva` + `Gpu.RasterizarTrianguloAlta`: quando os três vértices
têm profundidade do cache, os pesos baricêntricos são divididos por SZ e renormalizados (UV e cor); sem
profundidade em algum vértice, interpolação linear. O canônico não muda. Opção na tela Vídeo, liga a
geometria precisa (e 2x); `ConfiguracaoVideo.TexturasPerspectiva`, `--texturas-perspectiva`. Testes: UV no
subpixel (50,25; 0,25) do triângulo Z 100/300/100 = 25 com perspectiva, 50 linear e 50 se faltar um Z; VRAM
canônica idêntica com e sem a opção. Nativo × referência fase1 41400, reset 29000 e demo 20000 IGUAIS com a
opção desligada e os mesmos hashes de RAM com ela ligada em 2x. Custo: fase1 20000 quadros 2x sem janela
275,7 s (só geometria) → 294,9 s (+7%; 67,8 quadros/s). Capturas: `capturas/t12-2-*.png` (≈43% dos pixels
da cena mudam, sem artefatos).

## T12.3 — Carregamento rápido

**Abordagem:** medir primeiro quantos quadros duram os carregamentos (título → fase 1, troca de fase) e
onde o tempo é gasto (`PsyQ.Cd.cs`: velocidade de leitura/latência emuladas). Se houver espera
emulada, a opção `CARREGAMENTO RÁPIDO` / `--carregamento-rapido` a reduz sem mudar a ordem nem o
conteúdo das leituras. Se o tempo vier do próprio jogo (descompressão, esperas de quadro), registrar e
não forçar.

**Atenção:** com a opção ligada a RAM chega aos mesmos estados em quadros diferentes, e os roteiros
gravados por quadro dessincronizam. Verificação com a opção ligada: os mesmos arquivos lidos na mesma
ordem (log do CD), carregamentos medidos antes/depois, demo de 20000 quadros sem erro. Desligada: regra 2.

**Resultado (medição; nenhuma opção criada):** o CD emulado não tem espera. `CdRead` copia os setores na
hora e `CdSync`/`CdReadSync` respondem "pronto" (`PsyQ.Cd.cs`). O relógio do jogo é virtual (avança por
quadro, `Plataforma.Ciclos`), e no modo nativo o código do jogo não consome tempo emulado. Medição com log
temporário em `CdRead` (removido), sem janela, roteiro por quadro:
- fase1 41400: 17 rajadas de leitura. Cada fase (MVS, INT, STAGE, SAMPS, MODELS, CHARS; cerca de 1000
  setores) é lida em **12 quadros (0,2 s)**. A tela inicial (FE) e a cena (C1) levam 6 quadros. As maiores
  rajadas, após o reset, levam 38 e 72 quadros (0,6 e 1,2 s).
- demo 20000: 31 rajadas, todas entre 0 e 20 quadros.

Esses quadros são do próprio jogo: ele chama `VSync` entre um arquivo e outro, por exemplo para animar a tela
de carregamento. Encurtá-los mudaria a lógica do jogo. Rodá-los sem a espera de 1/60 s economizaria no máximo
cerca de 1 s por carregamento. Pela regra desta tarefa ("se o tempo vier do próprio jogo, registrar e não
forçar"), nenhuma opção foi criada. O código não mudou, então a regra 2 vale como na T12.2.

## T12.4 — Save states

**Problema conhecido:** no modo nativo parte do estado vive na pilha do .NET (a cadeia de chamadas C#
entre `main` e o `VSync` do quadro). Salvar só a RAM não basta.

**Passos:**
1. Investigar e documentar a cadeia de chamadas no ponto de `VSync` dos laços principais (título, jogo,
   menus) e escolher **pontos seguros** onde o estado inteiro pode ser reconstruído (por exemplo, o topo do
   laço do jogo, retomado como no `longjmp` da `main`).
2. Serializar RAM, scratchpad, CPU, GTE, GPU (VRAM e registradores), SPU, CD, DMA, contadores e plataforma,
   com versão e hash do `GAME.EXE`.
3. Teclas de salvar/carregar e espaços (slots) configuráveis; opção `SAVE STATES` no launcher.

**Verificação:** salvar no quadro N, carregar e continuar o roteiro deve produzir os mesmos hashes de RAM
que a execução contínua a partir de N; testes de serialização; regra 2. Se nenhum ponto seguro existir sem
alterar a estrutura das funções portadas, aplicar a regra 6.

**Resultado:** `FF1.Psx/EstadosSalvos.cs`, mais o gancho na entrada de `PsyQ.VSync`, `PsyQ.Estados.cs` e
`Gpu.Estados.cs`. Nenhuma função portada foi alterada.
- **Cadeia medida:** a pilha foi registrada a cada 50 VSyncs na fase1 (diagnóstico temporário, já removido).
  Durante o jogo a cadeia é `main > FUN_80014a34 > FUN_80058634` em 572 de 828 amostras. As demais são
  título, menus, cenas e carregamento.
- **Ponto seguro:** a entrada do `VSync(2)` de `FUN_80058634` com exatamente essa cadeia e o cartão de
  memória ocioso.
  - As variáveis locais de `FUN_80014a34` são todas reatribuídas antes de serem usadas na volta seguinte
    do laço.
  - As de `FUN_80058634` ainda não foram calculadas.
  - As da `main` valem o mesmo em qualquer fase: `savedS1..S5` são constantes, e `savedS0`/`iVar1` recebem
    o retorno de `FUN_80014a34` antes de serem usados.
  - Como salvar e carregar acontecem com a mesma cadeia viva, restaurar o estado estático basta.
  - Consequência: os estados funcionam só durante as fases. Fora delas, o pedido expira em 120 VBlanks
    com uma mensagem.
- **Estado salvo:**
  - CPU, GTE, RAM e scratchpad.
  - GPU: VRAM canônica e registradores. A VRAM ampliada é reconstruída ao carregar.
  - SPU com as vozes, DMA4, valores do roteador de hardware.
  - PsyQ: eventos, RCnt, marcadores de VSync e CD. Também a posição da música do CD e `Plataforma.Quadros`.
  - Formato: versão, SHA-256 do `GAME.EXE` e conteúdo GZip com SHA-256 próprio, cerca de 1,6 MB.
  - Cada campo estático de Runtime, Psx e Game está em `CamposSalvos` ou em `CamposIgnorados`, com o motivo.
    Um teste garante isso; removendo um campo de propósito, o teste falha.
- **Uso:**
  - Opção `SAVE STATES` na tela Saves, desligada por padrão. Teclas F5 salva, F8 carrega, F6/F7 trocam o
    espaço (1 a 9); configuráveis em `Saves.Tecla*`.
  - Mensagem na tela ao salvar, carregar ou recusar.
  - `--salvar-estado Q:arquivo` e `--carregar-estado Q:arquivo` para testes.
  - Depois de carregar, o roteiro de entrada é reposicionado. Carregar fica bloqueado enquanto um roteiro
    é gravado.
- **Verificação:**
  - fase1: salvo no 20000, carregado no 26000. Os 21.399 quadros seguintes têm RAM idêntica à execução
    contínua, incluindo a volta ao título, a cena e a nova fase. O estado completo salvo no 35000 é igual
    byte a byte ao da execução contínua.
  - demo: salvo no 5000 durante uma fase, carregado no 7500 durante outra. Os 14.999 quadros seguintes são
    idênticos, e o estado completo no 15000 é igual.
  - Pedido no título (demo, quadro 9000): recusado com mensagem.
  - Regra 2: fase1 41400, reset 29000 e demo 20000 IGUAIS.

## T12.5 — ESC abre o menu do jogo e descrições na tela Vídeo (pedido do usuário, 2026-11-20)

**Resultado:** ESC no jogo deixou de fechar a janela (o Raylib fecha com ESC por padrão): `SetExitKey(Null)`
e ESC do teclado vira START do jogador 1 (`MapeadorControles.AplicarEscComoStart`), que abre o menu do jogo.
O X da janela continua voltando ao launcher. A tela Vídeo mostra no topo o que faz a opção selecionada
(`EditorVideoRaylib.Descricoes`). Captura: `capturas/t12-video-descricoes.png`.

## T12.6 — Renderizador na GPU como caminho principal (pedido do usuário, 2026-11-20)

**Situação encontrada:** a opção `RENDERIZADOR GPU` não desenha o jogo na placa de vídeo. Os triângulos são
só catalogados (texturas HD); a imagem mostrada é a VRAM ampliada desenhada pela CPU
(`Gpu.RasterizarTrianguloAlta`), copiada pixel a pixel para uma textura a cada quadro. Por isso era
"experimental", e a escala interna alta custa caro na CPU.

**Objetivo:** a imagem ampliada passa a ser desenhada pela GPU do PC (OpenGL 3.3 via Raylib/rlgl), em
qualquer escala interna, com geometria precisa e texturas em perspectiva, sem a marca "experimental".

**Abordagem:**
1. Medir antes: tempo por quadro da lógica, do rasterizador canônico 1x e do ampliado (2x, 3x, 4x).
2. O rasterizador canônico 1024×512 em CPU continua (é a VRAM do jogo e a base das comparações). O ampliado
   em CPU deixa de rodar quando a GPU está ativa.
3. VRAM ampliada numa textura de renderização da GPU, com os valores de 16 bits do PS1 (para que texturas
   de 4/8 bits com CLUT, cópias VRAM→VRAM e efeitos que leem o que foi desenhado continuem corretos).
   Cada comando GP0 vira desenho na GPU, na ordem original: triângulos, retângulos, linhas, preenchimento,
   envio CPU→VRAM, cópia VRAM→VRAM; com área de desenho, deslocamento, janela de textura, semitransparência
   (4 modos), bit de máscara e dither.
4. Apresentação direto da textura da GPU (sem cópia pela CPU), com os filtros de saída atuais.
5. Geometria precisa e perspectiva: posição com fração e 1/Z nos vértices.

**Verificação:** regra 2 (canônico intacto); comparação de imagem GPU × rasterizador ampliado em CPU nas
mesmas cenas (fase1, título, menus, cena) com diferença medida; testes dirigidos por tipo de primitiva;
FPS em 2x/4x antes e depois; captura. Só então tirar "experimental" e tornar a GPU o padrão para escala ≥ 2.

**Resultado:**
- **Emulação:** `FF1.Psx/Gpu/Gpu.Placa.cs`, a interface `IRenderizadorGpu` e o desvio em `Gpu.cs`. A VRAM
  canônica continua igual. Cada escrita marca blocos de 64×64 para reenvio à placa, e com a placa ativa o
  ampliado em CPU não roda.
- **Janela:** `FF1.App/JanelaRaylib.Gpu.cs`.
  - A textura de renderização ocupa 1024s×512s.
  - A cópia da VRAM canônica é enviada à placa por blocos alterados, e só quando uma textura usa o bloco.
  - Um shader reproduz `LerTexel`/`Modular`/`Misturar`, com semitransparência em dois passes.
  - Os vértices vão num buffer próprio, desenhado em lotes. A posição tem fração, e W = SZ quando há
    perspectiva.
  - A apresentação sai direto da textura, com os filtros atuais.
- **Medição antes, em CPU, fase1 19000 quadros sem janela:** 1x 62 s, 2x 284 s, 4x 983 s.
- **Medição depois, com janela, 3000 quadros, sem limite:**

| Escala | CPU | Placa de vídeo |
|---|---|---|
| 2x | 68 quadros/s | 377 quadros/s |
| 4x | 20 quadros/s | 347 quadros/s |

- **Imagem GPU × CPU:** comparação da imagem interna do mesmo quadro (`--capturar-interna`).

| Quadro | Pixels diferentes | Diferença acima de 24/255 |
|---|---|---|
| 300 (título) | 0% | 0% |
| 2200 (demonstração na fase) | 0,17% | 0,01% |
| 18000 (fase1) | 0,13% | 0,01% |
| 18000 com geometria precisa e perspectiva | 0,13% | 0,01% |

  Capturas: `capturas/t12-6-*.png`.
- **Achado:** a configuração do usuário tinha TEXTURAS HD ligada com a pasta vazia, o que deixava tudo no
  caminho antigo. O caminho antigo agora só é usado se houver arquivos no pacote HD (ou no modo de catálogo).
- **Mudanças de uso:**
  - A placa é o padrão (configuração versão 3, com migração), e a tela Vídeo mostra RENDERIZADOR GPU/CPU,
    sem "EXPERIMENTAL".
  - Novas opções: `--renderizador-cpu`, `--capturar-interna` e `--sem-limite-fps` (medição).

## T12.9 — Resolução interna até 8x com a placa de vídeo (pedido do usuário, 2026-11-20)

**Limitação:** a resolução interna ia até 4x. Na CPU, 4x já fica abaixo de 60 quadros/s (T12.6). Na placa,
4x roda a 347 quadros/s.

**Passos:**
1. RESOLUCAO INTERNA de 1x a 8x com o renderizador GPU. Com o renderizador CPU, continua até 4x.
2. `--escala-interna` aceita até 8.
3. Com a placa ativa, a janela não reserva a textura ampliada da CPU (em 8x seriam 84 MB à toa).
4. Se a placa não conseguir criar a textura grande, o desenho volta para a CPU, sem travar.
5. Quando a imagem interna for maior que a tela (por exemplo 8x numa saída 1080p), a redução usa
   mipmaps com filtro trilinear, para não serrilhar nem cintilar.

**Verificação:**
- Configuração e linha de comando (limites por renderizador).
- Imagem interna 8x × 2x do mesmo quadro (8x reduzido deve ficar próximo do 2x).
- FPS em 6x e 8x.
- Regra 2.

**Resultado:**
- **Limites:** `Gpu.EscalaInternaMaxima = 8`. `ConfiguracaoVideo.EscalaMaxima(placa)` dá 8 com a GPU e 4 com a
  CPU. Na tela Vídeo, trocar para CPU baixa para 4x. `--escala-interna` aceita até 8.
- **Memória:** com a placa ativa, a textura de saída da CPU fica no tamanho nativo (antes, 84 MB em 8x).
- **Placa sem suporte:** se ela não conseguir criar a VRAM ampliada, `LiberarGpuParcial` desfaz o que foi
  criado e o desenho volta para a CPU, até 4x.
- **Redução sem serrilhar:** quando a imagem interna passa 1,25× o destino, a VRAM ampliada ganha mipmaps a
  cada quadro, com filtro trilinear (`AjustarFiltroReducao`).
- **Medição** (fase1, 3000 quadros, janela, sem limite):

| Escala | Quadros/s |
|---|---|
| 4x | 391 |
| 6x | 379 |
| 8x | 381 |

- **Imagem:** a interna 8x (2560×2048) reduzida para 2x difere da 2x em média 4,45/255 por canal (só o
  detalhe a mais). Recorte: `capturas/t12-9-recorte-2x-x-8x.png`.
- **Teste:** `Escala_interna_e_limitada...` atualizado para os limites novos (8 com GPU, 4 com CPU, 9
  recusado). O limite mudou a pedido do usuário.

## T12.10 — Texturas HD desenhadas pela placa de vídeo (pedido do usuário, 2026-11-20)

**Limitação:** com um pacote de texturas HD instalado, o desenho ampliado voltava para a CPU (caminho antigo).

**Passos:**
1. O renderizador GPU consulta o catálogo de texturas HD (`CatalogoTexturasHd`) por textura (página e CLUT
   na VRAM canônica), como o ampliado em CPU faz.
2. Com substituto, o lote passa a usar a textura HD na unidade 1. O shader mantém a mesma semântica da
   CPU:
   - texel original 0 é transparente;
   - o bit 15 do texel original decide a semitransparência;
   - a cor HD é reduzida a 5 bits e modulada como `Modular`;
   - alfa 0 no HD é transparente.
3. TEXTURAS HD passa a funcionar com o renderizador GPU e com o CPU. O caminho antigo fica só para o modo de
   catálogo (`--catalogar-texturas`).

**Verificação:**
- Pacote HD sintético gerado na hora, a partir das texturas catalogadas de um quadro, com cores trocadas
  (nada do jogo no repositório).
- Imagem interna GPU × CPU com o pacote, no mesmo quadro.
- Regra 2.

**Resultado:**
- **Catálogo:** `CatalogoTexturasHd.ObterTexturaGpu`. Na placa, cada textura HD é um estado do lote
  (`_hdLote`, unidade 1). O shader segue `RasterizarTrianguloAlta`:
  - texel original 0 descartado;
  - semitransparência pelo bit 15 do original;
  - HD por vizinho mais próximo em u, v módulo 256;
  - alfa 0 descartado;
  - cor reduzida a 5 bits e modulada.
- **Uso:** o catálogo HD é criado para GPU e CPU sempre que TEXTURAS HD está ligada (2x ou mais). O caminho
  antigo (`JanelaRaylib.RenderizacaoModerna`) fica só para `--catalogar-texturas`. Ligar TEXTURAS HD não
  força mais o renderizador.
- **Teste com pacote sintético (pasta temporária, nada no repositório):**
  - 364 texturas catalogadas até o quadro 2200 da fase1, ampliadas para 512×512 com vermelho e azul
    trocados.
  - GPU × CPU com o pacote: 0,17% de pixels diferentes (0,01% acima de 24), a mesma margem dos dois
    renderizadores sem HD.
  - GPU com × sem o pacote: 92,86% diferentes, ou seja, a substituição foi aplicada.
  - Captura: `capturas/t12-10-placa-sem-e-com-pacote-hd-sintetico.png`.

## T12.7 — Widescreen 16:9

**Abordagem:** comprimir a projeção horizontal no GTE (fator 3/4 aplicado a partir do `OFX`) e apresentar a
imagem esticada em 16:9, de modo que a cena 3D tenha campo de visão maior com proporção correta.
Elementos 2D (HUD, textos, telas) não passam pelo GTE e precisam continuar em 4:3, centralizados.
Investigar no C as funções de recorte (objetos fora da tela) para ampliar os limites só com a opção ligada.

**Verificação:** opção desligada → regra 2. Ligada: capturas 4:3 × 16:9 em cenas do jogo, HUD sem
distorção, sem objetos surgindo nas bordas na fase 1; roteiros sem erro. A RAM muda (coordenadas de tela),
então a comparação de quadros vale só com a opção desligada.

**Investigação (2026-11-20), antes de implementar:**
- **Projeção:** `FUN_8005748c` define `SetGeomScreen(0x100)` e `SetGeomOffset(0xa0,0x78)`. Os dois
  framebuffers ficam lado a lado na VRAM: (0,0) e (320,0), cada um com 320×256. Não dá para desenhar além
  dos 320 pixels na mesma VRAM, porque isso invadiria o outro buffer.
- **Só 6 funções do jogo projetam com perspectiva (RTPT):**
  - os renderizadores de modelo `FUN_8001060c`, `FUN_80010b18`, `FUN_8001100c`, `FUN_800112a4` e
    `FUN_80011594`;
  - `FUN_800120bc`, que projeta o ponto (0,0,0x7FFF) para a altura do horizonte (`0x8008D4D0`) usada pelos
    fundos das fases.
  - Os renderizadores só gravam pacotes, o cursor `DAT_8008d4b0` e o estado de textura. Nenhuma lógica de
    jogo lê coordenadas de tela.
- **Descarte por polígono:** "algum vértice com `0 ≤ x < 320`". Não há descarte por objeto antes. Comprimir
  o X do RTPT em 3/4 alarga o que é aceito de forma automática.
- **Buffer de pacotes (`FUN_80064684`):** os dois buffers ficam em `0x800E9140` e `0x800FF8A0`, cada um com
  0x16760 = 92000 bytes. O segundo termina em `0x80116000`, onde ficam os dados da fase
  (`FUN_80061448(..., 0x116000)`).
- **Medição** do maior uso do buffer por quadro, com sonda temporária já removida (fase1 41400 e demo 20000,
  sem janela):

| Projeção | Maior uso | Do buffer |
|---|---|---|
| 4:3 normal | 74560 bytes | 81% |
| Comprimida em 3/4 (widescreen) | 84640 bytes | 92% |

  Os dois picos caem no mesmo quadro mais carregado (6815). Os roteiros rodaram sem erro.
- **Conclusão:** cabe nas cenas medidas, mas com 8% de folga. Uma cena mais carregada (por exemplo, dois
  jogadores e muitos inimigos) pode passar de 92000 bytes. O transbordo do segundo buffer grava por cima dos
  dados da fase (corrupção). Pela regra 6, a decisão é do usuário antes de implementar.
- **Decisão do usuário (2026-11-21):** fazer, sem risco para quem joga em qualquer hardware.

**Resultado:**
- **`FF1.Runtime/CamadaPc.cs`:** junta as chaves que tocam o jogo. Todas ficam desligadas sem a opção.
  - **RAM extra:** `Mem.RamExtra`, 512 KB em 0x80200000, igual aos kits de desenvolvimento de 8 MB. Com ela
    desligada, a faixa espelha a RAM de 2 MB, como no PS1.
  - **Buffers de pacotes:** `FUN_80064684` passa a usar a RAM extra, com dois buffers de 256 KB (2,8 vezes o
    original). É a única função portada alterada, por um ramo de camada de PC.
  - **Projeção:** o RTPT comprime o X relativo ao OFX em 3/4 (também no vértice preciso).
- **HUD em 4:3:** `GeometriaPrecisa` passa a marcar também os vértices do GTE sem posição precisa
  (`VeioDoGte`). Na placa, o triângulo que não tem os três vértices vindos do GTE é 2D e é comprimido em 3/4
  em volta do centro do framebuffer (`OffsetX + 160`). Retângulos também são comprimidos. Primitivas com 320
  pixels ou mais (escurecimentos e fundos de tela inteira) não são.
- **Saída:** em 16:9 (`ApresentacaoVideo.CalcularDestino(..., largo)`).
- **Opção:** WIDESCREEN 16:9 na tela Vídeo, `ConfiguracaoVideo.Widescreen` e `--widescreen`. Liga o
  renderizador GPU e a geometria precisa. No boot, só vale no modo nativo com a placa (ou sem janela, para
  testes da lógica).
- **Estados salvos:** versão 2, agora com a RAM extra.
- **Provas (sondas temporárias, removidas):**
  - Só a RAM extra ligada: demo 20000 idêntica ao nativo de referência. O jogo não usa os espelhos dessa
    faixa.
  - Widescreen nos três roteiros (fase1 41400, reset 29000, demo 20000): sem nenhum erro.
  - O maior uso do buffer foi 84640 de 262144 bytes (32%). No espaço original seria 92%.
- **Testes:** `WidescreenTests` cobrem mapeamento da RAM extra e espelhos, buffers com e sem opção,
  compressão do RTPT (185 → 179,2), compressão só do 2D na placa (HUD sim, 3D e tela inteira não), saída
  16:9 e configuração.
- **Capturas:** `capturas/t12-7-4por3-x-16por9-q{300,18000}.png`. Na fase, a cena mostra mais nas laterais
  com proporções corretas e HUD sem esticar; o título fica em 4:3 centralizado.
- **Limitação:** objetos 2D desenhados com coordenadas de tela calculadas pelo jogo a partir de um ponto 3D
  (se houver) ficariam com largura 4:3.

## T12.8 — 60 FPS por interpolação

**Passos:**
1. Medir a taxa real do jogo (quadros de lógica por VSync) e localizar no C a câmera e a atualização de
   posição/animação dos objetos.
2. Desenhar quadros intermediários interpolando câmera e objetos entre o estado anterior e o atual,
   sem executar a lógica a mais (a lógica continua na taxa original).
3. Opção `60 FPS (INTERPOLADO)`.

**Verificação:** regra 2; com a opção ligada, os hashes de RAM dos quadros de lógica iguais à referência
(a interpolação não grava na RAM); capturas de quadros intermediários; FPS medido. Se a interpolação
exigir alterar funções de forma não comprovável, aplicar a regra 6.

**Resultado:**
- **Medição:** o jogo roda a lógica com `VSync(2)` (30 quadros/s) na fase (`FUN_80058634`), nas cenas
  (`do_cutscene`) e nos menus. Os 60 FPS ficam só na apresentação, na placa de vídeo. A lógica, a RAM e a VRAM
  canônica não mudam.
- **Gravação:** cada quadro desenhado é gravado como lista de comandos (triângulo com a textura HD do momento,
  preenchimento com cor e cópia da canônica). A limpeza do fundo (`ClearImage` e GP0 0x02) passou a chegar à
  placa com a cor (`IRenderizadorGpu.GpuPreencher`, com implementação padrão).
- **Quadro intermediário:** quando o quadro novo chega dois VBlanks depois do anterior, esse VBlank mostra um
  intermediário. A lista nova é redesenhada numa textura à parte (uniforms `origem` e `tamanhoAlvo`). Cada
  vértice 3D fica na média entre ele e o mesmo vértice do quadro anterior (posição, profundidade e cor). O
  VBlank seguinte mostra o quadro novo.
- **Como casar os vértices:** pela entrada do RTPT (VX, VY, VZ do modelo, guardada por `GeometriaPrecisa` e
  passada em `VerticeGpuPc.Id`). Entre instâncias repetidas, vale a mais perto, até 120 px. Testado nesta
  ordem:
  1. casar triângulos pela ordem dava pares errados, porque os pacotes vêm ordenados por profundidade;
  2. casar pelo triângulo mais perto ainda rasgava as pernas, porque peças espelhadas têm a mesma textura;
  3. casar por triângulo deixava frestas entre vizinhos.
  - A forma por vértice resolve os três.
- **HUD e 2D:** ficam como no quadro novo.
- **Corte de câmera:** um deslocamento médio acima de 48 px deixa o quadro sem interpolação.
- **Menus a 60 quadros/s:** não são interpolados.
- **Opção:** 60 FPS (INTERPOLADO) na tela Vídeo, `ConfiguracaoVideo.Interpolar60` e `--60fps`. Liga o
  renderizador GPU e a geometria precisa.
- **Verificação:**
  - Com a opção ligada (2x, janela), a demo 20000 deu hashes de RAM idênticos ao nativo de referência, com
    9947 intermediários em 20000 VBlanks.
  - Custo dentro da variação da medição: fase1 3000 quadros a 2x, sem limite, 296 → 307 quadros/s.
  - `Interpolacao60Tests`: identidade do RTPT (espelhados distintos), placa recebe 3D com identidade e o HUD
    sem marca, limpeza com a cor, opção e linha de comando.
  - Captura de 4 VBlanks seguidos (intermediário, novo, intermediário, novo):
    `capturas/t12-8-quatro-vblanks-intermediario-novo.png`.
- **Limitações:**
  - Um ou outro triângulo pode ficar levemente deformado no intermediário quando duas instâncias iguais se
    cruzam.
  - Cópias da canônica (linhas, envios no meio do quadro) aparecem como no quadro novo.
