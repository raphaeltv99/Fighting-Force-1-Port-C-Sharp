# Viabilidade de modelos HD na primeira fase

## Amostras verificadas

| Recurso | Arquivo e posição | Vértices | Quadriláteros | Materiais locais | Uso observado |
| --- | --- | ---: | ---: | ---: | --- |
| `STG1WALL.MOD` | `MODELS11.WAD + 0x7A18` | 57 | 36 | 4 | Parede estática, slot `0x3C` |
| `PCARBOD1.MOD` | `MODELS11.WAD + 0xD2AC` | 44 | 33 | 19 | Peça rígida da viatura, slot `0x6C` |
| `POLICAR.MOD` | `MODELS11.WAD + 0xB564` | 108 | 61 | 21 | Carregado no slot `0x53`, sem pacotes no recorte observado |
| `HAWK.ACH` | `HAWK.WAD + 0x35830` | 363 | 296 | 125 | Corpo do jogador, slot `0` |

O rastro identifica a carroceria da viatura pelo slot `0x6C` e pelo ponteiro do recurso, inclusive
quando o atlas é compartilhado. A parede é a amostra estática principal. Os vértices de todas as faces
da tabela foram validados contra o bloco XYZ de seu próprio modelo.

## Arquivos, vínculos e desenho

- **Contêiner WAD.** `FUN_800611f8` lê a contagem de entradas e os campos de tamanho e
  deslocamento com `FUN_80011f20`, que inverte a ordem dos bytes. A entrada tem 20 bytes,
  com nome comparado em 12 bytes, tamanho aos +12 e deslocamento aos +16.
  [Busca](../referencia/GAME/800611F8_FUN_800611f8.c) ·
  [Inversão de bytes](../referencia/GAME/80011F20_FUN_80011f20.c)
- **Parede e carroceria.** `FUN_800345a0` carrega a parede com base de material 7 e a
  carroceria com base `0x46`. `FUN_8005ff2c` guarda o cabeçalho carregado na tabela em
  `0x80081720`, normaliza as coordenadas originais com `>> 1` e remapeia o campo de
  material. Nos MODs amostrados, o XYZ começa em +`0x14`; são três `s16` mais dois
  bytes por vértice. O bloco de faces vem logo depois, em registros de 12 bytes.
  `FUN_80010b18` recebe uma matriz por chamada, projeta os registros com RTPT e escreve
  cada polígono visível na tabela de ordenação.
  [Carregamento da área inicial](../referencia/GAME/800345A0_FUN_800345a0.c) ·
  [Carregador MOD](../referencia/GAME/8005FF2C_FUN_8005ff2c.c) ·
  [Transformação e desenho](../referencia/GAME/80010B18_FUN_80010b18.c)
- **Índices e materiais.** Quatro `u16` nas faces amostradas são deslocamentos
  no buffer SXY, em passos de quatro bytes. O renderizador usa o mesmo índice para ler
  profundidade em passos de dois. O sinal de um dos campos comuta o formato para
  uma linha, ramo que existe no C e não apareceu nos quatro modelos acima. Os flags
  e a referência de material ocupam a última palavra da face. O material local vem em
  múltiplos de 12, é remapeado por `0x8009ACC8` com a base de `0x800AF418` e seleciona
  um registro de três palavras em `0x800A8768` para UV, página, CLUT e mistura no pacote
  GP0. O recorte da T15.4 comprovou que uma página e a CLUT podem ser reutilizadas.
  [Emissão e formato](../referencia/GAME/80010B18_FUN_80010b18.c) ·
  [Atlas da primeira fase](15_TEXTURAS_HD.md#sonda-limitada-ao-carro)
- **Hawk.** `FUN_80013a98` carrega `HAWK.ACH` no slot 0 com base de material
  `0x24` e registra `HAWK.ADT` para o mesmo personagem. `FUN_80060110` copia o
  bloco do modelo para `0x80094844` e ajusta os ponteiros de XYZ e faces relativamente
  à cópia, com chamadas MIPS em `0x80060190` e `0x8006019C`. O recurso tem
  XYZ em +`0x424`, faces em +`0xF7C` e 20 juntas, incluindo a raiz. A tabela de
  19 contagens em +`0x24` cobre 363 vértices. O fluxo em +`0x70` tem comandos de
  empilhar e restaurar matriz e 19 registros de transformação de 48 bytes. O campo
  +32 de cada registro referencia a junta da pose. A pilha chegou a dois níveis no arquivo.
  [Seleção](../referencia/GAME/80013A98_FUN_80013a98.c) ·
  [Carregador ACH](../referencia/GAME/80060110_FUN_80060110.c) ·
  [Percurso dos blocos](../referencia/GAME/8001060C_FUN_8001060c.c)
- **Animação.** `FUN_8001721c` associa nomes de clipes ADT a IDs de animação do jogo.
  O arquivo de Hawk tem 126 registros e 3.686 entradas de quadro. `FUN_80011a50` lê
  três ângulos por junta, 60 componentes de 16 bits neste modelo. Usa quadro base
  ou deltas comprimidos segundo máscaras, com saída no estado de pose em +`0xD8`.
  O MIPS lê a contagem de juntas de `modelo + 0x14` em `0x80011A60`.
  `FUN_8001060c` usa esses ângulos para transformar os blocos por junta e produzir SXY
  no RTPT, depois aplica os mesmos campos de face e material. Os registros examinados
  ligam intervalos de vértices a transformações rígidas. Pesos de deformação por
  vértice e suas regras ainda não foram comprovados.
  [Registro dos clipes](../referencia/GAME/8001721C_FUN_8001721c.c) ·
  [Decodificação da pose](../referencia/GAME/80011A50_FUN_80011a50.c) ·
  [Transformação e desenho animado](../referencia/GAME/8001060C_FUN_8001060c.c)

## Manifesto externo proposto

O manifesto teria uma versão de formato e uma lista de substituições opcionais.
Cada entrada identificaria o WAD, nome, SHA-256 do recurso original lido localmente,
slot e caminho de renderização esperado. Registraria o arquivo de malha de autoria
própria, autor, licença, base de coordenadas e unidades. Cada submalha declararia
seu material local e a regra de UV correspondente. Modelos compostos, como a
viatura, teriam entradas separadas por peça para evitar afetar outros usos do atlas.

Uma entrada animada declararia também o mapeamento ordenado de juntas, a hierarquia
e a pose-base. Submalhas rígidas apontariam para a junta original que as transforma.
Uma eventual deformação com pesos exigiria validação de poses e vínculos em uma
tarefa futura. Uma entrada incompatível, incompleta ou ambígua usaria o modelo
original. O pacote distribuiria arquivos novos e suas licenças. Os dados do disco
serviriam para validar a chave localmente.

## Compatibilidade e portão

Os limites físicos originais precisam continuar na simulação. `FUN_8003b77c`
chama `FUN_80016a28` para os modelos listados, e esta rotina calcula limites X/Z
diretamente dos vértices originais. Alterar o recurso em RAM afetaria essas entradas.
Um piloto de modelo teria de agir exclusivamente na apresentação após identificar a
chamada de desenho, com o mesmo caminho lógico de colisão, armas e animação.
[Seleção de colisores](../referencia/GAME/8003B77C_FUN_8003b77c.c) ·
[Limites derivados da malha](../referencia/GAME/80016A28_FUN_80016a28.c)

A parede fornece um candidato inicial rígido. O Hawk tem mapeamento verificável
de blocos e juntas no original, mas falta demonstrar o vínculo de uma malha
externa, incluindo orientações, encaixes e todos os materiais. A ordem de
desenho precisa ser comparada com a original quando diferentes peças se encontram.
Esta investigação termina com a especificação e as provas. A implementação
começaria em uma fase posterior aprovada pelo usuário.

## Reprodução

```powershell
python -I 'C#FF1/ferramentas/inspecionar_modelos_fase15.py'
powershell -NoProfile -ExecutionPolicy Bypass -File 'C#FF1/ferramentas/rastrear_modelos_fase15.ps1'
python -I 'C#FF1/ferramentas/desmontar.py' 80060110
python -I 'C#FF1/ferramentas/desmontar.py' 80011A50
```

A primeira ferramenta verifica offsets, índices, materiais, a pilha de
transformações e as posições dos quadros ADT. Ela só emite metadados e SHA-256.
A segunda observa dois quadros desenhados no roteiro de auditoria, compara os
pacotes completos nativo/MIPS, os ângulos do jogador e os hashes de RAM e
mantém as cópias instrumentadas em pasta temporária.

Em 3999 e 4001, o MIPS marcou estes pontos de entrada em chamadas reais:

| Amostra | Chamada MIPS | Ponteiro nessa execução | Pacotes GP0 nos dois quadros |
| --- | --- | --- | ---: |
| Parede | `0x8002A138` em `FUN_8002a0c4` → `FUN_80010b18` | `0x800C9150` | 8 |
| Carroceria | `0x8005AEDC` em `FUN_8005ae3c` → `FUN_80010b18` | `0x800CE9E4` | 38 |
| Hawk | `0x80059E70` em `FUN_800593fc` → `FUN_8001060c` | `0x800D7908` | 360 |

[Parede](../referencia/GAME/8002A0C4_FUN_8002a0c4.c) ·
[Carroceria](../referencia/GAME/8005AE3C_FUN_8005ae3c.c) ·
[Personagem](../referencia/GAME/800593FC_FUN_800593fc.c)

Os hashes da pose de Hawk mudaram entre as duas amostras e coincidiram
com o MIPS em cada uma. O rastro completo e os 4.004 hashes de RAM
coincidiram. O build Release terminou com zero avisos e erros.
