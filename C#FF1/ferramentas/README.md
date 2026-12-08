# Ferramentas

Scripts usados para extrair o disco, gerar a referência do Ghidra, portar e verificar as funções e testar o
jogo. Quase todos rodam no Windows (PowerShell 5.1 ou Python 3.9+) a partir da raiz do repositório, e a
maioria precisa de `C#FF1/dados` (gerado na fase 1).

## Do dia a dia

| Arquivo | Para quê |
|---|---|
| `extrair_disco.py` | fase 1: decifra e extrai o CD da versão Steam para `C#FF1/dados` |
| `descompilar.ps1`, `ghidra/` | fase 2: gera o C de referência do `GAME.EXE` com o Ghidra headless (`ghidra/` tem os pré e pós-scripts) |
| `simbolos_jogo.txt` | nomes conhecidos aplicados pelo Ghidra |
| `gerar_fila.py`, `fila.py` | a fila das 931 funções do jogo (`FILA_DE_FUNCOES.tsv`): próxima, concluir, bloquear |
| `classificar_pureza.py` | classifica quais funções são "puras" (`PUREZA.tsv`) |
| `traduzir.py`, `conferir_traducao.py` | tradutor automático C → C# e a conferência do rascunho (ver `docs/05_TRADUTOR.md`) |
| `desmontar.py`, `onde.py` | desmontador MIPS e "em que função está este endereço" |
| `comparar_quadros.ps1` | compara o hash da RAM quadro a quadro: MIPS puro × C# ligado (modo híbrido) |
| `comparar_nativo.ps1` | compara o hash da RAM quadro a quadro: MIPS puro × modo nativo (o critério de "igual ao original") |
| `testar_online.ps1` | teste de ponta a ponta do online, sem janela, com servidor local e duas instâncias do jogo |
| `comparar_ram.py` | compara as RAMs gravadas pelos dois PCs numa dessincronia do online |

## Investigações da fase 15 (modernização gráfica)

Scripts usados uma vez para medir e documentar as decisões da fase 15. Os resultados estão nos
`docs/15_*.md`; eles ficam aqui para que as medições possam ser repetidas.

| Arquivo | Para quê |
|---|---|
| `validar_fase15.ps1` | conferência Release da regra 6 da fase 15 com o perfil FIEL |
| `medir_prototipo_fase15.ps1` | valida o perfil MODERNO com configurações isoladas |
| `medir_filtros_fase15.ps1`, `medir_geometria_fase15.ps1`, `medir_interpolacao_fase15.ps1` | medições de filtros, geometria precisa e 60 FPS |
| `rastrear_sombras_fase15.ps1`, `rastrear_modelos_fase15.ps1`, `inspecionar_modelos_fase15.py` | viabilidade de sombras e de modelos de maior resolução |
| `sondar_uv.ps1`, `procurar_uv_na_captura.ps1` | localizar texturas (página, CLUT, UV) numa captura |
| `gerar_piloto_hd.ps1`, `testar_piloto_hd.ps1` | pacote de texturas HD piloto da primeira fase |
