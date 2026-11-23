# Fase 13 — Distribuição: o jogador só fornece a imagem do disco

Autorizada pelo usuário em 2026-11-20 e executada **antes** de T12.7/T12.8 (widescreen e 60 FPS), por
decisão dele. Substitui o item "Futuro — Distribuição exigindo a imagem de PS1 do usuário (ADIADO)" do
`PROGRESSO.md`.

**Objetivo:** qualquer pessoa baixa o programa, aponta no launcher a própria imagem do Fighting Force
(PS1, EUA, SLUS-00433) e joga, com todas as opções de PC (placa de vídeo, resolução interna, geometria
precisa, perspectiva, save states, filtros, controles e o que vier depois). Nenhum byte do jogo entra no
Git nem no pacote.

**Fatos que sustentam a fase:**
- O `GAME.EXE` é um arquivo dentro do CD (ISO9660, LBA 1085, 727040 bytes, MD5
  `710d16162394c279cc45496a09bf8523`, ver `dados/MANIFESTO.tsv` e `01_FATOS_VERIFICADOS.md`).
- No modo nativo, o código do `GAME.EXE` não roda. O arquivo só é usado pelos dados iniciais (tabelas,
  textos, ponteiros e variáveis com valor inicial), que o boot copia para a RAM como o PS1 faz, e pelo hash
  dos save states.
- O disco da Steam, decifrado, tem o formato de uma cópia comum de PS1: `.cue`, faixa 1 `MODE2/2352` e
  faixas de áudio CD-DA, cada uma no seu arquivo.

## Regras da fase

1. Nada do jogo no repositório nem no pacote: sem `dados/`, `referencia/`, `GAME.EXE`, faixas ou texturas.
2. As ferramentas de desenvolvimento (comparação de quadros, Ghidra, fila) continuam usando `C#FF1/dados/`.
   Só o jogador final deixa de precisar dela.
3. A regra 2 da Fase 12 vale ao fim de cada tarefa: `comparar_nativo.ps1` dá `IGUAIS` em fase1 41400,
   reset 29000 e demo 20000.
4. Versão errada do disco, arquivo faltando ou formato não suportado dão mensagem clara no launcher, nunca
   exceção ou tela preta.

---

## T13.1 — `GAME.EXE` lido de dentro da imagem

**Passos:**
1. `Iso9660.LerArquivo("\\GAME.EXE;1")`.
2. `CarregadorExe.Carregar(bytes, nome)`.
3. O boot passa a carregar o EXE a partir da imagem do disco, e o hash dos save states sai desses bytes.
4. Conferir o MD5 do `GAME.EXE` lido. Se for diferente do registrado, recusar com a mensagem "versão do
   disco não suportada (esperado SLUS-00433)".
5. A busca automática da pasta de dados e o diagnóstico procuram a imagem (`DISC.cue`/`DISC01.bin`), não
   `iso/GAME.EXE`.

**Verificação:**
- O jogo roda com uma pasta que só tem `DISC.cue`, `DISC01.bin` e `audio/`, sem `iso/`.
- Teste do MD5: o disco certo é aceito, e um EXE alterado é recusado.
- Build sem avisos, suíte completa e regra 3.

**Resultado:**
- **Código:** `FF1.Psx/Cd/DiscoJogo.cs` (leitura e conferência do MD5, com a exceção
  `DiscoNaoSuportadoException`), `Iso9660.LerArquivo`, `CarregadorExe.Carregar(bytes, nome)`.
- **Boot:** carrega o `GAME.EXE` da imagem logo depois de abri-la, e o hash dos save states vem desses
  mesmos bytes.
- **Pasta de dados:** a busca automática e o diagnóstico procuram `DISC01.bin`. O diagnóstico também
  confere o `GAME.EXE` dentro do disco.
- **Teste sem a pasta `iso/`:** pasta só com `DISC.cue`, `DISC01.bin` e `audio/` (28 arquivos, por link
  físico). A demo de 20000 quadros teve os 20000 hashes de RAM idênticos aos do modo nativo de referência.
- **Testes novos:** `DiscoJogoTests` (o EXE lido do disco é idêntico ao extraído, a versão alterada é
  recusada com a menção a SLUS-00433, e arquivo inexistente dá erro); diagnóstico com dados ausentes e com
  o disco real.
- **Correção junto:** um aviso CS8632 (`?` sem `#nullable` em `Gpu.cs`) que tinha entrado na T12.6 sem
  aparecer, por causa do build incremental.

## T13.2 — Abrir a imagem do jogador (`.cue`/`.bin`)

**Passos:**
1. `ImagemCd` abre qualquer `.cue`, com vários `FILE` (um `.bin` por faixa, padrão Redump) ou com um
   `.bin` único com várias faixas (`INDEX 00/01`).
2. A música é lida direto dos `.bin` das faixas de áudio, sem a pasta `audio/` extraída.
3. `.iso` (só a faixa de dados, 2048 bytes por setor): ~~aceita, sem música~~ **recusada com explicação**
   (ver Resultado). Um `.bin` sem `.cue` é aceito como só dados, sem música.
4. Identificação do disco pelo `SYSTEM.CNF` (`BOOT = cdrom:\SLUS_004.33;1`) e pelo MD5 do `GAME.EXE`.

**Verificação:**
- Testes de leitura de `.cue` com várias faixas, com faixa única e `.iso`, com arquivos sintéticos (nenhum
  byte do jogo nos testes).
- Montar uma cópia no formato Redump a partir de `dados/` e rodar demo 20000 por ela, com o mesmo hash de
  RAM da execução normal.
- Regra 3.

**Resultado:**
- **Código:** `FF1.Psx/Cd/ImagemCd.Jogador.cs` (`ImagemCd.AbrirImagem`).
  - Lê o `.cue` de verdade: as linhas `FILE` com os nomes do jogador, cada FILE continuando o LBA do
    anterior, e a trilha começando no INDEX 00 (ou 01).
  - Aceita vários `.bin` (padrão Redump) ou um `.bin` único (`TrilhaCd.SetorNoArquivo`).
  - Um `.bin` sem `.cue` vira só dados.
- **Recusados com mensagem:** `PREGAP`/`POSTGAP`, faixa 1 que não seja `MODE2/2352`, arquivo faltando e
  `.iso`.
- **Por que a `.iso` é recusada:** ela não tem os setores brutos de 2352 bytes que o PS1 lê, nem as faixas
  de música.
- **Sem faixas de música:** o jogo segue em silêncio (`MusicaCd.SemFaixa`), com um aviso no log.
- **Linha de comando:** `--disco CAMINHO`. Com ela, a pasta `C#FF1/dados` deixa de ser exigida.
- **Imagens de teste:** montadas a partir de `dados/` (fora do repositório):
  - Redump: 27 `.bin` por link físico, `.cue` com INDEX 00/01;
  - `.bin` único: 745 MB, 316875 setores, com tempos relativos ao arquivo.
  - Pelas duas, a demo de 20000 quadros teve os 20000 hashes de RAM idênticos ao modo nativo.
  - As amostras de música das faixas 2, 9 e 27 são idênticas no formato extraído, no Redump e no `.bin`
    único.
- **Testes sintéticos (`ImagemJogadorTests`, sem bytes do jogo):**
  - os dois formatos dão o mesmo layout de LBA;
  - a música é lida do mesmo ponto nos dois;
  - `.bin` sem `.cue` roda em silêncio;
  - os formatos inválidos são recusados com mensagem.
- **Fica para a T13.3:** a identificação pelo `SYSTEM.CNF`. Já basta o MD5 do `GAME.EXE` (T13.1), que vale
  para qualquer formato.
- **Acréscimos de 2026-11-23 (imagens de download comuns):**
  - `.cue` com `TRACK 1` / `INDEX 1` (sem o zero) é aceito.
  - Imagens compactadas em ECM (`.img.ecm`, `.bin.ecm`): o `.cue` cita `x.img`, e na pasta está
    `x.img.ecm`. `FF1.Psx/Cd/ArquivoEcm.cs` lê direto do `.ecm`, sem descompactar para outro arquivo:
    monta o índice dos blocos e reconstrói cada setor, com EDC/ECC recalculados. Os testes (`EcmTests`)
    conferem o EDC/ECC com setores reais do `DISC01.bin`.
  - O `DISC01.bin` da pasta `dados` escolhido no launcher abre com as músicas (`DISC.cue` +
    `audio/TRACKnn.raw` ao lado).
  - Imagem só de dados: o CD "toca" faixas virtuais 2..27 em silêncio, em vez de derrubar o jogo no GetlocP.
  - **Revisões do disco:** o dump da extração (`dados/`) é a **Rev 2**: o CRC32 das 27 faixas bate com o
    catálogo, e a faixa de dados tem 98592 setores, com demos de Tomb Raider III e Soul Reaver. Uma imagem
    da 1ª prensagem (volume de 1997-10-24, faixa de dados com 30600 setores, sem as demos) tem o **mesmo**
    `GAME.EXE` (MD5 `710d1616…`) e roda: a demo e a música foram conferidas. A Rev 1 não foi testada.

## T13.3 — Launcher: escolher e validar a imagem

**Passos:**
1. Seção "Disco" no launcher: arrastar o `.cue`/`.bin`/`.iso` para a janela ou digitar o caminho.
2. Validação imediata, com estas mensagens:
   - ✓ Fighting Force (EUA);
   - ⚠ sem faixas de música;
   - ✗ versão não suportada;
   - ✗ arquivo não encontrado.
3. O caminho fica em `ConfiguracaoUsuario` (com migração de versão). "Jogar" fica bloqueado, com o motivo,
   enquanto não houver imagem válida.
4. Linha de comando: `--disco CAMINHO`. `--dados` continua para desenvolvimento.

**Verificação:**
- Testes da validação e da configuração.
- Capturas das telas: sem disco, disco válido e versão errada.
- Partida pelo launcher com a imagem em outra pasta.

**Resultado:**
- **Configuração e validação:** `ConfiguracaoDisco` (`ConfiguracaoUsuario.Disco.Caminho`; propriedade nova
  com valor padrão, então configurações antigas continuam válidas sem migração). `ValidadorDisco` dá quatro
  estados: não escolhido, válido, válido sem música (0 ou menos de 26 faixas de áudio) e incompatível. Usa
  `ImagemCd.AbrirImagem` e `DiscoJogo.LerGameExe` e nunca lança exceção.
- **Seção DISCO (`EditorDiscoRaylib`):**
  - arrastar o `.cue`/`.bin` para a janela ou CTRL+V com o caminho;
  - DEL limpa;
  - um `.bin` com `.cue` ao lado vira o `.cue`;
  - a mensagem quebra em até três linhas.
  - O arquivo também pode ser arrastado para qualquer tela do launcher.
- **JOGAR:** mostra o estado do disco e, sem imagem válida, abre a seção DISCO com o motivo. A pasta
  `C#FF1/dados` vale como fonte só quando nenhuma imagem foi escolhida (desenvolvimento).
- **Ordem de prioridade (`Opcoes.UsarDiscoDaConfiguracao`):**
  1. `--disco` e `--dados` explícitos ganham;
  2. pelo launcher vale a imagem escolhida;
  3. execuções de teste (roteiro, hash) com `C#FF1/dados` presente ignoram a imagem do jogador, e as
     comparações não mudam.
- **Sem pasta `dados`:** o programa abre normalmente (a busca não lança mais exceção). Sem nenhuma fonte, o
  boot recusa com a mensagem "Nenhuma imagem do disco escolhida...".
- **Diagnóstico:** mostra a imagem do jogador.
- **Testes (`LauncherDiscoTests`):** classificação (vazio, inexistente, `.iso`, lixo, o `DISC01.bin` real
  sem música), persistência, normalização do caminho arrastado, prioridade das opções e bloqueio do JOGAR.
- **Capturas:** `capturas/t13-3-disco-{sem-imagem,valido,invalido}.png` (`--capturar-disco saída L A
  [imagem]`).
- **Teste de jogador:** programa copiado para `D:\Games\ff1_app_teste` (fora do repositório, sem `dados`).
  - Com `--disco` da imagem Redump e janela: placa de vídeo ativa, `GAME.EXE` lido do disco e fase1 até o
    quadro 2300 (captura interna da fase no quadro 2200).
  - Sem disco: sai com a mensagem clara.

## T13.4 — Instalação do Fighting Force Collection (Steam), opcional

**Removida do plano pelo usuário em 2026-11-20.** O jogador fornece só a imagem do disco (T13.2/T13.3).

Se o jogador apontar a pasta da Steam (com `data.key` e `game/ff1_v3`), o programa decifra em C# o disco
dessa pasta (o mesmo algoritmo de `ferramentas/extrair_disco.py`) para uma pasta do usuário, e usa a imagem
gerada.

**Verificação:**
- A imagem gerada tem o mesmo MD5 de `GAME.EXE` e o mesmo número de arquivos ISO (217) da fase 1.
- O jogo roda por ela.

## T13.5 — Pacote para o jogador

**Passos:**
1. `dotnet publish` autossuficiente para Windows x64 (sem exigir o .NET instalado), com Raylib.
2. Um `LEIA-ME` curto para o jogador: o que é, de onde vem a imagem (a cópia do próprio jogador), como
   apontar a imagem e o que cada recurso faz.
3. Script que gera o pacote e confere que nenhum arquivo do jogo entrou nele.
4. Registrar, sem dar parecer jurídico, os pontos que o usuário deve avaliar antes de publicar: código
   traduzido de decompilação e decifragem da versão Steam.

**Verificação:**
- O pacote roda numa pasta limpa, apontando a imagem.
- A lista de arquivos do pacote não tem nada do jogo.

**Resultado:**
- **Script:** `C#FF1/distribuicao/gerar_pacote.ps1`.
  - Faz `dotnet publish` Release win-x64 com o .NET embutido e sem arquivos de depuração.
  - Copia o `LEIA-ME_JOGADOR.txt` (como `LEIA-ME.txt`) e grava `VERSAO.txt` com o commit.
  - Confere todos os arquivos, por extensão de arquivo de disco, nome conhecido e MD5 contra os 214 MD5 do
    `dados/MANIFESTO.tsv` mais o do `GAME.EXE`.
  - Exige os arquivos essenciais e compacta em `distribuicao/saida/FightingForce1-PC-win-x64.zip`, fora do
    Git (`.gitignore`).
  - `-ApenasConferir` refaz só a conferência.
- **Pacote:** 194 arquivos, 75,4 MB descompactado e 34,8 MB em `.zip`.
- **Prova da conferência:** uma cópia renomeada do `GAME.EXE` (`inocente.dat`) colocada no pacote foi
  recusada pelo MD5, e nada foi compactado. Sem ela, o pacote passa.
- **Pasta limpa:** o `.zip` descompactado em `D:\Games\ff1_pacote_teste`, sem o `dotnet` no PATH e com
  `DOTNET_ROOT` inválido, abriu o launcher (captura `capturas/t13-5-launcher-do-pacote.png`, com a seção
  DISCO e "ESCOLHA A IMAGEM") e rodou a fase1 até o quadro 2300 pela imagem Redump, com a placa de vídeo.
- **Fundo do launcher (`Assets/launcher-fundo.png`):** gerado por IA, sem arte do jogo (registrado em
  `Assets/README.md`).
- **Código:** a T13.5 não mudou o código do jogo nem da plataforma (só script, texto e `.gitignore`), então
  a regra 3 da T13.3 continua valendo.

**Pontos para o usuário avaliar antes de publicar (registro, não é parecer jurídico):**
1. O pacote não tem nenhum arquivo do jogo, mas o `FF1.Game.dll` é a tradução para C# do código do
   `GAME.EXE` obtido por decompilação, ou seja, um derivado do programa original.
2. Os direitos de Fighting Force pertencem a terceiros. Nome, marca e a descrição do projeto devem deixar
   claro que é um projeto de fãs, sem vínculo, e que exige a cópia do próprio jogador.
3. A T13.4 (opcional, não feita) decifraria o disco da versão Steam. Isso é diferente de ler uma imagem
   que o jogador já tem.
4. A publicação (por exemplo, GitHub Releases) é decisão do usuário. Nada foi publicado.
