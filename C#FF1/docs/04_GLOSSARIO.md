# Glossário

| Termo | Significado |
|---|---|
| **PS1 / PSX** | PlayStation 1. CPU MIPS R3000A de 33,8 MHz, 2 MB de RAM, 1 MB de VRAM, 512 KB de RAM de som. |
| **MIPS R3000** | o processador. 32 registradores de 32 bits, little-endian, instruções de 4 bytes. |
| **Delay slot** | no MIPS, a instrução logo depois de um salto/desvio é executada ANTES do salto acontecer. |
| **Registradores** | `zero`(0) sempre 0; `at`(1); `v0,v1`(2,3) retorno; `a0–a3`(4–7) argumentos; `t0–t9` temporários; `s0–s7`(16–23) preservados; `gp`(28) ponteiro global; `sp`(29) pilha; `fp`(30); `ra`(31) endereço de retorno. |
| **jal / jr ra** | "chama função" / "retorna". |
| **gp** | registrador que aponta para o meio da área de variáveis globais. No GAME.EXE vale `0x8008D48C`. |
| **PS-X EXE** | formato de executável do PS1: cabeçalho de 2048 bytes + código. |
| **PsyQ** | o kit de desenvolvimento da Sony/Psygnosis. Suas bibliotecas (libgpu, libcd, libspu, libetc, libapi, libc, libgte, libcard) estão dentro do GAME.EXE. O `.hle` lista os endereços delas. |
| **HLE** | "High Level Emulation": em vez de emular o hardware, reimplementamos a função da biblioteca (ex.: `CdRead`) em C#. |
| **BIOS** | programa da ROM do PS1. Funções da BIOS são chamadas pulando para `0xA0`, `0xB0`, `0xC0` com o número da função em `t1`. |
| **GPU** | processador gráfico 2D: desenha triângulos, retângulos e linhas na VRAM. Não faz 3D. |
| **VRAM** | 1 MB de memória de vídeo: imagem de 1024×512 pixels de 16 bits. Guarda a tela, texturas e paletas. |
| **Pixel 15 bits** | `bit 0–4` vermelho, `5–9` verde, `10–14` azul, `15` = bit de máscara/semitransparência. |
| **OT (Ordering Table)** | lista ligada de primitivas na RAM, ordenada por profundidade. `DrawOTag` percorre a lista e manda cada primitiva à GPU. |
| **Primitiva** | um "pacote" de desenho na RAM: cabeçalho (tamanho + próximo) e palavras de comando da GPU (ex. `POLY_FT4` = quadrilátero texturizado). |
| **GP0 / GP1** | portas de comando da GPU: GP0 = desenho e transferência; GP1 = controle de tela. |
| **TPage** | "texture page": página de textura de 64×256 (em unidades de 16 bits) na VRAM + modo de cor (4/8/15 bits) + modo de semitransparência. |
| **CLUT** | "color look-up table": paleta (16 ou 256 cores) na VRAM, usada por texturas de 4 ou 8 bits. |
| **DRAWENV / DISPENV** | estruturas PsyQ que descrevem onde desenhar e qual parte da VRAM mostrar na tela. |
| **GTE** | "Geometry Transformation Engine", coprocessador 2 (COP2). Faz as contas 3D (rotação, projeção, iluminação) em ponto fixo. |
| **Ponto fixo 4.12** | número inteiro em que 4096 = 1,0. Usado por matrizes do GTE. |
| **SPU** | processador de som: 24 vozes, amostras em ADPCM, envelope ADSR, reverb. |
| **ADPCM (PS1)** | compressão de áudio: blocos de 16 bytes viram 28 amostras. |
| **ADSR** | Attack/Decay/Sustain/Release: envelope de volume de uma voz. |
| **CD-DA** | trilhas de áudio normais de CD (a música do jogo: trilhas 2–27). |
| **Setor / LBA** | o CD é dividido em setores de 2352 bytes (2048 de dados). LBA = número do setor. |
| **MSF / CdlLOC** | posição no CD em minuto:segundo:setor (75 setores por segundo), em BCD. `MSF = LBA + 150`. |
| **BCD** | número decimal em hexadecimal: 23 decimal = `0x23`. |
| **ISO9660** | sistema de arquivos do CD. |
| **Memory Card** | cartão de save: 128 KB, 15 blocos de 8 KB. Acessado como dispositivo `bu00:` / `bu10:`. |
| **VSync / VBlank** | o fim de cada quadro de vídeo (60 vezes por segundo no NTSC). |
| **Root counter (RCnt)** | temporizador de hardware. |
| **Scratchpad** | 1 KB de RAM rápida em `0x1F800000`. |
| **WAD** | arquivo de pacote do jogo (formato próprio da Core Design, ainda não documentado). |
| **Ghidra** | descompilador. Transforma o código de máquina em C aproximado. |
| **Modo híbrido** | interpretador MIPS + funções C# já portadas, juntos (ver `02_ARQUITETURA.md`). |
| **Verificação diferencial** | rodar a função original e a portada a partir do mesmo estado e comparar o resultado. |
| **psx-spx** | a documentação técnica de referência do hardware do PS1: https://psx-spx.consoledev.net/ |
