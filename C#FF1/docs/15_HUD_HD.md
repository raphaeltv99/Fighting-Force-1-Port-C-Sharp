# HUD em alta resolução — piloto da T15.3

Data: 2026-11-24. Roteiro: `roteiros/auditoria_grafica.txt`. Cena principal: quadro 4000;
pausa: quadro 4400.

## Origem comprovada

O HUD da fase 1 é emitido por `FUN_800620bc` (`referencia/GAME/800620BC_FUN_800620bc.c`): a função
desenha os painéis dos jogadores, a barra de vida, arma, números e textos. O atlas de fonte é montado por
`FUN_80063900` (`referencia/GAME/80063900_FUN_80063900.c`) e enviado à VRAM por `LoadImage`.

O catálogo foi gerado no caminho normal da GPU com geometria precisa ligada. A origem de cada vértice é
o registro do RTPT em `GeometriaPrecisa`. Três vértices encontrados nesse registro classificam a primitiva
como `3d`. O catálogo classifica retângulos e demais primitivas como `2d`. Essa classificação depende das
entradas recentes do cache, então o piloto foi avaliado com a geometria precisa ligada, nas cenas abaixo.
No roteiro até o quadro 4000 foram observadas
66 páginas 2D e 869 páginas 3D. Uma página apareceu nos dois contextos, portanto o hash sozinho realmente
produzia risco de falso positivo.

As seis páginas 2D que aparecem pela primeira vez junto do HUD no quadro 3907 são:

```text
b22efbde798ade712b320b970a8d6aa064f1889175202c8e47cb775951328e23
880ffc76658ddd8c8b28f5169a4e656036405ac8b646a28c9a4b64673bd1b1e5
48947f4c675712b98043262d0efad3fac923ee964175cea8c9c3c943ba8cd81f
330c0fd3d47e435f51a327d93360fec90c5447eb615f13ba16f8842b46372df2
5001c23b401072da79f1f39823a0927e76d07518a514d5cd9f2348dae4d85a53
aab9ce9d46a38da33fa194515a215edb747b37ef00aa0e6a841befcd61911197
```

## Chave e pacote-piloto

O catálogo registra `hash`, `contexto`, página, profundidade, CLUT e primeiro quadro. Um pacote pode usar
`HASH.2d.png` ou `HASH.3d.png`; `HASH.png` continua aceito apenas por compatibilidade com pacotes antigos.
O cache também inclui o contexto. O catálogo ignora `HASH.2d.png` ao procurar substitutos de uma
primitiva classificada como `3d`.

O piloto usado nas capturas contém somente as seis páginas acima, em 1024×1024, com nomes `.2d.png`.
Elas foram geradas localmente por ampliação bicúbica 4× das páginas decodificadas da cópia SLUS-00433 do
usuário. Os PNG derivados não são versionados nem distribuídos. Origem: disco fornecido pelo usuário;
licença: o porte não concede direitos sobre esses dados e seu uso depende dos direitos do proprietário da
cópia. Um pacote artístico final precisará declarar autor e licença próprios antes de ser distribuído.

Para testar um pacote local com as opções usadas na auditoria, execute na raiz do repositório:

```powershell
& "C#FF1\src\FF1.App\bin\Release\net8.0\FF1.App.exe" --sem-launcher --perfil-grafico fiel `
  --quadros 4001 --entrada "C#FF1\roteiros\auditoria_grafica.txt" --dados "C#FF1\dados" `
  --escala-interna 4 --geometria-precisa --texturas-perspectiva --texturas-hd "C:\caminho\pacote-local" `
  --capturar-interna "captura.png" --capturar-em 4000
```

## Resultado visual e custo

Comparação 4:3 contra as capturas modernas da T15.1 em 1280×1024. O par 16:9 foi repetido em 1920×1080
com a mesma configuração e a mesma entrada nas duas execuções.

| Cena | Pixels diferentes | Média | Máxima | Acima de 24 |
|---|---:|---:|---:|---:|
| Título, quadro 300 | 0,00% | 0,00/255 | 0/255 | 0,00% |
| Fase 1, quadro 4000 | 0,74% | 0,26/255 | 248/255 | 0,36% |
| Pausa, quadro 4400 | 0,81% | 0,28/255 | 248/255 | 0,39% |
| Fase 1 em 16:9, quadro 4000 | 0,54% | 0,19/255 | 248/255 | 0,26% |

Capturas: `capturas/t15-3-titulo-hud-hd-4x-4por3.png`,
`capturas/t15-3-jogo-hud-hd-4x-4por3.png`, `capturas/t15-3-jogo-hud-hd-4x-16por9.png` e
`capturas/t15-3-pausa-hud-hd-4x-4por3.png`. Os painéis de comparação estão no mesmo diretório.
No par 4:3, os 9.651 pixels alterados no jogo ficaram entre (64, 64) e (447, 135).
Na pausa, os 10.628 pixels alterados ficaram nas áreas do HUD e do texto de pausa.
Em 16:9, os 11.115 pixels alterados ficaram entre (312, 67) e (743, 142), na área do HUD.
O par em 16:9 está em `capturas/t15-3-comparacao-jogo-16por9.png`.

Medição de parede até o quadro 4000, RTX 3080, 4×, geometria e perspectiva, sem limite: sem pacote
72,889 s (54,9 quadros/s); com pacote 72,023 s (55,6 quadros/s), diferença dentro do ruído de uma execução.
As seis texturas RGBA somam 24 MiB de VRAM estimada e 9,3 MiB em PNG. A execução com o piloto ficou
abaixo do portão de 60 apresentações/s. O piloto permanece experimental, opcional e desligado por padrão.

Na repetição em 1920×1080, o contador do motor 3D do Windows registrou aproximadamente 1,922 ms de GPU
por quadro sem o pacote e 1,936 ms com o pacote. O contador foi amostrado a cada 500 ms por processo,
durante as regressões sem janela. Os dois processos concluíram 4.001 quadros em 73,903 s e 73,422 s.

## RAM e VRAM canônica

No roteiro da auditoria com GPU, escala 4×, geometria e perspectiva, os 4.050 hashes de RAM coincidiram
entre as execuções com e sem o pacote. O log confirmou o carregamento das seis texturas. Os estados salvos
no quadro efetivo 4001, que incluem a RAM e a VRAM canônica, tiveram o mesmo SHA-256.

O build Release passou com zero avisos e erros. A suíte aprovou os 8.659 testes. Com o perfil FIEL
explícito, o comparador confirmou 41.400 quadros iguais em `fase1`, 29.000 em `reset` e 20.000 em
`demo`, todos sem quadros forçados. Os caminhos dos roteiros foram passados a partir de `C#FF1/roteiros/`.
