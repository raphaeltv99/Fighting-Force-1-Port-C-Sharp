# Verificação da Fase 14 no Coolify

Data da verificação: 2026-11-25. O ambiente publicado pelo usuário
respondeu HTTP 200 e anunciou o serviço `ff1-servidor`, versão 1.0.0,
protocolo 1. [Endpoint público de saúde](https://ff1.signa-app.net/saude)

O teste do servidor abriu duas conexões WebSocket seguras. O primeiro
cliente criou uma sala, o segundo entrou pelo código e ambos receberam
o modo Clássico e atraso inicial de quatro quadros. O lote que o
primeiro enviou chegou ao segundo. A resposta de criação incluiu
expiração de 600 segundos.

## Sessão com o jogo

Foram usadas duas instâncias do porte no mesmo PC e a mesma imagem
SLUS-00433. Cada instância recebeu seu próprio roteiro de entrada e
gravou seus hashes de RAM. Em ambas, a escala interna foi fixada em
1×. Sem essa opção, o teste sem janela herdava a escala ampliada do
launcher e gastava CPU desenhando a imagem ampliada.

## Teste em redes distintas

A T14.6 exige uma partida inteira em cada modo em duas redes diferentes.
A verificação automatizada no mesmo PC percorre o endereço público e
o proxy TLS e deixa essa partida prática como critério de campo.


## Resultados da automação

| Servidor | Modo | Quadros por cliente | Esperas J1 / J2 | Último ping J1 / J2 | Divergências |
| --- | --- | ---: | ---: | ---: | ---: |
| Coolify, WSS | Clássico | 20.000 | 4.568 / 4.536 | 28 / 22 ms | 0 |
| Coolify, WSS | Modificado | 20.000 | 4.715 / 4.794 | 28 / 29 ms | 0 |
| Loopback | Clássico | 20.000 | 1.630 / 1.601 | 2 / 2 ms | 0 |
| Loopback | Modificado | 20.000 | 164 / 183 | 2 / 2 ms | 0 |

Todos os processos terminaram com código zero. Os dois clientes geraram
o mesmo arquivo de hashes de RAM em cada sessão. A sessão local e a
publicada também geraram o mesmo arquivo para cada modo. As esperas
contam entradas no caminho de espera do lockstep, inclusive quando
resolvidas antes de aparecer um aviso na tela. O ping é a última
amostra, em uma máquina sem limite de velocidade da simulação.

O build Release da branch main passou com zero avisos e erros.
Os 34 testes de rede, integração do servidor e fluxo online
passaram. A referência MIPS coincidiu com o modo nativo em todos os
90.400 quadros dos três roteiros em 1×, sem quadros forçados.

## Launcher

O fluxo de configuração e do launcher passou nos testes locais do
servidor. As seis imagens abaixo foram geradas pela rotina de captura
do launcher a 1280×720, com estados de interface de teste.

[Criar](capturas/t14-5-online-menu.png) ·
[Entrar](capturas/t14-5-online-entrar.png) ·
[Código e espera](capturas/t14-5-online-codigo.png) ·
[Pareado](capturas/t14-5-online-pareado.png) ·
[Erro](capturas/t14-5-online-erro.png) ·
[Fim](capturas/t14-5-online-fim.png)
