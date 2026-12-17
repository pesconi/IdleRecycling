# Registro de decisões — IdleRecycling (nome provisório)

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro. Ids: **P/D** = produto (usuário),
**T** = técnica ("técnica — decidida pelo maestro"; o usuário pode rever a qualquer momento). Protocolo das fichas:
`~/.claude/skills/maestro/decisao.md`. Decisões do motor: [`../../studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md)
(P1, T24 Incremental, T25 ItemFlow, T52 padrão de arte — **T52 do estúdio, "dois tons sem degradê/brilho", é histórico, superado em 2026-12-16 pelo padrão de arte v2 e pela D35 deste jogo**; não confundir com a T52 deste arquivo, peças reveladas da IR.15c).

## Pendentes


**Pendência futura do estúdio (2026-12-15, sem agir agora):** o Firebase Test Lab, usado pela fazenda de celulares (D24), será desligado em 2027-09-30; migrar o gate para o Developer Device Platform antes disso (aviso do `gcloud`).
A D1 foi decidida em 2026-12-06 (A, vilão Montão; registro em "Decididas"; a ficha fica abaixo como histórico). Já se sabe que vão ao usuário, cada uma na sua hora:

| Id | Assunto | Quando | Bloqueia |
|---|---|---|---|
| D1 | Ficha de arte do jogo (vilão/alvo com rosto, paleta e luz do primeiro terreno, fonte, tom do som, público), com imagens | **decidida em 2026-12-06: A (vilão Montão)** | — (a IR.3 foi feita sobre ela em 2026-12-06) |
| D2 | Nome na loja e application ID definitivo | **decidida em 2026-12-09: "Junk to Park", `com.jungledegree.junktopark`** (A; checagem de marca rápida sem nada online) | — (o AAB sai na entrega da loja) |
| D3 | Mercado e idioma do lançamento | **decidida em 2026-12-09: mundo todo, português e inglês** (jogo e página da loja nos dois, pelo idioma do celular) | — (pede o sistema de textos por idioma: T29) |
| D7 | Folga da placa de vídeo: nitidez cheia agora e 92% como reserva para a IR.4e/4f/4b (a IR.4d passou sem folga) | **superada em 2026-12-07 pela D8 (A, qualidade adaptável)** | — |
| D11 | O que o terreno limpo vira no mapa 1: o que cada área traz, a festa da área, a troca se a placa de vídeo pedir (IR.4b) | **decidida em 2026-12-07: A+** | — (a IR.4b foi fechada sobre ela) |
| D14 | Por que limpar, o Montão e os mapas | **decidida em 2026-12-08: A** | — (falas na IR.4h; temas e chefes na IR.5) |
| D22 | Prensa evolutiva e minijogo do conserto | **decidida em 2026-12-09: aprovada** (registrada em 2026-12-10) | — (entrega IR.8b) |
| D23 | Menu e loja com o que se compra à vista (pedido de 2026-12-10) | **decidida em 2026-12-14: A** | — (entrega IR.8c) |
| D24 | Regra de estúdio: gate de desempenho na fazenda de celulares (fraco, médio e forte) para todos os jogos (pedido de 2026-12-15, ex-"D-fazenda") | **decidida em 2026-12-15: A** (usuário, pelo maestro) | — (entrega IR.10, antes do AAB assinado) |
| D25 | Bibopzi atingido pelo chefe: legibilidade (pedido de 2026-12-15) | **decidida em 2026-12-15: D** (usuário, "D1 - opção D") | feita (IR.11, T46); **aceita em 2026-12-15** ("Aprovo a IR.11") |
| D26 | Progresso da limpeza perceptível: camadas + infinito gerado (C) × só legibilidade (D) (pedido de 2026-12-15) | **decidida em 2026-12-15: "C em duas entregas"** (usuário); IR.13 camadas, IR.14 infinito (a IR.14 pede o ok do usuário antes de mexer em economia e save, confirmado no aceite da IR.13) | feita (IR.13, T47), **IR.13 aceita em 2026-12-15** ("Aprovo IR.13"); IR.14 fica para depois da IR.15 e pede o ok antes; **adiada para depois do teste fechado (D34)** |
| D27 | Save dos aparelhos de teste é descartável até a primeira versão na loja (2026-12-15) | **decidida em 2026-12-15** (usuário) | — |
| D28 | IR.15: dashboard inicial, puzzle de progresso e álbum/fundo do mapa; o AAB assinado espera por ela (2026-12-15) | **decidida em 2026-12-15 como entrega de DESENHO primeiro** (usuário); escolha dele antes da implementação | AAB assinado |
| D29 | Áudio com ferramentas externas: regra 5 trocada, teto de 15 € no total, IR.16 antes da loja (pedido de 2026-12-15) | **decidida em 2026-12-15: autorizada** (usuário, "Autorizo a IR.16"); **o teto de 15 € foi SUPERADO pela D35 em 2026-12-16** (o resto da D29 vale) | IR.16 fase A feita; aceite pendente: gerar as faixas |
| D30 | Memória (PSS) vira alarme: a fazenda de celulares nos 3 aparelhos aprova o desempenho (pedido de 2026-12-15; regra para todos os jogos mobile) | **decidida em 2026-12-15** (usuário: "Confirmo") | — (regra 3 reescrita; supera em parte a D20) |
| D31 | Música do jogo: as 4 faixas novas do Stable Audio substituem as sintéticas (escuta cega, 2026-12-15) | **decidida em 2026-12-15** (usuário: a nova ganhou em 4 de 4: Lixão A, Praia B, Ferro-velho A, Tela inicial B) — **a entrada no jogo (fase C) espera a licença do plano Free por escrito (T49)** | — (fase C da IR.16) |
| D32 | Efeitos sonoros: 5 dos 6 efeitos do Kenney Impact Sounds substituem os sintéticos; `Tantrum` fica como está (escuta cega, 2026-12-15) | **decidida em 2026-12-15** (usuário: "novo ganhou em 5 de 6. Bonk: novo; Refused: novo; DigOut: novo; HammerOut: novo; Throw: novo; Tantrum: atual") | — (fase C da IR.16) |
| D33 | Efeitos sonoros, escuta 2: 5 de 7 novos (Interface Sounds e Casino Audio); moeda e prêmio ficam como estão (2026-12-15) | **decidida em 2026-12-15** (usuário: "novo ganhou em 5 de 7. Sold: atual; Click: novo; Buy: novo; Reward: atual; NewHelper: novo; NewModel: novo; Bloom: novo") | — (entrega IR.16d) |
| D34 | IR.14 (modo infinito): fazer antes da loja ou adiar (pergunta do usuário, 2026-12-15) | **decidida em 2026-12-15: adiar** (usuário: "Sim, adiar") | IR.14 ADIADA; retoma com dados da produção (IR.21: publicado direto, sem teste fechado) e pede o ok antes de economia/save |
| D35 | Padrão visual profissional (v2) e fim do teto de gasto: gasto por motivo e previsão; resolve D-A e D-B do menu (2026-12-16) | **decidida em 2026-12-16** (usuário, dono do estúdio) | — (regras 3–6 do `CLAUDE.md` reescritas na IR.24; prova de estilo é a próxima entrega) |
| D36 | Estilo do painel inicial: versão **B** (mais rica) da prova A/B e permissão para baixar a fonte de corpo Baloo 2 (2026-12-16) | **decidida em 2026-12-16** (usuário: "B e baixar fonte") | IR.26 (feita sobre ela) |
| D37 | Aceite do painel inicial no estilo B (IR.26) e extensão do estilo B às telas internas (2026-12-16) | **decidida em 2026-12-16** (usuário: "Aprovo") | IR.27 (telas internas), IR.28 (ícones) |
| D20 | Limite de memória (450 MB) com o sistema de anúncios do Google dentro do app (**superada em parte pela D30**: os 450 MiB são alarme, não bloqueio) | **decidida em 2026-12-09: A** | — (gate da IR.5e aprovado na memória) |
| D21 | CPU principal quando o Android põe o jogo nos núcleos lentos (11,2–11,4 ms em 3 de 9 rodadas de máxima) | **decidida em 2026-12-09: A** | — (gate da IR.5e aprovado na CPU) |

A ficha D3 de rascunho desta sessão (A/B/C/D) não foi ao usuário: o maestro levou a própria ficha, e a resposta está
em "Decididas" (D3, 2026-12-09). A ficha D2 abaixo ficou como histórico da busca de nomes; o nome escolhido foi outro.

### Ficha D23 (2026-12-14, entrega IR.8c) — respondida: A (ver "Decididas")

```text
DECISÃO D23 — Menu e loja do jogo: qual das três telas

O que você está aprovando: "O jogo passa a ter um menu com Mundos, Loja, Equipe e Ajustes, no formato da proposta
<A | B | C>. Compra-se só na Loja (chapéus, pinturas, especiais e bônus), que mostra o item num quadro grande,
desenhado pelo jogo, antes do botão COMPRAR; a Equipe só troca o chapéu e mostra quem trabalha. Trocar de mundo sai
de dentro da loja e vira um item do menu."

Por que agora: você pediu isso antes da loja da Play (2026-12-10). O fecho da loja (entrega IR.9) só começa depois
desta entrega, e o menu não pode ser programado sem a sua escolha.

Contexto que você precisa saber:
- Hoje há um só botão, o da semente (à esquerda do dinheiro): abre uma loja de texto, sem figura dos itens, e dentro
  dela um botão "mundos". Não há menu nem tela de ajustes; o jogo vibra e toca som sem opção de desligar. (fato, lido
  no código)
- Economia, preços e progresso salvo não mudam: chapéus 6, 9, 14 e 21 sementes, comprados em ordem; pinturas 8, 12, 18
  e 25; especiais 12, 20 e 30; bônus (um Bibopzi a mais no começo e mais dinheiro) continuam numa aba da Loja. O botão
  da semente continua, como atalho da Loja. (fato e proposta)
- Ajustes, nas três: música, sons, vibração, "privacidade dos anúncios" (rever o consentimento do Google) e política
  de privacidade (a página é feita na IR.9). Sem escolha de idioma: o jogo segue o idioma do celular. (proposta)
- As telas são desenhos feitos pela cena do próprio jogo, só em português; textos e nomes são de exemplo. A escolhida
  vira jogo nos dois idiomas e nos 4 formatos de tela. (fato)
- Capturas: https://claude.ai/artifact/Cp8qRqyxxNzyau2uUDpxNV

Opções:
A) Quatro abas numa barra escura embaixo + loja com vitrine (quadro grande em cima, miniaturas embaixo).
   + Um toque leva a qualquer lugar; o menu está sempre à vista; dá para comparar itens sem sair da tela.
   - Riscos: a barra ocupa altura: em tela curta (formato 16:9, celulares mais antigos) a fábrica aparece cerca de 13%
     menor que hoje (medido na captura; certa; médio). Mais botões perto das melhorias, com toque errado possível
     (baixa a média; baixo), por isso a barra é escura e separada.
   Custo: sem dinheiro; uma a duas sessões de trabalho (inferência). Dá para voltar atrás? Sim, é só tela.
B) Um botão MENU no alto + menu de quatro cartões + loja em grade; tocar num item abre o detalhe grande.
   + A tela de jogo quase não muda; a grade mostra quatro itens de uma vez.
   - Riscos: dois ou três toques até o item; a loja fica escondida atrás de um botão e o jogador pode não achar
     (média; médio, menos sementes gastas). Botão no alto é o mais difícil de alcançar com o polegar (certa; baixo).
   Custo: sem dinheiro; uma a duas sessões, um pouco mais de telas (inferência). Volta atrás: sim.
C) Botões LOJA, MUNDOS, EQUIPE e engrenagem no canto do terreno + um item por tela, passando com setas.
   + O maior quadro de cada item; a loja fica a um toque e chama atenção (botão dourado).
   - Riscos: quatro botões sobre o terreno, junto do vilão e do aviso de birra, poluindo a cena (certa; médio). Ver
     todos os itens exige passar um por um (certa; médio).
   Custo: sem dinheiro; uma a duas sessões (inferência). Volta atrás: sim.
D) Adiar: publicar com a loja de hoje e fazer o menu numa atualização.
   + A publicação na Play sai uma entrega antes.
   - Riscos: o seu próprio incômodo (itens sem figura, mundos escondidos) vai para os primeiros jogadores e para as
     primeiras avaliações (certa; médio a alto, inferência).
   Custo: nenhum agora; o menu depois custa o mesmo. Volta atrás: sim.

Nas três: as imagens dos itens usam memória, e o jogo está em 417 a 444 MB de um teto de 450 (medido na IR.8b). Elas
ficam carregadas só com a loja aberta; se não couber, ficam menores (inferência).

Recomendação: A — resolve a sua queixa com menos toques e deixa tudo à vista; o custo é a fábrica um pouco menor só
nas telas curtas.
Segunda opinião (fable): concorda com A. Apontou a barra parecida com os botões de melhoria e a figura borrada do
item (as duas corrigidas antes deste envio); sugere, se a altura incomodar, uma barra mais baixa só com ícones.
Se você não responder: a IR.8c fica parada e a IR.9 não começa.

Responda: A, B, C ou D, ou a letra + ajuste (ex.: "A com a loja em grade da B").
```

### Ficha D2 (2026-12-09, entrega IR.7, rascunho desta sessão) — superada: nome "Junk to Park" (2026-12-09), ID aberto

```text
DECISÃO D2 — Nome do jogo na loja e o identificador do app

O que você está aprovando: "O jogo se chama 'Scrap Bots' na Google Play, e o identificador do app (application ID) é
com.jungledegree.scrapbots."

Por que agora: o pacote final da loja (AAB) leva o identificador gravado; sem ele não há AAB nem ficha. O identificador
é PERMANENTE: depois do primeiro envio ao Play Console nunca mais muda (trocar = app novo, sem as instalações e notas).
O nome mostrado pode mudar depois, o identificador não.

Contexto que você precisa saber:
- Suas sugestões: "Scrap Bots" e "Trash to Park". Nome provisório interno: IdleRecycling; identificador de
  desenvolvimento hoje: com.jungledegree.idlerecycling.dev (fato: GameIdentity.cs). Os robôs do jogo são os Bibopzis,
  que limpam o lixão até virar parque.
- Busca rápida na web em 2026-12-09: nenhum app chamado exatamente "Scrap Bots"; existe "Trashcan: Clean the Park", um
  jogo incremental de limpar um parque com lixo, de tema muito parecido com "Trash to Park" (fato: busca; não é busca de
  marca registrada, que não fizemos).
- Título na Google Play: até 30 caracteres (fato: regra da loja, conferida pela ferramenta do kit).
- Depende da D3: se o jogo sair só em português, um nome em inglês ainda funciona como marca (inferência nossa).
- O identificador trava já no primeiro envio, mesmo de teste interno ou fechado (não verificado; regra conhecida da loja).

Opções:
A) "Scrap Bots: Idle Recycling" (26 caracteres) na loja, "Scrap Bots" no ícone, com.jungledegree.scrapbots —
   nome curto dos robôs, e o subtítulo traz as palavras que as pessoas buscam.
   + Sem concorrente com o mesmo nome achado; marca fácil de lembrar.
   - Riscos: "scrap" (sucata) não diz "limpar/parque" (chance média; impacto baixo) — a descrição curta explica;
     alguém ter a marca registrada (chance baixa; impacto alto) — você confere no INPI (Brasil), na base
     mundial da OMPI (WIPO Global Brand Database) e na busca da Play por "Scrap Bot" e "ScrapBots" antes do envio.
   Custo: zero. Dá para voltar atrás? O nome sim; o identificador não, depois do envio.
B) "Trash to Park", com.jungledegree.trashtopark — diz a meta do jogo.
   + Explica o jogo no próprio nome.
   - Riscos: confusão com "Trashcan: Clean the Park" (chance média; impacto médio: busca e reclamação de cópia).
   Custo: zero. Dá para voltar atrás? Idem.
C) Outro nome seu — você diz o nome; a gente checa o limite e monta o identificador do mesmo jeito.

Recomendação: A — nome sem choque achado, curto, e o identificador neutro (sem "idle", sem língua) serve para o mundo
todo se a D3 abrir o inglês depois.
Segunda opinião (fable): "Concordo com A: nome curto, sem choque achado e identificador neutro"; pediu o subtítulo com
palavra de busca e a busca de marca além do INPI antes do primeiro envio (já incorporados).
Se você não responder: o AAB não é gerado; o resto da IR.7 (som, ícone, rascunho dos gráficos) fica pronto.

Responda: A, B ou C + nome.
```

### Ficha D20 (2026-12-09, entrega IR.5e) — decidida em 2026-12-09 (A), fica como histórico

```text
DECISÃO D20 — O limite de memória de 450 MB vale com ou sem o sistema de anúncios?

O que você está aprovando (se A): "No IdleRecycling, o limite de memória do estúdio (450 MB
no aparelho de referência) vale para o jogo sem o sistema de anúncios do Google. Com o
sistema de anúncios, o total fora do anúncio (inclusive depois de assistir) fica em no
máximo 650 MB no OPPO; o pico enquanto o anúncio está na tela é só registrado. É exceção
deste jogo, como a D8; a regra do estúdio não muda para os outros."

Por que agora: é um dos dois limites do gate oficial antes da loja (o "gate" é a bateria
de medidas no celular de referência que aprova o desempenho). O código e a IR.7 (som,
ícone, loja) seguem sem a resposta; só o "gate aprovado" e o envio à loja esperam.

Contexto que você precisa saber:
- Memória do app = PSS, o que o Android conta para ele. A regra 3 do estúdio põe o teto
  em 450 MB no aparelho de referência, o OPPO CPH2791. Só você muda a regra.
- O jogo tem anúncios premiados (o jogador escolhe assistir para ganhar 2×). Eles vêm do
  kit de programação de anúncios do Google (AdMob), que o jogo liga ao abrir.
- Medidas no OPPO, em MB de 1024 KB (fato; APK de desenvolvimento; "sem anúncios" = o
  mesmo APK aberto com a opção `-irNoAds`, que só existe nesse APK: no APK da loja só se
  mede o total; qualidade máxima; comando `marco/mem-worlds.sh 40`). Entre rodadas a mesma
  medida varia ~5–10 MB:
    momento                                  Lixão  Praia  Ferro-velho
    antes de "um mundo por vez" (com anúnc.)  590    607    —
    um mundo por vez, com anúncios           582    588    585
    um mundo por vez, sem anúncios           473    472    468
    + 2 cortes de memória, sem anúncios      426    435    435
    + 2 cortes de memória, com anúncios      545    550    548
  Os 2 cortes desta entrega (malhas só na placa de vídeo; chapéus só quando vestidos)
  tiraram ~40 MB. Sem anúncios, o jogo cabe nos 450 MB nos 3 mundos.
- O sistema de anúncios parado ocupa ~110–120 MB. Com um anúncio de teste na tela o
  total foi a 702 MB; depois de fechá-lo, 568–572 MB (fato, Praia, 2026-12-09, um anúncio).
  Na IR.6, depois de dois anúncios, 601 MB (fato, versão mais antiga).
- Não foi medido depois de vários anúncios seguidos nem com anúncio real (vídeo de outro
  app), que pode pesar mais que o de teste (inferência).
- Para caber nos 450 com anúncios seria preciso tirar ~100–140 MB do jogo. A imagem de
  tela e os gráficos do Unity ocupam ~110 MB juntos; a D8 permite baixar a resolução até
  70%, o que pouparia algo como ~30–50 MB (inferência) e não chega lá.
- Um celular fraco (3–4 GB) pode fechar o jogo enquanto ele está em segundo plano, ou
  durante o anúncio (inferência; não há celular fraco para medir).

Opções:
A) 450 MB sem o sistema de anúncios; total com ele ≤ 650 MB fora do anúncio
   + o gate fecha hoje sem mexer na arte; o que é nosso continua vigiado à parte.
   - Riscos: celular fraco fecha o jogo durante o anúncio e o jogador perde a recompensa
     (chance: baixa–média; impacto: médio). O teto de 650 se apoia em 1–2 anúncios de
     teste; vários anúncios seguidos ou um anúncio real podem passar dele (chance: média;
     impacto: médio: o gate reprova e pede outra decisão). Mitigação técnica (entrega no
     kit, ~1 sessão): ligar o sistema de anúncios só quando a oferta "2×" estiver
     disponível e soltá-lo depois; pode virar condição antes da loja, se você quiser.
   Custo: nenhum. Dá para voltar atrás? Sim, fácil.
B) Um limite só, 650 MB com tudo
   + regra simples.
   - Riscos: o jogo pode crescer ~100 MB sem ninguém notar, escondido atrás do sistema
     de anúncios (chance: média; impacto: médio). Mesmo risco de celular fraco de A.
   Custo: nenhum. Dá para voltar atrás? Sim, fácil.
C) Manter 450 com tudo: baixar a resolução e cortar arte até caber
   + mais folga em celular fraco.
   - Riscos: a imagem fica visivelmente menos nítida e ainda assim pode não caber
     (chance: alta; impacto: alto). Contraria o padrão de arte.
   Custo: 1–2 entregas. Dá para voltar atrás? Com custo.
D) Manter 450 com tudo: tirar os anúncios premiados
   + memória folgada.
   - Riscos: o jogo grátis fica sem receita (chance: certa; impacto: alto).
   Custo: refazer a IR.6. Dá para voltar atrás? Com custo.

Recomendação: A — o jogo já cabe nos 450 MB; o que passa é o sistema de anúncios do
Google, igual em todo jogo que usa AdMob, e A continua vigiando o que é nosso.
Segunda opinião (fable, duas rodadas): concorda com A. Pediu, e entrou: medir depois de
assistir anúncio (feito), dizer qual APK foi medido, separar C e D, o risco do anúncio real
e de vários anúncios. Sugere ligar o sistema de anúncios só na oferta "2×" já antes da loja
(A + essa condição), por ser a única mitigação do risco de celular fraco.
Se você não responder: a IR.7 segue; o gate fica "aprovado menos a memória com anúncios"
e o envio à loja espera a sua resposta.

Responda: A, B, C, D, ou a letra + ajuste, ou "explica melhor".
```

### Ficha D21 (2026-12-09, entrega IR.5e) — decidida em 2026-12-09 (A), fica como histórico

```text
DECISÃO D21 — Como contar a CPU quando o celular põe o jogo nos núcleos lentos

O que você está aprovando (se A): "No OPPO, a CPU principal do IdleRecycling é aprovada
pela folga de celular fraco da T21 (≤ 3,7 ms com o relógio alto, sem carga extra) e pelos
quadros (30 qps, p95 ≤ 33,3 ms, menos de 5% acima de 50 ms). Os 11 ms ficam como alarme:
uma janela acima de 13 ms reprova e manda investigar."

Por que agora: é o outro limite do gate oficial antes da loja. Nada de código espera.

Contexto que você precisa saber:
- A regra 3 do estúdio: tempo da CPU principal (a parte do processador que roda o jogo a
  cada quadro), p95 ≤ 11 ms. É um terço dos 33,3 ms de um quadro a 30 qps.
- No gate (18 rodadas de 80 s nas duas pontas de qualidade, 3 mundos), em 3 das 9
  rodadas de qualidade máxima a pior janela de 5 s deu 11,2 / 11,3 / 11,4 ms (Ferro-velho
  a, Praia a e c). As outras 15 passaram (8,1–9,8 ms). Em todas: 30,3 qps, 0% de quadros
  acima de 50 ms (fato). As 9 rodadas de carga extra não contam aqui: nelas a CPU também
  prepara as 31 passadas artificiais da medida.
- Causa medida (T21, T23 e agora): uns 30 s depois de abrir, o Android passa o jogo para
  os núcleos econômicos, porque 30 qps sobram ali; o tempo típico sobe ~3,9× (2,2 → 8,6
  ms). No relógio alto o mesmo trabalho leva 2,3–3,4 ms (fato, janelas 2–5 da qualidade
  mínima, 5–25 s, antes da revelação do parque aos 50 s). O Android escolhe o núcleo; o
  jogo poderia pedir núcleos rápidos (dica de desempenho), ao custo de bateria e calor.
- A folga para celular fraco é medida à parte (T21): ≤ 3,7 ms no relógio alto, número
  tirado de placares públicos (inferência da T21). Passou nas 9 rodadas de mínima
  (2,3–3,4 ms), com folga curta.
- Repetir com o celular frio já foi tentado no marco (T21) e passou por pouco; agora
  falhou com 26–31 °C, então repetir não é confiável.

Opções:
A) Aprovar pela folga de celular fraco e pelos quadros; 11 ms vira alarme (12 reprova)
   + o gate fecha hoje; mede o que importa (o jogo roda liso e cabe no celular fraco).
   - Riscos: a folga é curta nos dois números (3,4 contra 3,7; 11,4 contra 13), então
     qualquer trabalho novo na CPU pode reprovar logo (chance: média; impacto: baixo:
     vira otimização). A medida no relógio alto não vê o pior momento (a revelação).
   Custo: nenhum. Dá para voltar atrás? Sim, fácil.
B) Manter 11 ms e otimizar a thread principal antes da loja (ou pedir núcleos rápidos)
   + mais folga de verdade.
   - Riscos: gastar 1–2 sessões e o Android baixar ainda mais o relógio (chance: média;
     impacto: médio: atrasa a loja).
   Custo: 1–2 sessões. Dá para voltar atrás? Sim.
C) Lançar com a exceção registrada e otimizar depois do lançamento
   + não atrasa; o trabalho vira tarefa.
   - Riscos: a tarefa fica para trás (chance: média; impacto: baixo).
   Custo: 1–2 sessões depois. Dá para voltar atrás? Sim.

Recomendação: A — o jogo roda a 30 qps sem engasgos e a folga para celular fraco
passou; os 11 ms estourados vêm da escolha de núcleo do Android, não do jogo.
Segunda opinião (fable): concorda com A; pediu o alarme mais folgado (12 ms ficava a 5%
do medido e daria falso alarme: subiu para 13), contar 3 de 18 rodadas e dizer que a
medida no relógio alto não cobre a revelação e que os 3,7 ms são inferência.
Se você não responder: o gate fica "aprovado menos a CPU principal na máxima" e o envio
à loja espera; a IR.7 segue.

Responda: A, B, C, ou a letra + ajuste, ou "explica melhor".
```

### Ficha D11 (2026-12-07, entrega IR.4b) — decidida em 2026-12-07 (A+), fica como histórico

Prévia privada: https://claude.ai/artifact/EbiDZ1f6gCbwfMCenpc6ea (capturas do jogo 0/25/50/75/100%, parque revelado,
birra e os 4 formatos). A ficha inteira está na página e no relato da sessão; resumo:

- **Aprovando (A, recomendada):** cada uma das 8 áreas, na ordem em que é limpa, traz a grama do meio para fora e as
  suas peças (1: arbusto + flores; 2: 2 arbustos + poste; 3: a árvore grande + banco; 4: 2 árvores + arbusto; 5: 2
  arbustos + flores; 6: poste + arbusto; 7: árvore alta + banco + arbusto; 8: 2 árvores + arbusto + a cerca pintada),
  mais 7 tufos e 2 canteiros por área e as pedras do caminho da linha ao laguinho; o laguinho nasce onde o Montão
  estava, só ao "Ver o parque". Festa: grama espalhando + pulinho das peças (feito), borboletas 1–2 s e um som curto ao
  fechar a área (a fazer).
- **B:** só a grama durante a limpeza; todas as peças e o laguinho de uma vez no "Ver o parque".
- **C:** A com ajustes do usuário.
- **Se a placa de vídeo pedir** (alarme do OPPO: > ~22 ms na máxima ou > ~7 ms na mínima): tirar primeiro as sombras
  das peças pequenas na máxima, antes da resolução; MSAA sempre ligado (D8). **Medido: o alarme não disparou**
  (máxima 15,9–16,2 ms, mínima 5,7–6,7 ms; números na T19), então a troca não é necessária agora.

### Ficha D7 (2026-12-07, entrega IR.4d; reescrita com números medidos) — superada pela D8, fica como histórico

```text
DECISÃO D7 — Folga da placa de vídeo para o campo maior e o terreno que revive

O que você está aprovando: a imagem continua na nitidez cheia agora; se a IR.4e (campo maior),
a IR.4f (máquinas vivas) ou a IR.4b (terreno que revive) passarem do limite da placa de vídeo,
a cena 3D passa a ser desenhada a 92% da resolução da tela (dinheiro, botões e textos
continuam na resolução cheia), sem voltar a te perguntar.

Por que agora: a IR.4d passou no teste de desempenho, mas sem folga. As três próximas
entregas acrescentam desenho (campo maior, peças girando, relva, árvores e lago). Decidir
agora evita parar cada uma delas para perguntar a mesma coisa.

Contexto que você precisa saber:
- Regra do estúdio (inegociável): a placa de vídeo (GPU) leva no máximo 11 ms por quadro em
  95% dos quadros, medida no celular de referência (Xiaomi Mi 9T Pro). Não existe "aceitar um
  pouco acima".
- Já feito sem mudar a imagem (fato, medido): mudar a ordem de desenho (~0 ms) e desenhar os
  botões e textos por cima da cena pronta (−0,3 ms). Com isso a IR.4d passou: 10,4–10,7 ms
  no jogo normal e 10,9–11,0 ms nos 5 s da birra, em 3 rodadas com o celular frio e 1
  depois de 10 min jogando (10,9). Folga: zero.
- Medido no celular, com os botões já na resolução cheia (fato, pior janela = a birra):
  95% da resolução → 10,6 ms; 92% → 10,2 ms; 90% → 10,1 ms; suavização de bordas
  (MSAA, que tira o serrilhado) desligada → 8,0 ms.
- Sem MSAA o contorno escuro das peças e dos Bibopzis fica serrilhado ("escadinha"), o que a
  ficha de arte (D1) e o padrão do estúdio não aceitam (inferência nossa; nas capturas da
  IR.3, o MSAA 4× já tinha caído para 2× pelo mesmo motivo).
- A 92% a imagem fica um pouco mais macia; num celular de 1080 × 2340 com a suavização de bordas
  ligada, a diferença é pequena (inferência nossa; conferível no celular antes de valer).
- Se ~0,8 ms não bastar para as três entregas (inferência nossa: a IR.4b é a mais pesada,
  relva e árvores no campo todo), as saídas são: cortar desenho na própria entrega (menos
  peças, malhas mais leves) ou uma nova ficha sobre a arte; 90% quase não ganha mais que 92%
  e o MSAA desligado fere o padrão.

Opções:
A) Nitidez cheia agora, 92% como reserva aprovada (recomendada).
   + Nada muda hoje; a reserva já está decidida e as entregas não param.
   - Riscos: imagem um pouco mais macia quando a reserva entrar (chance: média; impacto:
     baixo); você vê nas capturas e no celular e pode voltar atrás.
   Custo: nenhum agora. Dá para voltar atrás? sim, fácil (uma linha de configuração).
B) 92% já na IR.4e — a cena a 92% desde agora.
   + ~0,8 ms de folga desde já.
   - Riscos: imagem um pouco mais macia antes de precisar (chance: certa; impacto: baixo).
   Custo: um APK novo. Dá para voltar atrás? sim, fácil.
C) Nitidez cheia sempre — cada entrega compensa o que acrescenta, sem reserva.
   + Imagem sempre na nitidez cheia.
   - Riscos: a IR.4b pode ter de cortar relva, árvores ou o lago para caber (chance: média;
     impacto: médio); cada caso volta a você.
   Custo: tempo de otimização em cada entrega. Dá para voltar atrás? sim.
D) Desligar a suavização de bordas (MSAA) — 3 ms de folga, contornos serrilhados.
   + A maior folga.
   - Riscos: serrilhado visível em todo contorno (chance: certa; impacto: alto para o padrão
     de arte).
   Dá para voltar atrás? sim.
(Aceitar ficar acima de 11 ms não é opção: fere a regra 3 do estúdio, inegociável.)

Recomendação: A — não muda nada hoje, já deixa decidido o caminho de menor impacto na
imagem e evita parar as próximas entregas.
Segunda opinião: a fazer pelo maestro antes de apresentar.
Se você não responder: as entregas seguem na nitidez cheia; se alguma passar de 11 ms, ela
para e volta a esta ficha.

Responda: A, B, C ou D, ou "explica melhor".
```

### Ficha D1 (2026-12-06, entrega IR.2)

Imagens no celular (página privada): https://claude.ai/artifact/2ABgxBDKeiYyEa1RpYZraP (artefato `09616b78-740e-4b7a-915c-a3146ed00ec4`). Documento completo: [`ficha-de-arte.md`](ficha-de-arte.md).

```text
DECISÃO D1 — Cara do jogo: vilão, máquinas, Bibopzis, cores, fonte, som e público

O que você está aprovando: "A arte do IdleRecycling segue a ficha de arte de 2026-12-06: o vilão é o
Montão (o próprio monte de lixo, com rosto, braços e um cone laranja na cabeça, que encolhe e muda de
cara a cada fardo vendido: bravo, preocupado, derrotado); as quatro máquinas trocam de modelo nos
níveis 10, 25 e 50 (madeira com manivela → metal azul-aço com rebites → faixas de segurança e
giroflex → maior e dobrada), mudando a silhueta e crescendo a cada troca; os Bibopzis usam capacete
de obra, boné, capacete de mineiro e chapéu de palha, nas pinturas laranja/marinho, verde/amarelo,
roxo/menta e vermelho/creme; o terreno 1 é um lixão de terra e poeira quente que vira um parque verde
de céu azul, com um lago onde estava o monte; a fonte é a Baloo 2 ExtraBold (licença livre SIL OFL
1.1), em três tamanhos, com contorno e sombra; o som é feito por código, groove de oficina no lixão
e mais leve no parque, sem sino nem xilofone; o público é 13+ com humor, sem cara de infantil."

Por que agora: é a primeira trava do guia do estúdio para jogo novo. Sem ela a próxima entrega, a
"cena de palco" (a primeira tela do jogo rodando no celular, parada, sem jogo ainda), não pode
começar. Essa cena também espera os Bibopzis entrarem no kit do estúdio (uma entrega do kit ainda
não feita), então não há pressa de horas, mas a resposta destrava o resto do plano.

Contexto que você precisa saber:
- As imagens são prévias feitas por código do estúdio (fábrica de modelos do kit + Blender), sem IA
  externa, conferidas contra a lista "low-cost" do padrão do estúdio pela sessão (ficha-de-arte.md
  seção 9) e por um revisor independente, que achou seis problemas; todos foram corrigidos nas
  imagens que você vê. No jogo o desenho usa os shaders do kit, com as mesmas regras; pode sair um
  pouco diferente na luz (inferência nossa).
- Os Bibopzis não aparecem nas imagens: o modelo deles vem da K.v4f, que ainda não foi feita (fato,
  plano do kit). Aqui só se escolhe o que eles vestem: chapéus num pedestal e pinturas como latas.
- O padrão do estúdio proíbe "vilão que é um objeto": por isso os três caminhos têm rosto e corpo
  (fato, padrao-de-arte.md seção 1).
- Baloo 2 é a fonte que o estúdio já usa nos outros jogos, com o registro de licença pronto (fato,
  registro de licenças do jogo de corrida, conferido pelo hash do arquivo). Usar a mesma fonte dá
  identidade de estúdio, mas não dá uma letra própria a este jogo.
- O som é aprovado aqui só como tom (texto). Os sons de verdade você ouve numa página de escuta na
  entrega da fatia jogável e aprova lá (fato, plano de entregas IR.4).
- Ninguém conferiu semelhança com personagens dos concorrentes (Trash Tycoon, Garbage Tycoon, Idle
  Recycle); eles são jogos de gestão por menus e não conhecemos um "monte com rosto" neles
  (inferência nossa, não verificada; confere-se antes da loja).
- Já decidido e não muda aqui: o jogo da P2 (tela vertical, uma linha só, terreno que vira parque,
  4 melhorias, Bibopzis do estúdio).

Opções:
A) Aprovar a ficha com o vilão Montão — o monte de lixo é o vilão e a barra é ele encolhendo.
   + Vilão e meta são a mesma coisa: o jogador entende sem tutorial; um personagem só para animar.
   - Riscos: um monte "de bolha" pode parecer menos carismático que um bicho (chance: média;
     impacto: médio) → olhar as capturas da IR.3 e reforçar o rosto e as reações se precisar.
     O Montão some a cada parque: cada terreno pede uma versão nova dele (de praia, de rio), um
     custo de arte que se repete (chance: alta; impacto: baixo) → o mesmo corpo com lixo e chapéu
     de cada lugar. Ficar com pena do monte derrotado (chance: baixa; impacto: baixo) → derrotado
     é rabugento e cômico, não triste.
   Custo: nenhum extra agora. Dá para voltar atrás? sim, até a cena de palco; depois, com custo de
   uma entrega (inferência nossa).
B) Aprovar a ficha com o vilão Barão Urubu — um urubu de cartola, dono do lixão, sentado no monte.
   + Mais personalidade e mais "vilão de verdade"; bom para a vitrine da loja.
   - Riscos: o monte volta a ser um objeto ao lado do vilão, e a barra fica menos ligada a ele
     (chance: alta; impacto: médio); dois elementos para animar (chance: alta; impacto: baixo).
   Custo: um pouco mais de trabalho nas próximas entregas. Dá para voltar atrás? sim, até a cena de
   palco (inferência nossa).
C) Aprovar a ficha com o vilão Caçambão — a caçamba viva que cospe o lixo.
   + Engraçado e fácil de ler como "lixo".
   - Riscos: lê como "objeto com olhos", perto do que o padrão proíbe, e perde o rosto quando a
     tampa fecha (chance: alta; impacto: médio).
   Custo: igual ao B. Dá para voltar atrás? sim, até a cena de palco (inferência nossa).
D) Pedir ajustes antes de aprovar (outro vilão, outras cores, outra fonte como a Fredoka, outro tom
   de som) — a sessão refaz as imagens e a ficha volta.
   + Você só aprova o que gostar.
   - Riscos: mais uma rodada antes da cena de palco (chance: certa; impacto: baixo, a IR.3 ainda
     espera os Bibopzis no kit).
   Custo: uma sessão. Dá para voltar atrás? sim.

Recomendação: A — o vilão que é a própria meta é o que melhor explica o jogo numa olhada, e o resto
da ficha segue o padrão do estúdio. O Barão Urubu pode voltar mais tarde como chefe de um terreno.
Segunda opinião (fable): concorda com A — só no Montão o vilão é a própria barra —, com a condição de
o rosto continuar legível no tamanho pequeno e o parque não ficar com cara de infantil na cena de
palco; apontou as letras B/C trocadas e cinco faltas nas imagens, todas corrigidas antes desta ficha.
Se você não responder: a cena de palco não começa; o maestro segue com o que não depende da arte
(os Bibopzis no kit, se você liberar).

Responda: A, B, C ou D, ou a letra + ajuste (ex.: "A com a fonte Fredoka"), ou "explica melhor".
```

## Decididas

### 2026-12-16 — D35 — Padrão visual profissional (v2) e fim do teto de gasto: gasto por motivo e previsão — usuário (dono do estúdio)

Palavras do usuário (2026-12-16): o estúdio estava travado por medo de custo; agora é para entregar visual, cores e assets
gerados com cara de estúdio profissional de jogo mobile atual, não "cara de Atari". E: "O teto tem que ser dinâmico e não rígido,
a intenção é entregar o melhor resultado pelo menor custo possível, logicamente gastos são necessários e estão liberados, só temos
que saber o porquê estamos gastando e uma previsão disso, tendo isso o teto é irrelevante."
**Aprovado:**
1. **Sem teto de gasto.** O teto de 15 € da **D29 está superado** (a D29 vale no mais: ferramentas externas permitidas, IR.16 feita).
   Regra nova (regra 5 do `CLAUDE.md`): **cada gasto tem motivo, previsão registrada antes e valor real depois**, em
   [`gasto-ia.md`](gasto-ia.md); licença lida na fonte e registrada em [`licencas.md`](licencas.md) antes de qualquer arquivo entrar;
   nenhuma chave, conta ou `.env` no repositório; criar conta, assinar ou pagar é ato do usuário (a sessão prepara o pedido com motivo e
   previsão). Aviso ao usuário só quando o real passar bem da previsão, como definido nas regras do estúdio
   ([`ferramentas-de-ia.md`](../../studiokit/docs/ferramentas-de-ia.md); este arquivo não repete números para não divergir).
2. **Padrão de arte v2** do estúdio ([`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md), checklist P1–P20,
   [`pipeline-de-arte-e-ui.md`](../../studiokit/docs/pipeline-de-arte-e-ui.md), [`revisao-visual.md`](../../studiokit/docs/revisao-visual.md)):
   o alvo é o acabamento de um casual comercial atual. **A T52 do estúdio (dois tons, sem degradê nem brilho) é histórico superado.**
   Revisão visual registrada antes de mostrar arte e antes da loja.
3. **D-A do menu (exceção ao padrão só na interface): RESOLVIDA.** Não há mais exceção a abrir: gradiente, brilho e bisel valem no jogo
   todo, interface e mundo 3D, desde que passem pelo checklist e pelo gate da fazenda (a qualidade adaptativa baixa o que precisar).
4. **D-B do menu (sem IA / IA / pacote pago): decidida como "o melhor resultado pelo menor custo, com motivo e previsão".** Nem IA nem
   pacote estão proibidos; cada um entra se o motivo e a previsão justificarem, com licença registrada.
5. **Segue pendente do usuário a D-C** (quando publicar a 1.1), em [`analises/menu-inicial.md`](analises/menu-inicial.md).
**Efeito:** regras 3 (o desenho vem primeiro), 4, 5 e 6 do `CLAUDE.md`; cabeçalho do [`gasto-ia.md`](gasto-ia.md); entregas do menu
renumeradas IR.25 em diante (a IR.23 é a análise de anúncios); próxima entrega: prova de estilo (IR.25). Registrada na IR.24 (documentos).
O texto "sem teto" do estúdio pode ainda estar sendo escrito no `studiokit` (a seção 3 de `ferramentas-de-ia.md` dizia "em revisão"
no commit `f89fda8`); em conflito, vale a regra do estúdio mais nova e este arquivo é ajustado.

### 2026-12-15 — D34 — IR.14 (modo infinito) adiada até haver dados (da produção, após a IR.21) — usuário

Pergunta do usuário: "analise a ficha 14, isso realmente acrescenta um ganho ao jogo nesse momento?" Depois da análise do maestro, resposta: "Sim, adiar".
- **Motivo (análise do maestro, aceita):** o conteúdo atual (IR.13: 48 camadas nos 3 mundos; IR.15: 9 pinturas de 8 peças, cerca de 7,7 h de jogo ativo, estimativa nunca medida com jogador) já cobre as primeiras horas; o modo infinito só serve a quem termina tudo e não há dado de quantos chegam lá; a economia infinita só se equilibra com jogo real; a entrega mexe em economia e save (risco); e o que bloqueia o lançamento é outra coisa (ver "Caminho até a loja" no plano).
- **Contra-argumento registrado:** depois da 1ª versão publicada o save é preservado (regra 10 volta antes da loja), mas o id de pintura (mundo, variante, semente) e o formato versionado `IR3`/`P1` já deixam o caminho aberto para a IR.14 entrar depois sem quebrar saves.
- **Plano do usuário:** publicar sem a IR.14 (na prática direto em produção, sem teste fechado, IR.21), medir até onde os jogadores chegam e só então escrever a ficha detalhada da IR.14 com dados.
- **Gatilho de retomada:** dados da produção (a redação original dizia "do teste fechado"; corrigida na IR.21, sem decisão nova), por exemplo a parcela de jogadores que chega ao fim do 3º mundo e o ritmo de peças de pintura ganhas. Sem esses dados, não se abre a ficha.
- **Aviso mantido:** a IR.14 continua pedindo o ok do usuário antes de mexer em economia ou save (D26).
- **Ordem corrigida:** IR.13 ✔ → IR.15 ✔ (15a–15e) → IR.16 áudio ✔ → IR.17/17b → IR.17/17b ✔ → loja (AAB assinado; publicada direto em produção, IR.21) → IR.14 só com dados da produção.

### 2026-12-15 — D30 — Memória (PSS) deixa de ser limite fixo e vira alarme; a fazenda nos 3 aparelhos aprova — usuário

Palavras do usuário: "esse limite de 450 é legal e entendo, mas é algo estipulado por nós e que já tratamos em outros locais para ser diferente, ao invés de ser um valor fixo estamos atrás de rodar o aplicativo com qualidade em modelos distintos (fraco, médio, forte) isso que é o que importa no fim do dia." **Texto confirmado** ("Confirmo, altere a regra 3 não somente para esse projeto, mas como regra para todos os jogos mobile"): "Na regra 3, o PSS ≤ 450 MiB deixa de ser limite fixo e vira alarme. O jogo é aprovado pela fazenda de celulares nos 3 aparelhos (app não fecha, sem morte por falta de memória, 30 qps, quadro p95 ≤ 33,3 ms e menos de 5% de quadros acima de 50 ms), e o uso de memória pode variar por faixa de aparelho pela qualidade adaptativa."

**Efeito:** supera em parte a D20 (a D20 e a T40 fixavam 450 MiB como bloqueio; o histórico delas fica). A regra 3 do `CLAUDE.md`, o [`gate-fazenda.md`](gate-fazenda.md) (o `--criteria` perde `pss_max_mb<=450`) e o perfil do maestro foram reescritos; o PSS segue medido e registrado em cada rodada, com alarme de 450 MiB no OPPO sem anúncios e, por faixa, o último medido na fazenda (IR.13: A06 408, A36 343, Pixel 9 431 MiB). O OPPO segue para a mão humana, o dia a dia e a medida do build final com anúncios reais (T38; o celular fraco pode matar o app por memória só com o SDK de anúncios). A regra do estúdio (`studiokit/docs/gate-fazenda.md`, piso de estúdio com `pss_max_mb<=450`) é reescrita pela entrega K.mem do `studiokit`, que não é desta sessão.

### 2026-12-15 — D29 — Áudio feito com ferramentas externas, com teto de 15 € no total do jogo; a IR.16 entra antes da loja — usuário (pelo maestro)

**[O teto de 15 € desta decisão foi SUPERADO em 2026-12-16 pela D35: sem teto, gasto por motivo e previsão. O resto vale.]**

Palavras do usuário: "o audio estava sendo gerado por nós e isso fez ficar em uma qualidade jogos antigos anos 80... veja o que estou fazendo no blowsPerMinute e veja como podemos alterar isso para cá." Depois de o maestro propor trocar a regra 5 e fixar o teto de 15 euros: "Autorizo a IR.16". **Aprovado:** (1) a regra 5 do `CLAUDE.md` deixa de proibir IA externa na arte e no som e passa a ser a regra do estúdio ([`ferramentas-de-ia.md`](../../studiokit/docs/ferramentas-de-ia.md)): **teto de 15 € no total do jogo**, estimar antes de cada chamada paga, aviso acima de 70% (10,50 €), parar e pedir ok acima de 100%, só o usuário sobe o teto, licença lida na fonte e registrada antes de qualquer arquivo entrar, nenhuma chave no repositório, nada copiado de obra existente; registro em [`gasto-ia.md`](gasto-ia.md) (acumulado 0,00 €); (2) a regra 6 (nada copiado de outro jogo) segue; (3) nova entrega **IR.16**, antes da loja, em três fases: A documentos e preparo do teste (feita), B análise e escuta cega novo × atual (depois que o usuário puser os WAVs na pasta), C ligação no jogo e medidas. **Isto não aprova nenhuma faixa nem efeito:** o que entra no jogo depende da escuta cega, da licença registrada e do ok dele. **Pendente do usuário (fase A):** gerar as faixas no plano Free do Stable Audio, na conta dele, pelo roteiro de [`audio-teste-escuta.md`](audio-teste-escuta.md), salvar em `C:\temp\idlerecycling\audio-ia\`, e enviar ao suporte a pergunta sobre uso comercial e conversão (condição T49 abaixo).

### 2026-12-15 — T49 — Áudio externo: como testar, o que a licença deixa em aberto e o que o jogo exige (IR.16 fase A) — técnica — decidida pelo maestro

Decisões técnicas (sem dinheiro, sem produto novo):

- **Teste só no plano Free do Stable Audio, na conta do usuário, custo 0,00 €.** A sessão não cria conta nem entra na conta dele. 4 faixas × 2
  tentativas, prompts sem voz e sem nome de obra, original guardado intacto. Roteiro e página privada: [`audio-teste-escuta.md`](audio-teste-escuta.md).
- **Licença (fonte: [`licencas.md`](licencas.md), leitura de 2026-12-15):** os Termos da Stability dão ao usuário a propriedade da saída (§4(a)) e
  proíbem remover "knowingly" a credencial de conteúdo (§3(b)(10)), sem falar de cortar ou converter. **Não consegui ler na fonte a página do plano Free**
  (a licença comercial dele só aparece numa captura de tela do usuário no outro jogo). **Condição para uma faixa entrar no jogo:** captura da página do plano
  e/ou resposta do suporte (texto pronto em `audio-teste-escuta.md`), arquivadas e citadas em `licencas.md`; créditos do jogo dizem "música gerada por IA".
  Sem isso, a fase C não começa. Não é ficha agora: a decisão de risco só existe se o suporte negar ou calar; aí volta ao usuário (plano pago ou modelo local).
- **Efeitos sonoros:** os 22 efeitos sintéticos ficam até a escuta mostrar o contrário. Se o Free não tiver efeitos, a alternativa é Kenney (CC0, sem crédito;
  conferir o arquivo de licença de cada pacote ao baixar). ElevenLabs só com plano pago, mês inteiro no teto, e nunca música (regra do estúdio).
- **Exigências técnicas para a fase C:** música por mundo com troca suave, respeitando música/som silenciados da IR.8c; **uma faixa carregada por vez**
  ou *streaming*, para o PSS sem anúncios ficar ≤ 450 MiB (hoje 416–444); zero alocação por quadro, sem `Instantiate`/`Destroy` (um `AudioSource` fixo por
  papel, troca de clipe por cruzamento de volumes); medir no OPPO e repetir o gate da fazenda se o desempenho mudar. Laço sem emenda é conferido por script
  na fase B (deriva da grade de tempo, picos, volume), não de ouvido.
- **Regra 6 (nada copiado de outro jogo):** do BlowsPerMinute só se leram documentos. Ferramentas reaproveitáveis (preparo de laço, importação Vorbis com
  descompressão ao carregar, tratamento da credencial) viram entrega `K.x` do `studiokit`, pedida ao maestro (nota em `side-session-notes`); não se copia C# nem arquivo de lá.

### 2026-12-15 — D28 — IR.15: dashboard inicial, puzzle de progresso e motivo para jogar além dos 3 mundos; o AAB assinado só depois dela — usuário (pelo maestro)

Palavras do usuário: "a IR.15 tem que ser entregue para só depois lançarmos". **Aprovado:** nova entrega IR.15 — dashboard inicial ao abrir o jogo, com a fase atual e acesso a configurações, mapas e loja, mais um progresso que libera peças de um puzzle; o puzzle completo vai a um álbum ou vira fundo escolhível do mapa; motivo para jogar além dos 3 mundos. Aprovada como entrega de **DESENHO primeiro** (propostas para o usuário escolher); depois a implementação. Ordem: IR.13, IR.14, IR.15 desenho, escolha do usuário, implementação, loja (AAB assinado). Prompt da IR.15 no fim do plano.

### 2026-12-15 — D27 — Save dos aparelhos de teste é descartável até a primeira versão na loja — usuário (pelo maestro)

**ENCERRADA em 2026-12-16** com a publicação na Google Play (ver T61): a exceção abaixo não vale mais e o save é preservado.

Palavras do usuário: "esquece meu save atual, é um jogo em desenvolvimento o save que está lá pode ser apagado ou gerado de forma a testar a parte específica que estamos trabalhando" e "save é irrelevante no OPPO, pode brincar com isso como quiser". **Aprovado:** vale aqui a regra do estúdio `studiokit/docs/save-em-desenvolvimento.md` (K.dev-save): sem backup antes de reinstalar; formato e chaves do save podem mudar sem migração; save de teste gerado à vontade (a validação de entrada continua). A regra 10 do `CLAUDE.md` ganhou a exceção; a regra de preservar com migração volta antes da primeira versão publicada (inclusive teste fechado). O OPPO é compartilhado: só o nosso app.

### 2026-12-15 — D26 (resposta) — "C em duas entregas" — usuário (pelo maestro)

Resposta à página https://claude.ai/artifact/KtqrYWpqUSu9HLUo4QKwtG: "C em duas entregas". **Aprovado:** IR.13 (monte de lixo em camadas, barra por camada, sem mexer na economia) e IR.14 (modo infinito). Sobre a interface: "Não precisa mostrar o tempo que vai levar pra limpar pro usuário, só precisa ser claro a limpeza de cada camada, talvez mostrar algo como 15% da camada 5 limpa. É só uma ideia, se não fizer sentido ignore." O HUD mostra camada e fração, **sem tempo estimado**. A IR.14 pede o ok do usuário antes de mexer em economia e save (confirmar no aceite da IR.13).

### 2026-12-15 — D26 — Progresso da limpeza perceptível: desenho de duas direções antes de qualquer código (IR.12) — "fazer a recomendação" — usuário (pelo maestro)

Palavras do usuário: "A progressão da limpeza não é perceptível, acho melhor termos fases infinitas geradas do que ter uma fase que dure
muitas horas e que não me dê a noção real de progresso, outra forma de resolver é aumentando o lixo, sendo realmente algo grande, que tenha
camadas a serem limpas e de fácil visualização do progresso. Sei que são alterações grandes, mas não temos pressa de lançar, prefiro algo
bem feito que renda pouco do que algo inacabado que não rende nada." Resposta à ficha: "fazer a recomendação".
**Aprovado:** uma entrega só de desenho (IR.12), sem mudar economia, save nem comportamento, comparando **C** (híbrido: em cada mundo o monte
grande e em camadas, o monte baixa de forma visível, barra e marco por camada; depois do mundo 3 o ciclo vira modo infinito com fases
geradas por semente, curtas e crescentes) e **D** (só legibilidade: submarcos nas 8 áreas, "faltam X itens", tempo estimado ao próximo
marco, sem mexer em metas nem no save), com a D como base. Fatos de partida: cada mundo tem 8 áreas limpas em ordem com festa em cada; o
mundo 3 leva ~100 min ativos e ~25 h de relógio, ~12 min ativos por área; o jogo já repete os mundos em ciclos; mudar a estrutura refaz os
alvos do simulador; o save do usuário (Praia, funil nv 117, prensa nv 71) tem que continuar válido; o A06 só passa no degrau mais baixo e a
memória no OPPO está rente a 450 MiB. Lançamento sem pressa: o AAB assinado só sai depois desta entrega e da IR.11 (e do que for escolhido).

### 2026-12-15 — D25 — Bibopzi atingido pelo chefe: só legibilidade (opção D) — usuário (pelo maestro)

Palavras do usuário: "D1 - opção D". **Aprovado:** "Bibopzi atingido pelo chefe: o robô perdido na tela e a faixa 'N no conserto' sem
controle; só legibilidade: destaque no impacto, marcador com relógio sobre cada atingido, faixa com os retratos do kit e contagem
individual, economia intacta." Entrega **IR.11** (prompt em `plano-de-entregas.md`), aberta depois da IR.12. O AAB assinado espera as duas.

### 2026-12-15 — Resposta do usuário à página de aceite do ícone C — escolheu C1 (IR.8e 3) — usuário

Palavras do usuário, na página https://claude.ai/artifact/Un6WzK822jrNiRT5F6tmqL: "C1". **Aprovado:** o ícone C1 (setas verde-limão→esmeralda
sobre violeta profundo, rosto do robô à frente) vale para o app e para a loja; a C2 fica descartada. Aplicação em T44.

### 2026-12-15 — T47 — Monte de lixo em camadas, limpeza de cada camada clara (IR.13) — técnica — decidida pelo maestro

- **Feito:** o monte de cada mundo é uma pilha de 960 peças (antes ~80), gerada no Editor de uma semente fixa (`PlayScene.Junk`), e a meta de
  limpeza que já existia em `LineTuning` é só **dividida em camadas iguais** (`worldLayers` = Lixão 8, Praia 16, Ferro-velho 24;
  `PileLayers` faz a conta, pura e testada, e vale também no simulador). A economia não mudou: `economy-sim check` PASS, sem número novo em `docs/economia.md`.
- **Como o monte baixa:** cada peça tem um `rank` (0 = topo, sai primeiro; 1 = chão, sai por último) pela ordem de altura misturada com a altura
  relativa, e a peça sai quando a limpeza passa do rank dela. As peças são mais densas perto do chão, então o monte encolhe como um morro
  (sem virar rosca com o centro vazio, o que a 1ª versão fazia); cada camada tira o mesmo número de peças.
- **HUD:** a barra mostra só a camada atual e a linha diz "CAMADA 5/8 · 23%" (pt/en); ao fechar uma camada, "CAMADA n LIMPA!" por 2,2 s, só quando
  a camada sobe de uma em uma durante o jogo (não ao abrir nem ao pular). Sem tempo estimado, como o usuário pediu. Chave `hud.cleaned` saiu (teste exige uso de toda chave).
- **Desempenho (decisão e medida):** as peças vão em lotes instanciados por tipo (uma passada por mundo, sem `Instantiate`/`Destroy`, sem alocação
  por quadro); os lotes só são refeitos quando a limpeza muda (flag de sujo). Só sombras de peças baixas (<0,3 m). OPPO (build de desenvolvimento, máxima,
  `-irLayer 1`, Lixão/Praia/Ferro-velho): GPU p95 16,4–16,6 ms (limite 22), CPU principal p95 ≤ 8,3 ms, PSS 420/441/441 MiB (limite 450), 0 quadro > 50 ms.
  Comandos em `C:\temp\idlerecycling\ir13\run.sh`. **Medidos depois (2026-12-15):** mínima no OPPO (Ferro-velho, 130 s): GPU p95 9,6 ms (limite 11), CPU principal p95 9,6 ms, PSS 421–426 MiB; fazenda D24 (`ir13-r1`, 420 s por aparelho): A06 PASS (quadro p95 35,3 ms, PSS 408 MiB), A36 5G PASS (33,3 ms, 343 MiB), Pixel 9 PASS (33,4 ms, 431 MiB), alocação 51–52 quadros. Antes não medidos: a fazenda (o `gcloud` pede
  `gcloud auth login`, que é do usuário).
- **Save de teste:** argumento `-irLayer N [fração]` (com `-irWorld`), validado (N dentro das camadas do mundo, fração 0–1, entrada ruim é ignorada),
  põe o jogo na camada N sem tocar no save.

### 2026-12-15 — T46 — Legibilidade do Bibopzi atingido: relógio, aro e faixa de retratos (IR.11) — técnica — decidida pelo maestro

D25, opção D ("D1 - opção D"): só legibilidade; economia, duração do conserto, anúncio e minijogo intactos.

- **Lógica pura** `RepairWatch` (`Economy`, sem tipos Unity, testada em EditMode): lê o `LineCrew` (`InRepair`, `RepairLeft`,
  `RepairLength`) e entrega por Bibopzi: ativo, recém-atingido, segundos que faltam e fração. Só lê; não muda nada da economia.
- **View** `RepairBoard` (`Runtime`): pool pré-alocado de 8 marcadores sobre a cena e 8 chips na faixa; nenhum `Instantiate`/`Destroy`,
  zero alocação por quadro (arrays planos e um `Update` do HUD). O HUD é montado pelo Editor (`StageHud.Board.cs`), serializado por nome.
- **Posição:** o relógio fica preso ao ponto da oficina onde o Bibopzi conserta (`WorkshopPlace`), ou ao posto se ainda não chegou.
  A conversão usa a câmera do canvas (nula no jogo, que é overlay; a câmera da cena na vitrine do Editor). Relógios que se sobrepõem
  se afastam para o meio da tela (`Apart`) para os números continuarem legíveis.
- **Retratos:** as 20 cabeças (5 tipos × 4 aparências) são geradas por código do estúdio em 128 px ASTC (~8 KB cada) em
  `Resources/Crew` (`StageShots.Heads.cs`, `PASS crew heads 20`); a faixa fica abaixo do aviso, no céu livre, sem colidir.
- **Validação:** Configure PASS, EditMode 149/149, isolamento PASS, economia `check` PASS, capturas 4 formatos × en/pt.
  **PSS no OPPO, sem anúncios** (`-irNoAds -irCleaned 1 -irQuality max`, 46 s, APK de desenvolvimento): 441 / 441 / 445 MiB nos 3
  mundos, 439 com `-irTrouble`. O APK de medição com anúncios deu ~488–493 MiB (referência: com anúncios, T38 já dava mais que sem).
- **Fazenda de celulares:** não repetida (só interface e ~160 KB de textura); repete-se no gate antes da loja (D24).
- Página de aceite: https://claude.ai/artifact/P2UD1G79c9Uc7L9kZkn1wp

### 2026-12-15 — T48 — Dashboard inicial e puzzle de progresso: desenho das propostas, mockups e conta de custo (IR.15) — técnica — decidida pelo maestro

- **Feito (só desenho; nenhum código de jogo, economia, save nem `LineTuning` mudou):** quatro caminhos (base só dashboard; A pintura do
  parque; B álbum sem fim; C mural dos feitos), mockups por script a partir de capturas e postais reais do motor, documento
  [`ir15-dashboard-puzzle.md`](ir15-dashboard-puzzle.md), página de aceite privada. **Escolha FEITA em 2026-12-15 (usuário: "escolho a A na IR.15"): A, pintura do parque**, com a id de pintura (mundo, variante, semente) no save para o B entrar depois da IR.14; implementação 15a–15e a abrir, As 6 respostas de detalhe foram **aprovadas em 2026-12-15** (usuário: "aprovo as 6 respostas da IR.15"): (1) caminho A, com id de pintura (mundo, variante, semente) no save; (2) o fundo escolhido vale no painel e atrás do palco (fundo do mapa/mundos fica para depois); (3) o painel substitui o menu ☰, e as 4 abas viram atalhos MUNDOS/LOJA/EQUIPE/ÁLBUM; (4) o jogo abre no painel a cada abertura, com um toque em JOGAR e ganho offline mantido; (5) 8 peças por pintura; (6) anúncio premiado fora da IR.15 (ficha à parte, se o usuário quiser). Blocos 15a–15e: prompts no fim do plano.
- **Decisões técnicas:** (1) painel inicial é sobreposição do palco já carregado, não cena nova (memória); (2) pintura = textura comprimida
  carregada só com painel/álbum aberto (padrão T35); (3) id de pintura = (mundo, variante, semente) e save versionado `P1`, para o B entrar
  sem trocar formato; (4) peças por camada em `LineTuning` (Lixão 1, Praia 2, Ferro-velho 3 camadas por peça de 8), sem economia nova.
- **Conta [I]:** 9 pinturas ≈ 7,7 h ativas (11+44+100 min por volta, 3 voltas); textura ≈ 0,2 MB comprimida contra folga de ~6–20 MiB; gate
  da fazenda a repetir no marco da loja. Nada medido no aparelho nesta entrega.
- **Recomendação:** A agora (id já pronta para B), B depois da IR.14; C não.

### 2026-12-15 — T45 — Progresso da limpeza: desenho das propostas C e D, imagens do motor e conta de custo (IR.12) — técnica — decidida pelo maestro

- **Feito (só desenho; nenhum código de jogo, economia, save nem `LineTuning` mudou):** capturas pelo motor real (um script de Editor
  temporário, já removido) com um monte de ~970 peças reais do mundo empilhadas em camadas (Lixão 8, Ferro-velho 24), o vilão descendo
  com o monte e a faixa/coluna de camadas montadas por cima; para a D, a faixa de 32 marcas e "faltam X itens · ~tempo" sobre capturas
  existentes. Cartão de "Nova fase" para o modo infinito. Aceite: https://claude.ai/artifact/KtqrYWpqUSu9HLUo4QKwtG.
- **Conta de cadência** (jogador casual, minutos ativos; `dotnet run --project Tools/economy-sim -- check`: Lixão 11,2, Praia 44,4,
  Ferro-velho 99,5): marca visível hoje a cada ~12 min por área no Ferro-velho; D a cada ~3 min (8 áreas × 4 etapas); C a cada ~4 min
  (24 camadas; Lixão 8 camadas de ~1,4 min, Praia 16 de ~2,8 min). C e D não aumentam as horas de jogo; só as fases infinitas aumentam.
- **Simulador** (`-- --set cycleGoalGrowth=N`, nada gravado; só o ciclo 1): 10 → 0,9× (falha o alvo 1–4), 14 → 1,1×, 20 → 1,6× (atual),
  28 → 2,2× (passa), 40 → 3,0×, 60 → 4,3× (falha). Tempo da fase proporcional ao crescimento; as fases seguintes são estimativa [I].
- **Custo e risco:** D: economia, save e memória nenhuma; gate da fazenda só texto em cache sem alocação. C camadas: economia e save
  nenhuma (as camadas só dividem a fração limpa já existente), memória +1 a 3 MiB [I] contra folga de ~20–34 MiB, e o risco principal é
  desenho (~970 peças instanciadas em vez de 80; o A06 já roda no degrau mais baixo, GPU p95 24 ms) → peças simples em lote e nova
  rodada dos 3 aparelhos. C infinito: muda economia e save (campos novos com padrão, versão do formato, mapeamento ciclo→fase), refaz
  os alvos do simulador e exige formatação de números até ~1e15 e conferência de limite [I]; só reaproveita a arte dos 3 mundos já
  carregados (T26, 450 MiB).
- **Recomendação:** C em duas entregas: IR.13 (monte em camadas + barra/coluna, inclui o que a D mostra, sem economia nem save), IR.14
  (modo infinito, que pede novo ok antes de tocar economia e save). D fica como atalho barato.

### 2026-12-15 — T44 — Ícone C1 aplicado ao app e à arte da loja (IR.8e 3) — técnica — decidida pelo maestro

- `icon_c.py ... apply c1` copia launcher/back/front 1024 para `Assets/IdleRecycling/Store/LauncherIcon*.png`. `store_graphics.py` deixou de
  desenhar o ícone com o quadro do jogo (Bibopzi de chapéu): o `icon-512.png` da loja agora sai do `LauncherIcon.png` aplicado (reduzido a 512) e
  as camadas adaptativas só vêm do `icon_c.py` (código do ícone antigo removido).
- Conferência no aparelho: ver a seção IR.8e do plano.

### 2026-12-15 — Resposta do usuário à página de aceite do ícone (A/B) — reprovou as duas; pede C (IR.8e 2)

Palavras do usuário: "Nenhum dos dois, ambos sem vida, talvez os dois juntos? o símbolo por trás dele sabe?" Pedido: **versão C** = o rosto do
robô (cabeça próxima, como na A) com o símbolo de reciclagem grande **atrás**; o ponto central é **vida** (nada chapado). Conferir em 48/72/96/192 px.
Implementação e escolhas em T43 (abaixo).

### 2026-12-15 — T43 — Ícone C: rosto do robô sobre o símbolo de reciclagem, com vida, duas variações (IR.8e 2) — técnica — decidida pelo maestro

- **Gerador:** `Tools/store/icon_c.py` (vizinho de `store_icon.py`; reusa o contorno e a face renderizada pelo kit, `icon_face.py`). Só Pillow, repetível.
  `py -3.13 -I Tools/store/icon_c.py <face_base.png> <saída> [apply c1|c2]` escreve `<saída>/c1` e `/c2` (launcher/back/front 1024, store-512,
  sizes 48/72/96/192) e `test-c1.png`/`test-c2.png` (4 tamanhos × máscara quadrada e redonda × fundo claro e escuro). `apply` copia para os
  `LauncherIcon*.png` do Unity só depois do aceite; nada foi aplicado.
- **Vida (o ponto do pedido):** cabeça sem o corpo (recorte sob o queixo, ombros removidos) em 78% da tela, com luz suave de cima, sombra embaixo,
  luz de contorno quente e brilho (bloom) nas placas claras dos olhos; setas grandes atrás com degradê diagonal, chanfro (luz/sombra) e contorno de tinta;
  **sombra projetada da cabeça sobre as setas**; fundo escuro com brilho quente atrás da cabeça e raios de luz (não o teal chapado).
- **C1:** setas verde-limão→esmeralda sobre violeta profundo. **C2:** setas ciano→azul sobre vinho (a cabeça laranja se destaca das setas frias).
  Uma C2 inicial com setas amarelo-laranja foi descartada: a cabeça laranja se fundia às setas.
- **Leitura:** em 192/96 lê-se rosto (olhos, sobrancelhas, faixa, antena) e as três setas; em 72 e 48 o rosto (olhos e sobrancelhas) segue legível e as
  setas aparecem como duas pontas e o arco; nas máscaras redondas as pontas das setas ficam perto da borda mas inteiras. Conferido nas capturas,
  não no aparelho. Camadas adaptativas: frente em 62% da tela.
- **Aceite:** https://claude.ai/artifact/Un6WzK822jrNiRT5F6tmqL (A/B de referência e C1/C2 nos 4 tamanhos). Depois da escolha: `apply c1|c2` + configure + ícone da loja.

### 2026-12-15 — T42 — Ícone do app e da loja: duas versões geradas por código, aplicar só depois da escolha (IR.8e) — técnica — decidida pelo maestro

- **A (rosto):** a cabeça do Bibopzi laranja (cor da equipe, acento azul `2e4a7a`) renderizada de perto no Blender pelo código de
  figura do kit (`Tools/store/icon_face.py`, 2048 px, fundo transparente), **sem o chapéu de palha** (a aba larga vira mancha bege
  pequena e encolhe o rosto); fica a antena de mola e a faixa. Recorte e composição em `Tools/store/store_icon.py` sobre o fundo
  verde-azulado com luz suave e o contorno de tinta `#261E33` do estúdio. Não reaproveita o quadro do jogo (retratos do kit têm
  baixa resolução para recorte).
- **B (reciclagem):** três setas em ciclo desenhadas em código (verde, faixa de brilho, contorno de tinta), mesmo fundo, sem personagem.
- **Camadas adaptativas:** a frente ocupa 62% da tela (a máscara do Android mostra ~61–66% do centro).
- **Escolha fácil:** `py -3.13 -I Tools/store/store_icon.py <face_base.png> <saída> apply a|b` copia a versão para
  `Assets/IdleRecycling/Store/LauncherIcon*.png`; depois, `configure`. Nada foi aplicado: o ícone da IR.8d segue valendo até o usuário
  escolher; `store_graphics.py` não foi mexido (seu ícone passa a vir de `store_icon.py` quando aceito).
- **Leitura nos tamanhos** (vista nas imagens de 48/72/96/192, redondas e quadradas): A 192 e 96 nítidos (olhos, visor, antena, faixa);
  72 ainda lê o rosto bravo e a antena; 48 lê olhos e antena, o visor vira mancha clara e a faixa azul se funde ao contorno.
  B em todos os tamanhos lê as três setas e o contorno; em 48 o brilho interno some, sem virar borrão.
- Nenhum arquivo do Unity foi mexido; a página de aceite é um artefato privado.

### 2026-12-15 — Pedido do usuário — Ícone do app da IR.8d fraco: duas versões para escolher (entrega IR.8e) — implementado, aceite pendente (T42)

Palavras do usuário, no chat do maestro: "sobre a IR.8d o ícone ta fraco, tem que colocar mais proxímo do rosto do robo, ou então
algo nada a ver que só lembre o ato de reciclagem, esse atual vai virar apenas um borrão mal feito quando tiver menor." Pedido:
ícone do app e da loja em **versão A** (rosto do robô bem mais próximo, legível a 48 px) e **versão B** (símbolo de reciclagem, sem o
personagem), conferidas em 48, 72, 96 e 192 px; o usuário escolhe pela página de aceite. Vem **antes do AAB assinado** e antes do
ícone da ficha da loja ir à Play. Entrega **IR.8e** no plano; nada do código do ícone foi mexido na IR.10.

### 2026-12-15 — D24 — Regra de estúdio: o gate de desempenho passa à fazenda de celulares do Google, em 3 faixas — A — usuário (pelo maestro)

Resposta do usuário à ficha D24 do maestro, nas palavras dele: "Prossiga com A". **Texto aprovado (opção A):** "O estúdio
passa a aprovar desempenho em 3 celulares (um fraco, um médio e um forte) na fazenda de celulares do Google, em todos os
jogos. O OPPO continua para o que precisa de mão humana. Os modelos entram como dado, não como regra fixa. O IdleRecycling
adota na forma da opção A: regra agora e fazenda antes do app assinado; a loja só avança depois de passar nos 3 celulares."
Substitui o gate 3× no OPPO como aprovação de desempenho (D16, T21 e a regra 3 do `CLAUDE.md` daqui); o OPPO segue nas medidas
do dia a dia e nas que precisam de mão humana (a D8, a D20 e a T38 mantêm seus números do OPPO como alarme e como medida do PSS
sem anúncios do build final). Entrega: **IR.10** no [plano](plano-de-entregas.md); a regra do estúdio é a entrega K.32 do
`studiokit`.

### 2026-12-15 — D-do-usuário — Gate curto da IR.8d (só desta entrega) — usuário (pelo maestro)

Palavras do usuário, no chat do maestro: "Aprovo A, mas veja como o idleRecycling está fazendo isso, tenho pra mim que já
está tudo configurado e em uso, com regras de testar em 3 celulares incluindo um bem fraco... essa regra tem que ser válida
para todos os jogos que existem e os que hão de existir."

Resposta à ficha da IR.8d (A): o gate desta entrega é o **gate curto** no OPPO (~10 min), só desta entrega, no lugar das 3
rodadas completas e dos 25 min: (1) PSS sem anúncios (linha `pssdev`) ≤ 450 MiB, sem afrouxar; (2) uma rodada na qualidade
máxima (GPU p95 ≤ 22 ms, CPU principal p95 ≤ 11 ms, < 5% de quadros > 50 ms, sem alocação por quadro); (3) uma rodada na
qualidade mínima (GPU p95 ≤ 11 ms, com a folga da T21 pela carga 32). Reprovou algum limite: repetir só essa medida mais duas
vezes (vale 2 de 3) e, persistindo, achar a causa antes de aprovar. Os 30 min de aquecimento seguem dispensados (2026-12-08).
Script: `C:\temp\idlerecycling\ir8d\gate\gate-curto.sh` (cópia enxuta do `gate.sh`, que ficou como está).

### 2026-12-15 — Pedido do usuário — Regra de estúdio: gate na fazenda de celulares — registrado; decidido na D24 (acima)

O usuário quer o teste de desempenho em 3 celulares (Galaxy A06 fraco, A36 5G médio, Pixel 9 forte, na fazenda de celulares
do Google, como o BlowsPerMinute faz pela D7 de lá) como **regra do estúdio, válida para todos os jogos, existentes e
futuros**. **Achado do maestro:** o IdleRecycling **não usa a fazenda hoje**: o gate é só o OPPO CPH2791 (D16), e a folga de
celular fraco é simulada pela carga 32 da T21 (acima: "não há celular fraco para medir"). A regra 3 do `studiokit/CLAUDE.md`
ainda diz "gate 3× no OPPO", e a regra 3 do `CLAUDE.md` daqui também. **Fica para depois:** entrega futura antes da loja (antes
do AAB assinado), com ficha ao usuário pelo maestro (custo e conta da fazenda, qual regra vira o `studiokit`, o que o OPPO
continua medindo). Nada do `studiokit` nem da regra 3 foi mexido.

### 2026-12-15 — T41 — Como o critério da D24 é lido nos números da fazenda (IR.10) — técnica — decidida pelo maestro

Lido depois da primeira rodada (r1, 2026-12-15; a r1 não conta como rodada do gate: o roteiro estava errado, ver T40), com os
números crus no relatório da IR.10; o usuário pode rever.
- **Quadro p95: ≤ 36 ms, não ≤ 33,3 ms.** O teto de 30 qps dá p95 33,34–33,41 ms no A36 e no Pixel 9 (jitter do relógio,
  CPU principal 5–7 ms: nada a ver com carga) e **35,3 ms no A06**, cujo painel é de ~57 Hz: o quadro de 2 vsyncs dura 35,1 ms
  (p50 35,16 ms; o mesmo achado do jogo lutador, T21 de lá, no mesmo modelo `a06-35` [F: lido lá, não medido aqui]). Um
  quadro perdido custa um vsync a mais (50–53 ms): se mais de 5% deles se perdessem, o p95 passaria de 36 ms e o `over_50_pct`
  também. O limite de 36 ms garante "2 vsyncs em ≥ 95% dos quadros" em painéis de 56 a 60 Hz.
- **Alocação: ≤ 1 quadro com alocação por segundo medido (`alloc_frames<=360` nos 360 s) e nenhum quadro > 256 KiB**
  (`alloc_max_frame_bytes<=262144`; a revelação do parque aloca ~170–197 KB, T19). É o padrão que o jogo já tinha no OPPO
  ("até 5 quadros com alocação por janela de 5 s", IR.4h e IR.5e), lido como "sem alocação por quadro" (laço quente): o jogador
  casual compra e vende, e cada evento escreve texto. Na fazenda o contador é o do kit (`GC Allocated In Frame`), e a
  linha de log de troca de degrau, que alocava uma vez, passou a esperar o fim da corrida (T40).
- **Os outros limites ficam como aprovados:** < 5% de quadros > 50 ms (`over_50_pct<5`), PSS ≤ 450 MB, o app não fecha; CPU e
  GPU só registradas.

### 2026-12-15 — T40 — O jogo na fazenda: o executor do kit, o roteiro e o critério (IR.10) — técnica — decidida pelo maestro

- **No app (padrão do jogo lutador, só pelo pacote):** `DeviceRunRecorder` na cena (objeto `Boot`); `GameBoot` (ordem de
  execução -1000) lê `IsDeviceRun` no `Start` e, em corrida, desliga o serviço de anúncios antes do `Start` dele (o SDK nem
  inicia) e não adiciona as sondas do dia a dia (linha de log por janela, memória, carga: alocam num quadro que a corrida conta);
  `AdaptiveQuality` deixa o recorder capturar os tempos (lê a captura dele) e silencia a linha de estado; `LineGame` liga o
  jogador casual com a última máquina do mundo sobre o terreno sendo limpo e as festas de borboletas (os piores momentos que o build
  de desenvolvimento sabe encenar, como o gate do OPPO; as birras ficaram de fora: a r1 mostrou que elas deixam a fábrica enterrada
  e sem renda), fica no mesmo mundo (a revelação do parque e a troca de mundo alocariam e carregariam dentro da medida), **não grava o save** durante a corrida e chama `Finish()` aos `MaxSeconds`. Os extras só são lidos em build de
  desenvolvimento (ou `STUDIOKIT_DEVICERUN`): o build da loja nunca vira corrida.
- **Critério (aprovado na ficha D24, igual nos 3; lido nos números na T41):** `--fps 30`; quadro p95, `over_50_pct<5`,
  `pss_max_mb<=450`, alocação e `crashed==0`; CPU e GPU só registradas. A qualidade adaptativa é livre para baixar.
- **Roteiro:** 60 s de aquecimento (cobre os ~30 s em que o Android passa o jogo a núcleos lentos e a descida inicial da
  qualidade adaptativa) e 6 min medidos de jogador casual com birras e festas: `--seconds 420`, dentro dos 10 min.
- **PSS:** o build de desenvolvimento tem a memória do profiler e dos logs; o PSS da fazenda vale como teto de segurança [I]
  (se passar, o de release passa [I]); o PSS sem anúncios do build final segue medido no OPPO (T38) e **não** é trocado por este.
  Como os anúncios ficam desligados na corrida, o PSS da fazenda também não inclui o SDK deles (a D20 aceitou 450 MB
  com o SDK, medido no OPPO).

### 2026-12-15 — T39 — Menu atrás de um ícone, retratos do Bibopzi atual e os ajustes da IR.9 (IR.8d) — técnica — decidida pelo maestro

- **Menu:** um botão pequeno (☰) no canto superior direito, na linha da missão, abre a lista Mundos, Loja, Equipe e Ajustes;
  toque fora ou o "voltar" fecham a lista. A barra de quatro abas saiu, o HUD desceu e a faixa da missão e o banner da
  birra ficaram mais estreitos.
- **Bibopzi:** o atual é o robô atleta (`studiocast/README.md`; D45 do Runner vs Tower). As figuras da loja e da equipe
  vêm dos retratos do kit (K.31, `BibopziPortraits`) sobre um disco de chão; o ícone da loja e o do app usam o mesmo
  retrato composto sobre o fundo do jogo, porque o adesivo da cena visto de perto saía borrado.
- **Vistos na IR.9:** mundo sem recorde não mostra "RECORDE -"; "NÃO AJUDA AGORA" vai numa linha própria do botão; a
  captura dos chapéus tem um chapéu vestido (saiu a pose repetida `loja-chapeus-compra`).

### 2026-12-15 — T38 — O gate oficial do AAB fica para o fim da IR.8d (IR.9) — técnica — decidida pelo maestro

A IR.9 tentou o gate no OPPO e a tela travou com senha antes da primeira rodada: **nada foi medido, sem PASS nem FAIL**. A
IR.8d (pedido de 2026-12-15) vem antes do AAB assinado e muda menu, loja e equipe, então o gate oficial (3× CPU/GPU e PSS
sem anúncios ≤ 450 MiB) é do build final: **o AAB assinado não é enviado sem ele**. A IR.9 não mudou o que se desenha (só
identidade, endereço da política e o build da loja). Último número no aparelho: o alarme da IR.8c (PASS). Scripts prontos,
ainda nunca rodados: `C:\temp\idlerecycling\ir9\gate\gate.sh` e `run.sh`; o APK de medida (release) ignora
`-irCleaned`/`-irWorld`, então a cena pesada usa o de desenvolvimento com `-irCleaned`.

Ainda da IR.9: o destaque saía com o balão do vilão cortado, e a captura do parque com ele sob a faixa da missão; as duas
passaram a usar a pose sem balão `praia-loja` (`StageShots`). O script de assinatura agora restaura os arquivos dos IDs de
anúncio mesmo se o build falhar ou for interrompido, e a política diz a classificação real dos anúncios (PG).

### 2026-12-15 — D23, ajuste — Menu atrás de um ícone e o Bibopzi atual na loja — usuário (pelo maestro)

Palavras do usuário, no chat do maestro: "Sobre a IR.8C, ao invés de ter trocentos botoes, poderiamos ter um ícone pequeno
que quando o usuário clicasse abrisse o menu com as opções, o desenho do bibopzi usado na loja não é o modelo atual que
temos, é um modelo antigo que já esta em desuso."

Vira a entrega **IR.8d**, depois da IR.9 e antes de o usuário gerar o AAB assinado: (1) a barra de quatro abas dá lugar a um
ícone pequeno que abre o menu com Mundos, Loja, Equipe e Ajustes (leitura do maestro); (2) a loja e a equipe mostram o
modelo atual do Bibopzi (descobrir qual é no `studiokit`; se faltar no kit, entrega `K.x`).

### 2026-12-14 — T37 — Identidade da loja, migração do save e o AAB (IR.9) — técnica — decidida pelo maestro

- **Identidade (D2):** o projeto fica sempre com a de desenvolvimento, `com.jungledegree.junktopark.dev` ("Junk to Park
  Dev"); só o AAB da loja troca para `com.jungledegree.junktopark` ("Junk to Park"), por aquele build, e devolve
  (`Editor/StoreBuild.cs`). As fichas usam os títulos da D2 ("Junk to Park: Idle Recycling" e "Junk to Park: Reciclagem").
- **Migração do save:** fora do jogo, uma vez, no único aparelho que tem save: cópia do `playerprefs` de
  `com.jungledegree.idlerecycling.dev` para o pacote novo por `adb run-as` (os dois são builds de desenvolvimento). Código de
  migração no jogo seria morto no lançamento. O app antigo fica instalado até o usuário confirmar o novo.
- **IDs reais de anúncio:** só em `C:\projects\games\_privado\junktopark\admob-ids.json`, lidos e validados por `AdIds`
  (formato, mesma conta, nunca os de amostra) no AAB do usuário. Sem o arquivo ou sem a chave, o build falha.
- **AAB de conferência** (`-idleRecyclingCheckAab`): o mesmo build com a chave de debug e os anúncios de amostra, só para
  medir no aparelho; nunca enviado.
- **Estatística de hardware da Unity desligada** (`submitAnalytics: 0`): não cabe na política de privacidade.
- **Teste fechado da Play:** não deve ser exigido, porque a conta do estúdio é de organização ([`loja/declaracoes.md`](loja/declaracoes.md)). **Confirmado (IR.21, 2026-12-16, dito pelo usuário):** publicado direto em produção; teste interno/externo não é obrigatório para conta empresarial.
- **Migração conferida no OPPO (2026-12-15):** o save é só o `shared_prefs/<pacote>.v2.playerprefs.xml` (711 bytes). Cópia em
  `C:\temp\idlerecycling\save-backup-ir9\` (md5 `5cf68624b68519e56b9efff5adebd47e`, igual ao do aparelho), gravada como
  `com.jungledegree.junktopark.dev.v2.playerprefs.xml` no app novo (mesmo md5). Aberto pelo ícone: Praia, Funil 111,
  Esteira 107, Triturador 108, Prensa 68, Lavadora 75, Mochila 5, 70 sementes, 41,5T salvos mais o ganho offline, como no
  save. O app antigo continua instalado.
- **AAB de conferência conferido (2026-12-15, `bundletool` 1.17.2):** `com.jungledegree.junktopark`, versão 1.0 (código 1),
  `minSdk` 26, `targetSdk` 36, sem `debuggable`; 59,5 MB no arquivo, download de 57,9–58,0 MB (`get-size total`); 16 KB
  `PASS` (`page_size_check.py`); permissões como em `declaracoes.md`. O build suja `ProjectSettings.asset` e
  `AndroidResolverDependencies.xml` (o script do usuário os restaura).
- **Telemetria e consentimento (lido no kit e no logcat):** o SDK de anúncios, e com ele a telemetria (T31), só começa depois
  do passo de consentimento da UMP. Vale também quando a pessoa recusa (anúncio não personalizado), o que
  `privacidade.md` já cobre por interesse legítimo.

### 2026-12-14 — Aceite da IR.8c (menu e loja) — aprovada — usuário (pelo maestro)

Resposta do usuário: "Aprovo a IR.8c, segue". A entrega fica aceita; a sequência é a IR.9.

### 2026-12-14 — D23 — Menu e loja: proposta A (abas embaixo com loja em vitrine) — usuário (pelo maestro)

Resposta do usuário, no chat do maestro: "Escolho a A". Sem ajustes (a barra mais baixa só com ícones não foi pedida).
A ficha está em "Pendentes"; a implementação é a IR.8c.

### 2026-12-14 — Aceite da IR.8b (Prensa e minijogo do conserto) — aprovada — usuário (pelo maestro)

Resposta do usuário: "Aprovo a IR.8b, segue". A entrega fica aceita; a sequência é IR.8c → IR.9.

### 2026-12-09 — D22 — Prensa evolutiva e minijogo do conserto — aprovada ("Fica assim") — usuário

Pedido do usuário em 2026-12-09: a prensa destoa das outras máquinas; ela ganha melhorias e evolução visual (prensa,
fardo e caminhão), e a máquina estragada pela birra se conserta com um minijogo rápido de toque no tempo certo, 3
acertos, simples de implementar. Proposta aprovada (resposta: "Fica assim"): a Prensa vira o 5º botão de melhoria, cada
nível compacta mais e o fardo vale mais (~+5% por nível, acertado no simulador), modelo novo nos mesmos níveis e estilo
das outras máquinas; o fardo e o caminhão mudam junto. Minijogo: barra curta sobre a máquina com marcador que vai e
volta e faixa verde; acerto arranca um pedaço (som e moedinhas) e estreita a faixa; 3 acertos limpam com bônus pequeno;
erro só pisca; 3–5 s, um dedo. **Registrada só em 2026-12-10:** o maestro de 2026-12-09 parou no limite antes de
anotar, e o pedido ficou de fora da IR.5e. Entrega: IR.8b.

### 2026-12-09 — D3 — Mundo todo, em português e inglês — C — usuário (pelo maestro)

Opção C da ficha do maestro: lançamento global já, com o jogo e a página da loja em português e inglês, escolhidos
pelo idioma do celular. Resposta do usuário: "D3 - C, não temos testers, somos uma empresa que de apenas 1 funcionario
e que ninguém conhece, então lançamos com a maior qualidade possível porem dentro dessa realidade e por isso
precisamos de ingles e portugues pra ver se conseguimos alavancar um dos jogos." Consequência: sistema de textos por
idioma no kit e a tradução do jogo (T29). O usuário não tem testadores: se a conta da Play exigir o teste fechado
(12 testadores por 14 dias), isso vira pendência dele (anotado no Painel).

### 2026-12-09 — D2 — "Junk to Park" e com.jungledegree.junktopark — A — usuário (pelo maestro)

Resposta do usuário: "A + junktopark (antes de bater o martelo nisso faça uma checagem de marca rápida, se não tiver
nada online considere aprovado)". Títulos: "Junk to Park: Idle Recycling" (inglês) e "Junk to Park: Reciclagem" (pt-BR).
O Bibopzi fica fora do nome (A): aparece no ícone, nas primeiras imagens da loja e na primeira frase da descrição.
Application ID da loja: `com.jungledegree.junktopark`; o de desenvolvimento passará a `com.jungledegree.junktopark.dev`
só com a migração do save planejada (o save do usuário no OPPO está em `com.jungledegree.idlerecycling.dev`): fica para
a entrega da loja, registrada como T lá. **Checagem de marca (maestro, 2026-12-09): nada online** — nenhum app com o nome
na Google Play nem na App Store (busca web e API do iTunes), a página da Play com o id dá 404, nenhuma marca "Junk to
Park" na busca web (no Justia só marcas de remoção de entulho sem relação), junktopark.com não resolve. **Limitação:**
não deu para conferir as bases oficiais do USPTO, EUIPO, WIPO e INPI. Pela condição do usuário, conta como aprovada.

### 2026-12-14 — T35 — Os postais da galeria só na memória com a galeria aberta (IR.8b) — técnica — decidida pelo maestro

- **Problema:** PSS sem anúncios acima dos 450 MiB da D20 no OPPO com a IR.8b (cena pesada 449–464; mundos 431–450).
- **Causa (medida):** não vem da IR.8b. A build do último commit (933123e, sem a entrega), do zero, mediu o mesmo:
  Lixão 440/432, Praia 455/437, Ferro 457/449, pesada 457/449. A IR.8b soma ~2 MB de malha (14,6 → 16,6 MB no Lixão).
  Os três postais (1024×484 sem compressão, ~1,9 MB cada no build) ficavam carregados o jogo todo: a cena os referenciava.
- **Corte:** os PNGs foram para `Resources/Postcards`; `SeedsHud` carrega ao abrir a galeria e descarrega ao fechar. A
  arte não muda. Memória de textura: 17,0 → 10,9 MB (pesada 20,8 → 14,7 MB).
- **Depois** (APK de desenvolvimento, sem anúncios, qualidade máxima, foto aos 46 s, só as execuções que ficaram em
  primeiro plano): Lixão 432/417, Praia 427/428, Ferro 444/426/427, pesada 435/434 MiB. A folga menor é de 6 MiB no
  Ferro-velho; a variação entre execuções chega a ~18 MiB.

### 2026-12-14 — T34 — O minijogo do conserto (IR.8b, bloco 3, D22) — técnica — decidida pelo maestro

- **Lógica:** `Economy/RepairGame.cs`, pura e determinística (o lugar da faixa vem do número da birra e do acerto), usada
  pelo jogo, pelas capturas e pelo simulador; o estado mora em `LineCrew.Repair`. O toque único de `Unbury` saiu.
- **Números** ([`economia.md`](economia.md), seção 2e): marcador a 1,2 barras/s, faixa 30% → 24,5% → 19%, 3 acertos,
  erro trava 0,3 s, prêmio de 0,5 + 0,5 + 3 s da renda. A liberação sozinha em 20 s continua.
- **Toque:** com a barra aberta, qualquer ponto do lote acima do HUD de baixo conta; os botões de baixo seguem livres. Uma
  birra nova fecha a barra.
- **Tela:** cartão claro sobre a máquina (barra de tinta, faixa verde, marcador branco, 3 bolinhas); cada acerto arranca
  um terço do monte, com o som do desentupir de cada mundo, moeda e número. Sem som nem arte nova.
- **Economia:** o valor por ciclo subiu de × 22 para × 28, porque os poucos segundos do minijogo derrubavam o alvo do
  recomeço do Lixão ciclo 1 (folga de 0,02). As birras continuam em rodízio no funil, na esteira e no triturador (a
  Prensa não é soterrada).

### 2026-12-14 — T33 — Modelos da prensa, do fardo e do caminhão (IR.8b, bloco 2, D22) — técnica — decidida pelo maestro

- **Prensa:** quatro modelos nos mesmos níveis das outras máquinas; vira a 6ª máquina da linha (`LineMachines.Press`),
  em todos os mundos, sem birra e sem puxar os itens. Cresce em largura, profundidade e detalhe, não na altura da
  armação: a esteira em U sobe por cima do lado direito dela. No 1º, o parafuso com volante; nos de metal, êmbolos.
- **Fardo e caminhão** mudam com o modelo da prensa (verde e amarelo, azul com cintas de aço, laranja com faixa de
  segurança, roxo com anéis); o bloco triturado não muda. Caçamba e lugares dos fardos iguais nos quatro caminhões.
- **Cena:** o lote deixa de ter peça fixa; a folha de sombra `Lot1 Shadows` saiu (cada modelo leva a sua).
- **Triângulos:** a tela mais pesada fica em 139.952 de 140.000 (`StageTests`); os detalhes finos destes modelos são
  caixas sem chanfro. Qualquer peça nova precisa tirar de outra ou passar pelo gate no aparelho.
- **Capturas:** `StageShots.ModelsAndQuit` grava `modelos-prensa.png`, `modelos-caminhao.png` e `modelos-fardo.png`.
- **Falta:** gate 3× no aparelho (memória: três caminhões, três prensas e três fardos a mais carregados).

### 2026-12-14 — T32 — A Prensa como melhoria (IR.8b, bloco 1, D22) — técnica — decidida pelo maestro

- **Save:** a Prensa é a 6ª melhoria, no fim da lista do save do kit; um save sem ela carrega com a Prensa no nível 0 e o
  formato (`IR3:` + `W3` + `I1`) não muda.
- **Números:** 600 × 1,32 por nível; +5% no valor por nível e × 1,1 por modelo. O valor por ciclo subiu de × 15 para × 22
  para o Lixão do ciclo 1 continuar começando mais rápido que o Ferro-velho. As metas dos mundos não mudaram, para o
  progresso salvo ficar na mesma fração (os mundos ficaram mais curtos; [`economia.md`](economia.md), seção 2d).
- **HUD:** Funil, Esteira e Triturador na fileira de cima; Prensa, máquina do mundo e Bibopzis na de baixo (no Lixão,
  Prensa e Bibopzis em metades).

### 2026-12-14 — T31 — Erros vermelhos do console: o módulo UnityWebRequest entra no manifest (IR.8a) — técnica — decidida pelo maestro

- **Causa (fato):** a telemetria do plugin de anúncios (`GoogleMobileAds.Common.dll`, `RcsClient`) envia os lotes por
  `UnityWebRequest`; o manifest enxuto (T1) não tinha `com.unity.modules.unitywebrequest` e o `stripEngineCode` tirava o
  módulo, o que dava um `InvalidOperationException` a cada ~2 min. A telemetria liga sozinha no `MobileAdsClient` e o
  plugin não oferece chave para desligá-la (lido no IL).
- **Decisão:** o módulo (embutido na Unity, sem dependência nova) entra em `Packages/manifest.json`.
- **Consequência para a IR.9:** a telemetria passa a **enviar** ao Google. No logcat do OPPO: pacote e versão do app,
  versão da Unity e do Android, modelo do aparelho, um identificador, nomes de chamadas do SDK com o tempo de cada uma
  e exceções com a pilha (a lista completa de campos não foi decodificada). Declarar no formulário de segurança de dados
  e na página de privacidade.
- **Aviso do AssetPackManager:** `ClassNotFoundException` numa linha só do logcat, uma vez na abertura, nos dois builds;
  não aparece no console. [I] É a Unity procurando a biblioteca de entrega de assets do Google Play, que o jogo não usa.
  Fica como está: incluir a biblioteca só para calar o aviso aumentaria o app.
- **Conferido no OPPO (2026-12-14):** APK de desenvolvimento aberto pelo ícone, 5,5 min, nenhuma ocorrência do erro e
  nenhum console; o APK de medida (release, sem `DEVELOPMENT_BUILD`), 2,5 min, sem console. O AAB de loja ainda não
  existe (IR.9).
- **Aparelho e save:** o PC foi formatado e a chave de debug mudou: o app antigo foi desinstalado e o novo instalado; o
  save (`playerprefs`) foi restaurado com o mesmo md5. Cópia em `C:\temp\idlerecycling\save-backup-2026-12-14\`.

### 2026-12-09 — T30 — Os textos do jogo em inglês e português (IR.8) — técnica — decidida pelo maestro

- **Onde ficam:** `Assets/IdleRecycling/Resources/Texts/en.txt` (a volta e a referência) e `pt.txt`, no formato `TextTable`
  da K.30, carregados uma vez num `TextSet` por `GameTexts` (`Runtime/GameTexts.cs`). O código lê cada texto pela chave
  literal (`GameTexts.Get("hud.cleaned")`, uma busca no dicionário, sem alocar); as listas de nomes (melhorias, mundos,
  abas, pinturas, chapéus, especiais) e as falas dos vilões (`VillainLines`) guardam chaves, não textos.
- **Números no meio da frase:** `HudText.Arg(k)` + `HudText.Format(modelo)` preenchem `{0}`..`{3}` num buffer fixo (a
  ordem das palavras muda de um idioma para o outro); a vírgula decimal vem do idioma (`format.decimal`). Plural só com
  `.one`/`.other` escolhidos no código (português e inglês usam a mesma regra para 1). A frase "O FUNIL FOI SOTERRADO!",
  que antes juntava pedaços com o gênero, virou uma frase inteira por vilão e por máquina (`villain.<nome>.buried.<n>`).
- **Rótulos fixos** (botões e títulos sem ícone): `TextBinding` do kit no HUD e na loja, montado pelo Editor com rótulos e
  chaves; os botões com o ícone do anúncio são escritos pelo `LineHud` quando o idioma muda.
- **Idioma:** o do celular (`TextBinding.DeviceChoice`, inglês quando não é português). Um APK de desenvolvimento aceita
  `-e unity "-irLanguage en"` para conferir o outro idioma no aparelho. **Sem escolha de idioma dentro do jogo na v1**: o
  jogo segue o celular, como a ficha da loja; nenhuma chave de save nova.
- **Conferências:** a configuração do projeto falha com chave faltando/sobrando, marcador diferente ou caractere que a
  fonte não desenha (`TextTableCheck` do kit); um teste EditMode confere que toda chave citada no código está nos arquivos
  e que toda chave dos arquivos é citada (nada sobrando); o encaixe dos 4 formatos roda em cada idioma
  (`ScreenFit.CheckEveryLanguage`) no teste e nas capturas, que saem uma pasta por idioma; a fonte do palco é assada com
  `SdfFontFactory.CharactersOf(set)`.
- **Nomes em inglês** (conferidos contra a ficha da loja `docs/loja/`): os mundos THE DUMP, THE BEACH e THE SCRAPYARD; os
  vilões Big Heap (Montão), Big Swell (Marolão) e Big Rust (Ferrugão) — o "-ão" do português vira "Big"; a ficha en-US
  passou a nomeá-los como a pt-BR. Os Bibopzis mantêm o nome.

### 2026-12-09 — T29 — Caminho dos dois idiomas (D3) — técnica — decidida pelo maestro

- **O que existe** (lido no código): nem o jogo nem o kit têm textos por idioma; os textos do HUD, das falas do vilão
  e dos cartões estão no código e nos dados do jogo, em português.
- **Caminho:** (1) entrega **K.30** no `studiokit`: sistema de textos por idioma, genérico e sem citar nenhum jogo —
  tabela de textos por chave em dados (um arquivo por idioma), idioma escolhido pelo do celular com volta ao inglês,
  troca sem alocação por quadro, fonte do kit com os glifos dos dois idiomas, conferência que falha com chave
  faltando, e a conferência de encaixe (`ScreenFit`) rodando em cada idioma; aceite no kit. (2) entrega **IR.8** aqui:
  todos os textos do jogo passam para a tabela (HUD, falas, cartões, loja, mundos), tradução para o inglês, capturas
  nos 4 formatos nos dois idiomas, e a ficha da loja nos dois idiomas conferida pelo `listing_check.py` do kit.
  (3) depois, o fecho da loja (AAB com o application ID da D2, gráficos finais nos dois idiomas).
- **Por que nessa ordem:** reuso só pelo pacote (regra 6); o sistema serve aos próximos jogos.

### 2026-12-09 — D20 — Limite de memória com o sistema de anúncios — A — usuário ("A e A", pelo maestro)

Aprovado: "No IdleRecycling, o limite de memória do estúdio (450 MB no aparelho de referência) vale para o jogo sem o
sistema de anúncios do Google. Com o sistema de anúncios, o total fora do anúncio (inclusive depois de assistir) fica em
no máximo 650 MB no OPPO; o pico enquanto o anúncio está na tela é só registrado. É exceção deste jogo, como a D8; a
regra do estúdio não muda para os outros." Medido na IR.5e (T27): sem anúncios 426 / 435 / 435 MB, com anúncios
545–550 MB, 568–572 MB depois de um anúncio. A mitigação sugerida pela segunda opinião (ligar o sistema de anúncios só
na oferta "2×", entrega no kit) não foi tornada condição: fica como opção técnica se a medida passar de 650 MB.

### 2026-12-09 — D21 — CPU principal nos núcleos lentos — A — usuário ("A e A", pelo maestro)

Aprovado: "No OPPO, a CPU principal do IdleRecycling é aprovada pela folga de celular fraco da T21 (≤ 3,7 ms com o
relógio alto, sem carga extra) e pelos quadros (30 qps, p95 ≤ 33,3 ms, menos de 5% acima de 50 ms). Os 11 ms ficam como
alarme: uma janela acima de 13 ms reprova e manda investigar." (A opção A da ficha dizia "12 reprova"; o texto aprovado,
ajustado pela segunda opinião, vale: 13 ms.) Com isso, o gate oficial da IR.5e (T27) fica aprovado.

### 2026-12-09 — T28 — Som que faltava, ícone e gráficos da loja (IR.7) — técnica — decidida pelo maestro

- **O que faltava no som** (lido no código): o conserto da máquina soterrada ("desentupir!") tocava só o clique, e o
  prêmio de anúncio e de achado reaproveitava o som de modelo novo. Entraram 4 efeitos por síntese em
  `Tools/audio/line_sounds.py` (sem IA externa, sementes fixas): `DigOut` (Lixão: pazadas e estalo), `ShakeDry` (Praia:
  a máquina sacode a água), `HammerOut` (Ferro-velho: marteladas na chapa) e `Reward` (arpejo maior, sem sino). O
  conserto toca o do mundo mostrado (`LineAudio.MachineFreed`, mesma escolha por tipo de birra dos outros sons do
  vilão); `Reward` é o papel `AdReward` do tema do kit. Os 22 sons anteriores saíram com os mesmos bytes (md5).
  A música de cada mundo continua como na T25/T26 (groove da oficina + a camada do mundo); música própria por mundo
  fica para depois do lançamento, com os temas da D14 (D17).
- **Ícone (revisto na mesma entrega pela D2: os Bibopzis no ícone):** um quadro próprio que o jogo desenha, não um
  recorte da tela: `StageShots.IconPose` ("icone", Bibopzis nível 7, chapéu de palha) e `Stage.DrawIcon`, que enquadra
  como o jogo e depois põe a câmera diante do Bibopzi que mais anda para ela (20° fora da frente), o Montão ao fundo,
  sem HUD, 2048×2048 (`StageShots.IconAndQuit` faz só ele). Do nível 9 em diante a mochila da equipe tampa o rosto de
  perto, por isso o nível 7. O `store_art.icon` do kit reduz o quadro: o 1024 vira o ícone do aparelho
  (`Assets/IdleRecycling/Store/LauncherIcon.png`, posto pelo `ProjectSetup`; falta o arquivo = a configuração falha),
  o 512 vai para a loja. Conferido em 192 e 96 px. O Android não usa o ícone padrão: o `ProjectSetup` põe também o
  ícone adaptativo da plataforma (o único tipo no Unity 6.6), com as camadas `LauncherIconBack.png`, o ícone
  ampliado e desfocado, e `LauncherIconFront.png`, o ícone a 70%, feitas pelo mesmo script), senão o aparelho mostra
  o cubo do Unity (visto no OPPO no primeiro build).
- **Gráficos da loja:** `Tools/store/store_graphics.py` escolhe os quadros (7 capturas 1080×1920, a primeira com a
  equipe de chapéu de palha na linha; destaque 1024×500 do parque da Praia) sobre o `store_art` do kit; a captura (`StageShots`) passou a salvar também o formato 16:9 de cada
  pose. As capturas mostram os textos em português: ficam só em `C:\temp\idlerecycling\store7`, fora do repositório,
  até a IR.8 gerar as finais nos dois idiomas (D3).
- **Ficha da loja:** [`loja/ficha/en-US.md`](loja/ficha/en-US.md) e [`loja/ficha/pt-BR.md`](loja/ficha/pt-BR.md) (título "Junk to Park",
  descrições curta e completa; a primeira frase é dos Bibopzis), `listing_check.py` do kit PASS (curta 79/80 e 78/80,
  completa ~1,4 mil de 4 mil). Os nomes dos vilões em inglês ficam para a IR.8 (a ficha em inglês não os cita).
- **AAB:** não gerado. O application ID da D2 (`com.jungledegree.junktopark`) entra no fecho da loja, com a migração do
  save de `.idlerecycling.dev` (T nova lá); a assinatura é só do usuário (`signed-aab.ps1` do kit).
- **Medida:** ver o fecho da IR.7 no plano (alarme max/min e PSS dos 3 mundos no OPPO, com o som novo carregado).

### 2026-12-09 — T27 — Gate oficial dos 3 mundos no OPPO e dois cortes de memória (IR.5e, D16, T21) — técnica — decidida pelo maestro

**Cortes de memória (técnicos).**
- Corte 1 (`dbc082a`): malhas geradas salvas sem cópia na CPU (`StageAssets.SaveMesh(..., readable)`; só chão, fundo e
  avental do terreno ficam legíveis, pelo `TerrainRevival`). Unity Mesh 31 → 14,6 MB (Lixão), 40 → 18,6 MB (Ferro-velho).
- Corte 2 (`af9af9a`): cada chapéu da loja (K.27) é um prefab em `Resources/Hats/<id>` (`HelperCrew.HatFolder`), carregado
  por `HelperCrew.Wear` só quando vestido; o anterior é destruído e `Resources.UnloadUnusedAssets` solta a folha dele (só
  na troca de chapéu, como a troca de mundo da T26). Unity Texture 32,1 → 17,0 MB. Teste no `StageTests` (só o palco
  base na cena; cada chapéu veste e sai).
- Validação: `PASS configure`, EditMode 117/117, `PASS engine isolation`, `PASS android build`.

**PSS (MB), OPPO, `C:\temp\idlerecycling\marco\mem-worlds.sh 40`** (`-irWorld N -irCleaned 1 -irQuality max`, com e sem
`-irNoAds`, `dumpsys meminfo` aos 40 s; APK de desenvolvimento):

| Momento | Lixão | Praia | Ferro-velho |
|---|---|---|---|
| IR.5c (um mundo por vez), com anúncios | 582 | 588 | 585 |
| IR.5c, sem anúncios | 473 | 472 | 468 |
| + corte 1, sem anúncios | 442 | — | 453 |
| + cortes 1 e 2, sem anúncios | **426** | **435** | **435** |
| + cortes 1 e 2, com anúncios | 545 | 550 | 548 |

- Anúncio de teste (Praia, 2026-12-09, `dumpsys meminfo` à mão): 541 MB aos 40 s → **702 MB com o anúncio na tela**
  → 568–572 MB depois de fechá-lo (o 2× ativo). O SDK parado vale ~110–120 MB. Limite de 450: ficha D20.
- MB aqui = 1024 KB (`TOTAL PSS` ÷ 1024, como o kit). A mesma medida varia ~5–10 MB entre rodadas (uma repetição às
  18:47–18:50 deu sem anúncios 437/446/446 e com anúncios 558/563/562 em MB decimais, ou seja 427/436/436 e
  545/550/549 MiB).
- Troca de mundo: `[World] shown 0 in 17–18 ms`, `1 in 26–27 ms`, `2 in 26–28 ms`.

**Gate oficial (2026-12-09).** Pior momento de cada mundo (`-irWorld N -irCleaned 1 -irButterflies -irTrouble
-irRevealAt 50`), 80 s, 17 janelas de 5 s, app fechado antes de cada abertura, save nunca gravado, bateria 25,6–31 °C.
Scripts em `C:\temp\idlerecycling\marco\`: `gate.sh` (agora com `-irWorld 0`), `gate-praia.sh`, `gate-ferro.sh`, as
séries por `gate-all.sh`/`gate-rest.sh`; tabela por `table.sh`.

| Mundo | Máxima GPU p95 (a/b/c) | Mínima GPU p95 | Carga N = 32, por passada | CPU principal p95, pior janela | CPU no relógio alto (mínima, janelas 2–5) | PSS na rodada |
|---|---|---|---|---|---|---|
| Lixão | 17,4 / 16,3 / 16,2 | 7,1 / 7,0 / 6,6 | 0,57 / 0,53 / 0,57 | máx. 8,1–9,2; mín. 8,3–8,8 | 3,0–3,4 | 530–544 |
| Praia | 16,4 / 16,5 / 16,5 | 6,9 / 6,9 / 7,0 | 0,52 / 0,54 / 0,55 | máx. **11,3** / 9,8 / **11,4**; mín. 8,3–9,3 | 2,3–3,1 | 532–546 |
| Ferro-velho | 16,4 / 16,4 / 16,4 | 7,0 / 6,9 / 6,9 | 0,54 / 0,50 / 0,53 | máx. **11,2** / 8,8 / 8,8; mín. 8,5–8,8 | 3,0–3,3 | 515–541 |
| Limite | ≤ 22 | ≤ 11 | ≤ 1,3 | ≤ 11 | ≤ 3,7 | ≤ 450 (D20) |

- Todas as rodadas: 30,3 qps (61,8–62,0 nas de carga), p95 do quadro 33 ms, 0% de quadros > 50 ms, alocação de 5
  quadros por janela (igual ao marco), qualidade fixa no degrau pedido.
- **CPU da folga de celular fraco: medida na mínima sem carga, janelas 2–5.** Na rodada de carga a thread principal
  também prepara as 31 passadas extras da câmera (p50 ~11,5 ms, a mesma em qualquer mundo), então ela mede o artifício,
  não o jogo; no marco (T21) a cena era mais leve e essa conta dava 2,2–3,0. A partir daqui, a folga de CPU da T21 se
  lê nas janelas 2–5 da mínima (relógio alto, antes de o Android trocar de núcleo).
- **CPU principal da máxima acima dos 11 ms em 3 de 9 rodadas de máxima (11,2–11,4, uma ou duas janelas):** o efeito dos núcleos
  econômicos da T21/T23 (no começo da rodada 3,1–3,2 ms; depois de ~30 s, p50 ~8 ms). Ficha D21.
- PSS na rodada (com anúncios, sem assistir): 515–546 MB, dentro do medido por mundo.
- Conferência pelo ícone (APK com os 2 cortes, instalado por cima, preferências iguais antes e depois): o save do
  usuário abriu como estava (Praia, 98 Sementes, níveis 26–27, cartão "Enquanto você estava fora..."); o menu MUNDOS
  mostra Lixão (limpo 3 vezes), Praia (você está aqui) e Ferro-velho aberto; save `IR3:W3`.

### 2026-12-09 — T26 — Ferro-velho, Ímã, Ferrugão e um mundo por vez na memória (IR.5c, D18) — técnica — decidida pelo maestro

- **Ferro-velho** = `LotWorld` 3 (`Editor/LotWorlds.cs`), com os mesmos 15 papéis do terreno que revive: pátio de terra
  e pilhas de carros prensados no fundo, lixo de metal (engrenagem, calota, cano, chapa, pneu, tambor), e o parque com
  cerca colorida, banco, canteiro de pneu, girassóis e cata-vento. Modelos por `Tools/blender/scrap_models.py`, sons por
  `Tools/audio/line_sounds.py` (`ScrapBed`, `ScrapRumble`, `ScrapRoll`, `ScrapGrumble`; [`licencas.md`](licencas.md)).
- **Ímã** = a máquina do mundo 3 (`WorldMachineKind.Magnet`, `LineMachines.Magnet`), no mesmo lugar e botão da Lavadora
  (a 5ª melhoria do save do kit; cada visita recomeça a fábrica, então o nível de uma não passa para a outra). Dois
  efeitos, só em `LineTuning`: + 4% no valor do item por nível (`magnetValueStep`, o metal vendido à parte) e, do nível
  25 em diante (`magnetLiftFrom`), + 6% por nível no funil, na esteira e no triturador (`magnetLiftStep`,
  `LineModel.MachineLift`). É o alívio da parede dos níveis 50–100 que a T23 deixou para cá: a maior espera do mundo 3
  caiu para 380 s e o alvo apertou de 8 para 7 min. Com o Ímã o mundo caía para ~59 min, então a meta subiu de 2,5 para
  5,5 milhões de itens (117,2 min no casual, alvo 90–150; `dotnet run --project Tools/economy-sim -- check` PASS).
  O simulador deixou de contar a máquina do mundo nos "níveis nos 3 primeiros minutos" (é uma coisa a mais para
  comprar, não um começo mais rápido) e passou a medir os níveis dela por visita (`MachineBoughtOfVisit`).
- **Ferrugão** (chefe do Ferro-velho, D14): o esqueleto do Montão outra vez, com falas em `VillainLines.Ferrugao`. A
  birra é a mesma conta (D13) na forma `TantrumKind.Roll`: sucata grande rola do chefe até a linha, girando pelo caminho
  andado; a máquina atingida fica **amassada** ("DESAMASSAR!"). `TantrumView` recebe o tipo da birra e os objetos da
  varredura do próprio mundo, em vez de um "é onda?".
- **Um mundo por vez na memória** (resposta ao PSS de 590–607 MB medido no OPPO antes desta mudança, `dumpsys meminfo`
  com `-irWorld 0/1 -irCleaned`): cada mundo virou um prefab em `Resources/Worlds` com um `WorldSet` na raiz (chão,
  fundo, chefe, terreno que revive, os 4 modelos da máquina dele, luz, paleta e camada de som); o `WorldScenery` carrega
  o do mundo mostrado e solta o anterior (`Resources.UnloadUnusedAssets`). Isso instancia e destrói **só na troca de
  mundo** (uma vez por visita), não por item nem por quadro: a regra 8 continua valendo
  para itens, efeitos e UI. O construtor confere que nada no prefab aponta para fora dele. `-irNoAds` (só no APK de
  desenvolvimento) deixa o SDK de anúncios sem iniciar, para medir a memória do jogo sem ele. **O ganho no PSS ainda não
  foi medido** (o OPPO não estava conectado no fim da entrega); fica para o gate antes da loja.
- **Loja:** `worldsWithArt = 3`: a versão da loja vai Lixão → Praia → Ferro-velho → ciclo; o menu MUNDOS mostra o
  Ferro-velho aberto, com o postal dele (`Postcard_FerroVelho.png`, renderizado da cena).
- **Save:** formato IR3 `W3` sem mudança; `FerroVelhoTests` cobre o Ferro-velho voltando inteiro do save e o save do
  celular do usuário (copiado antes, sem os dados de anúncio) carregando como estava.

### 2026-12-09 — T25 — Praia, Lavadora, Marolão, menu de mundos e chapéus (IR.5b, D18 e D19) — técnica — decidida pelo maestro

- **Mundos como dado na cena.** Cada mundo com arte é um `LotWorld` (`Editor/LotWorlds.cs`): chão e fundo, os 15
  papéis do terreno que revive (os mesmos lugares e papéis do Lixão: toco → madeira de deriva, árvore → coqueiro,
  arbusto → guarda-sol, lago → poça de maré, banco → espreguiçadeira, poste → bandeira de salva-vidas, pedras → tábuas,
  borboletas → gaivotas), as cores do chão antes e depois, o céu do parque, o chefe e a cama dele, e o lixo do terreno,
  da linha, da birra e da máquina atingida. Na cena, cada mundo tem um objeto próprio (`World Lot1`, `World Lot2`: chão,
  fundo, borda, chefe, terreno que revive) e o `WorldScenery` liga só o mundo mostrado e aplica a luz e a paleta dele
  pelo kit (`ToonVinylLookApplier.Apply`, `ToonPaletteApplier.Apply`). As vistas em lote (lixo do terreno, linha, birra,
  achados, máquina atingida) têm os visuais de todos os mundos num só lote e trocam por deslocamento (`WorldLooks`):
  trocar de mundo não cria nem destrói nada. O fundo da praia é modelado limpo; o "antes" é ele mesmo visto pela sujeira
  (`LotWorlds.Murk`).
- **Lavadora** = máquina 3 da linha (`LineMachines.Washer`), no meio da esteira reta de cima, só no mundo que a tem
  (`LineMachines.Present`); quatro modelos como as outras, escova girando enquanto passa lixo (`Motion.Spin`). Botão
  "LAVADORA" na fileira de cima, que se divide em terços só onde ela é vendida (o retrato não aperta: os rótulos encolhem
  até 55%).
- **Marolão** (chefe da Praia, D14): o esqueleto do Montão com silhueta e cores novas; falas próprias em
  `VillainLines.Marolao` (o Montão em `VillainLines.Montao`; `For(mundo)`). A birra é a mesma conta (`LineCrew`, D13:
  aviso, proteger, dourado, conserto) com a forma de **onda** (`TantrumKind.Wave`): a crista rola do chefe até a beira do
  campo enquanto o lixo voa; a máquina atingida fica **encharcada** (algas e lixo de praia, botão "SECAR!").
- **Som da Praia:** maré, onda e gorgolejo por `Tools/audio/line_sounds.py`; a música da corrida do kit é uma só
  (`GameAudio.Configure` uma vez), então a praia ganha uma **camada** sem batida por cima (`BeachBed`, fonte própria que
  respeita o mudo da música). Lacuna do kit para depois: música por mundo.
- **Orçamento de triângulos por mundo** (`StageTests`, tela mais pesada ≤ 140 mil): a primeira praia deu 182 mil (parque
  93 mil). O teste passou a contar a máquina de cada mundo só no mundo dela (a Lavadora não aparece no Lixão). Cortes no
  `beach_models.py`: guarda-sol 1.536 → 592, palmeiras ~1.400 → 944/1.088, conchas 950 → 510, cerca 576 → 356, tábua
  360 → 108 (uma peça), poça 2.278 → 1.950, cadeira 1.244 → 972, fundo 9.664 → 8.056, Marolão 17.476 → 16.200,
  Lavadora (último modelo) 12.724 → 11.556, escova 2.480 → 1.740; e a praia com menos capim e conchas espalhados (3 e 1
  por área; o Lixão segue 7 e 2). Resultado no teste: ver a verificação abaixo.
- **Medir a Praia sem tocar no save:** `-irWorld N` (build de desenvolvimento, só junto de `-irCleaned`, que nunca grava)
  mostra o mundo N com a máquina dele no nível máximo (dinheiro inventado, nunca salvo).
- **Menu de mundos** (D19 item 2): a galeria virou "MUNDOS": um cartão por mundo com o postal, vezes limpo, recorde em
  tempo ativo e as Sementes de jogar de novo; "JOGAR" só com a visita intacta (logo depois de um parque); abre sozinho
  depois do parque quando há escolha. O Ferro-velho aparece fechado ("EM BREVE"). O cartão do parque mostra o tempo da
  visita e o recorde, ou "NOVO RECORDE!" com o bônus. A versão normal abre a Praia depois do Lixão (`worldsWithArt` = 2).
- **Recorde sem trapaça na migração:** uma visita começada antes do relógio (save `W2`/`W1`, ou migrado do `IR2`) fica
  **sem tempo** (`WorldLoop.Untimed`, gravado `-1`): não bate recorde nem paga faixa; a próxima visita já conta.
- **Chapéus** (K.27): a loja vende os 4 chapéus de obra do `studiocast` 0.5.0 em ordem (capacete, boné, mineiro, palha);
  a equipe toda usa o escolhido. O elenco pede as folhas de movimento dos 4 chapéus e a equipe tem um palco por chapéu
  (`HelperCrew.Wear` liga um e desliga o outro, só na troca). Custo: ~3,9 MB por folha no Android [I], 4 folhas.
- **Save `W3`** (mesma chave `IR3`): fronteira do caminho em frente, chapéu, tempo da visita e, por mundo, recorde e
  faixas pagas. `W2` e `W1` carregam sem perda (teste com um save no formato da IR.5d).
- **Menu sem buraco:** o mundo ainda sem arte mostra a moldura do postal coberta (`SeedsHud.closedFill`), nunca um vazio.
- **Verificação (2026-12-09):** EditMode 111/111 (`-runTests -testPlatform EditMode`), isolamento PASS, `check` PASS
  (`dotnet run -c Release --project Tools/economy-sim -- check`), capturas nos 4 formatos PASS (`StageShots.CaptureAndQuit`,
  poses `praia-*`, `mundos`, `chapeus`, `loja-chapeus-compra`), conferidas contra a lista low-cost. Tela mais pesada no
  teste: a Praia abaixo de 140 mil (o teste falhava com 141.036 antes do último corte, de −2.376). Build de
  desenvolvimento instalado por cima no OPPO (`adb install -r`; o save foi copiado antes, por `run-as`, só para
  conferência) e aberto pelo ícone: o save do usuário (`W2`, Lixão ciclo 2, 35 Sementes, níveis 50/51/52, Bibopzis 16)
  virou `W3` sem perda (mesmo progresso 9,6 mi, mesmos níveis, Lavadora 0, visita sem tempo `-1`); nada tocado no jogo.
  **Alarme no pior momento da Praia** (`marco/gate-praia.sh max-a min-a`: `-irWorld 1 -irCleaned 1 -irButterflies
  -irTrouble -irRevealAt 50`, Lavadora no último modelo, nunca grava; o save conferido igual depois): GPU p95 ≤ 17,4 ms
  na máxima e ≤ 7,8 na mínima (limites 22 / 11); CPU principal p95 ≤ 10,1 e ≤ 9,0 ms; 30,3 qps sem quadro > 50 ms;
  alocação igual (5 quadros por janela). **PSS 591–597 MB** (538–542 na IR.5d: +~55 MB das 4 folhas de chapéu e da arte
  da Praia [I]); segue para o gate antes da loja com o do SDK de anúncios (T22). APK de desenvolvimento 81,6 MB (dados
  +~11 MB sobre o do marco [I]). A primeira rodada travou ao abrir: o laço de `-irWorld` comprava a Lavadora "até o
  máximo", que ela não tem; corrigido (para no último modelo, teto de 200 compras), sem efeito fora do build de
  desenvolvimento.

### 2026-12-09 — T24 — Equipe de 8, mochila e tênis, loja nova e ganchos (IR.5d, D19) — técnica — decidida pelo maestro

- **Equipe (D19 item 1).** `LineTuning.maxCrew` = 8: a compra "Bibopzis" continua com 40 níveis e o mesmo preço; até o
  8º cada nível é um Bibopzi, depois os níveis dão, em rodízio, **mochila** (`backpackStep` +12,5% de carga para todos) e
  **tênis** (`shoesStep` +12,5% de ritmo). `LineModel.CrewShape` monta a equipe (comprados + extras da loja + especiais,
  no máximo 8; o que passa vira equipamento) e `LineRates` ganhou `Backpack`, `Shoes` e `Crew` (o que a equipe traz sobre
  um Bibopzi comum). Teste: nenhum nível rende menos que o Bibopzi que dava antes. **Migração sem perda:** o save guarda
  níveis, não Bibopzis, então o save do usuário (12 Bibopzis = nível 11) carrega com 8 na tela, 2 mochilas e 2 tênis,
  rendendo pelo menos o mesmo.
- **Visual do equipamento.** O kit não tem acessório por figura (a figura do Bibopzi é um adesivo animado do
  `studiocast`): a mochila e o tênis são modelos 3D do jogo (`crew_backpack` 864 triângulos, `crew_shoes` 1.920, saídos do
  `stage_models.py`), desenhados em lote (`InstancedBatches`) presos à posição e ao rumo de cada Bibopzi; a mochila
  cresce com o nível (até × 1,45), o tênis aparece nos pés. Sem rastro. **Lacuna do kit** levada ao maestro: acessórios
  por figura (chapéu, mochila, calçado) no `studiocast`, junto da K.27.
- **Loja de Sementes (item 2).** Abas **Melhorias / Pinturas / Chapéus / Especiais** (`SeedsHud.Tab`, 5 lugares por
  aba). **Pinturas** (8/12/18/25 Sementes, compra única, vestir grátis): a carroceria de madeira e metal de todas as
  máquinas vira "acento" no `stage_models.py` (UV3) e toma uma cor global do kit (`ToonVinylAccent.Wear`), trocada só
  quando a pintura muda: zero custo por quadro. **Chapéus:** aba pronta e vazia ("chegam em breve") até a K.27.
  **Especiais** (12/20/30, compra única, um lugar dos 8 cada, cor própria do `BibopziPaints`): Corredor (azul, +30% de
  ritmo), Carregador (amarelo, carga × 2, caixa maior), Resistente (verde, conserto na metade). Sem sorteio. O bônus de
  +2% por Semente continua contando as ganhas.
- **Save IR3 `W2`** (mesma chave): o laço ganhou a pintura vestida e a missão atual; o `W1` da IR.5a carrega com pintura
  0 e missão 0 (teste com o save do usuário: Lixão ciclo 2, 35 Sementes). Pintura não comprada, missão fora da faixa ou
  número não finito recusam o save inteiro (nada muda).
- **Ganchos (item 3)**, tudo em `Economy` (puro, testado, igual no simulador):
  - `MissionChain`: 14 missões em cadeia, uma por vez, depois repete da 5ª com alvo × 1,5 por volta; paga 12 s da renda
    (mínimo 12) e uma em cada 4 paga 1 Semente. As missões se cumprem jogando (comprar, trocar modelo, limpar área,
    achar, proteger, desviar), então pagam a todos. Faixa fina (64 px, 72% de opacidade) sob o dinheiro, que some sob o
    aviso da birra, o brinde e a festa.
  - `FindClock`: um achado a cada 45–90 s (sequência fixa, sem `Random`), alternando esteira e terreno, por 10 s; o toque
    paga 15 s da renda ou, um em cada 3, 2× por 20 s (o maior dos dois 2× vale; nunca Sementes). `FindView`: uma peça
    dourada em lote com sombra, flutuando e girando, faíscas pelo `puff` já existente, pisca nos últimos 2 s.
  - Birra ativa: durante o arremesso, tocar numa peça no ar (a mais perto do dedo, raio 7,5% da altura da tela) a desvia
    para fora do terreno e paga 1,5 s da renda, até 8 por arremesso. O voo ficou 1,35 s (era 0,95) para dar tempo.
  - **Primeira birra só depois da primeira vitória** (primeira troca de modelo ou área limpa) + 25 s.
  - Toques no mundo: um `TapCatcher` (imagem transparente em tela cheia sob o HUD) recebe o toque que nenhum botão pegou.
- **Ritmo dos 10 primeiros minutos como alvo do `check`** (cenário `ativo-casual-ganchos`): maior intervalo entre marcos
  ≤ 60 s (deu 20 s), primeira troca de modelo ≤ 3 min (1,0), primeira área ≤ 4 min (3,0), primeira birra depois da
  primeira vitória, ≥ 6 missões e ≥ 5 achados no mundo 1 (11 e 6). Para o mundo 1 do casual continuar ≥ 10 min com as
  missões pagando a todos, a missão paga 12 s da renda (o rascunho tinha 20). `check` PASS; números em
  [`economia.md`](economia.md).
- **Verificação (2026-12-09):** EditMode 106/106, isolamento PASS, `check` PASS, capturas nos 4 formatos PASS (poses
  novas equipe, pintura, achado e as três abas da loja; o botão das Sementes some com a loja aberta, que no 16:9 o
  cobria). OPPO, build de desenvolvimento instalado por cima e aberto pelo ícone: o save do usuário (`W1`, Lixão ciclo 2,
  35 Sementes, níveis 50/51/52, Bibopzis nível 16) virou `W2` sem perda: 35 Sementes, os mesmos níveis e dinheiro, 8
  Bibopzis com mochila 5 e tênis 4 na tela; loja e abas abertas por toque (nada comprado). **Alarme** (`gate.sh max-a
  min-a`, não grava o save): GPU p95 ≤ 17,2 ms na máxima e ≤ 7,4 na mínima; CPU principal p95 ≤ 8,8 e ≤ 9,3 ms; 30,3
  qps sem quadro > 50 ms; alocação igual à de antes (5 quadros por janela); PSS 538–542 MB (o do SDK de anúncios, T22,
  segue para o gate antes da loja).

### 2026-12-08 — T23 — Mundos, Sementes, loja, galeria e a migração do save (IR.5a, D18) — técnica — decidida pelo maestro

- **Economia como dado.** `LineTuning` ganhou os mundos (`worldGoals` 24 mil / 450 mil / 2,5 milhões, `worldValues`
  1 / 3 / 9, `worldTripScales` 1 / 1 / 1, `worldSeeds` 10 / 30 / 80), o ciclo (`cycleGoalGrowth` 20, `cycleValueGrowth`
  15, `cycleSeedGrowth` 2,5), as Sementes (`moneyPerSeed` 0,02, `seedAdMultiplier` 2) e a loja. Saíram a série
  geométrica de terrenos (`firstTerrainGoal`, `terrainGoalGrowth`, `terrainValueGrowth`). `LineModel` recebe um
  `WorldRun` (valor, escala da viagem, Bibopzis extras) no lugar do índice do terreno. Números e resultado em
  [`economia.md`](economia.md); `check` PASS.
- **`WorldLoop`** (lógica pura em `Economy`): mundo, ciclo, parques por mundo, o "2× Sementes" do parque atual e a loja,
  que é um `IncrementalEconomy` do kit com duas moedas (0 = Sementes para gastar, 1 = Sementes já ganhas). O bônus de
  dinheiro conta as **ganhas**, não as que sobram: comprar na loja nunca diminui o dinheiro. `LineSession.FinishWorld`
  credita as Sementes, zera o dinheiro e os níveis e troca o `StageProgress` pelo do mundo seguinte (uma etapa por mundo).
- **Mundos abertos.** O jogo só abre os mundos que têm arte (`worldsWithArt` = 1 no `LineGame` até a IR.5b): depois do
  último aberto o laço volta ao mundo 1 no ciclo seguinte. O argumento de desenvolvimento `-irAllWorlds` abre os três
  (só para medir; a Praia e o Ferro-velho ainda usam o cenário do Lixão e nunca são mostrados como finais). O simulador
  mede os dois casos (`so-lixao-casual` é a versão da loja de hoje).
- **Chapéus**: estão na economia (6, preço em Sementes) mas não aparecem na loja até os chapéus do kit (K.27, T9).
- **HUD** (`SeedsHud`, construído pelo `SeedsHudBuilder` com as peças do kit, tudo criado no Editor, sem
  `Instantiate`/`Destroy`, textos de buffer fixo): o botão das Sementes à esquerda do dinheiro (some sob o "PROTEGER!"),
  a página da loja (Sementes, bônus, dois itens com nível e preço, "parques", "fechar") e a galeria (um cartão-postal por
  mundo aberto; a foto é um render da própria cena do parque, `StageShots.PostcardAndQuit` → `Art/UI/Postcard_Lixao.png`,
  sem IA externa). O cartão do parque ganhou as Sementes, a nota "a fábrica recomeça do zero", "2× com anúncio" (as
  Sementes) e "recomeçar". Ícone de semente desenhado por código na folha de ícones da fonte (`StageFonts`).
- **Save IR3** (mesma chave): `IR3:` + `W1;mundo;ciclo;sementes;ganhas;dobrou;loja×3;parques×3` + `/` + o texto do kit
  (`I1|...`, etapa sempre 0). Validação de versão, faixas (até 8 mundos, 1000 ciclos, nada negativo ou não finito) e
  tamanho; um save recusado não muda nada (o laço volta ao que era). O "2× Sementes" fica salvo: fechar o app no cartão
  não o perde.
- **Migração IR2 → IR3 (regra justa, D18 "nunca perder sem compensar").** Terreno antigo *s* → Lixão no ciclo *s*;
  dinheiro, níveis e fração limpa ficam; cada terreno *k < s* já limpo vira um parque do Lixão e dá as Sementes do
  Lixão no ciclo *k* (`WorldSeeds(0, k)`). Nada é zerado na migração: o recomeço só acontece no próximo parque, com o
  jogador vendo o cartão. Exemplo testado (`WorldLoopTests`): terreno 2 a 52%, níveis 26/29/22/8 → Lixão ciclo 1 a 52%,
  mesmos níveis e dinheiro, 10 Sementes, 1 parque.
- **Alvo relaxado:** maior espera do mundo 3 ≤ 8 min (mundos 1 e 2 seguem 60 s e 6 min): de zero, o Ferro-velho em ~2 h
  passa por uma parede entre os níveis 50 e 100; o Ímã (IR.5c) é o lugar de aliviá-la.
- **Verificação (2026-12-08):** EditMode 96/96, isolamento PASS, `check` PASS, capturas nos 4 formatos PASS (poses novas
  "loja" e "galeria"). OPPO, build de desenvolvimento instalado por cima e aberto pelo ícone: o save real do usuário
  estava no **terreno 3 antigo** (índice 2) a 98%, níveis 50/51/52 e 12 Bibopzis; virou **Lixão ciclo 2** a 98%, mesmos
  níveis e dinheiro, **35 Sementes** (10 + 25 pelos terrenos 1 e 2) e "Lixão virou parque 2 vezes" na galeria; loja e
  galeria abertas por toque. O "recomeçar" foi conferido com `-irCleaned 1` (não grava): cartão com +62 Sementes,
  depois Lixão ciclo 3 do zero com 97 Sementes (`[Loop] park done: +62 seeds (97 earned), now world 1 cycle 3`); reaberto
  pelo ícone, o save do usuário continuava em 98% com 35 Sementes. [Nota: uma abertura com o argumento mal citado pelo
  adb funcionou como abertura normal e pagou o offline ao save do usuário, como abrir pelo ícone faria.] Com a migração
  o dinheiro por segundo do usuário subiu (valor do item do ciclo 2 = × 225, contra × 2,25 do terreno 3 antigo): ganho,
  nunca perda, como a D18 pede.
- **Alarme (1× cada ponta, pior momento, `gate.sh max-a min-a`):** GPU p95 ≤ 17,6 ms na máxima (IR.6 17,2; limite 22) e
  ≤ 7,2 na mínima (IR.6 6,6; limite 11); 30,3 qps sem quadro > 50 ms; PSS 531 MB (o do SDK de anúncios, T22). **CPU
  principal p95 até 12,3 ms (máxima) e 11,6 (mínima), acima dos 11:** nos primeiros ~30 s o p50 é 2,3 ms e o p95 ≤ 3,1;
  depois o p50 salta para ~8 ms com o núcleo principal a 800 MHz, o efeito de núcleos econômicos visto no marco (T21)
  [I: não é o HUD novo, que só reescreve um texto quando muda]. Fica para o gate oficial antes da loja, junto do PSS.

### 2026-12-08 — T22 — Anúncio premiado 2× e ganho offline (IR.6) — técnica — decidida pelo maestro

- **Anúncio:** o `RewardedAdService` do kit, num componente do objeto `Game`, com um `AdUnitSettings` próprio do jogo
  (`Assets/IdleRecycling/Settings/AdUnits.asset`) **com as unidades vazias**: assim todo build, inclusive o de release,
  carrega a unidade de teste pública do Google (`ca-app-pub-3940256099942544/5224354917`) e nunca a unidade antiga de
  outro jogo que o kit usa quando nenhum `AdUnitSettings` é dado. O ID do app continua o de exemplo do Google (T10). As
  unidades reais entram na IR.7, pelo usuário (regra 1). O teste `TheAdUnitsAreEmptySoEveryBuildLoadsGooglesTestUnit`
  segura isso. Nenhum pacote novo: o SDK já vinha do kit (`com.google.ads.mobile` 11.6.0, versão fixa).
- **Botão "2×"** ao lado do dinheiro (pílula no ouro de recompensa do kit, ícone de play desenhado por código na folha de
  ícones da fonte, 180 × 92, dentro da coluna): aparece quando a oferta vale e o anúncio está carregado; com o 2×
  correndo, mostra "2× m:ss" e não aceita toque; some sob o "PROTEGER!". O 2× é o `TimedMultiplier` do kit na
  `LineSession` (2 min, acumula até 4), passado ao `Deliver`: dobra o dinheiro, não a limpeza (T7). O "+X/s" do topo
  (dinheiro real dos últimos 10 s) já o reflete; os "+X/s" dos botões são multiplicados pelo fator enquanto ele corre.
  Não é salvo: fechar o app o perde, como no simulador.
- **Ritmo das ofertas** (`AdOffers`, lógica pura em `Economy`, usada pelo jogo e pelo simulador): até `adDailyLimit` = 20
  por dia UTC e `adSpacingSeconds` = 300 s de relógio entre um anúncio assistido e a próxima oferta. Relógio para trás
  nunca trava a oferta. Salvo numa **chave própria** (`IdleRecycling.Ads`, texto `A1:ticks;dia;contagem` validado; texto
  ruim = ritmo zerado): o save da linha (`IR2:`) não mudou de formato, então o save do usuário carrega sem migração.
- **Offline:** na abertura (com a hora já salva) e na volta de uma pausa (a hora da gravação ao pausar), a sessão paga
  pelo `OfflineEarnings` do kit (teto 2 h, 25%, mínimo 60 s) sobre o dinheiro por segundo da linha calma (sem birra, D13),
  **na hora** — fechar o app com o cartão aberto não perde nada — e o cartão "Enquanto você estava fora..." mostra o
  valor, o tempo e "2× com anúncio" (aparece assim que um anúncio carrega; paga o mesmo valor de novo; fora do limite
  diário, um por volta) e OK. O anúncio na tela também pausa o app: essa pausa não conta como tempo fora.
- **Verificação (OPPO, build de desenvolvimento instalado por cima, aberto pelo ícone):** o save do usuário (terreno 2)
  carregou; o cartão pagou 17 min fora; o anúncio de teste abriu ("Anúncio de teste", "Recompensa concedida") e o 2×
  começou (`[Ads] boost earned: 2x for 120 s`), com a contagem no botão e os ganhos dobrados. EditMode 86/86, isolamento
  e `check` da economia PASS. Depois, o cartão de novo pelo ícone (3 min fora, +272K) e o anúncio dele dobrou (+544K,
  `[Ads] offline doubled`); o "2×" do HUD ficou escondido nos 5 min do espaçamento.
- **Alarme relativo (1× cada ponta, pior momento do marco, `gate.sh max-a min-a`):** máxima GPU p95 ≤ 17,2 ms (marco
  17,1; limite 22), mínima ≤ 6,6 (marco 6,1; limite 11), CPU principal ≤ 9,4 ms, 30,3 qps sem quadro > 50 ms. **Ponto
  aberto para o gate antes da loja:** PSS 524–539 MB na rodada (marco 391–419; limite 450) e 601 MB depois de dois
  anúncios. A memória do Unity não mudou (`[Memory]` 391 MB reservados); o salto é do SDK de anúncios carregando um
  anúncio (código 106 MB, Java 41 MB no `dumpsys meminfo`) [I: o SDK já estava no APK desde a IR.3, mas nada carregava
  anúncio]. Na IR.7: medir com e sem o anúncio carregado e decidir com o usuário se o limite de PSS vale para a memória
  do SDK de anúncios ou se o jogo corta memória.

### 2026-12-09 — D19 — Equipe, mapas, loja e o que segura o jogador — A — usuário

Origem: o usuário jogou a IR.5a e pediu: (1) comprar Bibopzi depois do máximo da tela não parece fazer nada; (2) menu
para escolher o mapa, com o tempo de conclusão e o que ganha ao voltar; (3) loja de skins de máquinas e Bibopzis por
Sementes, com Bibopzis especiais com poder; (4) "como que manteremos o usuário jogando por mais de 5 minutos? sinto
falta de um atrativo forte". Ficha no chat do maestro, com segunda opinião (fable). Texto aprovado (opção A):
1. **Equipe:** no máximo 8 Bibopzis por mapa, todos na tela. Depois do 8º, o botão vende equipamento visível no
   Bibopzi: **Mochila** (carga maior; a mochila cresce) e **Tênis** (velocidade). A economia passa a vazão dos
   Bibopzis 9–40 para esses níveis.
2. **Menu de mundos** (entra com a Praia): cartão por mundo com recorde em tempo ativo de jogo, vezes limpo e Sementes
   de jogar de novo; repetir rende menos que a primeira vez; bater o recorde dá bônus uma vez por faixa de tempo.
3. **Loja de Sementes:** o +2% conta as Sementes ganhas na vida (gastar não tira poder). Skins: pinturas das máquinas e
   chapéus dos Bibopzis. Bibopzis especiais: Corredor (+30% velocidade), Carregador (carga ×2), Resistente (volta do
   conserto na metade do tempo); ocupam vagas dos 8, com visual próprio; sem sorteio nem caixa.
4. **Ganchos:** ritmo dos primeiros 10 min medido no simulador (um marco a cada 30–60 s; 1ª troca de modelo antes do
   minuto 3; 1ª área limpa antes do minuto 4; 1ª birra só depois de uma vitória); missões numa faixa fina, 1 por vez,
   encadeadas; achados raros a cada 45–90 s (dinheiro ou 2× curto, nunca Sementes); birra ativa (tocar no lixo no ar
   desvia e rende moedas).
Resposta do usuário: "D19 - A".

**Técnica — decidida pelo maestro:** 1, 3 e 4 viram a entrega **IR.5d**, antes da Praia; o 2 entra na IR.5b. Os
chapéus vêm da K.27 do kit quando ela fechar; a IR.5d deixa a aba de chapéus pronta como dado e entrega pinturas e
especiais com o que o kit já tem. Save: só acrescentar, com migração (Bibopzis acima de 8 do save viram níveis de
Mochila/Tênis equivalentes, sem perda).

### 2026-12-08 — D18 — Primeira versão com 3 mundos, recomeço da fábrica e novidade por mundo — A — usuário

Origem: ao aprovar a IR.6, o usuário recusou lançar só com o mapa 1: "o legal do idle é ser algo que posso jogar pra
sempre, sempre liberando novas skins, mapas, monstros, e entre cada mapa tem que rolar o reset da fábrica [...] Os
mapas tem que ter novidade entre eles, novas máquinas, novos tipos de upgrade [...] pelo menos 3 mundos seria o mínimo
aceitável como primeira versão publicada." Substitui a IR.5 enxuta da D17 (a ordem IR.6 → mundos → loja continua) e
o "sem prestígio na v1" da economia. Ficha no chat do maestro, com segunda opinião (fable), que pediu escopo enxuto.

Texto aprovado (opção A):
- **Laço:** ao limpar um mundo, a fábrica recomeça do zero no seguinte (dinheiro, níveis, Bibopzis). O jogador leva
  **Sementes** (moeda permanente, pela limpeza): cada uma dá +X% de dinheiro para sempre (o mundo novo começa mais
  rápido) e elas compram na loja de Sementes: Bibopzi inicial extra, multiplicador maior e chapéus dos Bibopzis. No
  fim de cada mundo, um anúncio dobra as Sementes. Os parques limpos ficam numa galeria (cartões-postais).
- **Para sempre:** depois do mundo 3, os mundos voltam num ciclo mais difícil (metas maiores, mais Sementes) até
  atualizações trazerem mundos novos.
- **Duração-alvo, jogando ativo (a ajustar no simulador):** mundo 1 ~15 min, mundo 2 ~45 min, mundo 3 ~2 h, mais o
  offline.
- **Mundo 1, Lixão** (pronto): funil, esteira, triturador, prensa; o Montão.
- **Mundo 2, Praia:** máquina nova **Lavadora** (o item lavado vale mais; melhoria própria); chefe feito a partir do
  Montão (mesmo esqueleto, silhueta e cores novas) com birra própria: uma onda de lixo que encharca e trava uma
  máquina; chapéus novos.
- **Mundo 3, Ferro-velho:** máquina nova **Ímã separador** (tira o metal; bônus na venda); chefe variante do Montão
  com entulho rolando pelo campo; chapéus novos.
- **Depois do lançamento:** Sementes por dinheiro real, mundos visitáveis, começar com máquina em nível alto, segundo
  produto de venda.
Resposta do usuário: "D18 - A".

**Técnica — decidida pelo maestro:** a IR.5 vira três entregas em sequência neste repositório: **IR.5a** o laço
(recomeço, Sementes e a loja delas, galeria, ciclo, save com versão nova e migração do save atual, economia dos 3
mundos no simulador antes de qualquer arte); **IR.5b** o mundo 2 (Praia); **IR.5c** o mundo 3 (Ferro-velho). Os
chapéus vêm do kit (K.27, ampliada para os chapéus da loja de Sementes), em paralelo no `studiokit`. O gate oficial
no OPPO roda uma vez, com os 3 mundos, antes da IR.7.

### 2026-12-08 — D17 — Caminho rápido para a loja — A — usuário

Origem: o usuário pediu para lançar o mais rápido possível ("somos uma empresa de uma pessoa só, nossa ideia é soltar
o mais rápido possível pra conseguir dinheiro pra manter a operação"). Texto aprovado (opção A): ordem IR.6 anúncios
premiados (2× por 2 min) e ganho offline → IR.5 enxuta (terrenos 2 e 3 reaproveitam o mapa do terreno 1 com outra
paleta de céu, chão e Montão, e metas maiores; temas e chefes próprios da D14 entram em atualizações depois do
lançamento) → IR.7 loja (ícone, textos, build de release). Processo leve: gate oficial só antes da loja; página de
aceite só quando muda o que o usuário vê; sem rodadas repetidas nem testes longos. Em paralelo, do usuário: conferir
no Play Console se a conta pede o teste fechado (12 testadores por 14 dias) e começá-lo cedo; criar o app no AdMob;
D2 e D3. Resposta do usuário: "D17 - A".

### 2026-12-08 — D16 — O gate oficial passa a ser no OPPO, com folga para celulares fracos — usuário

Substitui a D9. Palavras do usuário: "esqueça o Xiaomi, temos o OPPO, vamos validar nele, garantir que tenhamos uma
ótima margem de segurança pra rodar nos celulares fracos." O Xiaomi Mi 9T Pro deixa de ser o aparelho de referência; o
marco do lote de arte e o gate antes da loja rodam no OPPO CPH2791. A regra 3 do `CLAUDE.md` foi ajustada.

### 2026-12-08 — T21 — Como o OPPO aprova com folga para celular fraco — técnica — decidida pelo maestro

Revista no marco (2026-12-08, proposta A aceita pelo maestro), com fontes e medidas.

**O problema.** O OPPO (Dimensity 9500) é muito mais forte que um celular fraco. A 30 qps a GPU dele baixa o próprio
relógio, então o tempo de GPU a 30 qps não mede a folga. Tirar o teto também não resolve: o sistema prende o app em
60 qps de desenho, e a 62,5 qps a mínima marcou 5,05 ms, o mesmo que a 30 qps (5,1–5,5). O relógio continua baixo
para uma carga leve.

**A folga, por placares públicos [I].**
- GPU, 3DMark Wild Life Extreme: Dimensity 9500 7.163–8.251 contra 866–878 do Snapdragon 855 (o Xiaomi Mi 9T Pro).
  O OPPO vale ~8–9× o Xiaomi no pico, não os 3× da primeira versão.
- Wild Life (Unlimited), medianas: Snapdragon 855 3.050–3.440, Mali-G52 MP2 ~716, Adreno 610 ~418. Um celular de
  entrada fica ~4–8× abaixo do Xiaomi, ou seja, ~35–77× abaixo do OPPO no pico.
- Esses celulares desenham em 720p, ~2,2× menos pixels que os 1080×2354 do OPPO. Contando isso, a distância fica em
  ~16–35×. No teste de 20 minutos, o Find X9 (mesmo chip) cai a 3.286 contra 7.184 do melhor ciclo.
- **Fator escolhido: ~25×.** GPU da mínima no relógio cheio ≤ **1,3 ms** (33,3 ÷ 25).
- CPU, Geekbench 6 de um núcleo: Dimensity 9500 3.177–4.007 contra ~420 de um Helio G85 [I, de memória]. Fator ~9×:
  CPU principal da mínima no relógio cheio ≤ **3,7 ms**.
- Fontes: Notebookcheck ([D9500 e A19 Pro](https://www.notebookcheck.net/First-MediaTek-Dimensity-9500-hands-on-benchmarks-show-CPU-parity-but-GPU-dominance-over-the-A19-Pro.1120668.0.html),
  [Adreno 640](https://www.notebookcheck.net/Qualcomm-Adreno-640-Graphics-Card.374761.0.html),
  [Mali-G52 MP2 × Adreno 610](https://www.notebookcheck.net/Mali-G52-MP2-vs-Adreno-610-vs-Adreno-619_10399_9921_10584.247598.0.html),
  [Geekbench do D9500](https://www.notebookcheck.net/MediaTek-Dimensity-9500-Geekbench-score-estimate-hints-at-a-colossal-increase-in-single-core-performance.1035825.0.html)),
  [Gizmochina](https://www.gizmochina.com/2025/11/01/dimensity-9500-vs-snapdragon-8-elite-benchmarks-and-specs/),
  [Beebom](https://gadgets.beebom.com/guides/mediatek-dimensity-9500s-benchmark-specs),
  [UL, Galaxy S10+ SDM855](https://benchmarks.ul.com/hardware/phone/Samsung+Galaxy+S10*2B+(SDM855)+review).

**A medida de carga: `-irGpuLoad N`.** Só existe no APK de desenvolvimento (`GpuLoad.cs`). A cada quadro, a mesma
câmera desenha a cena mais N−1 vezes numa imagem fora da tela, e o teto sobe para 120 qps. Cada passada é igual ao
quadro real: a mesma resolução do degrau (`renderScale`), MSAA, sombras, contornos e o resto da câmera. Ela não
inclui o HUD nem a apresentação (a ampliação e a cópia para a tela). A captura do quadro 300 conferiu que a passada
desenha a cena inteira.

Linearidade na mínima (`-irCleaned 0.99 -irButterflies -irTrouble`, 50 s, média dos GPU p95):

| N | qps | GPU p95 | ÷ N |
|---|---|---|---|
| 1 | 62,5 | 5,05 ms | 5,05 |
| 4 | 62,5 | 9,20 | 2,30 |
| 8 | 62,3 | 12,64 | 1,58 |
| 16 | 62,1 | 16,94 | 1,06 |
| 24 | 61,9 | 17,37 | 0,72 |
| 32 | 61,7 | 16,09 | 0,50 |

- **Não é linear:** o relógio da GPU sobe com a carga (a frequência dela não é legível no OPPO).
- A partir de N = 16, a GPU fica ocupada o quadro inteiro.
- A opção B (60 qps, relógio da carga leve) daria 5,05 ms. Ela mede o relógio que o sistema escolhe, não o custo, e
  reprovaria por 4× sem degrau que baixe tanto.
- Por isso o teto é a **passada em saturação** (N = 32).
- O erro dela vai para cima: o relógio pode ainda não estar no máximo, e o tempo inclui a sobreposição de quadros.
- O erro também vai para baixo: repetir a mesma cena aquece os caches, e o HUD e a apresentação ficam de fora.
- Por isso o limite fica em 1,3 ms, com a folga medida de ~2,2×.

**Gate (2026-12-08).**
- Condições: pior momento da T19/T20 (`-irCleaned 1 -irButterflies -irTrouble -irRevealAt 50`: 100% limpo, birra,
  máquina soterrada, as 8 festas e a revelação), 80 s, 17 janelas de 5 s, app fechado antes de cada abertura, save
  nunca gravado.
- Scripts: `run.sh` e `gate.sh` em `C:\temp\idlerecycling\marco\`, medindo pelo `scene-measure-run.sh` do kit.

| Rodadas | GPU p95 (pior janela) | CPU principal p95 (pior janela) | Quadros | PSS |
|---|---|---|---|---|
| máxima d, e, f | 17,0 / 17,1 / 17,0 ms (≤ 22) | 8,7 / 11,0 / 8,5 ms | 30,3 qps, 0% > 50 ms | 406–419 MB |
| mínima a, b, c | 6,0 / 6,1 / 6,0 ms (≤ 11) | 7,7 / 8,4 / 9,2 ms | 30,3 qps, 0% > 50 ms | 391–395 MB |
| mínima no relógio cheio, N = 32, a, b, c | 0,58 / 0,59 / 0,55 ms por passada (≤ 1,3) | 2,2–3,0 ms nas janelas 2–5 (≤ 3,7) [I] | 61,8 qps | 476–478 MB* |
| automático a, b, c | 15,6 / 15,7 / 15,5 ms, sempre no degrau 0/6 | 8,5 / 8,9 / 8,6 ms | 30,3 qps, 0% > 50 ms | 397–406 MB |

\* A imagem extra fora da tela só existe na medida.

- **Máxima, primeira série (a, b, c):** GPU 15,7–15,8 ms. A CPU principal da rodada b passou do limite: 11,2 ms nas
  janelas 7 e 8. Causa medida:
  - a cerca de 30–35 s de cada abertura, o p50 da thread principal sobe de ~1,9 para 7,5–8,8 ms na mesma cena, e o da
    thread de desenho de ~0,6 para ~2,4;
  - amostrada, a thread principal estava nos núcleos 0–3 (econômicos, até 2,7 GHz); antes
    ela rodava nos núcleos 4–6.
  - [I] O sistema move a thread depois do impulso da abertura, porque 30 qps sobram nesses núcleos.
- **Repetição com o celular frio (25 °C):** a série d, e, f passou. A rodada e ficou em 11,0 ms, no limite e sem
  folga. O gate conta a rodada inteira; se uma rodada passar de 11 ms, a causa precisa ser achada antes de aprovar.
- **Alocação:** até 5 quadros com alocação por janela. A revelação aloca ~170–197 KB num quadro (já visto na T19).
  Há rajadas de ~1 KB/quadro por ~2 s (até 63 quadros numa janela) sem coleta, as mesmas da IR.4h. A origem fica para o
  Profiler (pendência).
- **30 min no automático (`long.sh 30`, `-irCleaned 1 -irButterflies -irTrouble`):** dispensados pelo usuário em 2026-12-08 (prioridade
  é lançar rápido); vale como evidência de calor a rodada longa que existe.
  - 1ª rodada (13:39–14:03): o adb caiu no minuto 22. Até ali foram 21 leituras por minuto, bateria a 29,4–31,2 °C,
    estado térmico sempre 0 e o automático sempre no degrau 0/6 (de 13:42 a 14:03). Nas 252 janelas, GPU p95 ≤ 15,3 ms
    e CPU principal ≤ 9,1 ms.
  - 3ª rodada (20:24–20:38), interrompida pela dispensa: a 2ª não começou. Foram 14 leituras, com o app em segundo
    plano de 20:32 a 20:35. Bateria a 25,6–26,1 °C, estado térmico 0, sempre no degrau 0/6. Nas 133 janelas, GPU p95
    ≤ 16,3 ms e CPU principal ≤ 10,1 ms.
  - [I] Sem nenhum sinal de queda de velocidade, a carga não aquece o OPPO de forma relevante. O gate da loja repete os
    30 min completos.

**PSS: o salto de 266 para 403–451 MB.**
- APK com `MemoryReport` (contadores do Unity) e `dumpsys meminfo`.
- Visão do Unity: 184 MB usados, 102 MB de gráficos, texturas 10,9 MB (47), malhas 28,9 MB (180), GC 4,7 MB.
- Visão do Android:
  - máxima: PSS 416 MB = GL mtrack 130 + EGL mtrack 32 + Unknown 115 + .so 52 + heap nativo 29 MB;
  - mínima: PSS 442 MB, com GL mtrack 146, EGL 46 e SwapPss 30;
  - a tela usa 5 buffers de ~10 MB, mais às vezes 3 da janela de trás.
- [I] O PSS sem o GL mtrack fica em ~250–300 MB, a faixa de 260–268 MB de 2026-12-07. O código, a resolução
  (1080×2354 nos dois dias) e o APK de diagnóstico eram os mesmos. O salto é a memória da GPU passando a contar no PSS,
  não o jogo.
- O limite de 450 MB vale com ela. O PSS ficou em 391–419 MB nas rodadas normais.

Se a mínima não couber, a entrega baixa o custo dela (degraus da T16, mantendo MSAA e HUD em resolução cheia) até
caber. Os limites são revistos se um celular fraco real for medido um dia.

### 2026-12-08 — D14 — Por que limpar, o Montão e os mapas — A — usuário

Origem: a pergunta do usuário depois de jogar a IR.4b ("por que estamos limpando? qual a intenção do chefe? qual a
diferença entre os mapas?"); ficha no chat do maestro com segunda opinião (fable). Texto aprovado (opção A): o Montão é
um lixão que ganhou vida com o que as pessoas jogaram fora; rabugento, não malvado: encolhe a cada fardo e, no fim, vira
parte do parque (canteiro ou mascote). Os Bibopzis são robôs de reciclagem que devolvem a terra à natureza. Cada terreno
tem tema próprio e um chefe próprio, com birra de jeito diferente (ex.: onda de lixo, entulho rolando), além de metas
maiores e viagens mais longas. A história é contada pela imagem e por frases curtas do chefe em balão. Custo aceito:
cada chefe novo é arte nova e passa pelo gate de desempenho. Resposta do usuário: "D14 - A".

**Técnica — decidida pelo maestro:** as primeiras falas do Montão em balão (aviso da birra, derrota, virar parque) e o
Montão virando parte do parque entram na IR.4h; temas e chefes dos terrenos 2–3 na IR.5, que começa por uma ficha de
tema com imagens.

### 2026-12-08 — D12, D13 e D15 — Clareza das melhorias, o custo da birra e a festa das áreas — A, A, A — usuário

Origem: o usuário jogou a IR.4b no OPPO e perguntou o impacto real de cada melhoria e quanto ganha por segundo, o que a
birra faz e por que proteger (sugeriu que, sem proteção, a birra tirasse melhorias ou matasse o Bibopzi atingido,
sobrando ao menos 1), por que limpamos e como os mapas diferem, e relatou borboletas com o mapa quase todo sujo. Fichas
apresentadas no chat do maestro, com segunda opinião (fable), que recomendou prêmio em vez de perda definitiva.

- **D12 = A — mostrar o efeito de cada melhoria.** No topo, o dinheiro por segundo real (média dos últimos ~10 s, que
  cai na birra); em cada botão, o ganho daquela compra agora ("+12/s"); melhoria que não ajuda agora fica apagada com
  "não ajuda agora"; o que segura a linha (uma máquina ou os Bibopzis) pisca de leve. A conferir no simulador: o
  Triturador (único que sobe o valor) não pode dominar as compras.
- **D13 = A — a birra premia quem protege e atrapalha sem tirar conquista.** Protegeu a tempo: o lixo arremessado vira
  "lixo dourado", itens valendo 2–3× por 15 s. Não protegeu: o Bibopzi atingido fica amassado e vai ao conserto (fora
  30–60 s, volta sozinho; sempre fica pelo menos 1 trabalhando) e uma máquina fica soterrada ~20 s (um toque
  desentope). Nunca se perde nível nem Bibopzi. Com o app fechado, não há birra. A opção B (a sugestão do usuário,
  perder nível ou Bibopzi) não foi escolhida: pune quem deixa o jogo rodando, com birra a cada 70 s.
- **D15 = A — a festa da área limpa fica discreta.** 2 borboletas menores em vez de 4, que pousam na área limpa (as do
  relato eram a festa da área 1 do terreno 2, a 12,5% limpo; nem defeito nem sobra de medida).

**Técnica — decidida pelo maestro:** a D15 entra como ajuste da IR.4b (ainda sem aceite). D12 e D13 viram a entrega
**IR.4h — clareza e birra**, antes do marco do Xiaomi, para o gate oficial medir o terreno 1 final (lixo dourado,
máquina soterrada e o HUD novo passam pelo gate). Os números novos (multiplicador do dourado, tempos de conserto e de
soterramento) ficam em `LineTuning`, com o simulador e o alvo "proteger vale a pena" refeitos.

### 2026-12-07 — D11 — O que o terreno limpo vira no mapa 1 — A+ — usuário

Origem: ficha D11 da entrega IR.4b, com a prévia privada do jogo (0/25/50/75/100%, parque revelado, os 4 formatos) e o
alarme do OPPO medido; revisada por um agente fable, que propôs a A+.

**Texto aprovado (A+):** é a A — cada área limpa traz a grama do meio para fora e as suas peças, com a festa (pulinho,
borboletas por 1–2 s, som curto); os tocos e a cerca do lixão somem com a área — mais três ajustes:
1. uma **pequena lagoa** já aparece numa área do meio do mapa durante a limpeza; o **lago grande** continua como prêmio
   final no "Ver o parque";
2. **o fundo esverdeia e o céu fica azul** conforme o terreno é limpo: morros e céu acompanham a fração limpa (a D1 pede
   "céu azul");
3. **capim e canteiros na densidade que couber no desempenho**, medida com tudo junto.

**Cuidados técnicos do revisor (decisão do maestro; detalhados na T19):** medir o pior caso de verdade (100% limpo +
birra + lago + revelação + festa ativa, 3× em cada ponta) com folga clara abaixo de ~7 ms na mínima, reduzindo a
densidade ou criando um degrau de densidade em vez de passar perto do alarme; CPU principal abaixo de 11 ms e sem a
alocação com GC vista numa rodada; o orçamento de triângulos somando as peças do parque; peças altas fora da rota dos
Bibopzis e o lixo verde legível sobre a grama, com captura de prova.

### 2026-12-07 — D10 — Campo maior: a linha desce até o dinheiro e o Montão vai 2,5 m para trás — B+ — usuário

Origem: ficha D10 da entrega IR.4e, com capturas de prévia do jogo (hoje × proposta B, nos 4 formatos); revisada por um
agente fable, que concordou com a B só com o usuário avisado da faixa bege acima do Montão nos celulares altos e
preferiu a B+. Resposta: "B+".

Texto aprovado:
- Esta é a B: em todo celular a linha fica presa logo acima do dinheiro. O Montão, a cerca e o fundo do campo vão 2,5 m
  para trás, e as áreas passam de 6 para 8. Só no 16:9 a cena aparece a 92%. O HUD não muda.
- **Mais (o "+"):** nesta entrega entra um céu simples no alto, com céu e silhueta de montanhas, sem os detalhes da
  IR.4b, para que nenhuma parte da tela pareça inacabada.
  - Se for preciso, mexer na câmera ou no fundo para o horizonte aparecer (o bege é chão com neblina e o horizonte fica
    acima da borda; um degradê sozinho não resolve).
  - O céu vem das fábricas do kit ou de código do estúdio, sem IA externa (regra 5).
  - Entra nos degraus da qualidade adaptável, se pesar.
  - A IR.4b depois só enriquece esse céu.

Números da ficha (conta da câmera do jogo, a mesma das capturas): campo na tela 16:9 21,7% → 28,6% (câmera ×1,09, linha
a 92%); 19,5:9 17,8% → 25,0%; 20:9 17,4% → 24,4%; 21:9 16,5% → 23,2%. Ajustes técnicos do revisor: na T17.

### 2026-12-07 — D9 — Aparelho de teste: OPPO no dia a dia, Xiaomi nos marcos — A — usuário

Origem: a esposa do usuário passou a usar o Xiaomi, e o usuário disse "vamos voltar a usar o Oppo pra teste". Ficha
levada pelo maestro e revisada por um agente fable. Resposta: "A".

Texto aprovado:
- O **OPPO CPH2791** (MT6993 / Dimensity 9500) é o aparelho do dia a dia: instalar, jogar, capturas, travamentos e um
  **alarme de regressão** de GPU/CPU.
- O alarme é relativo: uma proporção OPPO↔Xiaomi medida com o mesmo build da IR.4g (números lado a lado na T16, na
  máxima, na mínima e no automático).
- Na conversão os números não escalam de forma linear: GPU Mali × Adreno, o clock da GPU cai em carga leve e a resolução
  é outra. Por isso o alarme **não aprova nada**.
- **O gate oficial** (regra 3 com a D8: 22/11 ms e os 30 min de calor) continua no **Xiaomi Mi 9T Pro**, emprestado por
  cerca de 1 h, só nos marcos: depois do lote de arte (IR.4e + IR.4f + IR.4b) e antes da loja.
- Riscos aceitos: um problema só aparece no marco e custa retrabalho; o empréstimo depende da esposa.
- Se o empréstimo ficar difícil, a saída é comprar um celular de entrada usado (é gasto: nova ficha).

### 2026-12-07 — D8 — Qualidade gráfica que se ajusta a cada celular, com mais folga para a arte — A (22 ms) — usuário

Origem: o usuário perguntou de onde vem o limite de 11 ms (é a regra de 2026-11-16 do jogo de corrida,
`MultiplierRunner/SISTEMA.md` §5.4: folga 3× sobre 33,3 ms para celulares de entrada) e pediu "o mais bonito possível
e o mais liso sem engasgos", aceitando medir e ajustar os gráficos a cada celular. Ficha revisada por um agente fable
(concordou com a A; pediu as cinco correções incorporadas). Resposta: "A, adaptável 22 ms". **Supera a D7.**

Texto aprovado:
- **Muda a regra 3 do `CLAUDE.md` neste jogo, só para a GPU.** O jogo mede o próprio desempenho e ajusta a qualidade
  em degraus para ficar sempre liso: primeiro a resolução da cena (piso 70%), depois sombras e contornos. O MSAA
  (suavização de bordas) **nunca** é desligado; dinheiro, botões e textos ficam sempre na resolução cheia.
- No aparelho de referência (Xiaomi Mi 9T Pro), em qualidade máxima: **GPU p95 ≤ 22 ms**, confirmada por **30 min
  seguidos** jogando; se aquecer a ponto de cair de velocidade, o teto baixa (ex.: 16 ms) até passar.
- Na qualidade mínima: **GPU p95 ≤ 11 ms**, mantendo a folga 3× para celulares de entrada.
- CPU principal, quadro (p95 ≤ 33,3 ms a 30 fps), picos (< 5% > 50 ms), PSS e alocação seguem como estão.
- Os outros jogos do estúdio não mudam; o componente nasce aqui e vai depois ao kit (entrega `K.x`), para quem quiser.

Cuidados técnicos (do revisor; das sessões):
- `enableFrameTimingStats` está em 0 no ProjectSettings e a `DevFrameTimingProbe` só existe em `DEVELOPMENT_BUILD` /
  `RELEASE_MEASUREMENT`: o ajuste precisa funcionar no build da loja, com o tempo total do quadro como sinal quando o
  aparelho não informa a GPU; o gate mede também o build da loja.
- Trocar MSAA em tempo de execução realoca os alvos de desenho (engasgo): o MSAA não está entre os degraus.
- Histerese com tempo mínimo por degrau, para não oscilar e conseguir subir de volta.
- A qualidade mínima é conferida nas capturas contra a lista "low-cost" do padrão de arte.

Técnica — decidida pelo maestro: a qualidade adaptável é uma entrega própria, antes da IR.4e (que passa a medir nas
duas pontas: máxima ≤ 22 ms e mínima ≤ 11 ms); o teste de 30 min entra no gate dessa entrega e das entregas de arte.

### 2026-12-07 — D6 — Campo maior, máquinas animadas e terreno que revive — ordem e escopo — usuário

Pedido do usuário depois de jogar a IR.4d, analisado por uma sessão só de leitura (relatório
`analise-melhorias-IR4d.md` na pasta de notas do maestro). Texto aprovado ("Sim, segue"):
1. **IR.4e — campo maior:** a linha desce até perto do rótulo do dinheiro e o Montão, a cerca e o fundo do campo vão
   para trás, para o campo dos Bibopzis crescer (~50% mais fundo no mundo, ~40% mais na tela); viagem e carga
   reajustadas para o primeiro parque casual ficar em 10–15 min; o HUD não muda. Só no 16:9 a câmera se afasta e a linha
   aparece a ~88% (exceção técnica à T10, decidida pelo maestro).
2. **IR.4f — máquinas vivas:** peças móveis (funil que expele o lixo na esteira, lâminas do triturador, placa da
   prensa) e os fardos empilhando numa mesa até o caminhão vir buscar; sem regra nova.
3. **IR.4b ampliada — o terreno revive:** cada área limpa troca terra por relva e revela flores, árvores, o lago e o
   que o mapa esconde, até mostrar no fim como o terreno era antes do lixo; céu com montanhas atrás do Montão; o mapa
   como dado. **Só visual**, sem ganho no jogo por agora. "Cada mapa diferente" fica para a IR.5 (terrenos 2–3), com
   ficha de tema antes. Ficha curta do mapa 1 revelado antes da IR.4b; se a GPU exigir menos nitidez, ficha ao usuário.
Ordem: IR.4d (termina de medir) → IR.4e → IR.4f → IR.4b → IR.5.

Nota de correção (2026-12-07, IR.4e): os "~88%" do 16:9 no item 1 vinham de uma estimativa (câmera ×1,14). Com o
enquadramento da IR.4e, medido na conta da câmera e nas capturas, a câmera se afasta ×1,09 e a linha aparece a **92%**
(D10, T17).

### 2026-12-06 — D5 — Linha de produção na horizontal, embaixo — A — usuário

Reabre a P2 ("desce uma linha só", na vertical) e a A1 (capturas da IR.3 com a linha vertical). Texto aprovado: a
linha deita na horizontal, na parte de baixo da tela, acima do dinheiro e dos botões; o Montão fica no alto e o campo
de lixo no meio; os Bibopzis recolhem no campo, descem de frente com a carga e a jogam no funil; a birra só alcança o
campo e os Bibopzis (as máquinas ficam fora do alcance). Aceite nos 4 formatos de tela antes de mostrar (o espaço de
baixo encolhe no 16:9); "PROTEGER!", números de ganho e pontos de despejo mudam de lugar; economia re-simulada (primeiro
parque casual 10–15 min). Vale em qualquer opção e entra na mesma entrega: o lixo só entra no funil quando um Bibopzi o
joga, o arremesso visível da mão ao funil ("fundamental", nas palavras do usuário) e a caixa visível quando o Bibopzi
anda de costas. Máquina travada pela birra fica guardada para um terreno futuro. Segunda opinião (fable): concordou com
A, pedindo o registro da reabertura da P2/A1 e a conferência dos 4 formatos. Resposta do usuário: "A, horizontal".
**Ajuste decidido no mesmo dia, depois da avaliação do maestro (usuário: "Sim, mantém triturador"):** a linha horizontal
dobra em **duas fileiras em U** — em cima funil → esteira → triturador → esteira com curva de 180° (trechos retos
curtos do `ItemPath` do kit, modelo novo de esteira em curva); embaixo a prensa e um **caminhão que leva os fardos**
(chega, carrega, sai; o dinheiro entra quando ele parte). Nesta etapa o caminhão é **só visual**, sem regra nem
melhoria nova. O caminhão como "mais um comércio" (5ª melhoria, compradores, 4 modelos por nível, 5º botão) fica para
avaliar com a economia na IR.5.

### 2026-12-06 — D4 — Os Bibopzis passam a ser o coração da reciclagem — B (Montão faz birra) — usuário

Reabre a P2 (o lixo não cai mais sozinho no funil; o Bibopzi deixa de ser só a 4ª melhoria) e muda a fórmula da T4 e os
alvos da T5. Texto aprovado (opção B da ficha, apresentada no chat do maestro depois do usuário jogar a IR.4): o jogo
começa com 1 Bibopzi; os Bibopzis andam até o lixo, pegam **uma carga por viagem** (o tamanho da carga cresce com as
melhorias, para acompanhar o ritmo da linha), levam ao funil e voltam; comprar Bibopzi põe mais um trabalhando à vista
(até 8 visíveis, o resto como número). As máquinas (Funil, Esteira, Triturador) decidem quanto a linha aguenta; os
Bibopzis, quanto lixo chega a ela. O Montão continua chefão do terreno e não se joga mais no funil: **de tempos em
tempos faz birra e arremessa lixo pelo terreno** (encolhendo com isso), e os Bibopzis recolhem do chão; as caras brava,
preocupada e derrotada continuam. Ajuste do usuário: "quando ele se zangar poderíamos ter que esconder os robôs, ou então
eles seriam atingidos o que deixaria eles lento por um período" — leitura do maestro, a afinar na entrega: a birra avisa
antes; o jogador pode mandar os Bibopzis se protegerem (um toque); os que forem atingidos ficam lentos por um tempo.
Bibopzis continuam figurinhas (margem de GPU de 0,2 ms na IR.4). O save muda de formato (sem jogadores reais ainda).
Precisa de uma entrega no kit com os movimentos do Bibopzi (andar de lado e de frente, abaixar e pegar, carregar,
proteger-se, atingido/tonto) e posições em tempo de execução no palco (pedido K.x 2); o jogo troca as regras e refaz a
economia no simulador em paralelo, e só mostra ao usuário com os dois prontos. Segunda opinião (fable): concordou com a
direção, pedindo carga por viagem e o registro da reabertura da P2. Resposta do usuário: "B, Gostei muito da ideia da
birra do chefão, isso cria algo diferente no mapa e não simplesmente um bixo gigante chorando".

### 2026-12-06 — A1 — Capturas da cena de palco (IR.3) aprovadas e direção da restauração visual — usuário

O usuário aprovou as capturas da IR.3 (página privada de prévia; gate 3× já PASS com MSAA 2×) e gostou da arte. Pedido
de arte para depois, nas palavras dele: o terreno começa todo de terra; **à medida que uma área é limpa, aquela parte
ganha vida** (relva, flores, um lago), mostrando a restauração do ambiente durante a limpeza, e não só no fim; **atrás do
vilão, um céu pintado, talvez montanhas**, algo que mostre a beleza do mundo lá fora, que é o que se busca limpando.
Prioridade decidida pelo usuário: **jogabilidade primeiro (IR.4), melhoria visual depois** numa entrega de arte própria.
Decisão técnica do maestro que acompanha: a IR.4 já organiza o terreno em áreas cujo estado visual segue a limpeza
(como dado, em lote), para a entrega de restauração só trocar a arte; a restauração progressiva e a paisagem do fundo
viram uma entrega de arte depois da IR.4 e antes da IR.5 (os terrenos 2–3 já nascem nesse padrão).

### 2026-12-06 — D1 — Ficha de arte do jogo — A (vilão Montão) — usuário

Texto aprovado (o da ficha D1 acima, sem ajuste): a arte do IdleRecycling segue `docs/ficha-de-arte.md` de 2026-12-06.
O vilão é o **Montão**: o próprio monte de lixo, com rosto, braços e um cone laranja na cabeça, que encolhe e muda de cara
a cada fardo vendido (bravo, preocupado, derrotado). As quatro máquinas trocam de modelo nos níveis 10, 25 e 50 (madeira
com manivela → metal azul-aço com rebites → faixas de segurança e giroflex → maior e dobrada). Os Bibopzis usam capacete
de obra, boné, capacete de mineiro e chapéu de palha, nas pinturas laranja/marinho, verde/amarelo, roxo/menta e
vermelho/creme. O terreno 1 é um lixão de terra e poeira quente que vira um parque verde de céu azul com um lago onde
estava o monte. Fonte Baloo 2 ExtraBold (SIL OFL 1.1). Som por código, groove de oficina no lixão e mais leve no parque,
sem sino nem xilofone. Público 13+ com humor, sem cara de infantil. Resposta do usuário: "A, Montão".
Condições da segunda opinião, a conferir nas capturas da IR.3: o rosto do Montão legível no tamanho pequeno e o parque
sem cara de infantil. O Barão Urubu fica guardado como possível chefe de um terreno futuro (não decidido).

### 2026-11-22 — P1 — Jogo incremental próprio sobre o kit — A (jogo novo) — usuário

Registrada no motor ([`studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md), P1). Ideia do Banco de Ideias
("Modo idle incremental: fábrica de minérios"): itens descem um percurso, passam por estações que aumentam o valor e
são vendidos no fim, com melhorias, estágios e anúncio recompensado de multiplicador. Opções: A — jogo novo,
repositório próprio sobre o studiokit; B — modo dentro de um runner; C — adiar. **Resposta do usuário: A.** Tema,
nome, visual, save e application ID são do jogo novo e não entram no kit; o repositório do jogo foi criado pelo
usuário.

### 2026-12-06 — P2 — Tema: reciclagem de lixo com a meta de limpar o terreno — usuário

Registrado no Banco de Ideias (artefato `e73dcb54-d481-40b7-ad92-a8fc9f6ee659`, documento `ideias/idle-fabrica-minerios`).
O jogo, como o usuário fechou (não reabrir):

- Tela vertical com tudo visível. Em cima o terreno com o monte de lixo; o lixo cai num funil e desce **uma linha
  só**: funil → esteira → triturador → prensa → fardo vendido. Embaixo o dinheiro e a barra "terreno limpo: X%".
- 1 moeda, 4 melhorias: **Funil** (mais lixo por segundo), **Esteira** (lixo anda mais rápido), **Triturador**
  (processa mais e cada fardo vale mais), **Bibopzis** (compra mais um robozinho do estúdio que trabalha na linha e
  tira o gargalo; aparecem um a um).
- Máquinas trocam de modelo e ficam visivelmente maiores/mais rápidas em níveis marcados (ex.: 10, 25, 50).
- Barra em 100% → o terreno vira parque, comemoração, próximo terreno (praia, rio, cidade…). É a progressão por
  estágios; **sem prestígio na v1**.
- Anúncios premiados: 2× ganho por 2 min e 2× ganhos offline.
- Fora da v1: separar por material, gemas, caminhões, gerentes, mapa da cidade, eventos.
- Diferencial contra Trash Tycoon, Garbage Tycoon e Idle Recycle (todos de gerir empresa por menus): linha única à
  vista, o antes e depois do terreno, os Bibopzis.
- Nome da loja ainda não decidido (sugestões: Scrap Bots, Trash to Park); "IdleRecycling" é o nome provisório interno.

### 2026-12-06 — T1 — Projeto Unity igual aos outros jogos do kit — técnica — decidida pelo maestro

Unity 6000.6.7f1 na raiz do repositório, URP com um renderizador, Android, retrato, só o Input System, SDK mínimo 26
(o mesmo do match-3 e do Runner vs Tower). Kit pela pasta ao lado (`file:../../studiokit/com.jungledegree.studiokit`,
0.29.0 nesta entrega) e o OpenUPM só para `com.google`. Manifest enxuto: o Unity, ao criar o projeto do zero, injeta
pacotes padrão (compras, analytics, timeline, IDE…); foram tirados. Assemblies: `JungleDegree.IdleRecycling`
(jogo), `.Economy` (números e contas da linha, sem `MonoBehaviour`), `.Editor` (configuração em batchmode) e `.Tests`
(EditMode). Configuração repetível por `ProjectSetup.ConfigureAndQuit` (rodar de novo não muda nada). Identidade
provisória: produto "IdleRecycling", application ID de desenvolvimento `com.jungledegree.idlerecycling.dev` (o
definitivo é a D2). Cena de entrada vazia (`Assets/IdleRecycling/Scenes/Main.unity`, só câmera e luz). O APK de
desenvolvimento, o SDK de anúncios com o App ID de exemplo público do Google e os templates do Gradle entram na cena de
palco (IR.3), a primeira entrega que roda no aparelho.

### 2026-12-06 — T2 — Nomes: código em inglês neutro, documentos em português — técnica — decidida pelo maestro

O código chama as melhorias pelo papel (`Hopper`, `Belt`, `Crusher`, `Helpers`); os documentos, os CSV e o jogo usam os
nomes do jogador (Funil, Esteira, Triturador, Bibopzis). Pastas e assemblies usam o nome provisório `IdleRecycling`;
trocar o nome da loja (D2) não obriga a renomear pastas (o application ID e o nome do produto ficam em
`GameIdentity`). Entregas numeradas `IR.x`; pedidos ao kit continuam `K.x` no plano do kit.

### 2026-12-06 — T3 — Lista de termos de isolamento — técnica — decidida pelo maestro

`Assets/Editor/StudioKitIsolationTerms.txt`, lida pelo `EngineIsolationValidation` do kit: nomes do jogo (provisório e
os candidatos da loja), o application ID, a pasta `Assets/IdleRecycling`, o tema em inglês e em português (lixo,
reciclagem, sucata, entulho, aterro, triturador, fardo, prensa…) e "tycoon" (concorrentes). Ficam fora, de
propósito: "recycled" e "garbage" sozinhos (o kit já usa no sentido de pool e de coletor de lixo da memória),
"conveyor"/"esteira"/"funnel" (papéis genéricos do `ItemFlow`) e o nome dos Bibopzis (personagem do estúdio, que vai
para o pacote de conteúdo do kit na K.v4f, não deste jogo). O `TestProject` do kit tem a própria lista com os termos de
todos os jogos; atualizá-la é escrever no repositório do kit: fica pedido para a próxima entrega K (anotado no plano).

### 2026-12-06 — T4 — Modelo da linha — técnica — decidida pelo maestro

**Revista pela T12 (IR.4c, decisão D4):** a fórmula abaixo foi trocada por `min(máquinas, o que os Bibopzis trazem)`;
vale o resto (modelos, triturador, terreno). Texto original:

A linha anda no passo da máquina mais lenta: `itens/s = min(funil, esteira, triturador) × (1 + 0,25 × Bibopzis)`.
Cada máquina rende `base + passo × nível` e dobra a cada troca de modelo (níveis 10, 25, 50, 100, 150, 200, 300). O
triturador soma capacidade e valor do item (+10% por nível, × 1,25 por modelo). Os Bibopzis (até 8, um a um) aceleram
a linha inteira; na tela, ficam onde está o gargalo. A prensa e o fardo são a saída visível da linha, não melhorias
(as 4 melhorias da P2). O terreno conta itens limpos; melhorias e dinheiro seguem de um terreno para o outro. Conta
em [`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs), sem estado e sem alocação, sobre a
`IncrementalEconomy` do kit; números em [`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs). Alternativa
descartada: Bibopzi que sobe só a máquina do gargalo até a seguinte (com as máquinas equilibradas não faria nada, e o
jogador não veria o efeito).

### 2026-12-06 — T5 — Curva de economia e alvos, medidos por simulação — técnica — decidida pelo maestro

**Atualizada na IR.4c (T12):** sete cenários (mais o casual que protege) e um alvo novo; números atuais em
[`economia.md`](economia.md). Texto original:

Os números e os alvos estão em [`economia.md`](economia.md): primeiro parque em 10–15 min (dentro da primeira sessão),
terreno 2 em 20–40 min, terreno 3 em 60–120 min de jogo ativo (12–48 h de relógio jogando em sessões), primeira troca
de modelo antes de 6 min, primeiro Bibopzi antes de 12 min, nunca mais de 1 min sem compra no terreno 1. Medidos por
`Tools/economy-sim`, um programa .NET que compila os arquivos de economia do jogo e o `Incremental` do kit (a mesma
fonte que o Unity compila) e joga seis cenários determinísticos (casual, eficiente, com e sem anúncio, em sessões). O
`check` do simulador é parte da validação de toda entrega que mexer na economia. Sem protótipo visual: a simulação
mede o mesmo e não produz nada que possa ser mostrado como jogo. O terreno 4 em diante (parede em ~8,5 h ativas) fica
para a entrega de economia fina.

### 2026-12-06 — T6 — Ganhos offline pagam só dinheiro — técnica — decidida pelo maestro

Teto de 2 h, 25% da renda, mínimo de 60 s; o anúncio na volta dobra. A barra do terreno só anda com a linha à vista:
o jogador nunca volta e encontra o parque já revelado, e a festa acontece com ele olhando. Com 25% e 2 h, a volta vale
30 min de jogo (60 com anúncio) e, na mediana dos terrenos 1–3, mais de 20 melhorias das mais baratas. Alternativa
descartada: creditar a limpeza offline (com 50% o terreno inteiro se completava fora do jogo a cada volta).

### 2026-12-06 — T7 — Anúncio 2× dobra o dinheiro, não a limpeza — técnica — decidida pelo maestro

"2× ganho por 2 min" (P2) vale para o dinheiro; assistir de novo acumula até 4 min. Com um anúncio a cada 5 min de
jogo, o terreno 3 sai 11–13% mais cedo: ajuda sem ser obrigatório. Limite diário e espaçamento das ofertas ficam para
a entrega de anúncios.

### 2026-12-06 — T8 — Prévias de arte por script no Blender, sobre a fábrica do kit — técnica — decidida pelo maestro

As prévias da ficha de arte (IR.2) saem de `Tools/blender/`: `ir_geometry.py` (formas chanfradas, torno, bolhas, tubos,
em Python puro e sem modificadores), `ficha_models.py` (os modelos, gravados como dados simples pelo `simple_mesh.py` do
kit; o `run.sh` do kit confere que duas rodadas dão os mesmos bytes) e `ficha_render.py` (o traço do padrão: dois tons
com borda dura e sombra violeta, brilho pequeno, contorno de tinta por casca invertida, luz de cima e da esquerda). As
imagens (`docs/ficha-de-arte/*.png`) são versionadas com os scripts; os dados intermediários dos modelos ficam em
`C:\temp\idlerecycling\ficha\models`, porque são prévias e não entram no jogo: a cena de palco (IR.3) refaz os modelos
aprovados como dados do jogo, com o validador de hash do kit e orçamento de triângulos para o aparelho. A fonte da
prévia é conferida pelo SHA-256 da Baloo 2 ExtraBold que o estúdio já registrou (OFL 1.1); nada é copiado de outro
jogo. Alternativa descartada: montar as prévias no Unity (exigiria a K.v4f e a cena de palco antes da decisão de arte
que as destrava).

### 2026-12-06 — T9 — Bibopzi sem os chapéus da ficha até o kit tê-los — técnica — decidida pelo maestro

A ficha D1 pede os Bibopzis com chapéus de trabalho (capacete de obra por padrão, mais três) e a pintura "Obra"
(laranja #FF8A2B, peças azul-marinho #2E4A7A). O elenco do estúdio (`com.jungledegree.studiocast` 0.2.0, K.v4f) só tem
os chapéus `base`, `chef`, `heli` e `fire`, e a regra 6 proíbe fazer o personagem fora do kit. A cena de palco usa o
Bibopzi `base` com a pintura "Obra" (corpo tingido, peças pelo `_AccentColor`), em pose de festa ao lado do triturador.
Os quatro chapéus da ficha viram um pedido `K.x` ao `studiokit` (capacete de obra primeiro); quando o kit os tiver, basta
trocar `StageScene.Hat`. Alternativa descartada: modelar o capacete no jogo (quebra a regra 6 e o isolamento do
personagem).

### 2026-12-06 — T10 — Técnica da cena de palco — técnica — decidida pelo maestro

- **Modelos como dados:** `Tools/blender/stage_models.py` reusa os construtores aprovados na ficha
  (`ficha_models.py`) e grava os modelos do jogo em `Tools/blender/out/*.json` (formato simples do kit); o `run.sh` do
  kit confere que duas rodadas dão os mesmos bytes (`../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh
  Tools/blender/stage_models.py Tools/blender/out "[stage]"` → PASS). As máquinas são as do **nível 1** (madeira com
  cintas, `tier 0` dos scripts), como pede a IR.3; a imagem "terreno antes" da ficha usou o nível 10. No Unity,
  `StageModels` confere o hash dos scripts (`SimpleMeshData.Problems`) e o orçamento de triângulos de cada modelo e do
  palco (corpos ≤ 60 mil; hoje 45 108).
- **Traço:** `StudioKit/ToonVinyl` em três materiais (fosco, metal, plástico: só o brilho muda), contorno de tinta
  #2A2233 por casca invertida (malha soldada com normais médias, feita no Editor), sem mapa de sombra: as sombras
  longas e violeta do sol baixo são uma malha só, projetada no Editor ao longo da luz (`PlanarShadow`, um draw, nada
  por quadro). Peças deitadas no chão (poças, tábuas) não fazem sombra. Em volta do lote, um "avental" da mesma terra
  esconde a borda do bloco em qualquer formato de tela.
- **Câmera:** campo de visão horizontal fixo (22°), para a linha ter o mesmo tamanho em todo celular; num celular mais
  alto que 16:9, 75% da vista a mais vai para baixo do HUD e só 25% para o céu (`PortraitFraming`).
- **HUD:** peças do kit (`UiBuilder`, `ClayUi`) num canvas de câmera 1080 de largura, na coluna de 60 de margem e 24 de
  espaço: dinheiro, barra "TERRENO LIMPO" e as quatro melhorias de dois em dois; a que o dinheiro paga fica no verde da
  ação principal, as outras no "indisponível" do kit. Preços tirados de `LineTuning` (nenhum número da economia no HUD).
- **Aparelho:** 30 qps alvo (`GameBoot`), sem HDR; MSAA 2× e escala de render 1,0, decididos pelo gate (com MSAA 4×
  a GPU deu p95 14,5 ms, acima dos 11 ms; com MSAA 2× deu 9,8–10,0 ms, gate 3× PASS em 2026-12-06); o build de
  desenvolvimento lê `-irMsaa`/`-irRenderScale` do comando de abertura, com os valores validados, para medir opções
  numa instalação só; o build de desenvolvimento liga as estatísticas de quadro e
  o medidor do kit (`DevFrameTimingProbe`). O gate 3× decide.
- **Pacote do TMP:** o import de `.unitypackage` do Editor é adiado em batchmode; a configuração escreve os arquivos dos
  recursos essenciais do TMP direto do pacote do uGUI (`UnityPackageFiles`, só dentro de `Assets/TextMesh Pro`).

### 2026-12-06 — T11 — Técnica da fatia jogável (IR.4) — técnica — decidida pelo maestro

- **Sessão pura:** `LineSession` (em `Economy`, compila também no simulador) junta economia, terreno e save. A linha
  não paga sozinha: o que chega na pilha é entregue a `Deliver(itens)` (dinheiro = itens × valor do triturador; limpeza
  = itens), o mesmo modelo do simulador. Save `IR1:` (`IR2:` desde a IR.4c, T12) + texto do `IncrementalSaveCodec` do kit em `PlayerPrefs`
  (`IdleRecycling.Line`), gravado a cada compra, a cada 10 s e ao pausar; um save inválido (versão, tamanho, formato,
  valores) é recusado sem mudar nada e o jogo começa do zero. Ganhos offline ficam para a IR.6 (o save já guarda a hora).
- **Linha visual em lote:** `ItemFlowSimulation` do kit num caminho de segmentos (do Montão ao funil — desde a IR.4c, da boca do funil: T12 — esteira,
  triturador e prensa como estações, pilha). Na tela passam no máximo ~5 itens/s: cada item visível vale um lote de
  itens reais (`BatchFor`), então a economia é a mesma em qualquer velocidade. O tipo de lixo sai da posição na fila
  (sem estado por item); a esteira de modelo melhor acelera tudo 20% por modelo; cada segmento sobe com o modelo da
  máquina dele. Desenho pelo `ToonInstanceDraw` do kit (a rota do aparelho: um buffer ou blocos de 256), corpo e
  contorno das mesmas instâncias, materiais `ToonVinyl`/`ToonOutline` com a palavra-chave de instâncias.
- **Áreas do terreno como dado (A1):** `TerrainAreas` tem 6 áreas em ordem de limpeza e 60 peças de lixo soltas (seis
  tipos, semente fixa, fora do corredor da linha); o estado de cada área (0 suja, 1 limpa) sai da fração limpa
  (`TerrainCleanup`), e cada peça encolhe e some na sua vez. Tudo em arrays, um laço e um desenho por tipo; nenhum
  componente por área ou por peça. A IR.4b troca só a arte de cada área (relva, flores, lago) lendo o mesmo estado.
- **Modelos das máquinas e humores do Montão:** os 4 modelos de cada máquina e os 3 humores estão na cena, um ativo
  (troca por `SetActive`, sem criar nada), cada um com sua sombra projetada no Editor. O Montão fica preocupado aos
  34%, derrotado aos 70%, encolhe até 62% e afunda na festa.
- **Bibopzis um a um** (substituído na IR.4c pelo `HelperCrew` da T12): o `BibopziStage` do kit tem as figuras fixas; a cena guarda um palco por número de ajudantes
  (0 a 8) e só o do número atual fica ativo. Pedido ao kit (K.x): contagem visível e posições em tempo de execução num
  palco só.
- **Festa:** "VER O PARQUE" no lugar da barra aos 100%; o Montão afunda, confete (partículas do Unity emitidas por
  código, malha de lasca do kit), fanfarra e o cartão do parque com "PRÓXIMO TERRENO". Números e palavras saltam da
  pilha pelo `FloatingLabelPool` do kit; textos escritos de buffers fixos (`HudText`), só quando mudam.
- **Som:** `Tools/audio/line_sounds.py` sobre o `synth.py` do kit (8 efeitos e 2 músicas, determinístico,
  [`licencas.md`](licencas.md)); `GameAudio` do kit com o tema do jogo (`LineAudio`): groove do lixão enquanto a linha
  trabalha, fanfarra e música do parque na festa; os papéis do kit que a linha não usa recebem o som mais próximo.
- **Medida no aparelho:** o build de desenvolvimento lê `-irFresh` (começa do zero) e `-irAutoplay` (o jogador casual
  da economia: a cada 20 s compra o mais barato que pode; revela o parque e registra `[Autoplay] park 1 at …`), para
  cronometrar o primeiro parque no celular.

### 2026-12-06 — T12 — Técnica do laço D4: Bibopzis carregam, o Montão faz birra (IR.4c) — técnica — decidida pelo maestro

- **Modelo da linha (substitui a fórmula da T4):** `itens/s = min(aguenta, chega × trabalho)`, com
  `aguenta = min(funil, esteira, triturador)` e `chega = Bibopzis × carga / viagem`;
  `carga = carga base × (1 + 0,15 × soma dos níveis das máquinas)`, para a carga acompanhar a linha sem uma melhoria
  a mais. O gargalo é uma máquina ou os Bibopzis (`LineRates.Bottleneck`). Os Bibopzis começam em 1 e vão até 40 (a
  melhoria conta os comprados). Números em `LineTuning`, conta em `LineModel` (sem estado).
- **Birra como estado puro:** `LineCrew` (em `Economy`, compila no simulador) faz o ciclo calma → aviso → arremesso,
  com proteção (um toque, só no aviso ou no arremesso), atingidos lentos por um tempo e o lixo perto depois da birra
  (viagens mais curtas). Quem é atingido sai de `(índice + birra) % hitOneIn` — determinístico, sem sorteio, igual no
  jogo e no simulador. O fator de trabalho multiplica só o que chega, nunca o que as máquinas aguentam. Terreno novo
  e save carregado recomeçam a birra calma. O simulador ganhou o cenário "casual que protege" e o alvo "proteger vale
  a pena" (0,5–30% mais rápido no terreno 1). `hitOneIn = 1`: com menos punição, proteger não compensava.
- **Save `IR2:`** (decisão D4: sem jogadores reais, o formato muda); `IR1:` e qualquer outra versão são recusados e o
  jogo começa do zero. A birra não é salva.
- **Bibopzis em tela:** um `HelperCrew` só, sem palcos por número: até 8 figuras (o resto é número no HUD) em
  arrays planos, cada uma numa viagem (andar até o lixo → pegar → carregar → despejar no funil, `CrewTrip`) cujo
  tempo é o da economia (mais lento se atingido, mais curto com lixo perto), então o que se vê é o que a linha
  recebe. Alvo: lixo arremessado perto da linha primeiro, depois peça do terreno, depois o pé do monte — sempre do
  lado da linha em que o Bibopzi está (nunca atravessa as máquinas). Um ponto de despejo por Bibopzi em volta do
  funil. Ao abrir o jogo as viagens se espalham pela razão áurea (ninguém anda em passo). Sombras e cargas por
  `InstancedBatches`. Os 8 assets `Crew N Shadows` e os palcos por número saíram.
- **Movimentos do kit (K.26, kit 0.31.0 e studiocast 0.3.0):** as figuras são um `BibopziStage` do kit na folha de
  movimentos do chapéu `base` (só esse chapéu: ~3,9 MB no Android; pintura "Obra", T9), com 8 figuras extras e
  `Visible` = Bibopzis mostrados. O `HelperCrew` decide e o palco desenha: a cada quadro `SetPlace` (pés e rumo da
  caminhada: o shader escolhe a direção vista na tela), `SetPose` e `SetLook`, sem alocar. `CrewMove` (Stand, Walk,
  Pick, Carry, Drop, Cover, Dizzy) é o que o jogo pede e `HelperCrew.PoseOf` é o único lugar que o vira clipe: Walk,
  Carry (o clipe já leva o pacote), Pick, Drop → Cheer (braços para cima; o saco sobe e cai no funil), Cover →
  Protect, Dizzy (nos primeiros 2,5 s do golpe, parado; depois anda devagar). Despejar, proteger e esperar olham para
  a câmera; o resto olha para onde vai. A viagem continua com o tempo da economia (8 s), então o passo nem sempre
  bate com o chão: a velocidade sem deslizar do kit (`WalkSpeed` 0,62 m/s × tamanho) fica para a IR.4b (escolher alvos
  pela distância ou ajustar a fatia de caminhada). Antes do K.26 a sessão usou provisoriamente a folha de corrida
  (`CrewFigures`, removido).
- **Arremesso:** `TantrumView`, um pool fixo de 8 peças (Hidden → voando → no chão → reservada por um Bibopzi) com
  os modelos de lixo da linha; uma cai em cada Bibopzi atingido (o "bonk"), o resto em pontos perto da linha; as que
  ninguém pegou somem quando o lixo perto acaba. O Montão treme no aviso e arfa no arremesso, sempre com a cara
  brava. Nada criado em tempo de execução.
- **HUD:** faixa no céu, acima do Montão (deixa o vilão à vista), e o botão "PROTEGER!" na cor de perigo logo acima
  do dinheiro, sob o polegar; somem fora da birra. Capturas novas "aviso" e "birra".
- **Som:** `Tantrum` (aviso), `Throw` (arremesso, vibra) e `Bonk` (Bibopzi atingido, vibra), sintetizados por
  `Tools/audio/line_sounds.py` (determinístico, [`licencas.md`](licencas.md)).
- **Linha:** o lixo entra pela boca do funil (despejado pelos Bibopzis); o trecho do Montão ao funil saiu do caminho.

### 2026-12-06 — T13 — Técnica da linha em U e do arremesso (IR.4d) — técnica — decidida pelo maestro

Como a D5 (duas fileiras em U, caminhão só visual) e os pedidos do usuário sobre o Bibopzi entraram no código:
- **Disposição** (`PlayScene`, números todos ali): a câmera olha o lote girada 180° em y, então a direita da tela é o
  -x do Unity (`ScreenRight`). Fileira de cima em z = 1,15, da esquerda para a direita: funil, esteira, triturador e
  o começo do U; fileira de baixo em z = 2,85 (raio do U 0,85 m): a curva volta sobre a prensa, os fardos deslizam até
  o caminhão estacionado à esquerda. As máquinas aparecem a **0,8 do tamanho da ficha** (`LineScale`), para os modelos
  do nível 50 ("maior e duplicado") caberem lado a lado; cada modelo mostrado é um grupo no lugar da máquina (o "pop"
  da troca amassa o grupo a partir de 1), com o modelo da ficha em escala 0,8 e, na esteira, a curva do mesmo nível.
  Os modelos agora são posicionados no frame do pai (corrige o Montão escalado duas vezes, 1,05 × 1,05; agora 1,1 uma
  vez, o mesmo tamanho na tela).
- **Curva** (`belt_curve_1..4`) e **caminhão** (`truck`) por script em `Tools/blender/stage_models.py`, com a varredura
  de perfil `sweep` nova em `ir_geometry.py`; a curva já no tamanho da linha, um modelo por nível da esteira (madeira
  e lona; aço com rebites; guarda-corpo e giroflex; arcos), 4.544–5.970 triângulos; caminhão 5.502. No `ItemPath` do
  kit a meia-volta são 12 cordas retas; a curva anda a 1,1 contra 0,75 da esteira reta (os blocos triturados se
  espaçam).
- **O lixo só entra quando um Bibopzi o arremessa** (`LineFlow.Feed`): cada carga que pousa no funil soma
  `carga × Bibopzis / figuras` itens a um estoque do funil (cabe 6 s do que as máquinas levam; o resto se perde, como
  o excedente da economia), e a linha tira desse estoque no ritmo das máquinas: no longo prazo anda no menor dos dois,
  como `LineModel`. Um passo do jogo é `LinePlay.Step`, o mesmo no jogo e nas capturas.
- **Arremesso visível** (`CrewTrip.Thrown`): no movimento de despejo a caixa fica na mão até 30% do gesto e voa numa
  parábola (0,6 m acima da reta) até a boca do funil (que sobe com o modelo do funil), pousando aos 80%; só então a
  carga conta. O Bibopzi vira para o funil.
- **Caixa de costas:** os quadros de "carregar de costas" da folha de movimentos do kit escondem a caixa atrás do corpo
  (só uma tira laranja aparece). O jogo desenha a sua caixa sobre os ombros, do lado da câmera, quando o Bibopzi anda
  de costas (`HelperCrew.ShowsBack`). Pedido ao kit (K.x 5, no plano): quadros de costas com a caixa visível.
- **Viagem:** pela distância média da disposição nova (3,3 m, pontos de arremesso × áreas) e a velocidade sem
  escorregar do kit, `tripSeconds` 8 → 14 e `baseLoad` 8 → 14 (mesmo lixo por segundo por Bibopzi; `check` PASS,
  [`economia.md`](economia.md)).
- **Caminhão** (`TruckView`): chega de ré pela esquerda (1,6 s), carrega até 6 fardos ou 6 s depois do primeiro, sai
  e volta em 0,8 s; fardos que chegam com ele fora esperam numa pilha e sobem primeiro. O dinheiro e a limpeza entram
  quando ele sai (`LineSession.Deliver`), com o número de ganho e a poeira sobre ele.
- **Birra só no campo:** o lixo da birra pousa só no campo (z < 0,3) e o lixo do terreno também; as máquinas ficam fora
  do alcance. "PROTEGER!" ocupa o lugar do dinheiro e da linha da barra enquanto aparece (some com eles de volta).
- **Enquadramento:** com a linha embaixo, o que um celular mais alto mostra a mais vai 60% para cima (campo, Montão)
  e 40% para baixo (`PortraitFraming.topShare` 0,25 → 0,6).

### 2026-12-07 — T14 — Ordem de desenho do que as peças escondem (gate da IR.4d) — técnica — decidida pelo maestro

O gate da IR.4d deu GPU p95 até 11,1–11,2 ms nas janelas do fim (limite 11) no aparelho de referência, com o celular
frio; o CPU principal ficou em 6–7,4 ms. Medição por partes com um APK de diagnóstico (descartado): sem contornos
−0,5 ms, sem sombras −0,3, sem caminhão −0,3, sem a curva −0,2, com `-irRenderScale 0.9` −2,3 ms. Menos nitidez exige
ficha ao usuário (D6); tirar contornos, sombras ou peças fere o padrão de arte. A causa é o que se pinta à toa: no
mesmo "Geometry" o URP agrupa por material antes da ordem de perto para longe, e o chão, as sombras e os cascos de
contorno eram pintados e depois cobertos pelas peças. **Decisão:** as peças primeiro (2000), depois o casco do
contorno (2001), a folha de sombras (2002, pelo `_QueueOffset` do Unlit do URP, que recalcula a fila ao validar o
material) e por último o chão e a aba (2003, material "Lot1 Ground", igual ao fosco). Tudo é opaco e com teste de
profundidade: a imagem é a mesma (capturas conferidas), só o teste de profundidade descarta antes os pixels cobertos.
Constantes em `StageLook` (`OutlineQueue`, `ShadowQueue`, `GroundQueue`), teste `WhatTheBodiesHideIsDrawnAfterThem`.
Resultado no aparelho: ganho de ~0,05 ms [I: a GPU já descartava o que fica escondido]; fica por ser barato e não mudar a imagem. A falta de margem vai ao usuário (ficha D7).

### 2026-12-07 — T15 — HUD por cima da cena (Overlay) e a opção E do gate da IR.4d — técnica — maestro, verificada por 2 agentes

Decisão do maestro (verificada por 2 agentes independentes): antes de levar a D7 ao usuário, tentar otimizar sem mudar
a imagem. Feito: o HUD passa de `ScreenSpaceCamera` para `ScreenSpaceOverlay` (`StageHud`): é desenhado por cima da
cena pronta, na resolução da tela, fora do MSAA e da escala de resolução da cena; nada no jogo converte posições do
mundo para o canvas. As capturas desenham numa textura, que um overlay não alcança: `StageShots` põe a sua cópia na
câmera (`StageHud.UseCamera`). Imagem igual (capturas conferidas, `PASS shots`). Medido no aparelho: GPU −0,3 ms (birra
11,1–11,2 → 10,9–11,0). Com o HUD em overlay, a escala de resolução rende menos que antes (a 95%, 10,6 contra 9,7 com o
HUD na câmera [I: a cena reduzida passa a precisar de uma textura intermediária e da ampliação]), mas a interface fica
na resolução cheia. As outras alavancas da opção E (contornos em lote, malha mais leve do caminhão, sombras, curva)
mudam a imagem ou cortam desenho; ficam como recursos de cada entrega se precisar (D7). Sombras da luz já estavam
desligadas (distância 0, sol sem sombra).


### 2026-12-07 — T16 — Qualidade adaptável: degraus, sinal e histerese (IR.4g, D8) — técnica — decidida pelo maestro

**O que é.** `QualityLadder` (lógica pura, sem alocação depois de criada) decide o degrau; `AdaptiveQuality` (no objeto
Boot da cena) lê o tempo do quadro e aplica o degrau. Degraus e direção são dado (`StageQuality`, gravados na cena pelo
configurador; teste `TheSceneSteersItsQualityWithTheLaddersData`).
- **Degraus:** 100%, 90%, 80% e 70% da resolução da cena (`renderScale` do URP; o piso de 70% é da D8). Depois, a 70%,
  contornos simples e, por último, sombras simples. O MSAA nunca entra, porque trocá-lo realoca os alvos de desenho. O
  HUD já é overlay (T15) e fica na resolução cheia.
- **O que sai nos detalhes, contra o padrão de arte:** "contornos simples" tira a tinta do cenário
  (`Lot/scenery_lot1/Outline`) e a dos itens desenhados em lote (`StageDetail.SimpleOutlines` no `InstancedLook`).
  "Sombras simples" tira as sombras projetadas do cenário, que foram para uma folha própria (`Lot/Scenery Shadows`, na
  mesma fila da folha das peças, T14). Montão, Bibopzis, máquinas e caminhão mantêm a tinta e a sombra; o lixo mantém o
  sombreado e a sombra de contato. Capturas da mínima conferidas contra a lista "low-cost": nenhum item da lista.
- **Sinal:** o tempo da GPU pelo `FrameTimingManager`. `PlayerSettings.enableFrameTimingStats` fica ligado em todo
  build, conferido no build e em teste. Quadros repetidos são descartados pelo `frameStartTimestamp`. O componente só
  chama `CaptureFrameTimings` quando a `DevFrameTimingProbe` do kit não está no objeto, para não capturar duas vezes por
  quadro. Se metade da janela vem sem tempo de GPU, julga o tempo do quadro inteiro.
- **Histerese:** janelas de 1 s julgadas pelo p95, com 1 s ignorado no começo e depois de cada troca.
  - Com GPU: desce acima de 26 ms e tem folga abaixo de 18 ms. Os 18 ms foram escolhidos para que nem a subida maior
    (70%→80%, ×1,31 em pixels) passe de 26 ms; há teste disso.
  - Sem GPU: desce com o quadro p95 acima de 40 ms (quadros perdidos) e tem calma com ≤ 36 ms.
  - Desce depois de 2 s no degrau. Sobe um degrau por vez depois de 15 s seguidos de folga; sem GPU, tenta subir às
    cegas depois de 60 s.
  - Se desce em até 30 s depois de subir, a subida falhou e a calma pedida dobra, até 240 s. Assim não oscila: em
    30 min são no máximo ~11 tentativas (teste).
- **Argumentos** (só em `DEVELOPMENT_BUILD` e `RELEASE_MEASUREMENT`, validados): `-irQuality max|min|auto|N` fixa o
  degrau; valor fora da escada ou inválido vale `auto`. `-irRenderScale` desliga o ajuste (medição à mão).
  - Testes EditMode (11): descer, subir devagar, entre os limiares nada se mexe, subida que falha, sem sinal de GPU,
    degrau fixo, argumentos e nenhuma alocação ao julgar.
- **Build de medição da loja:** `ProjectSetup.BuildAndroidMeasurementAndQuit` gera um APK sem `DEVELOPMENT_BUILD`, com o
  define `RELEASE_MEASUREMENT`, só para ligar a sonda e os logs. Ele instala como um segundo app,
  `com.jungledegree.idlerecycling.measure` ("IdleRecycling M"), e a identidade do projeto é restaurada depois do build.
- **Achado no aparelho:** `Array.Sort` aloca no runtime do Android. O juízo de cada janela, uma vez por segundo, fez as
  janelas de 5 s irem de 1–3 para 6–9 quadros com alocação. A troca foi por ordenação por inserção num buffer
  pré-alocado, com o teste `JudgingAllocatesNothing`.

**Medido no Xiaomi Mi 9T Pro** (aparelho de referência, primeiro APK; a correção da alocação não muda a GPU):
- Comando: `gate.sh` (o `scene-measure-run.sh` do kit, 80 s e 10 s de acomodação, todas as janelas lidas).
- Frame pacing nos 9 gates: 30,35–30,41 qps, quadro p95 33 ms, 0% acima de 50 ms, 0 quadros perdidos, PSS 236–246 MB.
- GPU p95 da pior janela:

  | Rodadas | GPU p95 | CPU principal p95 | Teto |
  |---|---|---|---|
  | 3× máxima | 11,1 / 10,9 / 10,9 | ≤ 6,9 | 22 |
  | 3× mínima | 7,6 / 7,6 / 7,7 | ≤ 7,1 | 11 |
  | 3× automático | 10,9 cada (ficou no 0) | ≤ 7,3 | — |
  | degrau 3 (só 70%) | 8,0 | — | — |
  | degrau 4 (70% e contornos simples) | 7,4 | — | — |

  As sombras simples rendem quase 0.
- **30 min seguidos no automático** (`-irFresh -irAutoplay`, 09:59–10:33): sempre no degrau 0. GPU p95 por bloco de
  5 min ficou entre 10,6 e 11,1, máximo 12,0; CPU principal p95 até 8,8. Bateria 28,2–29,0 °C, frequência máxima do
  CPU7 sempre 2841,6 MHz (sem limite por calor). Primeiro parque aos 14,85 min.

**Medido no OPPO CPH2791** (D9: o alarme relativo; não aprova nada), com os APKs corrigidos dev2 e release2. Rodadas
de 80 s com birra, num save avançado do terreno 1 (ele cresceu de ~31% para ~88% ao longo das rodadas):
- Frame pacing: 30,3 qps, quadro p95 33 ms, 0% acima de 50 ms, 0 quadros perdidos; PSS 267 MB no dev e 205–215 MB no
  release.
- GPU p95 da pior janela, ao lado do Xiaomi (a proporção é a base do alarme da D9):

  | Rodadas | OPPO | Xiaomi | OPPO ÷ Xiaomi | CPU principal p95 (OPPO) |
  |---|---|---|---|---|
  | 3× máxima (dev2) | 14,1 / 14,4 / 14,5 | 11,1 / 10,9 / 10,9 | ≈ 1,3 | ≤ 6,5 |
  | 3× mínima (dev2) | 4,8 / 4,9 / 4,8 | 7,6 / 7,6 / 7,7 | ≈ 0,63 | ≤ 8,2 |
  | 3× automático (dev2) | 15,2 cada (fica no degrau 0) | 10,9 cada | ≈ 1,4 | ≤ 10,8 |
  | 3× automático, release2 | 13,4 cada (degrau 0, `signal=gpu`) | — | — | ≤ 8,5 |

- A proporção não é linear: o OPPO é 1,3× mais lento na máxima e 0,63× na mínima. [I] A 30 qps em carga leve a GPU Mali
  do OPPO baixa o próprio clock (por isso cerca de 13 ms mesmo na primeira janela), e a resolução e a arquitetura são
  outras. O alarme compara o OPPO com ele mesmo entre builds; a proporção só serve para estimar o Xiaomi.
- **Alocação** depois da correção: no dev2, 1–3 quadros com alocação por janela de 5 s, cerca de 4 KB, como na IR.4d. O
  começo da rodada tem mais (até 8 quadros e 18–20 KB, a carga do save). No release2, 0 quadros com alocação nas janelas
  estáveis.
- **Build sem `DEVELOPMENT_BUILD`** (release2, `RELEASE_MEASUREMENT`): o ajuste roda e o tempo da GPU chega pelo
  `FrameTimingManager`: as linhas `[Quality] status ... signal=gpu gpu p95=12,3–13,2`.
- **Pelo ícone, sem argumentos** (`monkey`), nos dois apps: a cena abre inteira e o ajuste começa no degrau 0. O app de
  medição saiu sem a marca "Development Build" e foi removido; o dev ficou instalado com o save zerado.

### 2026-12-07 — T17 — Técnica do campo maior e do céu (IR.4e, D10) — técnica — decidida pelo maestro

**Enquadramento (`PortraitFraming`).** O mundo é o mesmo em todo celular; muda só a câmera.
- O ângulo da câmera sai de uma conta fechada que prende um ponto do chão a uma altura da tela:
  `θ = depressão − atan((1 − 2y) · tan(V/2))`. O ponto é a frente da linha (`PlayScene.LineBottom`) e a altura é o topo
  do HUD mais 12 px de folga (`StageHud.Top + FramingMargin`). Assim, em todo formato, a linha fica logo acima do
  dinheiro.
- A câmera só recua (busca binária a partir de um pivô, no máximo ×1,3) quando o topo do Montão passaria a faixa do
  aviso de birra (`StageHud.BannerBottom` + 12 px). Isso só acontece no 16:9: câmera ×1,09, a cena aparece a 92%
  (teste `TheLineSitsOnTheHudAndTheVillainUnderTheBannerOnEveryShape`; a D6 dizia 88%, corrigida na nota dela).
- Lê a `Screen.safeArea` em tempo de jogo e reenquadra quando o formato ou a área segura mudam (sem alocação).
- Campo na tela: 16:9 21,7% → 28,6%; 19,5:9 17,8% → 25,0%; 20:9 17,4% → 24,4%; 21:9 16,5% → 23,2%.

**Campo.** `PlayScene.FieldBack = 2,5 m`: o Montão, o ponto do arremesso da birra, os montes, a cerca e os tocos do fundo
vão 2,5 m para trás (o chão e o cenário saem do Blender com `back = FIELD_BACK`). As áreas passam de 6 para 8, em ordem
de distância; os 12 pontos de queda da birra se espalham pelo campo mais fundo.

**Viagem por área.** Detalhes e números em [`economia.md`](economia.md) (seção 1).
- `LineTuning.tripSecondsByArea`: uma viagem por área, a ida e volta no passo das figuras (`CrewTrip.TripSeconds`, que
  agora conta o tamanho da figura, 1,11).
- `HelperCrew` divide a viagem pelos segundos fixos de pegar (1,0 s) e arremessar (1,1 s), não por fração.
- A carga foi de 14 para 17 para o terreno 1 casual ficar em ~12 min.
- Teste `EachAreasTripMatchesItsDistanceAtTheCastsPace`: a tabela bate com a cena (folga de 0,3 s) e só cresce.

**Céu (o "+" da D10).**
- O céu é o degradê do kit (paleta: topo `#9FB4C4`, horizonte na poeira `#E9CFA3`).
- Na frente dele, o modelo `backdrop_lot1` (`Tools/blender/stage_models.py`, `backdrop()`): colinas a −13,6 m e
  montanhas a −19 m, cones e bolhas do `ir_geometry` com sementes fixas, fosco, ~6 900 triângulos, tinta de 0,05.
- O chão longe é um quarto pedaço do avental de terra, de trás da laje até −14 m, sob as colinas.
- Nada vem de IA externa (regra 5).
- A tinta das montanhas entra nos detalhes da qualidade adaptável (sai em "contornos simples", como a do cenário), e
  elas não projetam sombra.

**Ajustes do revisor da D10.**
1. **Folga caminhão–HUD**, conferida nas capturas `aviso`, `birra` e `meio` dos 4 formatos (`StageShots`, pasta
   `C:\temp\idlerecycling\ir4e\d`):
   - as rodas do caminhão ficam ~16 px (0,6% da altura, 21:9) acima da placa do dinheiro;
   - o "PROTEGER!" fica no centro, embaixo da linha, e o caminhão à esquerda, sem se cobrirem;
   - os números de ganho (`StageHud.GainHome`, 150 px acima do HUD, à esquerda) nascem sobre o caminhão, onde a venda
     acontece, e não mudaram.
   - Para a mesa de fardos da IR.4f: o canto entre o caminhão e a prensa já tem a pilha de fardos. A mesa deve ocupar
     esse canto sem descer abaixo das rodas do caminhão; o que não couber sobe pela lateral esquerda do campo.
2. **Saves de 6 áreas carregam com 8:** o save guarda só o progresso do terreno, nunca o número de áreas, então não há
   migração. O teste `ASaveFromTheSixAreaLotLoadsOntoTheEightAreaLot` prova que a mesma fração limpa vale para 6 e 8
   áreas, limpando em ordem (regra 10: chaves e formato iguais, `IR2`).
3. **Economia** (`dotnet run --project Tools/economy-sim -- check`, PASS; o "antes" é o mesmo comando com
   `--set "tripSecondsByArea=14;14;14;14;14;14;14;14" --set baseLoad=14`):
   - terreno 1 casual: 12,6 → 11,8 min;
   - primeira melhoria ao alcance: 6 → 3 s;
   - primeira compra: casual 20 → 20 s, eficiente 31 → 7 s. A 1ª compra não ficou mais lenta.
   - Com 1 Bibopzi, uma entrega a cada 7,8 s na área 1 (eram 14 s) até 26,4 s na última.
4. **Nota de correção na D6** (92% / ×1,09 medidos, não 88% / 14%): feita.

**Validação no Editor:** `ConfigureAndQuit` PASS; EditMode 56/56; `StageShots` PASS; isolamento do kit PASS.

**Medido no OPPO CPH2791** (D9: alarme relativo, não aprova), APK dev da IR.4e:
- **Primeiro parque** com `-irFresh -irAutoplay`: 13,48 min (808,5 s; níveis 35/32/29/7). Na IR.4d eram 14,85 min no
  Xiaomi; o simulador dá 11,8 min ao casual (o automático no aparelho olha a cada 20 s em tempo real).
- **Alarme**, comando `C:\temp\idlerecycling\ir4e\oppo.sh` (o `scene-measure-run.sh` do kit, 80 s, 10 s de acomodação,
  `logcat -G 16M`, `-irQuality max|min`; com birra; save do começo do terreno 2, cheio de lixo). GPU p95 da pior janela,
  sem a primeira:

  | Rodadas | IR.4e | IR.4g (T16) | Razão | Limite do alarme | CPU principal p95 |
  |---|---|---|---|---|---|
  | 3× máxima | 15,9 / 15,8 / 15,8 | 14,1 / 14,4 / 14,5 | ×1,10 | ×1,5 (~22 ms) | ≤ 11,6 |
  | 3× mínima | 5,2 / 5,2 / 5,2 | 4,8 / 4,9 / 4,8 | ×1,07 | ~7 ms | ≤ 11,8 |

  Sem alarme. Pela proporção da T16, ~12,2 ms na máxima e ~8,3 ms na mínima estimados no Xiaomi [I]. Frame pacing nas
  6: 30,3 qps, quadro p95 33 ms, 0% acima de 50 ms, 0 quadros perdidos; PSS 279–283 MB (era 267 MB no dev da IR.4g);
  1–2 quadros com alocação por janela de 5 s, ~4–5 KB, como antes.
- **Pelo ícone, sem argumentos** (`monkey`): a cena abre inteira com céu e montanhas, a qualidade começa no degrau 0, e
  um toque em "FUNIL" comprou o nível 36. Depois o save foi zerado com `-irFresh` (o OPPO recusa `pm clear` pelo
  adb: falta `CLEAR_APP_USER_DATA`), conferido pelo ícone (nível 0, dinheiro 0), e o app dev ficou instalado para o
  aceite do usuário.

### 2026-12-07 — T18 — Técnica das máquinas vivas e da mesa de fardos (IR.4f, D6 item 2) — técnica — decidida pelo maestro

**Peças à parte (opção A do relatório).** O que mexe sai como modelo próprio por script e o corpo fica sem ele:
`ficha_models.py` ganhou chaves que tiram as peças (`belt(cleats=False)`, `crusher(rollers=False)`,
`press(ram=False, filled=False)`; as prévias da ficha não mudam) e `stage_models.py` escreve `crusher_N_roller` (um rolo,
colocado 2× ou 4×), `crusher_4_gear`, `press_1_plate`, `press_1_screw` (o fuso com o volante), `belt_cleat_wood` e
`belt_cleat_steel` e a `bale_table`. As posições dos rolos e engrenagens são as do construtor da ficha
(`crusher_rollers`, `crusher_gears`), repetidas no `PlayScene` (`RollerPivots`, `GearPivots`). As peças que mexem não têm
sombra própria (a do corpo basta). Triângulos: os mesmos de antes nas máquinas (só separados); a prensa perdeu o fardo
modelado dentro (~700); a mesa soma 1 724; as travessas são instâncias (108 cada).

**`LineMachines` (um laço só sobre arrays planos, sem alocação depois do primeiro quadro).**
- `LineFlow` conta, uma vez por passo, o que as máquinas mostram: `PastFunnel` (itens que já saíram da calha do funil),
  `InCrusher` e `PressTop` (a base mais alta de um bloco na prensa). Itens dentro de uma estação ficam em pé (sem girar).
- **Triturador:** os rolos giram um contra o outro (topo para o meio) a 420°/s × a velocidade da esteira só com lixo
  dentro, com 0,35 s para ganhar ou perder velocidade; as engrenagens do último modelo a meia velocidade.
- **Prensa:** a placa descansa a 0,76 m (0,95 da ficha × 0,8), logo abaixo da viga, e desce apoiada no bloco
  (0,166 m acima da base dele), nunca abaixo de 0,356 m; volta a 2,5 m/s; um bloco que entra sob a placa subindo a
  empurra (a placa nunca corta o bloco). O bloco entra a 0,58 m e é prensado até 0,2 m (velocidade 0,55 no caminho). O
  fuso, mais comprido que o da ficha para o volante ficar acima da viga no fim do curso, desce com a placa e gira
  720° no curso inteiro.
- **Funil:** cada item que sai da calha dá uma tosse (o `Squash` da compra com força 0,3, no máximo uma a cada 0,3 s),
  sem poeira (a nuvem na boca da calha saiu a pedido do usuário: poluía a linha).
- **Travessas:** desenhadas em lote (`InstancedBatches`, 2 desenhos) ao longo de trilhas por modelo da esteira (a reta
  e a curva em U, da conta do `curve_path` de `stage_models.py`), uma a cada 0,181·k m (o passo da ficha), na velocidade
  do lixo daquele trecho (0,75 e 1,1 × a da esteira); encolhem nos últimos 6 cm das pontas, como se dessem a volta no
  rolo.

**Mesa de fardos.** `bale_table` (palete de madeira com duas cintas e rebites, metros do Unity) em
`PlayScene.TablePlace` (0,3; 0; fileira de baixo − 0,67), no canto entre a prensa e a traseira do caminhão, atrás do fim
da linha: não desce abaixo das rodas do caminhão (T17, ajuste 1) e fica longe da esteira de cima no maior modelo
(teste). Oito lugares, 2 × 2 × 2, a camada de baixo primeiro. Com o caminhão fora, o fardo pula do fim da linha para a
mesa (0,2 s, arco de 0,45 m); quando ele volta, os fardos pulam um a um, o de cima primeiro, levando cada um a sua parte
do que a mesa guarda; a caçamba cheia para os pulos e o resto espera o próximo caminhão com a sua parte. O caminhão só
parte depois dos pulos (até 8 × 0,2 s a mais por viagem). A economia não muda (nenhum número no `LineTuning`; `check`
PASS).

**Capturas.** O recorte "crop-line" do `StageShots` passou a mostrar a linha em U (desde a IR.4e ela fica embaixo; o
recorte antigo pegava o campo). Novo: 30 quadros da linha trabalhando, 0,1 s entre eles, em `movimento/`, para a página
de aceite.

**Kit.** Nada obrigatório. Um componente genérico de "peças que giram ou vão e voltam" vira pedido K.x só se outro jogo
precisar.

**Ajuste depois da primeira olhada do usuário (2026-12-07).** O usuário pediu para tirar a nuvem de poeira do funil
(feito: só a chamada e a constante saíram; o `Puff` continua nas compras e vendas) e notou a esteira abarrotada e fardos
sumindo quando a mesa enchia. Fatos: o jogo roda em velocidade normal (`Time.deltaTime`, nenhum argumento de tempo; pelo
ícone não há argumento nenhum). O save do OPPO tinha os níveis 6/3/1/2 (funil, esteira, triturador, Bibopzis), 7% limpo.
Medido no Editor com a cena e esse save (`StageShots.Stage`, 60 s): a linha leva **4,2 itens/s** (o triturador no nível 1
é o gargalo; os Bibopzis trazem 16,4/s e o excesso transborda do funil, como a economia conta) e a tela mostrava um item
por item real até 5/s: **41 itens na linha** ao mesmo tempo, e 4,2 fardos/s no fim contra ~1,2/s que o caminhão de 6
levava: a mesa ficava cheia 78% do tempo e cada fardo que chegava então sumia (o valor nunca se perdeu, só o desenho).
Decisão (só visual, nenhum número da economia; `check` PASS):
- **A tela mostra no máximo 2 itens/s** (`PlayScene.ScreenItemsPerSecond`, o `visualRate` do `LineFlow`, que era 5):
  acima disso cada item vale vários (o `Batch` que já existia). No save do usuário cada item vale 3: **14 itens na linha**,
  com folga de uns dois itens entre eles na esteira; no fim do jogo (31/27/24/6) cada um vale 25 e são os mesmos ~14.
- **O caminhão acompanha:** caçamba de duas camadas (12 fardos), ida e volta em 1,2 s (era 1,6) e pulo de 0,2 s (era
  0,3). Teste: com 2 fardos/s por 4 min a mesa nunca enche (`TheTruckKeepsUpWithTheLineSoNoBaleVanishes`); no save do
  usuário, medido, a mesa cheia 0 vezes em 60 s (era 465 de 600 amostras).
- Descartadas: pilha mais alta na mesa (só adia o problema: a 4,2/s qualquer pilha enche); um caminhão a mais (mais
  regra visual e mais desenho para o mesmo efeito).
- Medido depois do ajuste: EditMode 63/63 (o teste novo do caminhão), isolamento e `check` PASS, capturas nos 4 formatos.
  OPPO, uma rodada de 80 s com birra em cada ponta (`oppo2.sh`, a mesma do alarme com 1 rodada): GPU p95 **15,4 ms na
  máxima** e **5,0 ms na mínima** (menos itens na tela: um pouco abaixo de antes), CPU principal ≤ 7,6 ms, PSS 268–272 MB,
  nenhum quadro > 50 ms. Pelo ícone sem argumentos: esteira espaçada, sem poeira, caçamba em duas camadas, um toque em
  "Esteira" comprou (3 → 4).

**Medido (IR.4f).** EditMode 61/61 (o teste do orçamento de triângulos passou a somar os rolos, as engrenagens, a
placa, o fuso e a mesa; continua ≤ 90 000), isolamento PASS, `check` PASS (nenhum número no `LineTuning`). Alarme do
OPPO (D9), APK dev, `C:\temp\idlerecycling\ir4f\oppo.sh` (o `scene-measure-run.sh` do kit, 3 × 80 s com birra em cada
ponta, `-irQuality max|min`): GPU p95 do pior trecho **15,7–15,8 ms na máxima** (IR.4e 15,8–15,9: ×1,0; IR.4g ×1,09) e
**5,2 ms na mínima** (×1,0); CPU principal p95 ≤ 10,3 ms; 30,3 fps médios, nenhum quadro > 50 ms, PSS 274–282 MB;
alocação só em 2–3 quadros por trecho de 5 s (5–22 KB, as mesmas linhas de antes), nenhuma por quadro. **Alarme sem
disparar; nada entrou no `StageQuality.Wire`** (as peças novas não pesam na GPU). Pelo ícone sem argumentos, com o save
do usuário: cena inteira, funil soprando, um toque em "Esteira" comprou (nível 2 → 3) e os fardos da mesa pularam para a
caçamba antes do caminhão vender.

### 2026-12-07 — T19 — Técnica do terreno que revive (IR.4b, D6 item 3) — técnica — decidida pelo maestro

**O chão muda de cor por vértice, sem textura nova.** O topo do terreno saiu do `ground_lot1` (que ficou só com as
laterais da laje) e virou uma grade de 0,25 m feita no Editor (`LotRevival.BuildGround`, ~50 × 70 quadrados), com a cor
de terra (e as poças, de borda suave) nas cores do vértice e a cor de grama (#7DB462 com manchas claras e escuras por
ruído) no UV4. Em jogo, `TerrainRevival` copia a malha uma vez ao carregar e, só quando a limpeza muda, mistura as duas
por vértice num array guardado (`Mesh.SetColors`, sem alocar). A grama nasce do meio de cada área para fora: cada vértice
tem a sua ordem por área (distância ao centro da área / 2,4 m, mais ruído de 0,35 para a borda não sair redonda), e o
verde de cada área é uma rampa suave dessa ordem contra o quanto a área está limpa; o vértice fica com o maior verde
entre as áreas. O lugar do Montão (raio 2,3 m) só fica verde com o parque revelado.

**O que volta, em lote e como dado.** Árvores, arbustos, banco, poste, tufos, flores, pedras do caminho, a cerca pintada e
o laguinho são modelos por script (`stage_models.py`, `park_*`) desenhados em lote (`InstancedBatches`, um desenho por
modelo), com escala 0 → 1 e um pulinho (passa a 1,15 e assenta, 0,45 s) quando a grama chega neles; os tocos e a cerca
quebrada do lixão (`lot1_stump`, `lot1_fence_*`) encolhem até sumir (troca, não soma). O mapa 1 é dado em
`LotRevival` (o que nasce em cada área, o caminho de pedras da linha ao laguinho, a cerca, as poças, as cores, a semente
do espalhado); nenhum componente por área ou por peça. Sombras: árvores, arbustos, banco, poste e cerca têm sombra
projetada própria (malha achatada por modelo, desenhada em lote com o `BlobShadowInstanced`); tufos, flores, pedras e
laguinho não têm sombra nem contorno. Na qualidade baixa (`StageDetail.SimpleShadows`) as sombras das peças saem, junto
com os contornos simples.

**Saiu o `scenery_lot1`** (o cenário fixo de pedras/tocos da IR.3) e a sua malha de sombra: o terreno agora é todo do
`TerrainRevival`. O `StageShots` ganhou as poses "quarto" (25%), "tres-quartos" (75%) e "revelado" (o parque sem o
cartão). Para medir no aparelho sem mexer no save do jogador, uma build de desenvolvimento aceita `-irCleaned <0–1>`
(mostra o terreno nesse ponto e não grava nada).

**Medido (IR.4b, antes da resposta da D11).** EditMode 66/66 (4 testes novos do terreno; os testes renderizam câmera, então
rodam sem `-nographics`), isolamento PASS, `check` PASS (nenhum número no `LineTuning`). Alarme do OPPO (D9), APK dev,
`C:\temp\idlerecycling\ir4b\oppo.sh` (3 × 80 s com birra em cada ponta, `-irQuality max|min -irCleaned 1`: o terreno
100% limpo, todas as peças do parque menos o laguinho, sobre o save do usuário sem gravá-lo): GPU p95 do pior trecho
**15,9–16,2 ms na máxima** (IR.4f 15,4–15,8: ×1,03) e **5,7–6,7 ms na mínima** (IR.4f 5,0–5,2: até ×1,3, abaixo dos ~7 ms
do alarme); CPU principal p95 7,5–12,6 ms (um trecho de 5 s em 12,6; IR.4f ≤ 10,3 — a olhar no marco do Xiaomi [I]);
30,3 fps médios, nenhum quadro > 50 ms, PSS 265–268 MB. **Alarme sem disparar.** Pelo ícone sem argumentos: o save do
usuário intacto (terreno 0%, níveis 26/26/22), cena inteira, um toque em "Esteira" comprou (26 → 27).

**Depois da D11 (A+, IR.4b).** O que a resposta do usuário acrescentou e os cuidados do revisor:

- **A festa de cada área.** Quando `TerrainCleanup.AreaState` de uma área passa a 1 jogando, `TerrainRevival.SetCleaned`
  chama `Celebrate(área)` e devolve quantas áreas fecharam; a `LineGame` toca o `Bloom.wav` (farfalhar e duas notas
  subindo, `line_sounds.py`, sem sino). As borboletas são uma fila fixa de 32 voos (`MaxFlights`), 4 por área, 1,8 s
  cada (depois da D15: 2 por área, menores, que pousam; ver abaixo): uma asa (`park_butterfly_orange|blue`, 380 triângulos, sem contorno nem sombra) desenhada duas vezes, espelhada e
  batendo, num `InstancedBatches` próprio; nada é criado em jogo.
- **Laguinho no meio.** Um `park_pond` a 0,42 nasce com a área 5 (índice 4, frente à direita, ao lado da esteira); o
  lago grande continua só no "Ver o parque". O laguinho cobre quase todo o chão que é só da área 5 (o resto é das
  áreas 1–4, que verdejam antes), então ali ele faz as vezes dos tufos: o teste pede 2 peças pequenas nessa área (o
  laguinho e um canteiro) e 4 nas outras. Um arbusto que encostava na borda dele saiu.
- **Fundo e céu.** O `backdrop_lot1` e o avental do terreno guardam uma cópia com as cores do parque (colinas verdes,
  montanhas mais frias, `LotRevival.BackdropPark`); `TerrainRevival` mistura as duas por vértice e o céu/neblina
  (cinza → #5aa6e0/#cfe6ee) por `Background(f) = smoothstep((f − 0,3)/0,7)`; a borda da laje longe de toda área
  acompanha o fundo, sem emenda.
- **Rotas.** Árvores e postes foram para as bordas: o teste `TreesAndLampsKeepOutOfTheBibopzisWalks...` confere 0,6 m
  de folga de toda rota (centro da área → ponto de entrega → monte) e que nenhuma rota de área posterior cruza o
  laguinho. A garrafa ficou #3E9C93 (verde-azulado mais escuro) para não sumir na grama.
- **CPU.** `InstancedBatches` só reenvia à GPU o visual que mudou (antes reenviava todos a cada quadro);
  `TerrainRevival` só repinta o chão quando a limpeza anda ≥ 0,1% (ou no 0, no 1 e na revelação) e só remonta os lotes
  quando uma peça está pulando ou a qualidade troca as sombras.
- **Triângulos.** `StageBudget` 90 000 → 140 000: o teste da tela mais pesada passou a somar o parque inteiro com contornos
  (árvores, arbustos, bancos, postes, tufos, flores, pedras, cerca, os dois lagos) e uma festa de borboletas: 132 424
  no total, 62 680 do parque. Antes, as copas das árvores, os arbustos e as pedras do lago foram aliviados sem mudar o
  desenho (árvore 1 268–1 348, arbusto 720, lago 1 776). Quem decide é a GPU medida abaixo.
- **Para medir o pior momento**, a build de desenvolvimento aceita `-irButterflies` (a festa de todas as áreas a cada 2 s)
  e `-irRevealAt <s>` (revela o parque nesse segundo, se o terreno estiver limpo); como no `-irCleaned`, nada é gravado.
- **A folga da mínima (pedido do maestro: alvo ≤ ~6 ms).** O último degrau do `QualityLadder` (7 degraus agora) ganhou
  dois detalhes: `sparseGround` (os tufos e canteiros, `LotRevival.GroundCover`, não são desenhados) e `plainCard` (o
  cartão do parque aparece sem o véu que escurece a tela, `AdaptiveQuality.detailVeils`). Medido no OPPO, onde está o
  custo: antes de "Ver o parque", com todas as peças e as festas no ar, a mínima fica em 5,2–5,6 ms; o salto para
  6,5–6,6 vem só com a revelação (lago grande, cartão e véu, desenhados na resolução cheia do HUD). Os tufos e canteiros
  não pesam (com o degrau ralo: 5,4–5,5 antes, 6,5–6,6 depois, igual); o véu pesa ~0,3–0,4 ms (APK de diagnóstico sem véu,
  2×: 6,2). Ficaram os dois, que só mudam o último degrau (celular fraco ou quente): é a alavanca de menor impacto visual;
  o lago e o cartão ficam. O resto do salto é [I] o relógio da GPU, que na mínima trabalha mais devagar (na máxima a
  revelação quase não muda o número).

**Medido (IR.4b, final).** EditMode 67/67, isolamento PASS, `check` PASS (nenhum número no `LineTuning`), compilado sobre
o kit de hoje (0.35.0, studiocast 0.4.0: as entregas K.r1–K.r4 e C.1 entraram pelo `file:` durante a sessão; nada delas é
usado aqui). OPPO (D9), APK dev, `C:\temp\idlerecycling\ir4b\oppo.sh` e `oppo-final.sh`: 80 s por rodada com
`-irQuality max|min -irCleaned 1 -irButterflies -irRevealAt 50` (100% limpo + birra + as 8 festas no ar a cada 2 s + a
revelação aos 50 s e o lago grande depois), janelas de 5 s sem a primeira (carga):
**GPU p95 15,0–15,9 ms na máxima** (3×, 2026-12-07; pior janela = a da revelação; IR.4f 15,4–15,8) e **6,2–6,3 ms na
mínima** (3×, 2026-12-08, com o degrau novo; 5,6 jogando, 6,2–6,3 só com o cartão na tela; alarme ~7); **CPU principal
p95 ≤ 8,0 ms em todas as janelas** (antes 10,8–12,6 em 3 de 6 rodadas; [I] o reenvio de todos os lotes a cada quadro), p50
3,4–6,0; 30,3 fps médios, nenhum quadro > 50 ms. **Alarme sem disparar.** **Alocação:** 4–6 KB em 1–2 quadros por janela
e 18 KB em 2–3 quadros em algumas janelas, que já existiam na IR.4e e no gate da IR.4g (não são deste terreno; [I] o
registro de medição da build dev); **195 KB uma vez, no quadro da revelação** (o toque em "Ver o parque", uma vez por
terreno; gc+1, sem quadro > 50 ms; [I] o cartão e a saída do Montão, caminho anterior a esta entrega). O pico de 195 KB
visto antes da D11 era a troca de orientação da primeira abertura depois de instalar. Nenhuma alocação por quadro.
**Memória (atenção):** em 2026-12-07 o PSS foi 260–268 MB em todas as rodadas; em 2026-12-08 deu 403–406 MB na mínima e 451 MB
na máxima (dumpsys logo após abrir pelo ícone; GL mtrack 139 MB, Unknown 113 MB), acima do limite de 450 MB. O APK de
diagnóstico compilado em 2026-12-07 às 21:00, antes de qualquer commit novo do kit e com o mesmo código, também deu 404 MB
em 2026-12-08: [I] é o estado do OPPO (ligado há 8,5 h, carga média 21, compartilhado com a bancada da K.r0), não o
jogo. Fica para o marco do Xiaomi medir o PSS de novo; se lá passar de 450, a IR.4b volta.
**Pelo ícone sem argumentos (2026-12-08):** cena inteira com a primeira mancha de grama no save do usuário (terreno 5%,
níveis 26/27/22, 9 Bibopzis, 76 mil moedas), um toque em "Esteira" comprou (27 → 28); o app ficou instalado. O save
andou desde a véspera (0% → 5%): ~80 s de uma rodada que abriu sem os argumentos (o app já estava aberto quando o
`am start` chegou: "brought to the front") mais os ganhos offline da noite; nada foi zerado. Desde então cada rodada
fecha o app antes de abrir. **O OPPO caiu do adb duas vezes** (2026-12-07 ~21:02, com a K.r0 usando; 2026-12-08 10:19,
logo depois de um `adb install -r` do APK de diagnóstico, antes do primeiro `force-stop`).

**Depois da D15 (A, ajuste da IR.4b, 2026-12-08).** A festa ficou discreta: `ButterfliesPerParty` 4 → 2 e
`ButterflyScale` 1,9 → 1,2. Cada borboleta sai da grama a 0,55 m do seu poleiro, faz um arco curto (1,3 s, até 0,7 m
de altura), pousa, fica 4,5 s com as asas quase fechadas abrindo devagar e some em 0,4 s (6,2 s no total; a fila de 32
voos não mudou). Os poleiros são dado (`TerrainRevival.perches`, 2 por área), escolhidos na montagem por
`LotRevival.Perches`: canteiros e tufos da própria área, na grama dela (fora da linha e do laguinho) e a mais de 1,1 m
de árvores e postes, que a escondiam na captura; sem candidato, uma busca em anéis em volta do centro da área. O teste
`AnAreasPartyIsTwoSmallButterfliesThatLandOnItsCleanGrass` confere os poleiros, o pouso, o arco e o fim. EditMode
68/68, isolamento PASS, `check` PASS. OPPO (D9), `oppo-d15.sh` (a rodada b da máxima foi interrompida pelo
lado do PC, com o celular conectado, e refeita com `oppo-d15-rest.sh`), mesmo pior momento de antes (as 8 festas a
cada 2 s, que mantêm os 32 voos sempre no ar, mais a revelação aos 50 s), 3× em cada ponta: **GPU p95 16,5–16,7 ms na
máxima** (15,0–15,7 antes da revelação; na véspera 15,0–15,9: ×1,05, [I] o estado do OPPO, que também está com o PSS
alto) e **6,0–6,2 ms na mínima** (antes 6,2–6,3); CPU principal p95 ≤ 8,3 ms, 30,3 fps médios, nenhum quadro > 50 ms.
**Alarme sem disparar.** Alocação como antes: 4–24 KB em 1–2 quadros por janela e 226 KB uma vez, no quadro da
revelação; nada por quadro. PSS 406–416 MB (igual à manhã; segue para o marco do Xiaomi). Instalado com `adb install
-r`: o save do usuário ficou (terreno 2 a 52%, níveis 26/28/22, 9 Bibopzis); pelo ícone, cena inteira, e um toque em
"Esteira" comprou (28 → 29); o app ficou instalado.

### 2026-12-08 — T20 — Técnica da clareza e da birra nova (IR.4h, D12, D13, D14) — técnica — decidida pelo maestro

**O ganho de cada compra é conta pura (D12).** `LineModel.Gain` dá o dinheiro por segundo da linha no nível seguinte
menos o de agora (linha calma, sem birra nem dourado: é o que a compra muda); `LineModel.HelpsNothing` apaga o botão
quando o ganho é zero (abaixo de 0,01/s ou de um milionésimo da renda). Com a esteira em 3,6 itens/s no nível 0, o funil
6 e a esteira 5 empatavam exatamente (8,4 itens/s) e as duas compras davam "+0/s": quem lia o ganho só comprava o
triturador (82%). A base da esteira foi para 3,65 (o teste `NoTwoMachinesEverTie...` confere os níveis 0–160) e o corte
ficou só no zero. O topo do HUD mostra o dinheiro que entrou de fato nos últimos 10 s (`RecentRate`, um anel de 10
segundos inteiros sem alocação; o HUD só reescreve quando o segundo muda). O botão do gargalo (`LineRates.Bottleneck`)
pisca de leve na cor da face; o texto de cada botão é escrito pelo `HudText` só quando muda.

**A birra nova é estado puro em `LineCrew` (D13).** Por Bibopzi, `repairLeft`/`repairLength` (fora 30–60 s, 7 degraus
por `(índice × 5 + birra × 3) mod 7`); `IsStruck(i, birra, hitOneIn)` escolhe os atingidos da última posição para trás
enquanto mais de `minWorkingHelpers` (1) trabalham. A máquina soterrada é `BuriedBy(birra) = birra mod 3` por
`buriedSeconds` (20), a `buriedRate` (0) da sua capacidade; `Unbury()` desentope. O dourado (`goldLeft`, `goldValue`
2,5 × por 15 s) só começa no fim do arremesso e só se a proteção veio antes dele (`lastCovered`, gravado na passagem
aviso → arremesso): proteger no meio do arremesso poupa os Bibopzis mas não paga. `LineSession.Deliver` multiplica pelo
`ValueFactor`; `MachineCapacity` usa a máquina soterrada. Nenhum desses estados entra no save: o formato `IR2:` e as
chaves ficaram iguais, e o teste `ASaveWrittenBeforeD13StillLoads` carrega um save como o do usuário (terreno 2 a 52%,
níveis 26/29/22, 9 Bibopzis) e o grava de volta idêntico. Com o app fechado não há birra (o offline segue a linha
calma). Os números estão no `LineTuning` (calma 80 s, `hitOneIn` 2, conserto 30–60 s, soterrada 20 s, dourado 2,5 ×
15 s); simulador `check` PASS com os alvos novos "proteger encurta o terreno 1 em 15–45%" (casual 26,8%, quem lê o
ganho 28,0%) e "triturador ≤ 55% das compras de quem lê o ganho" (28,7%) ([`economia.md`](economia.md)).

**A arte do que a birra deixa, em lote e sem `Instantiate`.**

- **Lixo dourado:** `item_<tipo>_gold` em `stage_models.py` (`gold_item`): o mesmo item com cada cor levada a uma rampa
  de ouro pela luminosidade (os escuros continuam escuros, o item ainda se lê) e um brilho de quatro pontas; acabamento
  Metal. O `TantrumView` tem as `goldLooks` (mesma ordem das `looks`) nos mesmos lotes e desenha o arremesso dourado
  quando a proteção veio a tempo; a caixa que o Bibopzi arremessa no funil vira dourada (`HelperCrew.goldLoad`) enquanto
  o dourado dura. A caixa no colo da figura é da folha do kit e não muda de cor [I: só a arremessada e a de costas mudam].
- **Bibopzi amassado e conserto, sem pedido ao kit:** a figura atingida fica tonta no lugar (o `Dizzy` do kit), manca
  até a oficina (`CrewMove.Limp`, o andar a 0,6 do passo), espera tonta na bancada com faíscas (o `Puff` com cor e
  tamanho próprios, `EmitParams`) e volta consertada; enquanto está amassada, a pintura fica mais fosca e 8% menor
  (`BibopziStage.SetLook`, que o kit já tinha). A oficina (`workshop`: toldo listrado laranja e creme, bancada com morsa,
  caixa de ferramentas, quadro de ferramentas e almotolia, 4 612 triângulos) fica à direita, acima do U, na faixa entre
  o campo e a linha onde nunca há lixo (`FieldEdge`); 4 lugares de espera ao lado dela.
- **Máquina soterrada:** `BuriedView`, 22 peças de lixo (os tipos da linha com pneu e tábua) numa cúpula sobre a máquina,
  posições fixas por semente; caem uma depois da outra e, no "DESENTUPIR!", voam para fora encolhendo; um lote, um
  desenho por tipo. O botão "DESENTUPIR!" (laranja do cone, a cor de ação diferente do vermelho do perigo) fica em cima
  da máquina soterrada, onde o jogador está olhando, preso dentro das margens; o "PROTEGER!" continua sob o polegar.
- **Faixa do topo:** perigo (birra e máquina soterrada, vermelho), dourado ("LIXO DOURADO! ×2,5 · 13 s", amarelo com
  tinta escura) e conserto ("N BIBOPZIS NO CONSERTO", tinta). A fonte ganhou "×" e "·".

**O Montão fala e vira parte do parque (D14).** Balão do kit (`UiBuilder.Card` com tinta e um rabicho girado 45°),
colocado sobre a cabeça do Montão pela câmera (`MontaoView.Head`) e preso na coluna da tela; 3,2 s por fala, só quando
algo muda (aviso, fim do arremesso com acerto ou dourado, humor que cai, terreno pronto, parque, terreno novo). As
falas (`MontaoLines`, português, rabugentas e secas, sem cara de infantil) se alternam pelo número da birra. No parque,
o Montão afunda e no lugar nasce o **canteiro do Montão** (`montao_bed`, 6 568 triângulos): uma ilha no meio do lago,
o monte coberto de grama e flores, o cone torto e uma cara contente a contragosto (pálpebras pesadas, sorriso torto);
cresce com um pulinho depois do afundar e diz "Até que ficou bonito. Não conta pra ninguém." Terreno novo: o canteiro
some e o Montão volta ("Achou que eu ia sumir?"). Temas e chefes dos terrenos 2–3 ficaram para a IR.5.

**Para medir e capturar.** A build de desenvolvimento aceita `-irTrouble`: com a calma, a máquina da vez fica soterrada,
o lixo fica dourado (`LineCrew.Stage`, só para medida e captura) e a próxima birra vem em 6 s; uma birra sim, outra não,
os Bibopzis se protegem (arremesso dourado) e nas outras são atingidos (oficina). O `StageShots` ganhou as poses
"dourado", "soterrada" e "conserto" e o balão nas poses "aviso", "dourado", "soterrada" e "revelado" (o balão e o botão
são recolocados para cada formato).

**Medido (IR.4h, 2026-12-08).** EditMode 79/79, isolamento PASS, `check` PASS. OPPO (D9), `oppo-ir4h.sh`
(`-irQuality max|min -irCleaned 0.99 -irButterflies -irTrouble`, 80 s, janelas de 5 s, app fechado antes de cada
abertura), o pior momento da T19 mais a birra a cada poucos segundos com lixo dourado, máquina soterrada e Bibopzis na
oficina, 3× em cada ponta: **GPU p95 16,0–16,1 ms na máxima** (antes 16,5–16,7; [I] o estado do aparelho, já que a cena
só ganhou peças) e **5,4–5,7 ms na mínima** (antes 6,0–6,2); CPU principal p95 ≤ 10,0 ms, 30,3 fps médios, nenhum
quadro acima de 50 ms, PSS 404–411 MB. **Alarme sem disparar.** Alocação: na maioria das janelas 4–6 KB em 1–2 quadros, como antes;
em 4 das 114 janelas de jogo houve uma rajada curta de ~1 KB por quadro por cerca de 1 s (23–43 KB em 25–43 quadros,
gc+=0), sem padrão fixo ([I] um evento da birra ou do kit; fica para o Profiler no marco do Xiaomi). Nenhum erro novo
no log (só o `AssetPackManager` de antes). Instalado com `adb install -r`: o save do usuário ficou (terreno 2 a 52%,
mesmo formato `IR2`); pelo ícone, sem argumentos, cena inteira com "+19/s" no Triturador e "NÃO AJUDA AGORA" nos
outros. Logo depois os níveis subiram bem mais que um toque (Funil 26 → 33, Esteira 29 → 33, Triturador 22 → 34; [I] o
usuário jogando no aparelho ao mesmo tempo), e a sessão parou de tocar no OPPO. O app ficou instalado.

### 2026-12-15 — T50 — Painel inicial no lugar do menu ☰ (IR.15a) — técnica — decidida pelo maestro

- **O que mudou:** o botão ☰ e a lista do menu saíram (`MenuHud`, `MenuHudBuilder`, `StageHud`, `LineGame.ToggleMenu`); o painel inicial (`HomeScreen : MenuScreen`) abre a cada abertura do jogo (`menu.OpenHome()`, exceto na corrida da fazenda, que segue direto ao palco). Conteúdo: sementes, AJUSTES, cartão postal do mundo atual (Resources/Postcards, carregado ao abrir e solto ao fechar), "CAMADA N DE M", ciclo e ganho por segundo, barra com %, JOGAR, atalhos MUNDOS / LOJA / EQUIPE / ÁLBUM e a faixa da missão. Mundos, Loja, Equipe e Ajustes seguem como telas de destino e voltam ao painel (X ou Escape); JOGAR fecha tudo; escolher um mundo fecha tudo; o botão de sementes do HUD abre a loja sem voltar ao painel. Ganho offline mantido.
- **Decisões técnicas:** (1) ajustes é uma pílula de texto "AJUSTES/SETTINGS", não um ícone de engrenagem (o glifo pode faltar na fonte SDF); (2) véu do painel a 0,97 (a 0,82 o HUD aparecia atrás); (3) a linha da missão foi extraída para `MissionLine.Write` e é usada pelo HUD e pelo painel (sem duplicação); (4) **ÁLBUM aparece desligado até a 15d**; (5) textos novos `home.layer`, `home.note`, `home.album` em pt e en.
- **Validação:** Configure PASS, EditMode 152/152, isolamento PASS, economia `check` PASS, capturas pt/en em 4 formatos (16:9, 19,5:9, 21:9 e o alto) sem item da lista low-cost e com tudo dentro da área segura.
  **OPPO, sem anúncios** (`-irNoAds -irCleaned 1 -irQuality max -irWorld 2 -irLayer 1 0`, APK de desenvolvimento): PSS com o painel aberto **448 MiB aos 46 s** (464 aos 30 s, ainda subindo; T48 media 441–445 aos 46 s, +3 a +7), depois de tocar JOGAR **422 aos 66 s e 419 aos 86 s**; teto 450 respeitado por pouco, sem folga: a 15b (texturas de pintura) tem de caber nessa margem ou liberar memória. Quadro em jogo (qualidade máxima): CPU principal p95 5–6,3 ms, render p95 ≤ 2 ms, GPU p95 22,0–22,5 ms (limite da qualidade máxima: 22); alocação pontual de 4–85 KB em 1–4 quadros por janela e `gc+` 0–1, mesmo padrão já registrado na T48. Fazenda de celulares: não repetida (só interface; repete-se no gate antes da loja). Aparelho: só o nosso app foi instalado e removido.
- **Ficou de fora:** pintura por peças, álbum e luzes (15b–15d); revisão de limpeza e segurança (15e).

### 2026-12-15 — T51 — 9 pinturas renderizadas do motor, catálogo e carregador sob demanda (IR.15b) — técnica — decidida pelo maestro

- **O que mudou:** `PaintingCatalog` (puro, em `Economy`: id = mundo, luz, semente 1500+índice; 8 peças; nome pt/en por chave `painting.<mundo>.<luz>`; arquivo e recurso por id) e `LineTuning.paintingLayersPerPiece` {1, 2, 3} com `PieceLayersAreValid` (camadas por peça × 8 = camadas do mundo). Script de Editor repetível `StageShots.PaintingsAndQuit` (`StageShots.Paintings.cs`): para cada mundo abre o palco limpo, sem HUD, e para cada luz (manhã, entardecer, noite) troca a luz e a paleta **em memória** (cópias de `ToonVinylLook` e `ToonPalette`: cor e intensidade da chave, ambiente, tinta da sombra, borda, céu e névoa; nada é salvo nem há filtro de imagem), desenha em 1536×2304 com MSAA, reduz a 768×1152 e grava em `Resources/Paintings/Painting_<Mundo>_<Luz>.png`, importado como sprite ASTC 6x6 (Android). O painel inicial passou a mostrar a pintura da manhã do mundo atual, inteira (2:3, sem corte), no lugar do postal: o carregador é o de T35 (`MenuHud.Picture` carrega ao abrir, `Close` solta a textura), sem alocação por quadro. O postal segue só na tela de mundos.
- **Decisões técnicas:** (1) luz por variação do `ToonVinylLook`/`ToonPalette` aplicada depois de `stage.Show` (o `Show` reaplica a luz do mundo); (2) câmera 20% mais perto e centrada no parque para encher o quadro 2:3 (na primeira rodada o parque ocupava só 60% de cima); (3) entardecer e noite reajustados depois da primeira rodada (entardecer lamacento e marrom, noite verde-esverdeada): entardecer mais claro e rosado, noite mais azul; (4) ASTC 6x6 a 768×1152 = 384,6 KB cada (9 = 3,4 MB na memória só quando a pintura está carregada: uma por vez, a do painel).
- **Validação:** `dotnet run --project Tools/economy-sim -- check` PASS; Configure PASS; EditMode **157/157** (`-runTests -testPlatform EditMode`); isolamento PASS; build de desenvolvimento PASS. As 9 capturas lado a lado (3 mundos × 3 luzes) conferidas contra a lista low-cost: sem sombra chapada, sem item de formas simples, luzes distintas e legíveis.
- **Memória (OPPO CPH2791, sem anúncios, `-irNoAds -irCleaned 1 -irQuality max -irWorld 2 -irLayer 1 0`, painel aberto, sem toque; PSS em MiB = TOTAL PSS ÷ 1024):**
  - **Antes (APK da 15a, 2 execuções):** 439 / 450 / 439 / 429 / 430 (15, 30, 46, 60, 90 s) e 447 / 453 / 457 / 446 / 447 / 437 / 434 (20, 25, 30, 35, 40, 50, 80 s). O pico de 450–464 aos 30 s é **transitório de partida**; o estado estável é 430–440.
  - **Explicação do pico:** em 450 MiB aos 30 s: Java 13,6, Native 33,3, Code 72,3, **Graphics 182,2**, Private Other 137,5, System 19,7; aos 90 s o Graphics cai para 159,8 (430 MiB). Contadores da Unity: TotalReserved 402 MB, TotalUsed 188 MB, Gfx 111 MB, texturas 12,9 MB, malhas 20,5 MB, tela 1080×2354, MSAA 2.
  - **Corte tentado e revertido:** escala de render ≤ 0,7 atrás do menu (`AdaptiveQuality`/`MenuHud`): o Graphics caiu ~15 MB mas o total não (444 / 454 / 434 / 433 / 434 em 20, 30, 46, 60, 90 s): sem ganho líquido, revertido. Pela D30 a memória é alarme, então o corte de 15 MiB pedido não bloqueou a entrega.
  - **Depois (APK da 15b, com a pintura carregada):** **447 / 450 / 451 / 455 / 444 / 447 / 438 / 436** (15, 20, 25, 30, 35, 46, 60, 90 s). Dentro da faixa do antes (estável 436–438 contra 430–440; pico 455 aos 30 s contra 450–457): **diferença abaixo do ruído da medida** (o alvo [I] de ≤ +1 MiB não é distinguível do ruído de ±5 MiB entre execuções; a conta direta da textura é +0,4 MiB).
- **APK:** 88 032 232 bytes contra 88 029 259 da 15a (+2,9 KB). Diferença pequena demais para 9 texturas de 384,6 KB: o relatório do build lista cada pintura com 384,6 KB; não investigado por que o APK quase não cresceu (inferência [I]: o conjunto de recursos já estava em uma faixa de preenchimento do bundle).
- **Comandos:** `Unity.exe -batchmode -projectPath C:\projects\games\IdleRecycling -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.PaintingsAndQuit -logFile C:\temp\idlerecycling\ir15b\paintings.log` (esperar `PASS paintings 9`); depois Configure; PSS: `adb shell dumpsys meminfo com.jungledegree.junktopark.dev` com `-e unity '-irNoAds -irCleaned 1 -irQuality max -irWorld 2 -irLayer 1 0'`.
- **Ficou de fora:** peças reveladas, save `P1` e modal (15c); álbum e fundo (15d); revisão de limpeza e segurança, gate da fazenda e aceite (15e).

### 2026-12-15 — T52 — Peças reveladas, save `P1` e modal de peça nova (IR.15c) — técnica — decidida pelo maestro

- **O que mudou:** `PaintingProgress` (puro, em `Economy`): peças ganhas = camadas limpas ÷ camadas por peça (1/2/3 por luz), por (mundo, variante); a variante avança a cada volta ao mundo (1ª manhã, 2ª entardecer, 3ª noite); peças como bits na ordem embaralhada `Slots`. Save versionado `P1:<fundo>:<18 hex>` anexado ao formato `IR3` depois de `~` (formato final em [`economia.md`](economia.md) seção 5), entrada validada (versão, 3 partes, ≤ 48 caracteres, 18 hex; uma parte `P1` presente e malformada recusa a linha inteira, sem mudar nada). Sem migração (D27). UI: painel inicial com a pintura, peças reveladas e silhuetas escuras com "?" (`PaintingView`, revelação de 0,7 s); chip "3/8" com miniatura ao lado da linha de camada; modal "PEÇA NOVA! 4 DE 8" e "PINTURA COMPLETA" (USAR DE FUNDO / VER NO ÁLBUM, ainda ligado só ao fundo), em pool pré-alocado (`PaintingHud`), bloqueia no máximo um toque. Argumento de teste `-irPainting <fundo> <peças> [announce]` validado, nunca toca o save real. Textos pt/en.
- **Decisão técnica T52 (da entrega):** **da 4ª visita em diante nenhuma peça nova é ganha; as nove pinturas são o álbum; o que vem depois é a IR.14.** O painel e o chip continuam mostrando a pintura da noite do mundo depois da 3ª visita (`VariantOf(ciclo)` = 0..2, senão −1).
- **Validação:** `dotnet run -c Release --project Tools/economy-sim -- check` PASS; Configure `PASS configure`; EditMode 177/177 (`total="177" passed="177" failed="0"`); `PASS engine isolation`; capturas `StageShots.CaptureAndQuit` pt/en nos 3 formatos (16:9, 19,5:9, 21:9) com poses `pintura-0/-3/-8`, `pintura-chip`, `peca-nova`, `pintura-completa`, conferidas contra a lista "low-cost" (achados corrigidos: emendas entre capas → `inset = 0`; modal capturado no meio da revelação → `SettlePieceModal`; rótulo inglês no pt → `secondaryLabel` atualizado ao abrir).
- **Memória (OPPO CPH2791, sem anúncios, `-irNoAds -irCleaned 1 -irQuality max -irWorld 2 -irLayer 1 0 -irPainting 6 3`; alarme de 450 MiB, não bloqueia — D30):** painel aos 20/30/45/60 s: **464 / 474 / 462 / 453 MiB** (outra rodada 464/475/464/454); no jogo (depois de tocar JOGAR): **449–451 MiB estável**. APK da 15b no mesmo dia e mesmas condições: 457 / 467 / 457 / 448 MiB (o ruído do antes é de ±10 MiB; a diferença de ~+7 MiB no painel fica na faixa do pico transitório da 15b, 455). Uma leitura de 536–547 MiB nas duas versões saiu com o jogo anterior ainda em segundo plano e foi descartada (reiniciando o app voltou a 453–474). Alocação por quadro: sem alocação nos laços (arrays e pool pré-alocados, sem `Instantiate`/`Destroy`, textos só mudam ao ganhar peça); não medi o Profiler por quadro no aparelho [I]. Tempo de quadro na fazenda fica para a 15e.
- **APK:** 88 033 471 bytes contra 88 032 232 da 15b (+1,2 KB).
- **Comandos:** `Unity.exe -batchmode -projectPath C:\projects\games\IdleRecycling` com `-buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.ConfigureAndQuit`; `-runTests -testPlatform EditMode -testResults <xml>`; `-executeMethod JungleDegree.StudioKit.Editor.EngineIsolationValidation.RunAndQuit`; `-executeMethod JungleDegree.IdleRecycling.Editor.StageShots.CaptureAndQuit -idleRecyclingShots <pasta>`; `-executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.BuildAndroidDevAndQuit -idleRecyclingApk <apk>`; adb `install -r`, `dumpsys meminfo`, `uninstall com.jungledegree.junktopark.dev` (só o nosso app; o OPPO ficou sem ele).
- **Ficou de fora:** álbum e fundo (15d); revisão dos 3 aparelhos da fazenda e o AAB (15e).

### 2026-12-15 — T53 — Álbum, fundo escolhível e resolução da pintura por faixa de aparelho (IR.15d) — técnica — decidida pelo maestro

- **Decisão técnica T53 (da entrega):** cada pintura tem uma variante `_Small` (384×576, ASTC 6x6, gerada do próprio render por `StageShots.SmallPaintingsAndQuit`, sem fonte externa: nada a registrar em `licencas.md`). A qualidade adaptativa (D8) decide qual é usada: `QualityTier.smallPaintings` → `StageDetail.SmallPaintings`, ligada nos degraus de escala no piso e no último; a pintura grande aberta e o fundo trocam de variante num evento (um carregamento, nunca por quadro). O álbum usa a miniatura `_Small` só das pinturas com ao menos uma peça (as bloqueadas são silhueta "???", sem textura). `PaintingLoader` conta referências e descarrega (`Resources.UnloadAsset`) quando o último detentor solta: no máximo uma pintura grande em memória por vez (a do fundo e a do painel são a mesma quando coincidem).
- **Fundo atrás do palco:** `StageBackdrop`, um quad filho da câmera a 97% do plano distante, shader URP unlit próprio (`PaintingBackdrop`, escreve profundidade, `_Cover` recorta o lado longo): só o lugar do céu mostra a pintura, colinas e lote ficam na frente. Sem escolha o quad fica desligado e a textura liberada (comportamento de antes). O fundo escolhido aparece também no painel (a pintura grande de cima é a mesma). **Limite visto nas capturas e no aparelho:** como o céu ocupa só a faixa de cima, o fundo aparece como uma faixa de pintura acima das colinas; se o usuário quiser mais dela, o passo seguinte é baixar as colinas ou trocar o corte (decisão de produto, não tomada).
- **Álbum:** `AlbumScreen` (5ª página do `MenuHud`, atalho ÁLBUM do painel habilitado), grade 3×3 pré-construída pelo builder (nada de `Instantiate` em runtime), visualizador grande com USAR DE FUNDO / TIRAR O FUNDO, tag FUNDO ATUAL. Só pintura completa pode ser fundo (`TryChoose`). Textos pt/en; o "✓" saiu porque a fonte SDF estática não o tem.
- **Argumentos de desenvolvimento:** `-irBackdrop` (usa de fundo a pintura de `-irPainting`) e `-irAlbum` (abre o álbum), só em build de desenvolvimento, sem tocar o save.
- **Validação:** `dotnet run -c Release --project Tools/economy-sim -- check` PASS; Configure PASS; EditMode 178/178 (incl. ScreenFit das poses `album`, `album-pintura`, `fundo`, `fundo-painel` em 4 formatos × pt/en); `PASS engine isolation`; capturas pt/en em `shots\{pt,en}` (16:9, 19,5:9, 21:9).
- **Memória (OPPO CPH2791, sem anúncios, qualidade máxima; alarme de 450 MiB, não bloqueia — D30):** álbum aberto 448/457/442/434 MiB aos 20/30/45/60 s; fundo ligado atrás do painel 447/453/448/435; fundo ligado jogando (JOGAR tocado) 440/437/435. Tudo dentro do ruído de ±10 do 15c. Comandos: `-irNoAds -irCleaned 1 -irQuality max -irPainting 0 8 -irLayer 1 0 -irAlbum` e `... -irBackdrop`; `dumpsys meminfo com.jungledegree.junktopark.dev`.
- **Ficou de fora:** gate da fazenda nos 3 aparelhos, `/simplify`, `/security-review` e a página de aceite (15e); mapa/mundos.

### 2026-12-15 — T54 — Medida final, fazenda D24 e limpeza da IR.15 (IR.15e) — técnica — decidida pelo maestro

- **Limpeza e segurança (commit `2adcd26`):** `/simplify` removeu membros mortos das 15a–15d (`PaintingLoader.Held`, `PaintingSlot.Sprite`, `PaintingHud.ModalPainting/ModalShown`, `LineHud.PieceModalShown`, `AlbumScreen.Viewing`) e corrigiu o comentário de `HomeScreen`; `tempidlerecyclingconfigure.log` da raiz apagado (era só log). Revisão de segurança do que mudou (47ce609..2eb6ee0): **nenhum achado**: o trecho `P1` do save tem tamanho limitado, 3 partes, versão, 18 hex, `TryParse` e índices em faixa, e `chosen` só vale -1 ou pintura completa; os argumentos de desenvolvimento só existem em build de desenvolvimento/Editor e não gravam o save; `PaintingLoader` só abre nomes do catálogo. **Informativo para antes da loja:** `LineSession.TryLoad` rejeita o save inteiro se só o trecho `~P1:` vier malformado (um teste fixa isso); antes da loja vale cair para álbum vazio em vez de recomeçar a linha (hoje é aceitável: save descartável, D27).
- **Fazenda de celulares (D24/D30), uma rodada por aparelho, `ir15e-r1`, build de desenvolvimento** (`devicerun.py run --devices weak,medium,strong --fps 30 --warmup 60 --seconds 420 --shots 90+300 --pss-alarm-mb 450 --criteria "frame_p95_ms<=36,over_50_pct<5,alloc_frames<=360,alloc_max_frame_bytes<=262144,crashed==0"`, sem `pss_max_mb` no critério): **PASS nos 3 na 1ª rodada.**

  | Aparelho | quadro p95 | > 50 ms | quadros com alocação | maior alocação | app fechou | PSS máx (alarme) | CPU p95 | GPU p95 |
  |---|---|---|---|---|---|---|---|---|
  | A06 (SM-A065M) | 35,3 ms | 0,059% | 55 | 222 KB | não | 400,6 MiB | 11,0 ms | 30,1 ms |
  | A36 5G (SM-A366E) | 33,3 ms | 0,019% | 57 | 222 KB | não | 351,6 MiB | 8,2 ms | 23,9 ms |
  | Pixel 9 | 33,4 ms | 0% | 55 | 222 KB | não | 438,2 MiB | 6,0 ms | 19,2 ms |

  PSS abaixo da referência de 450 MiB nos 3 (antes, IR.13: 408, 343, 431); sem alarme. Saída: `C:\temp\idlerecycling\ir15e\farm-r1`.
- **Lacuna do roteiro da fazenda, coberta no OPPO:** o roteiro da fazenda (`farmRun`) pula o painel e o álbum (joga com autoplay e borboletas), então **painel, álbum e fundo não passam por ele**. Para medir alocação por quadro com eles ligados, usei no OPPO (sem anúncios, só instalar e remover o nosso app) as janelas `[DevTiming]` do kit (`adb logcat -s Unity`, janelas de 5 s): álbum `-irAlbum`; fundo `-irPainting 0 8 -irBackdrop`; HUD de peças `-irPainting 0 3`; painel sem argumento. Resultado: **1 quadro com 4 KB por janela de 5 s** (é o próprio `Debug.Log` da janela, o mesmo padrão da T48) e `gc+=0`; picos pontuais de 70–120 KB em 3 quadros (transição de tela) e 774 KB uma vez na troca de qualidade; **nenhuma alocação por quadro** nos laços do jogo. Um solavanco de 132 ms (espera de apresentação da GPU) apareceu uma vez na abertura do painel; não se repete nas janelas seguintes.
- **OPPO CPH2791, build de desenvolvimento, sem anúncios (alarme, D30):** qualidade **mínima** com fundo ligado: GPU p95 **6,9 ms** (≤ 11), CPU principal p95 1,0 ms, PSS 431 MiB; qualidade **máxima**: GPU p95 **17,3–17,4 ms** (≤ 22), CPU p95 7,5–7,7 ms (≤ 11), PSS 426 MiB; álbum aberto: GPU p95 16,7–16,8 ms, CPU p95 6,2–7,3 ms, PSS 433 MiB; HUD de peças: CPU p95 8,0–10,2 ms (janela de transição). Tudo dentro dos alarmes. Script: `C:\temp\idlerecycling\ir15e\timing.sh` (`am start -e unity '-irNoAds -irCleaned 1 <args>'`, `logcat -d -s Unity | grep DevTiming`, `dumpsys meminfo`). App removido do aparelho ao final.
- **Fluxo completo (painel → ganhar peças → completar → usar de fundo → painel):** a lógica por EditMode (178/178: `PaintingProgress`, save `P1`, `TryChoose` só em pintura completa) e as poses do motor `pintura-0/-3/-8`, `peca-nova`, `pintura-completa`, `album`, `album-pintura`, `fundo`, `fundo-painel`; no aparelho, `-irPainting`/`-irBackdrop`/`-irAlbum` (o fluxo por toque no OPPO fica como conferência do usuário no aceite).
- **Validação:** simulador `check` PASS; Configure PASS; EditMode 178/178; `PASS engine isolation`; capturas finais pt/en em `C:\temp\idlerecycling\ir15e\shots` (3 proporções), conferidas contra a lista "low-cost".
- **Ficha de produto para o aceite (não decidida aqui):** o fundo só aparece como faixa de pintura no lugar do céu, acima das colinas. **A** como está; **B** mostrar mais da pintura (baixar as colinas ou trocar o corte). Recomendação: **A agora** (zero risco de memória e de leitura do palco), B depois, junto com a IR.14.
- **Ficou de fora da IR.15:** anúncio premiado (ficha à parte), mapa/mundos com o fundo, modo infinito (IR.14).
- **Nota (IR.18, T59):** a pendência do save malformado `~P1:` está resolvida: um trecho de peças ruim agora cai em álbum vazio e o resto do save é mantido.

### 2026-12-15 — D31 — Música: as faixas novas vencem a escuta cega — usuário (pelo maestro)

Resultado da escuta cega (página privada, 12 s por mundo, volume igualado em −18 LUFS, nova contra atual): **a nova ganhou em 4 de 4 mundos** (Lixão: A era a nova; Praia: B; Ferro-velho: A; Tela inicial: B). Decisão: trocar a música sintética pelas 4 faixas do Stable Audio, **sujeita à condição da T49** (licença do plano Free por escrito: captura da página do plano mostrando uso comercial e/ou resposta do suporte, arquivadas e citadas em [`licencas.md`](licencas.md)). Antes disso nada entra em `Assets/`. Os efeitos sonoros continuam sintéticos até a segunda escuta (Kenney CC0).

### 2026-12-15 — T50 — Música externa: laço por corte, uma faixa por vez, efeitos (IR.16 fase B) — técnica — decidida pelo maestro

- **Laço por corte** nos pontos medidos ([`audio-analise.md`](audio-analise.md)): Lixão 21,991–51,991 s; Praia 23,590–67,227 s (r=0,92, a conferir de ouvido); Ferro-velho 3,600–80,400 s; Início 5,748–79,594 s; fusão igual-potência de 30 ms; sem gerar de novo (0 crédito).
- **Uma faixa carregada por vez** (descomprimida estéreo chega a 13,6 MB; as 4 juntas ≈ 40 MB): Vorbis, *streaming* ou carga sob demanda; mono só se a escuta aceitar. Volume do jogo abaixo do teto das faixas (−14 LUFS, pico 0 dBFS).
- **C2PA:** o bloco de 17.966 bytes de cada WAV fica no original; a conversão para Vorbis o descarta como efeito da conversão, sem remoção deliberada (T49 mantém a pergunta ao suporte).
- **Efeitos:** continuam os sintéticos; alternativa CC0 da Kenney (Impact Sounds, Interface Sounds, Casino Audio), baixada só para fora do repositório. O site da Kenney recusa download por script (HTTP 403 e a navegação do painel foi negada): o usuário baixa os 3 zips pelo navegador dele.

### 2026-12-15 — T49 (adendo) — Resposta do suporte da Stability sobre a C2PA — técnica — registrada pelo maestro

Fonte: e-mail do suporte da Stability (Joshua Lopez, stability.ai) de 2026-12-15 às 19:58, visto em captura pelo usuário e pelo maestro. Texto citado: "Our terms of service prohibit intentional removal of the C2PA watermark. Editing your audio does not constitute intentional removal." **Efeito:** cortar para laço e converter para Vorbis não é remoção intencional; remover o bloco de propósito segue proibido (nunca fazer). A dúvida da C2PA está fechada. **Continua em aberto:** a resposta não trata de uso comercial no plano Free nem de créditos; a condição da T49 fica só com isso (captura da página do plano e/ou nova pergunta ao suporte).

### 2026-12-15 — T49 (adendo 2) — Uso comercial do Stable Audio (Free) confirmado pelo usuário — usuário (pelo maestro)

Palavras do usuário: "Uso comercial já estava confirmado, não se preocupe com isso." **Confirmado pelo usuário em 2026-12-15, para todos os jogos do estúdio; a fonte original não foi vista pelo maestro nem por esta sessão.** Pendente, sem bloquear: o usuário anexa a prova (captura do plano ou e-mail) em `docs/` quando puder; a pergunta ao suporte e a captura do plano deixam de ser necessárias. Com a C2PA fechada (adendo anterior) e o uso comercial confirmado, a **fase C da música está liberada** como proposta de plano. O estúdio registra o mesmo em `studiokit/docs/ferramentas-de-ia.md` (sessão K.sa).

### 2026-12-15 — T55 — Música do Stable Audio no jogo: Vorbis mono pela Unity, duas fontes com troca suave, dados por mundo (IR.16 fase C) — técnica — decidida pelo maestro

- **Faixas:** [`Tools/audio/music_pack.py`](../Tools/audio/music_pack.py) corta o laço nos pontos de [`audio-analise.md`](audio-analise.md) (dados em [`music_tracks.json`](../Tools/audio/music_tracks.json)), funde a emenda em 30 ms (potência igual), mistura para mono e ajusta o nível para −19 LUFS com teto de pico de −3 dBFS (as 4 saíram limitadas pelo pico: −20,3 a −21,0 LUFS). Mesmos bytes em duas rodadas. Só `MusicDump`, `MusicBeach`, `MusicScrap` e `MusicHome` entram em `Audio/`; os originais ficam em `C:\temp\idlerecycling\audio-ia\`.
- **Vorbis:** pela importação da Unity (kit `AudioClipImport`: mono, q0,45, CompressedInMemory); nenhuma ferramenta nova. A normalização do importador de mono é desligada para a música (`StageAudio.KeepLevel`), para o nível do arquivo valer.
- **C2PA:** os WAV do jogo são escritos só com as amostras; não se procura, copia nem apaga o bloco de propósito (resposta do suporte em T49). Registro por faixa em [`licencas.md`](licencas.md); crédito "música gerada por IA (Stable Audio)" na tela de ajustes, pt e en.
- **Motor:** `LineAudio` tem duas `AudioSource` em laço e um `Update` de troca suave (1,2 s, tempo não escalado) que sai na hora quando nada muda; sem alocação por quadro. A fonte que chega a volume 0 solta o clipe, e o clipe do mundo some da memória com o prefab do mundo. Faixa desejada: nenhuma se a música está desligada (IR.8c) ou o jogo foi vencido; a do painel inicial (`MusicHome`) no painel e no cartão do parque; senão a do mundo ativo. Faixa e volume por mundo ficam em `WorldSet` (`music`, `musicVolume`), a do painel em `LineAudio`.
- **Saíram:** `DumpGroove`, `ParkLoop`, `BeachBed`, `ScrapBed` e suas funções em `line_sounds.py` (os 22 efeitos saem com os mesmos bytes). Os efeitos sintéticos ficam.
- **Kit sem música opcional:** `ThemeAudio.Validate` exige `menuMusic` e `runMusic`; o jogo põe `MusicHome` nos dois com `musicVolume = 0`, então a fonte de música do kit fica muda e a de `LineAudio` toca de verdade (sem mexer no kit; possível K.x "música opcional").
- **Medidas (2026-12-15, APK de desenvolvimento 88,64 MB, +0,6 MB):** fazenda, 1 rodada (`ir16c-r1`), os 3 passaram: A06 p95 35,2 ms, PSS 393 MiB; A36 5G 33,3 ms, 349 MiB (referência 343); Pixel 9 33,4 ms, 440 MiB (referência 431); >50 ms ≤ 0,14%, alocação 55 quadros, sem queda. OPPO sem anúncios, qualidade máxima, por mundo: CPU p95 7,1–7,4 ms, GPU p95 19,8–20,0 ms, PSS 433 (Lixão), 440 (Praia), 445 MiB (Ferro-velho) (alarme 450). A36 e Pixel 9 passaram da referência em 6 e 9 MiB, dentro dos +14 MiB previstos (D30: registrar, sem bloquear). Falta o usuário ouvir no OPPO (emenda da Praia, troca entre painel e mundos, volume contra os efeitos).

### 2026-12-15 — D32 — Efeitos sonoros do Impact Sounds: 5 de 6 entram — usuário (pelo maestro)

Palavras do usuário: "novo ganhou em 5 de 6. Bonk: novo; Refused: novo; DigOut: novo; HammerOut: novo; Throw: novo; Tantrum: atual". Decisão: `Bonk`, `Refused`, `DigOut`, `HammerOut` e `Throw` passam a usar os candidatos do Kenney Impact Sounds (CC0; arquivos em [`audio-analise.md`](audio-analise.md)); **`Tantrum` mantém o efeito atual sintetizado** (o aviso da birra dura 3,2 s e o golpe curto não serviu). Entram só na fase C, depois de registrar arquivo e data em [`licencas.md`](licencas.md). A escuta 2 (moeda, clique, compra, prêmio, peças novas, floresce) segue com o usuário.

### 2026-12-15 — D33 — Efeitos sonoros, escuta 2: 5 de 7 entram — usuário (pelo maestro)

Palavras do usuário: "novo ganhou em 5 de 7. Sold: atual; Click: novo; Buy: novo; Reward: atual; NewHelper: novo; NewModel: novo; Bloom: novo". Decisão: `Click`, `Buy`, `NewHelper`, `NewModel` e `Bloom` passam a usar os candidatos do Kenney Interface Sounds e Casino Audio (CC0; tabela em [`audio-analise.md`](audio-analise.md)); **`Sold` (moeda) e `Reward` (prêmio) mantêm o efeito sintetizado atual**. Com a D32, os efeitos novos são 10: `Bonk`, `Refused`, `DigOut`, `HammerOut`, `Throw`, `Click`, `Buy`, `NewHelper`, `NewModel`, `Bloom`; `Tantrum`, `Sold`, `Reward` (e os demais, sem candidato) ficam sintetizados. A integração é a entrega IR.16d, depois da IR.16c (música).

### 2026-12-15 — T56 — Efeitos do Kenney no jogo: WAV derivado do .ogg, nível calibrado por dado, normalização da Unity desligada (IR.16d) — técnica — decidida pelo maestro

- **Premissa da IR.8c conferida:** os ajustes têm som, música e vibração silenciáveis (`SettingsScreen` → `GameAudio.SetSoundMuted`/`SetMusicMuted`; vibração por `GameHaptics.Pulse`, por evento). `PlayExtra` já respeita o mudo; os novos clipes herdam, sem código novo. A vibração dos eventos não mudou.
- **WAV, não .ogg:** o validador do kit (`AudioClipImport.TryValidate`) exige cada clipe como WAV em `Audio/` e registrado em `licencas.md`; a Unity recodifica em Vorbis na importação (como a música). [`effects_pack.py`](../Tools/audio/effects_pack.py) lê o `.ogg` (fora do repositório), corta o silêncio (−55 dB; `DigOut` limitado a 0,7 s), mixa em mono, nivela e grava o WAV com o nome do efeito, de forma determinística, a partir de [`effects_kenney.json`](../Tools/audio/effects_kenney.json). Nenhum zip nem `.ogg` no repositório. O Python 3.13 do sistema não decodifica Ogg: venv de construção em `C:\temp\idlerecycling\ir16d\venv` (`soundfile 0.13.1`); só a ferramenta usa, o jogo não.
- **Nível:** alvo = RMS do efeito antigo depois da normalização de pico da Unity; ganho limitado pelo pico (−1 dBFS + 3 dB de limitador suave). Onde não alcança, o volume do evento sobe até 1,0 (`StageAudio`): `Bonk`, `Refused`, `HammerOut`, `Throw`, `Click`, `NewHelper`, `Bloom` em 1,0; `DigOut` 0,85; `NewModel` 0,91; `Buy` 0,8. Ganho de cada clipe em [`audio-analise.md`](audio-analise.md). Limite conhecido: `Refused`, `Click` e `Bloom` ficam abaixo do antigo em RMS (ataque curto, pico no teto); o ouvido decide no aceite.
- **Importação:** `StageAudio.KeepLevel` (normalização da Unity desligada) vale agora também para os 10 clipes (`KeepsFileLevel`); sem isso a Unity renormalizaria ao pico e desfaria a calibração. O resto da importação é a do kit (mono, DecompressOnLoad, Vorbis q0,7).
- **Geração:** `line_sounds.py` deixa de gerar os 10; os outros 12 saem byte a byte iguais (`cmp`).
- **Memória:** os 10 somam 316.376 B de WAV (0,30 MiB), contra 413.700 B dos antigos (−0,1 MiB); com a música no pior caso (T50, 13,6 MB) o áudio residente fica em ~13,9 MB. Mapa evento → clipe no `LineAudio` não mudou (mesmos nomes).
- **Medidas:** ver a linha da IR.16d no plano (fazenda, 1 rodada `ir16d-r1`). OPPO: **não medido nesta entrega** para não trocar o app de teste da música, que o usuário ainda ouve (instruções no aceite).

### 2026-12-15 — T57 — Ganho do botão de atualização com decimais, no jogo, sem mexer no kit (IR.17) — técnica — decidida pelo maestro
- **Causa:** `IncrementalNumberFormat.Format` (kit, compartilhado) faz `Floor` para inteiro abaixo de 1000; ganhos de 0,3 a 0,6/s liam "+0/s" embora `LineModel.HelpsNothing` fosse falso. Economia, `HelpsNothing` e gargalo conferidos por sonda: sem erro.
- **Decisão:** `GainNumber` no jogo (kit intocado). Abaixo de 10/s: 1 casa; abaixo de 1/s: 2 casas (truncado, nunca arredonda para cima); marca decimal do idioma (`format.decimal`); de 10 para cima, o kit como antes. Buffers do `HudText`, sem alocação.
- **Ganho abaixo de 0,01/s:** continua "NÃO AJUDA" (`SmallestGain` = 0,01 já define isso em `HelpsNothing`). "<0,01/s" foi descartado porque o `<` abre uma tag no texto rico do TMP. Todo botão que ajuda mostra pelo menos "+0,01/s".
- **Fora do escopo:** pt mostra "1.79K" com ponto em números grandes (o `AppendShort` não passa a marca ao kit); fica como melhoria futura. **Feito na T58 (IR.17b).**

### 2026-12-15 — T58 — Número grande com a vírgula decimal em português (IR.17b) — técnica — decidida pelo maestro
- **Pedido do usuário:** "numeros grandes em portugues ficam assim 1.7k que significa 1.700,00"; em pt o ponto é milhar, o certo é "1,7K"; em inglês continua "1.7K".
- **Decisão:** `HudText.AppendShort` passa `GameTexts.Get("format.decimal")[0]` ao `IncrementalNumberFormat.Format` do kit (que já aceitava a marca); kit intocado. É o único ponto do jogo que escreve número curto: moedas, preços, ganho, sementes, ofertas offline, loja, modais e álbum passam por ele. Os demais formatos com ponto (`AdaptiveQuality`, `GameBoot`, `MemoryReport`) são diagnóstico de log, não texto de tela. O texto estático de `Editor/StageHud.cs` é só marcador de cena de captura, sobrescrito em execução.
- **Teste:** `ShortNumbersTakeTheLanguagesDecimalMarkWithoutAllocating` (pt 1790→"1,79K", 12345→"12,3K", 1000→"1K", 999→"999"; en "1.79K"; zero alocação).

### 2026-12-15 — T59 — Parte `~P1:` malformada cai em álbum vazio em vez de descartar o save (IR.18) — técnica — decidida pelo maestro

- **Problema (pendência da T54):** `LineSession.TryLoad` recusava o save inteiro quando a parte `~P1:` vinha malformada (`PaintingProgress.IsWellFormed`). Com a regra de preservar o save voltando antes da loja (D27, regra 10), um dano só nas peças do álbum custaria a linha toda do jogador.
- **Decisão:** só o texto da **linha** (versão `IR3`, laço, save do kit) decide se o save é recusado. A parte `~P1:` é lida por `PaintingProgress.TryRead`, que nunca lança e agora é tudo-ou-nada nas peças: versão diferente de `P1`, número de partes errado, texto acima de 48 caracteres, hex que não seja exatamente 18 dígitos (truncado, longo ou inválido) deixam o **álbum vazio**; um fundo fora da faixa ou que não seja pintura completa vira o padrão (sem fundo). As peças que as camadas já dão voltam por `ObservePaintings`, como num save sem `~P1`. `IsWellFormed` (código morto depois da mudança) foi removido.
- **Entrada validada:** o teto de tamanho continua, com folga de 256 caracteres além da linha para a parte das peças (um excesso pequeno cai em álbum vazio; muito além do teto o save é recusado); o texto da linha acima do seu próprio teto ainda recusa.
- **Testes (EditMode 193/193):** `ADamagedPiecesPartFallsBackToAnEmptyAlbumAndKeepsTheLine` (10 casos: malformado, hex truncado, só `~`, `~P1:`, hex inválido, fundo 99 e −7, versão `P2`, fundo sem pintura completa; o resto do save sai igual ao de um save sem a parte), `AnOversizedPiecesPartAlsoFallsBackToAnEmptyAlbum`, `ADamagedLinePartStillRefusesTheSave`, `AGoodPiecesPartStillRoundTripsInTheSession`; `ABadSaveIsRefusedAndChangesNothing` passa a estragar a linha, não o fim do `~P1`.
- **Economia:** nenhum número mudou; simulador `check` PASS. Configure e `PASS engine isolation` PASS. Sem fazenda (só nos marcos) e sem aparelho (mudança só de leitura de save, coberta por EditMode).

### 2026-12-15 — T60 — Gate de marco da loja: fazenda 3 de 3, OPPO com anúncios e correção do número (IR.19) — técnica — decidida pelo maestro

- **Revisão (`/simplify` e `/security-review`) do que mudou desde a IR.15e (`44609ac`):** sem problema de segurança (o leitor do save limita comprimentos; parte `~P1:` ruim só esvazia o álbum). Um defeito real: em `GainNumber`, um valor um pouco abaixo de 10 (`9,999999999`) subia com o ajuste de `1e-7` para 100 centésimos e escrevia o caractere `:` no lugar do dígito. Corrigido com um teto (`Math.Min(fixedPoint, 10·scale − 1)`), com assert em `LineClarityTests` (EditMode 193/193).
- **Ficha:** o texto (en-US e pt-BR) ganhou o álbum de nove pinturas e a música por mundo; `check_listing.py` PASS (título 28/24 de 30, curta 79/78 de 80, longa 1586/1588 de 4000). Os gráficos foram refeitos em `C:\temp\idlerecycling\ir19\graficos` (8 capturas 1080×1920 por idioma, a 8ª nova é `08-album`; destaque 1024×500; ícone 512), sem gasto de IA (acumulado 0,00 €). A pasta `loja\graficos` do usuário continua com o conjunto antigo (7 capturas): copiar a nova quando for subir.
- **Fazenda D24 de marco, build de desenvolvimento do commit desta entrega** (`devicerun.py run … --label ir19-r1`, uma rodada, 420 s): **PASS nos 3 aparelhos.** A06 (`a06-35`): quadro p95 35,30 ms, 0,059% > 50 ms, 55 quadros com alocação (máx. 221 364 B), sem queda; A36 5G (`a36xq-35`): 33,33 / 0,009% / 57 / 221 314 B; Pixel 9 (`tokay-35`): 33,44 / 0% / 55 / 221 314 B. Registrados, sem limite: PSS 399 / 350 / 437 MiB (referência IR.13: 408 / 343 / 431; A36 +7 e Pixel 9 +6 MiB, alarme anotado, sem bloqueio), CPU principal p95 11,8 / 8,2 / 6,0 ms, GPU p95 30,1 / 23,9 / 19,1 ms.
- **T38, medida no OPPO CPH2791 com o SDK de anúncios real** (APK de medição release, `…junktopark.measure`, anúncios de **teste** do Google; os IDs reais do AdMob não foram lidos nem usados, para não gerar tráfego inválido na conta; o peso do SDK é o mesmo): qualidade máxima, 60 s: quadros 30,3 qps, p95 33 ms, 0,1% > 50 ms, **CPU principal p95 8,3 ms (≤ 11), GPU p95 17,5 ms (≤ 22)**, alocação 0; qualidade mínima (duas rodadas): **CPU 6,0–6,6 ms, GPU p95 9,5 ms (≤ 11)**, 0% > 50 ms, alocação 0, sem falha fatal. **PSS com anúncios: 521 MiB (máx.), 485–486 MiB (mín.); a primeira rodada fria deu 469 (sem quadros medidos).** Acima do alarme de 450 MiB, como a T38/IR.8d já mostravam (488–493 com anúncios); pela D30 é alarme: registrado, sem bloqueio, a investigar se o teste fechado mostrar morte por memória em celular fraco. Os apps `.measure` e `.dev` foram removidos do OPPO; o app do usuário não existia nele. **Não medido:** o AAB assinado com os IDs reais no OPPO (é o artefato do usuário; o gate da fazenda e a medida acima usam o mesmo código).
- **Também:** `PASS engine isolation`, economia `check` PASS (nenhum número mudou). Os arquivos que o Unity reescreveu (cena, prefabs dos mundos, `AndroidResolverDependencies.xml`) foram revertidos; não fazem parte da entrega.

### 2026-12-16 — T61 — Publicação na Google Play: a exceção D27 termina e o save passa a ser preservado (IR.20) — técnica — decidida pelo maestro

- **Fato (dito pelo usuário em 2026-12-16, não verificado na loja pela sessão):** o Junk to Park foi publicado, https://play.google.com/store/apps/details?id=com.jungledegree.junktopark, versão 1.0, `versionCode` 1, AAB `JunkToPark-1.0-1.aab` gerado por `Tools/store/build-signed-aab.ps1` e assinado com a chave de upload dele.
- **Decisão:** a exceção D27 (save descartável, regra do estúdio `save-em-desenvolvimento.md`) **terminou com a publicação** (D27 dizia: "volta antes da primeira versão publicada"). A partir de agora, mudar o formato ou as chaves do save exige **migração** de quem tem o save da 1.0 e **teste de compatibilidade** (EditMode que lê saves da versão publicada: `W2`/`IR3`/`P1` e os anteriores, e valida entrada); não se apaga nem se reinstala sem backup save de gente de fora. O save de teste do OPPO segue só nosso app e pode ser gerado por argumento de teste, mas sem tocar o formato real. Mudança de economia ou de save continua pedindo o ok do usuário antes (D26, IR.14).
- **Versões:** toda atualização enviada precisa de `versionCode` maior que 1 (e `versionName` coerente); o script de AAB deve receber o número novo, e o AAB só vai ao Play Console pelas mãos do usuário.
- **Faixa do lançamento (dito pelo usuário em 2026-12-16, IR.21):** o mesmo AAB `JunkToPark-1.0-1.aab` (código 1) serviu ao teste interno/externo e à produção; o app foi publicado direto em produção (estúdio de uma pessoa só; essas etapas de teste não são obrigatórias para conta empresarial). Os aceites da IR.17 e da IR.17b no OPPO também foram dados nessa data.
- **Não informado (não registrado):** países, ligação do AdMob à ficha e se o AAB assinado foi medido no OPPO com os IDs reais.
- **Documentos ajustados:** regra 10 do `CLAUDE.md`, Painel, "Caminho até a loja" e Histórico do plano, `loja/passo-a-passo.md`. Nenhum código, asset, economia ou save mudou; gasto de IA 0,00 €.

### 2026-12-16 — D36 — Estilo do painel inicial: versão B e download da fonte de corpo Baloo 2 (IR.26) — usuário (dono do estúdio)

- **Escolha (palavras do usuário, 2026-12-16, sobre a página privada da prova A/B da IR.25):** "B e baixar fonte".
- **O que foi aprovado, por inteiro:** (1) a versão **B** da prova de estilo da IR.25 passa a ser o estilo do painel inicial e, depois, das telas internas: contorno de tinta de 8–10 px, borda de luz 0,75, brilho 0,55, papelão ondulado na barra de navegação, borda creme e brilho atrás do título, folhas e estrelas flutuando; a versão A fica descartada. (2) Permissão para **baixar o arquivo da fonte de corpo Baloo 2 (Medium e SemiBold, licença OFL)** da fonte oficial (o repositório do autor ou o Google Fonts), com a licença lida na fonte e registrada em `licencas.md` antes de o arquivo entrar no jogo. Gasto: nenhum (fonte gratuita), previsão 0,00 €.
- **Efeitos:** IR.26 leva o `HomeScreen` real ao estilo B, com a fonte nova, zona livre do título em 16:9, toque, ganho e transições com modo de movimento reduzido, textos em pt e en. Economia e save não mudam.

### 2026-12-16 — D37 — Aceite do painel inicial no estilo B (IR.26) — usuário (dono do estúdio)

- **Escolha (palavra do usuário, 2026-12-16, sobre a página privada da IR.26):** "Aprovo".
- **O que foi aprovado:** o painel inicial no estilo B entregue na IR.26 (placas, Baloo 2, título com zona livre em 16:9, toque 0,94, pulso de ganho, movimento reduzido). Desfaz a pendência "aceite do usuário pendente" da IR.26.
- **Efeitos:** a IR.27 leva as telas internas (loja/melhorias, álbum, ajustes, aviso de volta) ao mesmo estilo. Economia e save não mudam.

### 2026-12-16 — D38 — Reprovação das telas internas da IR.27 e abertura da IR.27b — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-16, sobre a página privada da IR.27):** "Tá muito ruim e destoando totalmente do que fizemos na dashboard... ajustou os botões e fontes, entendo, mas as telas internas sofriam do mesmo problema da dashboard, então precisam passar pelo mesmo processo de revamp."
- **O que fica decidido:** a IR.27 (commit `718a958`) **não é aceita**. Ela trocou só a pele (placas, fonte, toque) sobre os layouts antigos; a composição das telas (folha creme cobrindo a cena, título pequeno sem relevo, quadros grandes vazios, faixas de miniaturas, metade da tela sem nada) continuou a mesma e destoa do painel aprovado (D37). O código da IR.27 fica no jogo até a nova composição substituí-lo (ele não piora nada em relação à IR.26), e a revisão P1–P20 da IR.27 é dada como errada nos itens de composição.
- **Efeitos:** abre-se a **IR.27b**, com o mesmo processo do painel (IR.22 → IR.25 → IR.26): diagnóstico por tela, sistema das telas internas no `style-guide.md`, prova A/B (A contida, B rica) de loja e álbum em 4 formatos × pt/en, revisão P1–P20 registrada antes de mostrar e página privada para o dono escolher. As demais telas só são refeitas depois da escolha. A IR.28 (ícones) passa a vir depois. Economia e save não mudam.

### 2026-12-16 — D39 — Escolha da versão B das telas internas — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-16, sobre a página privada da IR.27b):** "Escolho B".
- **O que fica decidido:** as telas internas seguem a versão B (rica) da prova da IR.27b: contorno 8–10, brilho atrás do título, folhas e estrelas, faixa dourada do mundo, anel dourado no item em uso, sistema da seção 11 do `style-guide.md`. A IR.27c leva isso a todas as telas reais refazendo a composição (não só a pele).
- **Efeitos:** abre a IR.27c (loja com todas as abas, álbum, ajustes, mundos, equipe, volta ao jogo, cartão do parque, peça nova), com as correções 1–3 da revisão da IR.27b. Economia e save não mudam.

### 2026-12-16 — D40 — Aceite das telas internas no estilo B (IR.27c e IR.27d) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-16, sobre a página privada da IR.27d):** "Sim aprovado".
- **O que foi aprovado:** as telas internas recompostas no estilo B (loja, álbum, ajustes, mundos, equipe) e os pendentes da IR.27d (3 modais, listas altas, faixa do cabeçalho, privacidade), commit `3ae1d32`. Desfaz o "aceite pendente" da IR.27c e da IR.27d.
- **Efeitos:** abre-se a IR.28 (ícones). Economia e save não mudam.

### 2026-12-16 — D41 — Aceite dos ícones da IR.28 — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-16, sobre a página privada da IR.28):** "Aprovo, abre a IR.29".
- **O que foi aprovado:** a família de ícones (25, 13 novos) aplicada em ajustes, abas e bônus da loja, álbum, missão, capas "?", privacidade e moeda/semente em texto, commit `a51109e`. Desfaz o "aceite pendente" da IR.28.
- **Efeitos:** abre-se a IR.29 (revisão visual final, vale como revisão de loja). Economia e save não mudam.

### 2026-12-17 — D42 — Refazer o HUD do jogo a correr no estilo B (IR.31) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17):** "Abre a IR.31".
- **O que foi decidido:** proposta da revisão IR.29 (limite 1) aceita: o HUD do jogo a correr (barras de recursos, botões de melhoria, faixas de birra e sucata dourada, barra de missão, balão do vilão, botões de ação) é refeito no estilo B do painel e das telas internas (placas, Baloo 2, ícones da família IR.28, bisel e sombra do sistema), com alvo de toque ≥ 48dp e sem cobrir a ação do jogo. Entram também os cadeados de mundos e chapéus bloqueados (limite 2 da IR.29).
- **Efeitos:** abre-se a IR.31; a IR.30 (gate na fazenda + AAB 1.1) fica depois dela. Economia e save não mudam.

### 2026-12-17 — D43 — Aceite do HUD do jogo a correr (IR.31) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17):** "Aprovo Ir 30 e Opp está desbloqueado" (o "Ir 30" é a IR.31, commit `2bc0539`; a IR.30 é a entrega seguinte).
- **O que foi aprovado:** o HUD do jogo a correr no estilo B (placas creme, toque ≥ 48 dp, balão do vilão fora do rosto em 16:9, cadeados). Desfaz o "aceite pendente" da IR.31.
- **Efeitos:** abre-se a IR.30 (gate de desempenho + AAB 1.1); o OPPO está desbloqueado para medir. Economia e save não mudam.

### 2026-12-17 — D44 — HUD mais limpo, voltar ao menu, bibopzis brincando no terreno limpo, botão sem costura (IR.32) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17, "Ok, combinado"):** gostou do HUD da IR.31, mas "não temos como voltar para o menu"; "as coisas que não são botões parecem botões" (ganho por segundo, rótulo de camada, o 0/8); "tela muito poluída"; com o terreno limpo "os robôs continuam coletando lixo invisível e até ganhando dinheiro, não faz sentido"; os bibopzis deviam brincar no terreno (banco, bola); o botão da loja "tem uma marcação ao meio que quase divide o botão em 2".
- **O que foi decidido:** (1) HUD enxuto: só informação que ajuda, e informação nunca parece botão (sem placa/bisel); botão parece botão. (2) Botão claro de voltar ao menu no HUD. (3) Terreno limpo: bibopzis brincam (banco, bola, passeio), sem coletar; a renda com terreno limpo é investigada e, se for regra de economia ou tocar no save publicado, vira ficha. (4) Costura do botão removida em todos os botões.
- **Efeitos:** abre-se a IR.32; a IR.30b (fazenda + AAB 1.1) fica depois dela.

### 2026-12-17 — D45 — Faixa única do HUD: MENU, dinheiro e camada legíveis, sem parecer botão (IR.33) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17, depois de jogar o HUD da IR.32):** "A loja ficou ótima, já no jogo temos pequenos problemas. Agora o valor que estamos a ganhar, a camada que estamos a limpar estão quase invisíveis; creio que o correto seja o botão menu, logo após o valor ganho e ao fim, na mesma linha, a indicação das camadas, e mudar a forma como ela é mostrada para ser possível ver isso sem pensar que é um botão clicável."
- **O que foi decidido:** (1) uma única faixa acima da barra de progresso e das melhorias, nesta ordem: botão MENU à esquerda, logo depois o dinheiro (moeda + valor) e, no fim da mesma linha, à direita, a indicação "CAMADA n/total". (2) Dinheiro e camada legíveis (tamanho e contraste adequados, sobre fundo claro e escuro) e **sem forma de botão**: chip informativo chato (sem bisel, relevo nem sombra de clique, sem placa creme); só MENU e as melhorias têm forma de botão. (3) MENU com alvo ≥ 48 dp sem cobrir a ação. Economia e save não mudam.
- **Decisão técnica (sessão):** os chips usam o `HudSkin.Info` (tinta escura translúcida, raycast desligado) já existente; o botão 2× (sucata dourada) ganha lugar próprio fora da faixa.
- **Efeitos:** abre-se a IR.33; a IR.30b (fazenda + AAB 1.1) fica depois dela.
- **Pedido adicional (2026-12-17, com captura do jogo real):** "os robôs que estão próximos aos bancos estão escondidos atrás do banco e não sentados." **Causa (lida no código):** os Bibopzis são adesivos (`StickerInstanced`: quadrado voltado para a câmera, ancorado nos pés) e o kit não tem pose sentada; como o quadrado se afasta da câmera com a altura, o encosto e o assento cobriam o torso, qualquer que fosse o recuo (testados 0,06 m e 0,2 m, capturas conferidas). **Decisão técnica (sessão):** o ponto junto ao banco passou a ser calculado do banco (`LotRevival.BenchPlace`) e fica **ao lado do banco, na altura dele** (0,95 m do meio, +0,1 m de profundidade); um segundo robô no mesmo banco fica na outra ponta (1,9 m). O robô aparece inteiro, nunca atrás nem atravessando o banco. **Não está sentado:** sentar de verdade depende de pose sentada e âncora de assento no kit (candidato em `docs/kit-sobe-ir33.md`). Conferido a olho nos 3 mundos em pt e en, 4 formatos.

### 2026-12-17 — D46 — Parque limpo sem botão "VER O PARQUE"; HUD de saída; faixa do HUD sem omissões (IR.34) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17):** "nós realmente precisamos do botão see the park? se o trabalho já terminou o parque já é considerado limpo, a animação que muda o boss já pode acontecer e os robôs começam a comemorar e brincar no parque, só isso, não precisa de botão físico pra isso; após a limpeza pode tirar os botões da HUD, já que não tem como fazer mais upgrade, e teria um botão só pra sair voltando à dashboard inicial onde ela pode selecionar outro mapa para limpar; enquanto o usuário não sair os robôs continuam brincando e fazendo atividades no parque que terminaram de limpar." Sobre a faixa da IR.33 (capturas dele): em pt 1080×2340 "ficou excelente"; em inglês no 16:9 a indicação da camada some e o botão MENU fica grudado no botão "SEE THE PARK".
- **O que foi decidido:** (1) o último lixo do lote limpa o parque na hora e o que o botão fazia acontece sozinho (vilão vira, bibopzis comemoram e depois brincam), sem toque. (2) No estado "parque limpo" somem melhorias, barra e missão; fica um único botão de sair, que volta à dashboard inicial (onde se escolhe outro mapa); dinheiro e "PARQUE LIMPO" ficam como chip informativo; os bibopzis brincam até o usuário sair, sem limite de tempo. (3) A faixa da IR.33 não omite a camada nem encosta o MENU em outro botão em nenhum dos 4 formatos × pt/en.
- **Decisão técnica (sessão):** o que o botão fazia está em [`analises/ver-o-parque.md`](analises/ver-o-parque.md); todos os efeitos úteis ficam, só sem o toque. O que depende de decisão (cartão de sementes, recorde e anúncio de dobrar as sementes) segue ligado à saída (ver a análise e a nota em IR.34 do plano). Economia, formato e chaves do save intactos.
- **Efeitos:** abre-se a IR.34; depois dela, IR.35 (integrar a pose sentada do kit nos bancos) e IR.30b (fazenda + AAB 1.1).

### 2026-12-17 — D47 — Parque limpo como vitrine: tela inteira, sem maquinário, um único botão SAIR (IR.34b) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17), reprovando a IR.34:** "Não aprovo, o que adianta tirarmos os botões debaixo e deixar sem uso? a intenção era dar mais espaço pra ideia, talvez um zoom na tela pra não mostrar o maquinário e realmente mostrar o resultado da limpeza, usando a tela toda para mostrar o quanto ficou lindo e o quanto os robôs estão se divertindo... e lá embaixo um botão único, sem label de valores, sem label parque limpo, só o botão sair."
- **O que foi decidido:** (1) no estado "parque limpo" a cena ocupa a tela toda (a faixa de baixo e a de cima não reservam mais espaço); (2) a câmera faz uma transição suave (corte direto com movimento reduzido) para um enquadramento de vitrine que não mostra o maquinário e mostra o terreno revivido e os bibopzis brincando, inteiros e centralizados; (3) o HUD fica só com o botão SAIR embaixo: sem chip de dinheiro, sem "PARQUE LIMPO", sem faixa, sem missão/barra/melhorias; (4) o SAIR leva ao painel inicial, onde se escolhe outro mundo, com o mundo concluído marcado.
- **Decisão técnica (sessão):** enquadramento por mundo como dado; o estado novo entra na máquina pura `ParkFlow` com testes; o maquinário sai do quadro pelo enquadramento e, onde não bastar, é recolhido (escolha registrada na entrega). Economia e save intactos. Substitui o item (2) da D46 quanto ao chip de dinheiro e "PARQUE LIMPO".
- **Efeitos:** abre-se a IR.34b; depois dela, IR.35 (pose sentada) e IR.30b (fazenda + AAB 1.1).

### 2026-12-17 — D48 — Vitrine do parque limpo COMPOSTA para a tela inteira, em dois tratamentos A/B (IR.34c) — usuário (dono do estúdio)

- **Palavras do usuário (2026-12-17), reprovando a IR.34b:** "Não aprovo, que modelo está realizando os desenhos? agora temos um espaço gigantesco de background que não é usado.... talvez podemos pensar em remover o maquinário já que não vai ser usado, e ocupar o espaço inteiro da tela com coisas úteis, não é pra simplesmente remover um elemento e deixar o espaço dele em aberto, o ajuste aqui precisa ser maior, se necessário mais árvores, mais itens no cenário, o background pode ter mais detalhes, coloca pelo menos um Opus pra pensar nisso e gerar modelos de teste A/B".
- **Resposta já dada:** nenhum modelo de IA desenhou nada até aqui (gasto-ia 0,00 €); a arte sai de fábricas de código e de renders do Blender no kit. O uso de IA está liberado por motivo e previsão (D35).
- **O que foi decidido:** a vitrine vira uma cena de parque completa de 9:16 a 16:9 (primeiro plano, meio e fundo/horizonte, pontos focais), sem nenhuma área vazia nem cara de "fábrica com peças tiradas"; mais árvores, itens e detalhe de fundo; robôs espalhados por toda a área, longe do SAIR, ao lado dos bancos; o SAIR continua o único elemento do HUD. Dois (ou três) tratamentos realmente diferentes (A/B), selecionáveis por opção de depuração e capturas, mostrados lado a lado numa página privada de aprovação com capturas do jogo rodando (4 formatos × pt/en); nenhum é apagado até o dono escolher. Efeitos animados extras respeitam a qualidade adaptativa.
- **Decisão técnica (sessão):** composição da vitrine por mundo como DADO; arte na ordem fábrica de código → Blender → ComfyUI local (licença lida na fonte e registrada antes; previsão e real em `gasto-ia.md`); economia, save e chaves intactos; `ParkFlow` puro e testado.
- **Efeitos:** abre-se a IR.34c; depois dela, IR.35 (pose sentada) e IR.30b (fazenda + AAB 1.1).
