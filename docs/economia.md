# Economia — três mundos, Sementes e o ciclo (D18)

Entrega IR.1 (2026-12-06); refeita na IR.4c para o laço da decisão D4 (os Bibopzis trazem o lixo, o Montão faz birra),
re-simulada na IR.4d (linha em U, D5), na IR.4e (campo maior, D10) e na IR.4h (birra nova e ganho visível, D12, D13), e
**refeita na IR.5a para a D18**: três mundos (Lixão, Praia, Ferro-velho) com a fábrica recomeçando do zero entre eles,
Sementes que dão dinheiro para sempre, a loja de Sementes e o ciclo mais difícil depois do mundo 3. **Na IR.5d (D19)**:
no máximo 8 Bibopzis, depois mochila e tênis; Bibopzis especiais e pinturas na loja; missões, achados e lixo desviado no
ar, com o ritmo dos 10 primeiros minutos conferido pelo simulador (seção 2a). **Na IR.5b**: a Praia com a máquina dela, a
**Lavadora** (seção 2b), o menu de mundos com recorde em tempo ativo e jogar de novo, e os quatro chapéus da loja. **Na
IR.5c**: o Ferro-velho aberto, com a máquina dele, o **Ímã** (seção 2c), que alivia a parede dos níveis 50–100.
**Na IR.8b (D22)**: a **Prensa** vira melhoria nos três mundos (seção 2d) e o ciclo passa a render × 28 (era × 15). O conserto da máquina
soterrada vira um minijogo de 3 acertos (seção 2e).
Decisões técnicas T4 a T7, T12 e T23 em [`decisoes.md`](decisoes.md). Os números moram num lugar só,
[`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs), e as contas em
[`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs) (a linha), [`LineCrew.cs`](../Assets/IdleRecycling/Economy/LineCrew.cs)
(a birra) e [`WorldLoop.cs`](../Assets/IdleRecycling/Economy/WorldLoop.cs) (os mundos, as Sementes e a loja). O jogo e o
simulador ([`Tools/economy-sim`](../Tools/economy-sim)) usam esses arquivos e as peças do kit (`IncrementalEconomy`,
`UpgradeDefinition`, `StageProgress`, `TimedMultiplier`, `OfflineEarnings`), compiladas da pasta do kit ao lado. A
curva desta página é, portanto, a que o jogo joga. As tabelas completas estão em [`economia/`](economia):

| Arquivo | O que tem |
|---|---|
| [`melhorias.csv`](economia/melhorias.csv) | custo do próximo nível, custo acumulado, modelo da máquina, itens por segundo e valor do item (na Prensa, o multiplicador dela), nível a nível (máquinas até 120, Bibopzis até 40) |
| [`mundos.csv`](economia/mundos.csv) | cada visita a um mundo em cada cenário: minutos no mundo, níveis e renda no fim, Sementes ganhas, níveis comprados nos 3 primeiros minutos e o que a loja tinha |
| [`loja-de-sementes.csv`](economia/loja-de-sementes.csv) | a loja nível a nível (preço em Sementes e efeito) e, depois, cada mundo em cada ciclo: meta, valor do item e Sementes do parque |
| [`offline.csv`](economia/offline.csv) | cada volta do jogador nos cenários por sessões: em que visita, quanto o offline pagou e quanto isso vale |
| [`linha-do-tempo.csv`](economia/linha-do-tempo.csv) | o jogador de referência a cada 30 s: mundo, ciclo, % limpo, dinheiro, renda, o que as máquinas aguentam, o que os Bibopzis trazem, níveis, Sementes |

## 1. Como a linha rende (D4)

- **Uma moeda** (dinheiro). Cada item que sai da prensa vira um fardo vendido: `dinheiro/s = itens/s × valor do item`
  (× 2 enquanto o anúncio estiver ativo).
- **As máquinas decidem quanto a linha aguenta**: `aguenta = min(funil, esteira, triturador)`. Cada máquina rende
  `base + passo × nível` itens por segundo e **dobra** a cada troca de modelo, nos níveis 10, 25, 50, 100, 150, 200 e
  300. Uma máquina acima das outras não acelera nada.
- **Os Bibopzis decidem quanto lixo chega**: o jogo começa com 1; cada um faz viagens (anda até o lixo, pega uma carga,
  leva ao funil, arremessa nele) e traz uma carga por viagem: `chega = Bibopzis × carga / viagem`. A carga cresce com
  as máquinas, para acompanhar o ritmo da linha: `carga = 17 × (1 + 0,15 × soma dos níveis das três máquinas)`.
- **A viagem depende da área que está sendo limpa (IR.4e, D10/T17)**: o terreno limpa as 8 áreas em ordem, da mais
  perto à mais longe (área atual = `piso(limpo × 8)`), e cada área tem a sua viagem em `LineTuning.tripSecondsByArea`:
  7,8; 9,5; 15,1; 16,3; 17,5; 19,9; 23,7; 26,4 s. Cada número é a ida e volta, do ponto médio de arremesso ao lado do
  funil até o centro da área (`PlayScene.Areas`), no passo em que os pés das figuras do kit não escorregam (andar 0,62 e
  carregar 0,38 m/s no tamanho 1, vezes o tamanho da figura, 1,11), mais 1,0 s para pegar e 1,1 s para arremessar
  (`CrewTrip.TripSeconds`; o teste `EachAreasTripMatchesItsDistanceAtTheCastsPace` confere a tabela contra a cena, com
  folga de 0,3 s). Assim o começo é rápido (o lixo perto da linha) e o terreno pesa no fim, quando há mais Bibopzis.
  Até a IR.4d a viagem era uma só, 14 s, com carga 14.
- **Ritmo das entregas com 1 Bibopzi** (revisão da D10): uma carga a cada 7,8 s na primeira área (eram 14 s), a cada
  26,4 s na última. Lixo por segundo de 1 Bibopzi sem níveis: 2,2 itens/s no começo, 0,64 no fim (era 1,0 o tempo todo).
- **O caminhão (D5) só atrasa o dinheiro, não o muda**: os fardos sobem no caminhão e o dinheiro entra quando ele sai
  (cheio com 6 fardos ou 6 s depois do primeiro); o atraso é de no máximo ~10 s e a média por segundo é a mesma. O
  simulador não o modela [I: atraso pequeno frente às esperas de 20 s a 7 min da curva].
- **A linha anda no menor dos dois**: `itens/s = min(aguenta, chega × trabalho)`. Quem está no gargalo (uma máquina
  ou os Bibopzis) é o que pede compra, e o HUD mostra isso.
- **A birra do Montão** (`LineCrew`; refeita na IR.4h pela D13): calmo por 80 s, depois avisa por 3,5 s (tela de aviso,
  botão "PROTEGER!") e arremessa por 2,5 s. Protegidos, os Bibopzis param de trabalhar até o arremesso acabar.
  - **Protegeu a tempo** (tocou antes do arremesso): o lixo arremessado vira **lixo dourado** por 15 s, e tudo o que é
    vendido nesse tempo vale **× 2,5**. Proteger durante o arremesso só poupa os Bibopzis; o dourado é de quem protegeu
    antes.
  - **Não protegeu**: metade dos Bibopzis na rua é atingida (um a cada dois, pela posição e pelo número da birra) e vai
    ao **conserto**: fica fora por 30 a 60 s (7 degraus iguais, também pela posição e pela birra) e volta sozinho;
    **sempre fica pelo menos 1 trabalhando**. E uma máquina fica **soterrada** por 20 s (funil, esteira e triturador em
    rodízio): ela para (a linha anda a 0 enquanto isso) até o jogador tocar "DESENTUPIR!" em cima dela e vencer o
    minijogo do conserto (seção 2e), ou o tempo acabar.
  - Nunca se perde nível, dinheiro nem Bibopzi. Com o app fechado não há birra (o offline paga a linha calma).
  - Depois da birra, por 15 s, o lixo arremessado está perto da linha e as viagens duram 75% (trazem um terço a mais).
  O "trabalho" acima é a fração dos Bibopzis comprados que está trabalhando (0 protegidos; os do conserto não contam;
  dividida por 0,75 com lixo perto). Tudo é determinístico e puro (`LineCrew`), igual no jogo e no simulador.
- **O HUD mostra o que cada compra rende agora (D12)**: em cada botão, `+X/s` é a diferença de dinheiro por segundo entre
  o nível de agora e o próximo (`LineModel.Gain`, com a linha calma); uma melhoria que não muda nada (uma máquina acima da
  mais lenta, Bibopzis além do que as máquinas aguentam) aparece apagada com "NÃO AJUDA AGORA". No topo, ao lado do
  dinheiro. (O ganho por segundo que ficava no topo foi tirado do HUD na IR.32, D44: informação sem ação poluía a tela; o cálculo `RecentRate` saiu junto.)
- **Triturador** e **Prensa** dão valor: `valor = 1 × (1 + 0,1 × nível) × 1,25^modelo × Prensa × valor do mundo × bônus das
  Sementes`, com `Prensa = (1 + 0,05 × nível da prensa) × 1,1^modelo da prensa` (seção 2d), vezes a máquina do mundo onde há
  (o valor do mundo e o bônus estão na seção 2).
- **Bibopzis (D19)**: comprados um a um até **8 no mapa** (todos na tela). Os níveis seguintes da mesma compra (até 40,
  custo 30, × 2,4 a cada um) dão, em rodízio, **mochila** (+12,5% de carga para todos, a mochila cresce nas costas) e
  **tênis** (+12,5% de ritmo, as viagens ficam mais curtas; tênis vermelhos nos pés). O 9º Bibopzi de antes vira a 1ª
  mochila: quem tinha 12 Bibopzis tem 8 na tela e 2 níveis de mochila e 2 de tênis, que rendem pelo menos o que os 4 a mais rendiam
  (teste `NoLevelBringsLessThanTheBibopzisItGaveBefore`). Os extras e os especiais da loja de Sementes ocupam lugares dos 8.
- **Terreno limpo** conta itens: cada item que sai da linha soma 1, até a meta do mundo (seção 2). A barra para em
  100% e o jogador toca para ver o parque; o cartão do parque mostra as Sementes ganhas, oferece "2× com anúncio" e
  "recomeçar". Mundo novo ou save carregado: a birra recomeça calma.
- **Entre mundos a fábrica recomeça do zero (D18)**: dinheiro, níveis e Bibopzis comprados voltam a zero; ficam as
  Sementes, a loja e a galeria de parques.

Nomes no código (inglês, neutros): `Hopper` = Funil, `Belt` = Esteira, `Crusher` = Triturador, `Helpers` = Bibopzis,
`WorldMachine` = máquina do mundo (Lavadora, Ímã), `Press` = Prensa.

## 2. Os números

| Melhoria | Custo do nível 1 | Custo × por nível | Itens/s no nível 0 | + por nível | Observação |
|---|---|---|---|---|---|
| Funil | 6 | 1,22 | 3,0 | 0,90 | dobra nos níveis 10, 25, 50, 100… |
| Esteira | 10 | 1,23 | 3,65 | 0,96 | idem (3,65 desde a IR.4h: com 3,6 o funil 6 e a esteira 5 empatavam em 8,4 itens/s, e o "+X/s" dos dois dava 0) |
| Triturador | 15 | 1,24 | 3,3 | 0,90 | idem; valor do item +10% por nível e × 1,25 por modelo |
| Bibopzis | 30 | 2,4 | 1 Bibopzi | +1 até 8, depois mochila e tênis (+12,5% cada) | até 40 níveis; viagem de 7,8 a 26,4 s pela área; carga 17 × (1 + 0,15 × níveis das máquinas) |
| Prensa (D22) | 600 | 1,32 | não limita a linha | — | valor do item +5% por nível e × 1,1 por modelo (seção 2d) |

| Birra do Montão | Valor |
|---|---|
| Calma entre birras | 80 s |
| Aviso, arremesso | 3,5 s, 2,5 s |
| Protegeu a tempo: lixo dourado | × 2,5 por 15 s |
| Não protegeu: atingidos, conserto | 1 a cada 2 na rua (`hitOneIn = 2`), 30–60 s, sempre ≥ 1 trabalhando |
| Não protegeu: máquina soterrada | 20 s parada (`buriedRate = 0`); o minijogo do conserto (seção 2e) libera antes |
| Lixo perto depois da birra: duração, viagem | 15 s, 75% |

**Mundos (D18).** Cada mundo é dado (`worldGoals`, `worldValues`, `worldTripScales`, `worldSeeds`), com lugar para a
máquina nova de cada um (Lavadora na IR.5b, Ímã na IR.5c). A viagem dos Bibopzis por mundo começa igual (× 1) até a
arte de cada mundo dizer a distância.

| Mundo | Meta (itens) | Valor do item | Sementes do parque |
|---|---|---|---|
| 1 Lixão | 24.000 | × 1 | 10 |
| 2 Praia | 900.000 | × 3 | 30 |
| 3 Ferro-velho | 5.500.000 (2,5 milhões até a IR.5b) | × 9 | 80 |
| **Ciclo** (depois do mundo 3, volta ao 1) | × 20 por ciclo | × 28 por ciclo (× 15 até a IR.8b) | × 2,5 por ciclo (arredondado) |

Ciclo 1: Lixão 480 mil itens, valor × 28, 25 Sementes; Praia 18 milhões; Ferro-velho 110 milhões (`loja-de-sementes.csv`).

**Sementes e loja.** Cada Semente **ganha** (não a gasta) dá **+2% de dinheiro para sempre**: gastar na loja não tira o
bônus. O anúncio no cartão do parque **dobra as Sementes daquele parque** (fica salvo: fechar o app no cartão não perde).

| Loja de Sementes | Preço (Sementes) | Efeito | Máximo |
|---|---|---|---|
| +1 Bibopzi no começo de cada mundo | 4, × 3 por nível | +1 Bibopzi grátis | 4 |
| Dinheiro + 25% | 6, × 1,6 por nível | × (1 + 0,25 × nível) no dinheiro | sem teto |
| Chapéus | 5, × 1,5 por nível | só aparência | 6 (aba pronta e vazia até os chapéus do kit, K.27) |
| Pinturas das máquinas (D19) | 8, 12, 18, 25 | só aparência: a carroceria de todas as máquinas na cor (Menta, Telha, Uva, Noite) | uma vez cada; vestir é grátis |
| Corredor (D19) | 12 | um Bibopzi azul com +30% de ritmo | 1 |
| Carregador (D19) | 20 | um Bibopzi amarelo com carga × 2 | 1 |
| Resistente (D19) | 30 | um Bibopzi verde: atingido, volta do conserto na metade do tempo | 1 |

Sem sorteio: cada item tem preço e efeito escritos. Os especiais entram no começo de cada mundo, cada um num lugar dos 8.

O dinheiro de um mundo é `renda da linha × (1 + 0,02 × Sementes ganhas) × multiplicador da loja`.

### 2a. Ganchos (D19)

| Gancho | Valor |
|---|---|
| Missões: faixa fina sob o dinheiro, uma por vez, em cadeia | 14 na primeira volta (comprar, trocar modelo, limpar área, achar, proteger, desviar), depois repete da 5ª com o alvo × 1,5 por volta |
| Missão paga | 12 s da renda (mínimo 12); uma a cada 4 paga 1 Semente em vez de dinheiro |
| Achado raro: aparece a cada | 45 a 90 s (determinístico), alternando esteira e terreno; fica 10 s |
| Achado tocado | 15 s da renda; um a cada 3 dá 2× dinheiro por 20 s; nunca Sementes |
| Lixo da birra tocado no ar | 1,5 s da renda por peça, até 8 por arremesso |
| Primeira birra | só 25 s depois da primeira vitória (primeira troca de modelo ou área limpa) |

O cenário "casual com ganchos" do simulador toca tudo isso e confere o ritmo dos 10 primeiros minutos (seção 3).

### 2b. Praia, Lavadora, menu de mundos e chapéus (IR.5b, D18 e D19)

| Peça | Valor |
|---|---|
| Praia: meta, alvo | 900 mil itens (eram 450 mil na IR.5a: com a Lavadora a Praia ficava curta), ~45 min ativos (D18) |
| Lavadora: preço | 600, × 1,3 por nível; só é vendida no mundo que a tem (`worldMachines`) |
| Lavadora: efeito | cada nível + 8% no valor do item (`1 + 0,08 × nível`, vezes o degrau dos modelos); modelo novo nos mesmos níveis das outras máquinas |
| Birra da Praia | a mesma conta da birra do Lixão (aviso, proteger, dourado, conserto, máquina encharcada = soterrada), em forma de onda (`worldTantrums`) |
| Jogar de novo um mundo já limpo | rende 50% das Sementes daquele parque (`replaySeedShare`, mínimo 1); depois o laço volta ao caminho em frente |
| Recorde | tempo **ativo** da visita (não conta o cartão do parque nem o tempo fora); faixas de 150%, 100%, 75% e 50% do alvo do mundo (15, 45 e 120 min) |
| Bônus de recorde | cada faixa nova alcançada paga 25% das Sementes da 1ª visita do mundo (mínimo 1), **uma vez por faixa** |
| Menu de mundos | escolhe o mundo só com a visita ainda intacta (logo depois de um parque, antes da primeira compra); abre sozinho depois do parque |
| Chapéus | 4 (capacete, boné, mineiro, palha), em ordem: 6 Sementes, × 1,5 por chapéu; só aparência, a equipe toda usa o escolhido |

Uma visita começada antes do relógio existir (um save da IR.5d ou mais velho, migrado) fica **sem tempo**: não bate
recorde nem paga faixa; a próxima já conta. Resultado (`dotnet run --project Tools/economy-sim`): Praia em 44,4 min ativos
no casual (alvo 35–60), 47,1 no eficiente; 45 níveis de Lavadora comprados na Praia pelo casual.

### 2c. Ferro-velho e Ímã (IR.5c, D18 e T23)

| Peça | Valor |
|---|---|
| Ferro-velho: meta, alvo | 5,5 milhões de itens (eram 2,5 milhões: com o Ímã o mundo caía para ~59 min), ~2 h ativas (D18) |
| Ímã: preço | o da máquina do mundo (600, × 1,3 por nível); só é vendido no Ferro-velho (`worldMachines`); o nível da Lavadora não passa para cá (cada visita recomeça a fábrica) |
| Ímã: valor | cada nível + 4% no valor do item (`magnetValueStep`; o metal separado vende melhor), vezes o degrau dos modelos |
| Ímã: ritmo | do nível 25 em diante (`magnetLiftFrom`), cada nível + 6% no funil, na esteira e no triturador (`magnetLiftStep`; sem o metal a linha corre): é o que alivia a parede dos níveis 50–100 |
| Birra do Ferro-velho | a mesma conta da birra (aviso, proteger, dourado, conserto, máquina amassada = soterrada), em forma de sucata rolando pelo pátio (`worldTantrums` = `Roll`) |

O simulador não conta os níveis da máquina do mundo no "recomeço ganho na hora" (é novidade do mundo, não começo mais
rápido). Resultado (`dotnet run -c Release --project Tools/economy-sim -- check`, 2026-12-14): Ferro-velho em 99,5 min
ativos no casual (alvo 90–150), 100,6 no eficiente, 101,5 em quem lê o ganho; 62 níveis de Ímã comprados pelo casual, 61 por
quem lê o ganho; maior espera no mundo 3 em 300 s (o alvo é 7 min).

### 2d. Prensa (IR.8b, D22)

| Peça | Valor |
|---|---|
| Onde | nos três mundos; no HUD, o primeiro botão da fileira de baixo (Prensa, máquina do mundo, Bibopzis) |
| Preço | 600, × 1,32 por nível, sem teto |
| Efeito | cada nível +5% no valor do item (`pressValueStep`), × 1,1 a cada modelo (`pressTierValueMultiplier`); não muda o que a linha aguenta |
| Modelos | nos mesmos níveis das outras máquinas (10, 25, 50, 100…); o índice é `LineModel.Tier` (no jogo, `session.Tier(LineUpgrade.Press)`). A arte dos modelos vem no bloco seguinte |
| Missões | conta em "compre melhorias de máquina" e em "troque de modelo" |

Resultado (2026-12-14): o casual leva 10 níveis até o parque do Lixão, 43 até o da Praia e 58 até o do Ferro-velho (111
níveis nos três mundos; quem lê o ganho, 115). As metas dos mundos não mudaram (o progresso salvo fica na mesma fração);
os mundos ficaram mais curtos (Praia 49,0 → 44,4 min, Ferro-velho 117,2 → 99,5 min no casual, já com o minijogo). Para o Lixão do ciclo 1
continuar começando mais rápido que o Ferro-velho (1,15×), o valor por ciclo subiu de × 15 para × 22 (e depois para
× 28 com o minijogo, seção 2e; vale também para um save que já esteja no ciclo 1 ou depois).

### 2e. Minijogo do conserto (IR.8b, D22)

| Peça | Valor (`LineTuning`) |
|---|---|
| Barra | o marcador vai e volta a 1,2 barras por segundo (`repairMarkerSpeed`) |
| Faixa verde | 30% da barra no 1º acerto, 24,5% no 2º, 19% no 3º (`repairZone`, `repairZoneShrink`) |
| Acertos para limpar | 3 (`repairHits`); a cada um a faixa passa para o outro lado da barra |
| Erro | a barra pisca e não aceita toque por 0,3 s (`repairMissSeconds`); nada mais |
| Prêmio | 0,5 s da renda nos dois primeiros acertos (`repairHitMoneySeconds`) e 3 s no que limpa (`repairBonusSeconds`) |
| Jogador dos robôs (e do `-irAutoplay`) | lê a barra por 0,8 s (`repairPlayerHitSeconds`) e toca com o marcador no meio da faixa |

A máquina continua se liberando sozinha em 20 s. No simulador o casual abre o minijogo quando olha (a cada 20 s) e leva
3,8 s para limpar; a máquina fica parada nesse tempo. O eficiente continua sem consertar. Como o alvo "níveis nos 3
primeiros minutos do Lixão ciclo 1 ÷ Ferro-velho ≥ 1,15×" tinha folga de 0,02, esses poucos segundos o derrubavam: o
valor por ciclo subiu de × 22 para × 28.

| Offline e anúncio | Valor |
|---|---|
| Offline: teto, eficiência, mínimo | 2 h, 25%, 60 s |
| Offline: anúncio na volta | × 2 |
| Anúncio 2×: duração, acúmulo máximo | 2 min, 4 min |
| Anúncio 2×: limite por dia (UTC), espaçamento | 20, 5 min de relógio desde o último |
| Anúncio no parque | × 2 nas Sementes do parque |

## 3. Alvos e resultado

Os jogadores-robô são os mesmos: o **casual** (de referência) olha a cada 20 s e compra o mais barato; o **eficiente**
compra o plano que se paga mais rápido; o **que protege** toca "PROTEGER!" em toda birra; o **que lê o ganho** compra o
maior "+X/s". Todos compram a Prensa (IR.8b). Entre mundos todos gastam as Sementes na loja, sempre no item mais barato
entre o Bibopzi extra e o multiplicador. Os cenários "com anúncio" também dobram as Sementes de cada parque. "Ativo" é
tempo com o jogo aberto; "relógio" inclui o tempo fora. Saída completa: `dotnet run --project Tools/economy-sim --
check` (2026-12-14, `PASS economy targets`).

| Alvo (conferido por `Tools/economy-sim check`) | Faixa | Resultado |
|---|---|---|
| Mundo 1, casual | 10–18 min | 11,2 min |
| Mundo 2, casual (minutos no mundo) | 35–60 min | 44,4 min |
| Mundo 3, casual (minutos no mundo) | 90–150 min | 99,5 min |
| Mundo 1, eficiente | 6–18 min | 8,1 min |
| Mundo 3, eficiente | 60–150 min | 100,6 min |
| Mundo 1 / 3, quem lê o ganho | 6–18 / 60–150 min | 9,2 / 101,5 min |
| **O recomeço é ganho na hora**: níveis comprados nos 3 primeiros min, visita nova ÷ anterior (casual) | ≥ 1,15× | 2,4× (M2÷M1), 2,0× (M3÷M2), 1,15× (Lixão ciclo 1 ÷ M3) |
| Lixão ciclo 1 ÷ Lixão ciclo 0, casual | 1–4× | 1,6× (17,9 min) |
| Versão da loja (só o Lixão aberto): 2ª visita ao Lixão | 10–60 min | 22,8 min |
| Idem, níveis nos 3 primeiros min, 2ª ÷ 1ª | ≥ 1,15× | 4,3× |
| Anúncio a cada 5 min encurta o mundo 3 (casual / eficiente) | 10–40% / 5–40% | 22,4% / 23,2% |
| Proteger em toda birra encurta o mundo 1 (casual / lê o ganho) | 15–45% | 29,2% / 27,9% |
| Triturador nas compras de quem lê o ganho | ≤ 55% | 22,3% |
| Primeira melhoria ao alcance | ≤ 10 s | 3 s |
| Primeira troca de modelo / primeiro Bibopzi, casual | ≤ 6 / ≤ 12 min | 1,0 / 1,0 min |
| Maior espera entre compras, casual: mundo 1 / 2 / 3 | ≤ 60 s / 6 min / 7 min | 40 s / 80 s / 300 s |
| Mundo 1 dentro da primeira sessão | ≤ 0,3 h de relógio | 0,2 h |
| Mundo 3 em sessões (15 min na 1ª, depois 10 min a cada 3 h) | 18–72 h | 38,1 h |
| Idem, com anúncios | 12–60 h | 28,7 h |
| Volta depois de 2 h ou mais vale (mediana) | 20–45 min de jogo | 30 min |
| Idem, em melhorias mais baratas | ≥ 2 | 14,9 |
| Níveis de Lavadora no mundo 2 / de Ímã no mundo 3 (casual e quem lê o ganho) | ≥ 20 | 45 e 47 / 62 e 61 |
| Níveis de Prensa nos mundos 1 a 3 (casual e quem lê o ganho) | ≥ 60 | 111 e 115 |
| **Ganchos (D19), primeiros 10 min** do jogador que toca missões, achados e o lixo no ar: maior intervalo entre marcos | ≤ 60 s | 20 s |
| Idem: primeira troca de modelo / primeira área limpa | ≤ 3 / ≤ 4 min | 1,0 / 3,0 min |
| Idem: primeira birra só depois da primeira vitória | sim | sim |
| Idem: missões pagas / achados tocados no mundo 1 | ≥ 6 / ≥ 5 | 11 / 6 |

Por cenário (minutos ativos no mundo; entre parênteses, horas de relógio acumuladas quando há tempo fora; a 4ª visita é
o Lixão no ciclo 1):

| Cenário | Mundo 1 | Mundo 2 | Mundo 3 | Lixão, ciclo 1 |
|---|---|---|---|---|
| eficiente | 8,1 | 47,1 | 100,6 | 20,0 |
| eficiente com anúncio | 6,6 | 43,9 | 77,3 | 19,3 |
| casual | 11,2 | 44,4 | 99,5 | 17,9 |
| casual com anúncio | 9,5 | 40,5 | 77,3 | 17,1 |
| casual que protege | 7,9 | 34,3 | 66,2 | 15,1 |
| lê o ganho | 9,2 | 47,5 | 101,5 | 20,5 |
| lê o ganho e protege | 6,6 | 33,1 | 62,1 | 14,5 |
| sessões, casual | 11,2 (0,2 h) | 37,5 (12,8 h) | 77,8 (38,1 h) | 17,0 (41,4 h) |
| sessões, casual com anúncio | 9,5 (0,2 h) | 34,5 (9,7 h) | 60,3 (28,7 h) | 15,5 (35,0 h) |
| só o Lixão aberto (versão da loja), casual | 11,2 | — | — | 22,8 (2ª visita); 3ª visita 170,5 |
| casual com ganchos (missões, achados, lixo no ar; D19) | 7,4 | — | — | — |

Ritmo: o primeiro parque sai na primeira sessão (~11 min, 10 Sementes = +20% de dinheiro para sempre); quem toca os
ganchos o limpa em ~7 min. O segundo mundo leva ~44 min ativos; o terceiro, ~1,5 h. Os números caíram ~15 a 20% no
mundo 2 e no 3 com a Prensa (IR.8b), que soma valor sem mudar as metas.

**Por que o mundo 3 tem a espera mais longa.** De zero, o Ferro-velho passa por uma parede entre os níveis 50 e 100 das
máquinas (o modelo seguinte custa muito mais que o anterior). Antes do Ímã a maior espera chegava a 7,3 min; **na IR.5c
o Ímã alivia essa parede** (do nível 25 dele em diante a linha toda corre mais) e a meta subiu para 5,5 milhões para o
mundo não encurtar demais. Com a Prensa a maior espera está em 260 s (alvo: 7 min).

## 4. Anúncios e offline

- **2× ganho por 2 min**: dobra o dinheiro, não a limpeza (T7). Assistir de novo acumula até 4 min. No cenário "com
  anúncio" o jogador assiste um a cada 5 min de jogo; isso encurta o mundo 3 em ~10%. Limite de 20 por dia (UTC) e 5
  min de relógio entre um anúncio e a próxima oferta (`AdOffers`, igual no jogo e no simulador). O 2× não é salvo.
- **2× Sementes no parque (D18)**: um anúncio por parque, no próprio cartão, fora do limite diário (é um por parque).
- **Offline**: paga **só dinheiro** (T6), 25% da renda por até 2 h (no máximo 30 min de jogo), a partir de 60 s fora;
  o anúncio na volta dobra. O terreno não anda com o jogo fechado: o parque é sempre revelado com o jogador olhando.
  Com relógio para trás nada é creditado (regra do kit). Na volta o cartão "Enquanto você estava fora..." mostra o valor.

## 5. Save e migração (T23)

- **IR.8b**: o formato não muda (`IR3:` + `W3` + `I1`). A Prensa entra como a 6ª melhoria, no **fim** da lista do save do
  kit: um save sem ela carrega com a Prensa no nível 0 e tudo o mais como estava (testes
  `ASaveWrittenBeforeThePressLoadsWithItAtZero` e `ThePhonesSaveLoadsAsItWas`); a partir daí o save leva 6 níveis. Um app
  antigo não lê um save com 6 (o kit recusa melhorias que não conhece).
- **IR.5b**: o laço passa a `W3` (acrescenta a fronteira do caminho em frente, o chapéu, o tempo da visita e, por mundo,
  recorde e faixas pagas; `-1` = visita sem tempo). O `W2` da IR.5d e o `W1` da IR.5a carregam com tudo o que tinham, a
  visita em curso sem tempo e a Lavadora no nível 0 (o save do kit com 4 melhorias carrega com as novas em zero).
- **IR.5c**: o formato não muda. O Ímã usa o mesmo nível da máquina do mundo (a 5ª melhoria do save do kit, que recomeça
  em zero a cada visita), e o Ferro-velho já existia no laço desde a IR.5a: um save `W3` parado no mundo 3 carrega como
  estava, agora com a arte e o Ímã do Ferro-velho.
- Save **IR3**: `IR3:` + o laço (`W1;mundo;ciclo;sementes;ganhas;dobrou;loja×3;parques×3`) + `/` + o save do kit
  (`I1|...`, sempre na etapa 0: o terreno de um mundo é um só). Tudo validado ao carregar (versão, faixas, tamanho);
  um save recusado não muda nada.
- **Migração do IR2** (o save antigo, terrenos em série): o terreno antigo *s* vira o **Lixão no ciclo s**; dinheiro,
  níveis e a fração limpa ficam como estavam; cada terreno antigo *k < s* já limpo vira um parque do Lixão na galeria e
  rende as Sementes que o Lixão daria no ciclo *k* (10 no ciclo 0, 25 no 1, 62 no 2...). Nada se perde: quem já tinha
  limpado terrenos ganha Sementes por eles e continua de onde estava. Exemplo, o save do OPPO (terreno 3 antigo a 98%,
  níveis 50/51/52, 12 Bibopzis): Lixão ciclo 2 a 98%, os mesmos níveis e dinheiro, 35 Sementes (+70%), 2 parques.
- **IR.15c (T52)**: o save passa a `IR3:` + laço + `/` + save do kit + `~` + **`P1`** (as peças da pintura). Formato do `P1`:
  `P1:<fundo>:<peças>`; `<fundo>` é o índice da pintura escolhida de fundo (`-1` = nenhuma, `0..8`) e `<peças>` são **18
  dígitos hexadecimais** (9 pinturas × 1 byte; cada byte tem 1 bit por peça, 8 peças). A pintura é o par (mundo, luz) do
  `PaintingCatalog` (índice = mundo × 3 + luz; a semente é fixa, 1500 + índice); a luz vem da visita ao mundo (1ª manhã,
  2ª entardecer, 3ª noite). Peça ganha = camadas limpas ÷ camadas por peça (`LineTuning.PaintingLayersPerPiece`: Lixão 1,
  Praia 2, Ferro-velho 3); a ordem em que as peças aparecem é a fixa `5,2,6,1,4,7,0,3`. **Da 4ª visita em diante nenhuma
  peça nova** (as nove pinturas são o álbum; o que vem depois é a IR.14). Validação ao carregar: versão `P1`, 3 partes,
  texto de no máximo 48 caracteres e exatamente 18 hex; um texto de peças presente e malformado (versão, partes, tamanho ou
  hex errados) **deixa o álbum vazio e mantém o resto do save** (IR.18, T59; só a linha malformada recusa o save);
  valor numérico fora de faixa (fundo) vira o padrão. Um save sem a parte `~P1` carrega com 0 peças e sem
  fundo. Sem migração (D27: save de teste descartável).

## 6. O que fica em aberto

- **Os três mundos abertos** (IR.5c): depois do Ferro-velho o laço volta ao Lixão no ciclo seguinte (D18), ~17 min no
  casual.
- **Viagem por mundo** (`worldTripScales`) fica × 1 até a arte de cada mundo; a máquina nova de cada mundo entra como
  melhoria nova (o save do kit carrega um save com menos melhorias).
- **A birra (D13)** e o **"+X/s"**: sem mudança (calma, atingidos, conserto e dourado nos mesmos campos).
- **Jogadores reais** compram diferente dos robôs. Os alvos voltam a ser conferidos com o tempo do primeiro parque
  medido no aparelho.

## 7. Como rodar

Da raiz do repositório, com o `studiokit` ao lado (`C:\projects\games\studiokit`) e o .NET SDK 10:

```powershell
dotnet run --project Tools/economy-sim
```

Simula os dez cenários, imprime o resumo, reescreve `docs/economia/*.csv` e confere os alvos (código de saída 0 =
todos dentro). Só conferir, sem escrever: `dotnet run --project Tools/economy-sim -- check`. Testar um número sem
mexer no jogo (não grava nada): `dotnet run --project Tools/economy-sim -- --set cycleGoalGrowth=25` (qualquer campo
do `LineTuning`; listas com `;`, ex.: `--set "worldGoals=24000;450000;2500000"`). A saída é determinística: a mesma
entrada dá os mesmos CSV.

## Camadas do monte (IR.13, T47)

A economia não mudou. A meta de limpeza de cada mundo (a fração que já existia) é dividida em camadas iguais para mostrar o progresso:
Lixão 8, Praia 16, Ferro-velho 24 (`LineTuning.worldLayers`). `economy-sim check` PASS.
