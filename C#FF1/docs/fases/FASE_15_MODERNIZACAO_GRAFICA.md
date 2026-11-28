# Fase 15 — Modernização gráfica opcional

Autorizada pelo usuário em 2026-11-24 e desenvolvida exclusivamente na branch
`feature/fase-15-modernizacao-grafica`. Esta fase não substitui a direção artística de Fighting Force 1:
ela cria uma apresentação de alta qualidade, reversível, sobre o jogo original. A Fase 14 permanece em
`main` aguardando publicação e validação externa; não misturar mudanças do online nesta branch.

## Objetivo

Entregar um perfil gráfico moderno e coeso, começando por um protótipo completo da primeira fase e só
depois ampliando a cobertura. O modo fiel continua sendo a referência. A ordem foi escolhida para obter
ganho visível cedo, medir cada mudança e deixar modelos, iluminação e sombras — que exigem recuperar
informação 3D — atrás de portões de viabilidade.

## Regras desta fase

1. Cada melhoria é uma camada de PC, opcional e reversível. Desligar o perfil moderno deve produzir o
   mesmo jogo da Fase 12, sem alteração de RAM, VRAM canônica, regras, colisão, IA, dano ou animação.
2. Nenhum comportamento, estrutura 3D, material, endereço ou nome pode ser deduzido no renderizador.
   Quando for necessário atravessar a fronteira GP0, rastrear a informação no
   `referencia/GAME/*.c` e registrar a prova conforme `00_REGRAS.md`.
3. Não modificar `dados/`, `referencia/`, `ferramentas/` nem arquivos do jogo. Recursos gráficos novos
   ficam fora dos dados extraídos e devem ter origem/licença registradas. Não versionar recursos
   derivados do disco que impeçam a distribuição limpa do porte.
4. Não adicionar pacote NuGet. Shaders e código do caminho OpenGL/Raylib atual podem ser estendidos
   somente quando a tarefa pedir.
5. Toda opção nova deve existir no launcher e na linha de comando, persistir com migração de
   configuração e ter descrição em português. Recursos experimentais ficam identificados como tal.
6. Para qualquer tarefa que mude `src/`: build Release com 0 erros e 0 avisos, suíte completa e os três
   roteiros longos com o perfil moderno desligado:

   ```powershell
   dotnet build "C#FF1\src\FF1.sln" -c Release
   dotnet test "C#FF1\src\FF1.sln" -c Release --no-build
   powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_nativo.ps1" -Roteiro fase1.txt -Quadros 41400
   powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_nativo.ps1" -Roteiro reset.txt -Quadros 29000
   powershell -ExecutionPolicy Bypass -File "C#FF1\ferramentas\comparar_nativo.ps1" -Roteiro demo.txt -Quadros 20000
   ```

7. Com uma melhoria ligada, os hashes da RAM e a VRAM canônica permanecem iguais à execução sem ela,
   salvo autorização explícita numa tarefa. A imagem de apresentação pode e deve mudar.
8. Toda mudança visual exige capturas pareadas do mesmo quadro, em 4:3 e 16:9 quando aplicável, além de
   custo de GPU/CPU medido em uma cena reproduzível. Registrar resolução, escala interna, opções e GPU.
9. Um protótipo só avança se não introduzir artefatos graves e sustentar pelo menos 60 apresentações por
   segundo em 1080p no computador de referência. Caso contrário, documentar a medição e manter desligado.
10. Mesmo erro três vezes ou documento incompatível com a realidade: registrar em `BLOQUEIOS.md` e parar.

## Critérios visuais comuns

As comparações de imagem usam capturas sem compressão e o mesmo quadro do roteiro. Além de inspeção lado
a lado, registrar: pixels diferentes, diferença média por canal, diferença máxima e regiões com diferença
acima de 24/255. Essas métricas não definem beleza; servem para detectar mudanças acidentais fora da área
pretendida. Cada tarefa lista também cenas problemáticas observadas e o resultado nelas.

O protótipo da primeira fase é aceito quando título, seleção de personagem, HUD, cenário, personagens,
efeitos, pausa e transições continuam legíveis; não há costuras, vazamento de textura, halos, fantasmas,
HUD deformado nem regressão no widescreen; e o perfil pode ser desligado sem reiniciar a configuração.

---

## T15.0 — Planejar a fase e isolar a branch

**Passos:** criar a branch exclusiva; documentar escopo, ordem, portões e verificações; colocar a fase
antes das pendências externas da Fase 14 no checklist, conforme a nova prioridade do usuário.

**Verificação:** branch atual é `feature/fase-15-modernizacao-grafica`; este arquivo existe; o primeiro
item `[ ]` de `PROGRESSO.md` é T15.1; `git diff --check` não encontra erro.

**Pronto quando:** plano e prioridade estão registrados, sem alteração em `src/`.

## T15.1 — Auditoria visual e linha de base reproduzível

**Objetivo:** decidir com evidência quais defeitos têm maior impacto e fixar as cenas usadas em toda a
fase.

**Passos:**

1. Capturar nos mesmos quadros os perfis fiel 1x, moderno atual em 4x/8x, 4:3 e 16:9, com e sem 60 FPS.
2. Cobrir título, seleção, primeira fase, personagem próximo da câmera, chão inclinado, parede, sombra,
   efeito transparente, HUD, pausa e um quadro intermediário.
3. Classificar cada defeito: textura/HUD, aliasing/pós-processamento, geometria, perspectiva, interpolação
   ou falta de dados 3D. Não propor correção sem identificar a camada responsável.
4. Medir FPS e tempo de quadro de CPU/GPU em 1080p e 4K; registrar GPU, driver e configuração.
5. Escrever `docs/15_AUDITORIA_GRAFICA.md` com a matriz de cenas, defeitos priorizados, capturas e valores.

**Verificação:** todas as cenas são reproduzíveis por roteiro e quadro; a auditoria contém medições, não
apenas opiniões; nenhuma alteração em `src/`; build Release permanece limpo.

**Resultado:** `docs/15_AUDITORIA_GRAFICA.md` e `roteiros/auditoria_grafica.txt`. Foram fixadas cenas de
título, menu, opções, seleção, primeira fase, widescreen, pausa, efeito e quadro intermediário. O upscale
4x não altera o título 2D (0,00% após nearest), enquanto seleção/jogo mudam 58,51%/56,57% pela geometria e
perspectiva. O quadro intermediário de 60 FPS reproduziu triângulos pretos (32,39% da imagem diferente),
portanto a opção fica fora do perfil recomendado até T15.7. A medição ponta a ponta ficou em 42,2–51,5
quadros/s e mostrou regeneração repetida de mipmaps; T15.2 deve isolar essa diferença contra os 347–391
quadros/s históricos. Build Release: 0 avisos e 0 erros; nenhum arquivo de `src/` foi alterado.

## T15.2 — Perfil moderno e infraestrutura de comparação

**Objetivo:** agrupar melhorias sem esconder os controles individuais e automatizar capturas pareadas.

**Passos:** criar o perfil `MODERNO` no launcher, que seleciona somente opções já existentes nesta altura;
manter `FIEL` como restauração explícita; expor a seleção na linha de comando; acrescentar comparação de
duas capturas do mesmo quadro usando apenas infraestrutura autorizada pela tarefa; testar migração da
configuração e independência das opções.

**Verificação:** testes do perfil e migração; capturas fiel/moderno reproduzíveis; regra 6; RAM e VRAM
canônica iguais com os dois perfis.

**Resultado:** a tela Vídeo e `--perfil-grafico` oferecem `FIEL` (1x/nearest) e `MODERNO`
(GPU/4x/geometria/perspectiva/FXAA), mantendo controles individuais e mostrando `PERSONALIZADO` após um
ajuste. Texturas HD continuam independentes; widescreen ficou fora porque altera pacotes na RAM, e 60 FPS
aguarda T15.7. A configuração v4 migra sem sobrescrever campos. `--comparar-capturas` gera painel
fiel/moderno/diferença e métricas; no quadro 4000: 56,57% diferentes, média 7,03/255, máxima 240/255 e
9,23% acima de 24. Testes provaram VRAM canônica e RAM intactas; 4.000/4.000 hashes dos perfis foram iguais.
Build Release: 0 avisos/0 erros; suíte: 8.657/8.657; regra 6: fase1 41.400/41.400, reset 29.000/29.000 e
demo 20.000/20.000 iguais, sem quadros forçados. Capturas em `docs/capturas/t15-2-*.png`.

## T15.3 — HUD, fontes e elementos 2D em alta resolução

**Objetivo:** melhorar o elemento mais constante da imagem sem alterar coordenadas ou lógica do HUD.

**Passos:** usar a auditoria para identificar texturas e primitivas 2D; provar sua origem e duração;
estender o catálogo HD somente se o mecanismo atual não as distinguir com segurança; criar um pacote-piloto
com barra de vida, números, textos e ícones da primeira fase; preservar cores, alinhamento e leitura em
4:3/16:9. Recursos finais precisam de origem e licença registradas.

**Portão:** se um elemento não puder ser distinguido sem falso positivo pelo SHA-256/contexto existente,
não substituí-lo globalmente; documentar o caso antes de alterar a chave do catálogo.

**Verificação:** testes de identificação sem colisão; capturas em título, jogo e pausa; nenhuma troca fora
do contexto; regra 6; RAM/VRAM canônica iguais; medição de memória e tempo de GPU.

## T15.4 — Pacote de texturas HD piloto da primeira fase

**Objetivo:** validar o fluxo artístico e técnico de um cenário completo antes de produzir conteúdo em
escala.

**Passos:** gerar inventário do catálogo durante um roteiro da primeira fase; agrupar terreno, paredes,
objetos, personagens e efeitos; documentar repetição, CLUT, transparência e bordas; definir convenção de
nomes e manifesto com hash, dimensão, autor e licença; criar substitutos-piloto mantendo paleta e leitura
visual; validar mipmaps, atlas, semitransparência e retorno à textura original quando faltar arquivo.

**Portão:** primeiro entregar um conjunto pequeno representativo (chão, parede, objeto, personagem e
efeito). Só completar a fase se não houver identificação ambígua, costuras ou vazamento entre CLUTs.

**Verificação:** pacote ausente não muda a imagem; arquivo inválido é recusado com mensagem; GPU e CPU
produzem resultado compatível; capturas do piloto e da fase; regra 6; uso de VRAM da placa e tempo de quadro.

## T15.5 — Pós-processamento e anti-aliasing

**Objetivo:** reduzir serrilhado, cintilação e banding sem borrar HUD nem descaracterizar o PS1.

**Passos:** medir primeiro os limites de FXAA, bilinear e bicúbico atuais; implementar no máximo uma opção
por problema comprovado na auditoria; processar em passes explícitos e manter o HUD nítido quando a técnica
exigir separação; incluir intensidade configurável apenas se houver diferença útil demonstrada.

**Portão:** não acumular filtros por gosto. Cada passe precisa resolver um defeito registrado e mostrar
vantagem sobre as opções atuais nas capturas pareadas.

**Verificação:** testes de seleção/fallback de shader; capturas com movimento e transparência; ausência de
halo e borrão de HUD; regra 6; desempenho em 1080p e 4K.

## T15.6 — Estabilidade geométrica e costuras

**Objetivo:** corrigir somente os casos residuais de tremor, rachadura ou associação errada de vértices
encontrados na T15.1.

**Passos:** medir a taxa de acerto do cache de geometria por cena; registrar falhas por idade, colisão de
SXY ou primitiva sem origem GTE; rastrear no C de referência qualquer informação adicional necessária;
fazer um teste dirigido antes de mudar a associação; preservar o rasterizador canônico.

**Portão:** não inferir malha ou identidade de objeto pela proximidade visual. Sem uma chave comprovada,
o caso permanece documentado e usa o fallback atual.

**Verificação:** testes dos casos reais reduzidos; métricas antes/depois; capturas de câmera parada e em
movimento; regra 6; RAM/VRAM canônica iguais.

## T15.7 — Revisão dos 60 FPS interpolados

**Objetivo:** remover fantasmas, pareamentos errados e interpolação durante cortes sem mudar a lógica de
30 Hz do jogo.

**Passos:** catalogar artefatos por cena; medir acertos/rejeições do pareamento atual; usar somente dados
de RTPT e estados já comprovados; melhorar detecção de cortes e rejeitar interpolação duvidosa; manter HUD
e menus no quadro novo.

**Portão:** um quadro original nunca é substituído nem a simulação roda a 60 Hz. Quando não houver
correspondência segura, repetir/apresentar o quadro novo sem interpolar aquela primitiva.

**Verificação:** testes de corte, desaparecimento, transparência e câmera; capturas dos quadros original,
intermediário e seguinte; mesmos hashes de RAM; regra 6; contagem de intermediários e custo.

## T15.8 — Viabilidade de sombras e iluminação

**Objetivo:** descobrir, sem implementar por aproximação, quais dados reais permitem sombras suaves ou
iluminação moderna opcional.

**Passos:** localizar no C de referência as rotinas que montam sombras, normais, cores e luzes; mapear o
caminho até GP0; confirmar endereços/estruturas por comparação com MIPS; produzir um relatório com uma
proposta mínima e cenas cobertas.

**Portão:** esta tarefa é investigação. Só criar uma tarefa de implementação se posição, geometria e
material necessários forem comprovados. Caso contrário, encerrar com a limitação documentada.

**Verificação:** `docs/15_SOMBRAS_ILUMINACAO.md` cita arquivos/funções/endereço e provas; qualquer função
instrumentada temporariamente volta ao estado original; build limpo.

## T15.9 — Viabilidade de modelos de maior resolução

**Objetivo:** determinar o formato real de malha, índices, materiais, esqueleto e animação antes de propor
substituição de modelos.

**Passos:** escolher um objeto estático e um personagem da primeira fase; rastrear carregamento,
transformação e montagem de primitivas no C; documentar estruturas e limites comprovados; projetar um
manifesto externo que não distribua dados originais; estimar compatibilidade com colisão e animação sem
alterá-las.

**Portão:** não criar modelo substituto enquanto a correspondência de vértices, materiais e ossos não for
determinística. A implementação, se viável, será uma fase posterior aprovada pelo usuário.

**Verificação:** `docs/15_MODELOS_HD.md` contém provas reproduzíveis e separa fatos de hipóteses; build
limpo; nenhuma mudança permanente no jogo nesta tarefa.

## T15.10 — Integração do protótipo e decisão de expansão

**Objetivo:** consolidar um perfil moderno da primeira fase e decidir, com o usuário, se o padrão visual
deve ser expandido ao jogo inteiro.

**Passos:** revisar opções e dependências; garantir fallback quando shader ou recurso externo falhar;
documentar instalação e autoria do pacote; produzir galeria fiel/moderna em 4:3 e 16:9; medir inicialização,
memória, 1080p e 4K; listar cobertura e limitações; não tornar o perfil moderno padrão sem nova autorização.

**Verificação:** regra 6; roteiro completo da primeira fase com o perfil moderno; perfil fiel reproduz a
referência; pacote ausente continua jogável; testes de fallback; relatório final com desempenho e galeria.

**Pronto quando:** o usuário aceita ou rejeita a direção do protótipo. A expansão para todas as fases e
eventuais implementações de sombras, iluminação ou modelos recebem tarefas próprias depois dessa decisão.
