# Fase 10 — Launcher e recursos de PC

Objetivo: abrir uma tela de configuração antes do jogo e usar o modo híbrido já funcional como base.
O launcher deve parecer parte de Fighting Force 1, mas permanecer separado da lógica original do jogo.
Requisitos e decisões detalhadas: `docs/07_LAUNCHER_E_RECURSOS_PC.md`.

Esta fase **não depende da fila completa**. Se uma tarefa provar que precisa interceptar uma função MIPS,
porte apenas essa função pela receita completa da fase 9, na branch exclusiva de porte. O desenvolvimento
do launcher e dos demais recursos desta fase ocorre normalmente na `main`.

---

## T10.1 — Fundação: configuração persistente e fluxo launcher → jogo

**Objetivo:** separar configuração do boot e permitir abrir o launcher antes do jogo sem quebrar os modos
de teste/automação.

**Passos:**
1. Criar em `FF1.App` um modelo versionado de configuração, usando apenas APIs do .NET (`System.Text.Json`).
2. Salvar por usuário fora da pasta de instalação; gravação atômica e recuperação de arquivo inválido.
3. Manter os argumentos atuais de linha de comando como prioridade sobre o arquivo de configuração.
4. Abrir o launcher somente na execução interativa normal. `--sem-janela`, testes, roteiros e verificadores
   continuam entrando direto no jogo.
5. O botão **Jogar** fecha/transiciona o launcher e inicia `Boot.Rodar` com a configuração escolhida.

**Verificação:** testes de carregar, migrar, salvar atomicamente e recuperar configuração corrompida;
167 testes existentes continuam passando; execução `--sem-janela` não abre launcher.

---

## T10.2 — Interface visual inspirada em Fighting Force 1

**Direção visual:** ação urbana do fim dos anos 1990: aço escuro, concreto, vermelho/âmbar, tipografia
forte, painéis diagonais, iluminação dramática e silhuetas dos quatro personagens. Evitar aparência de
aplicativo genérico e evitar copiar material externo sem licença.

**Telas:** início, Jogar, Controles, Vídeo, Saves, Online, Créditos/diagnóstico e Sair. Navegável por
mouse, teclado e controle, com foco visível, animações curtas e opção de reduzir movimento.

**Restrições:** usar Raylib já existente; nenhuma dependência NuGet nova sem autorização. A interface
deve funcionar em 1280×720 e redimensionar corretamente até 1920×1080.

**Verificação:** capturas em 1280×720, 1600×900 e 1920×1080; navegação completa sem mouse; nenhum texto
cortado; retorno seguro para a tela anterior; build com 0 avisos/erros.

---

## T10.3 — Controles

**Opções:** dispositivo por jogador, teclado ou gamepad, remapeamento de todos os 16 botões PS1,
restaurar padrão, detecção de conflito, zona morta e teste visual em tempo real. Jogadores 1 e 2 têm
perfis independentes.

**Integração:** `JanelaRaylib.LerBotoes` deixa de usar mapeamento fixo e consulta a configuração. O formato
de bits entregue ao jogo permanece exatamente igual ao controle de PS1 original.

**Verificação:** testes de serialização e conversão para os 16 bits; dois dispositivos simultâneos;
desconectar/reconectar gamepad; roteiros determinísticos continuam produzindo o mesmo resultado.

---

## T10.4 — Vídeo

**Opções imediatas:** modo janela/tela cheia/sem borda, monitor, resolução de saída, limite de FPS/VSync,
escala inteira, proporção original 4:3, esticar e filtro nearest/bilinear.

**Limite técnico:** essas opções melhoram a apresentação da imagem do PS1. Aumento real da resolução
interna 3D exige alterar o rasterizador/GTE e será um experimento separado, com comparação visual e opção
de voltar ao modo fiel.

**Verificação:** alternar opções sem reinício quando seguro; persistência após reiniciar; imagem 4:3 sem
distorção por padrão; modo fiel continua pixel a pixel equivalente nos testes existentes.

---

## T10.5 — Saves

**Opções:** pasta de saves, perfil ativo, cartões virtuais das portas 1 e 2, criar, duplicar, importar,
exportar e backup antes de sobrescrever. Nunca apagar ou substituir um save sem confirmação explícita.

**Integração:** remover a dependência rígida de `AppContext.BaseDirectory/saves` e injetar a raiz escolhida
na plataforma de cartão. Preservar exatamente o formato de arquivo já usado pela emulação.

**Verificação:** testes em pasta temporária para criar/ler/copiar/importar/exportar; tentativa de caminho
inválido não sai da raiz configurada; save real existente continua legível.

---

## T10.6 — Tela e diagnóstico online

**Objetivo:** entregar a experiência de configuração antes de prometer uma partida funcional.

**Campos:** nome do jogador, hospedar/entrar, endereço e porta, teste de conectividade, latência estimada,
estado da sessão e aviso **Experimental**. Não incluir matchmaking público ou relay sem infraestrutura
de servidor definida.

**Verificação:** validação de endereço/porta, cancelamento e timeouts sem travar a interface; nenhuma
conexão é aberta apenas por visitar a tela.

---

## T10.7 — Protótipo online determinístico

**Estratégia inicial:** netplay de dois pares sincronizando somente entradas, com atraso configurável.
Antes da rede, provar que duas execuções locais, alimentadas pelas mesmas entradas, mantêm hashes iguais
por um roteiro completo. Trocar versão do jogo/configuração incompatível deve impedir a sessão.

**Etapas:** handshake, sincronização de início, números de quadro, buffer de entradas, confirmação,
detecção de dessincronização por hash e encerramento limpo. Usar `System.Net`; sem dependência externa.

**Fora do primeiro protótipo:** rollback, espectadores, matchmaking, relay/NAT traversal automático e
quatro jogadores. Esses itens exigem arquitetura própria após o protótipo estável.

**Verificação:** duas instâncias locais completam um roteiro com os mesmos hashes; perda, atraso e
reordenação simulados não travam; dessincronização é detectada e informada, nunca escondida.

---

## T10.8 — Integração e acabamento

1. Fluxo completo launcher → jogo → retorno/saída.
2. Mensagens claras para dados do jogo ausentes, configuração inválida, controle desconectado, save sem
   acesso e falha de rede.
3. Acessibilidade: escala de interface, alto contraste, reduzir movimento e navegação sem mouse.
4. Testes existentes, testes novos e comparação longa dos roteiros `fase1` e `reset`.

**Verificação final:** build Release com 0 avisos/erros; toda a suíte passa; jogo offline continua
equivalente; configurações sobrevivem ao reinício; online local não apresenta diferenças de hash.

---

## Futuro — modo 100% nativo

O antigo fechamento nativo não foi descartado. Quando o usuário retomar essa frente: concluir T9.2–T9.5,
medir o MIPS restante, portar bibliotecas restantes, implementar boot nativo e só então remover o
interpretador. Essa frente não bloqueia o launcher nem os recursos de PC.
