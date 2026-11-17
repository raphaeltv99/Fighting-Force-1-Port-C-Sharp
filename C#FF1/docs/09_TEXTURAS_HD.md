# Texturas HD externas

As texturas HD são opcionais e nunca substituem dados dentro da RAM ou da VRAM canônica do PS1.
Elas são usadas somente pela VRAM ampliada de apresentação em resolução interna 2x ou 3x.

## 1. Gerar o catálogo

Execute o jogo até as telas/fases desejadas, informando uma pasta vazia:

```powershell
cd "D:\Games\Fighting Force Collection\C#FF1\src"
dotnet run --project FF1.App -c Release -- --sem-launcher --velocidade-maxima --quadros 19000 --catalogar-texturas "D:\FF1-catalogo"
```

O comando força resolução interna 2x quando a configuração anterior estiver em 1x ou 4x. A pasta recebe:

- `catalogo.tsv`: hash SHA-256, texpage, profundidade, CLUT e primeiro quadro observado;
- `originais/<hash>.png`: página decodificada 256×256, com transparência.

O catálogo é uma operação offline e pode ser mais lento porque comprime cada PNG sem perdas.

## 2. Criar substituições

Edite ou recrie uma página mantendo a mesma organização UV e transparência. O PNG pode ter resolução
maior que 256×256, mas a proporção deve continuar quadrada. Salve-o como `<hash>.png` na pasta de
texturas HD. A pasta padrão é:

```text
%LOCALAPPDATA%\FightingForce1\texturas-hd
```

Também é possível escolher outra pasta pela linha de comando:

```powershell
dotnet run --project FF1.App -c Release -- --sem-launcher --escala-interna 2 --texturas-hd "D:\FF1-HD"
```

No launcher, `VÍDEO > TEXTURAS HD` liga ou desliga o pacote persistente. Um arquivo ausente usa a textura
original; um PNG inválido é ignorado e informado no log. A substituição respeita a ordem GP0 original,
modulação de cor, transparência e máscaras porque ocorre durante a rasterização ampliada.

## Limites conhecidos

- O hash identifica o conteúdo decodificado junto com a paleta; a mesma página com outra CLUT recebe
  outro hash.
- Texturas animadas ou regravadas na VRAM podem produzir hashes diferentes.
- O modo 1x continua integralmente fiel e não usa substituições.
- A textura externa melhora detalhe e resolução espacial, mas não aumenta polígonos nem corrige
  animação/câmera; isso exige estruturas do jogo e marca o retorno à Fase 9.
