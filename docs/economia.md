# Economia — três mundos, Sementes e o ciclo (D18)

Entrega IR.1 (2026-12-06); refeita na IR.4c para o laço da decisão D4 (os Bibopzis trazem o lixo, o Montão faz birra),
re-simulada na IR.4d (linha em U, D5), na IR.4e (campo maior, D10) e na IR.4h (birra nova e ganho visível, D12, D13), e
**refeita na IR.5a para a D18**: três mundos (Lixão, Praia, Ferro-velho) com a fábrica recomeçando do zero entre eles,
Sementes que dão dinheiro para sempre, a loja de Sementes e o ciclo mais difícil depois do mundo 3.
Decisões técnicas T4 a T7, T12 e T23 em [`decisoes.md`](decisoes.md). Os números moram num lugar só,
[`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs), e as contas em
[`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs) (a linha), [`LineCrew.cs`](../Assets/IdleRecycling/Economy/LineCrew.cs)
(a birra) e [`WorldLoop.cs`](../Assets/IdleRecycling/Economy/WorldLoop.cs) (os mundos, as Sementes e a loja). O jogo e o
simulador ([`Tools/economy-sim`](../Tools/economy-sim)) usam esses arquivos e as peças do kit (`IncrementalEconomy`,
`UpgradeDefinition`, `StageProgress`, `TimedMultiplier`, `OfflineEarnings`), compiladas da pasta do kit ao lado. A
curva desta página é, portanto, a que o jogo joga. As tabelas completas estão em [`economia/`](economia):

| Arquivo | O que tem |
|---|---|
| [`melhorias.csv`](economia/melhorias.csv) | custo do próximo nível, custo acumulado, modelo da máquina, itens por segundo e valor do item, nível a nível (máquinas até 120, Bibopzis até 40) |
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
    rodízio): ela para (a linha anda a 0 enquanto isso) até o jogador tocar "DESENTUPIR!" em cima dela, ou o tempo
    acabar.
  - Nunca se perde nível, dinheiro nem Bibopzi. Com o app fechado não há birra (o offline paga a linha calma).
  - Depois da birra, por 15 s, o lixo arremessado está perto da linha e as viagens duram 75% (trazem um terço a mais).
  O "trabalho" acima é a fração dos Bibopzis comprados que está trabalhando (0 protegidos; os do conserto não contam;
  dividida por 0,75 com lixo perto). Tudo é determinístico e puro (`LineCrew`), igual no jogo e no simulador.
- **O HUD mostra o que cada compra rende agora (D12)**: em cada botão, `+X/s` é a diferença de dinheiro por segundo entre
  o nível de agora e o próximo (`LineModel.Gain`, com a linha calma); uma melhoria que não muda nada (uma máquina acima da
  mais lenta, Bibopzis além do que as máquinas aguentam) aparece apagada com "NÃO AJUDA AGORA". No topo, ao lado do
  dinheiro, o dinheiro que entrou de fato por segundo nos últimos 10 s (`RecentRate`: cai na birra, sobe no dourado).
- **Triturador** também dá valor: `valor = 1 × (1 + 0,1 × nível) × 1,25^modelo × valor do mundo × bônus das Sementes`
  (o valor do mundo e o bônus estão na seção 2).
- **Bibopzis**: comprados um a um, até 40 (8 aparecem trabalhando, o resto é número no HUD). Custo 30, × 2,4 a cada um.
  Os Bibopzis extras da loja de Sementes entram de graça no começo de cada mundo, por cima dos comprados.
- **Terreno limpo** conta itens: cada item que sai da linha soma 1, até a meta do mundo (seção 2). A barra para em
  100% e o jogador toca para ver o parque; o cartão do parque mostra as Sementes ganhas, oferece "2× com anúncio" e
  "recomeçar". Mundo novo ou save carregado: a birra recomeça calma.
- **Entre mundos a fábrica recomeça do zero (D18)**: dinheiro, níveis e Bibopzis comprados voltam a zero; ficam as
  Sementes, a loja e a galeria de parques.

Nomes no código (inglês, neutros): `Hopper` = Funil, `Belt` = Esteira, `Crusher` = Triturador, `Helpers` = Bibopzis.

## 2. Os números

| Melhoria | Custo do nível 1 | Custo × por nível | Itens/s no nível 0 | + por nível | Observação |
|---|---|---|---|---|---|
| Funil | 6 | 1,22 | 3,0 | 0,90 | dobra nos níveis 10, 25, 50, 100… |
| Esteira | 10 | 1,23 | 3,65 | 0,96 | idem (3,65 desde a IR.4h: com 3,6 o funil 6 e a esteira 5 empatavam em 8,4 itens/s, e o "+X/s" dos dois dava 0) |
| Triturador | 15 | 1,24 | 3,3 | 0,90 | idem; valor do item +10% por nível e × 1,25 por modelo |
| Bibopzis | 30 | 2,4 | 1 Bibopzi | +1 | até 40; viagem de 7,8 a 26,4 s pela área; carga 17 × (1 + 0,15 × níveis das máquinas) |

| Birra do Montão | Valor |
|---|---|
| Calma entre birras | 80 s |
| Aviso, arremesso | 3,5 s, 2,5 s |
| Protegeu a tempo: lixo dourado | × 2,5 por 15 s |
| Não protegeu: atingidos, conserto | 1 a cada 2 na rua (`hitOneIn = 2`), 30–60 s, sempre ≥ 1 trabalhando |
| Não protegeu: máquina soterrada | 20 s parada (`buriedRate = 0`), um toque desentope |
| Lixo perto depois da birra: duração, viagem | 15 s, 75% |

**Mundos (D18).** Cada mundo é dado (`worldGoals`, `worldValues`, `worldTripScales`, `worldSeeds`), com lugar para a
máquina nova de cada um (Lavadora na IR.5b, Ímã na IR.5c). A viagem dos Bibopzis por mundo começa igual (× 1) até a
arte de cada mundo dizer a distância.

| Mundo | Meta (itens) | Valor do item | Sementes do parque |
|---|---|---|---|
| 1 Lixão | 24.000 | × 1 | 10 |
| 2 Praia | 450.000 | × 3 | 30 |
| 3 Ferro-velho | 2.500.000 | × 9 | 80 |
| **Ciclo** (depois do mundo 3, volta ao 1) | × 20 por ciclo | × 15 por ciclo | × 2,5 por ciclo (arredondado) |

Ciclo 1: Lixão 480 mil itens, valor × 15, 25 Sementes; Praia 9 milhões; Ferro-velho 50 milhões (`loja-de-sementes.csv`).

**Sementes e loja.** Cada Semente **ganha** (não a gasta) dá **+2% de dinheiro para sempre**: gastar na loja não tira o
bônus. O anúncio no cartão do parque **dobra as Sementes daquele parque** (fica salvo: fechar o app no cartão não perde).

| Loja de Sementes | Preço (Sementes) | Efeito | Máximo |
|---|---|---|---|
| +1 Bibopzi no começo de cada mundo | 4, × 3 por nível | +1 Bibopzi grátis | 4 |
| Dinheiro + 25% | 6, × 1,6 por nível | × (1 + 0,25 × nível) no dinheiro | sem teto |
| Chapéus | 5, × 1,5 por nível | só aparência | 6 (aparecem com os chapéus do kit, K.27; até lá ficam fora da tela) |

O dinheiro de um mundo é `renda da linha × (1 + 0,02 × Sementes ganhas) × multiplicador da loja`.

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
maior "+X/s". Entre mundos todos gastam as Sementes na loja, sempre no item mais barato entre o Bibopzi extra e o
multiplicador. Os cenários "com anúncio" também dobram as Sementes de cada parque. "Ativo" é tempo com o jogo aberto;
"relógio" inclui o tempo fora. Saída completa: `dotnet run --project Tools/economy-sim -- check` (2026-12-08, `PASS
economy targets`).

| Alvo (conferido por `Tools/economy-sim check`) | Faixa | Resultado |
|---|---|---|
| Mundo 1, casual | 10–18 min | 12,2 min |
| Mundo 2, casual (minutos no mundo) | 35–60 min | 46,2 min |
| Mundo 3, casual (minutos no mundo) | 90–150 min | 115,5 min |
| Mundo 1, eficiente | 6–18 min | 10,0 min |
| Mundo 3, eficiente | 60–150 min | 132,2 min |
| Mundo 1 / 3, quem lê o ganho | 6–18 / 60–150 min | 10,1 / 119,6 min |
| **O recomeço é ganho na hora**: níveis comprados nos 3 primeiros min, visita nova ÷ anterior (casual) | ≥ 1,15× | 3,1× (M2÷M1), 1,4× (M3÷M2), 1,2× (Lixão ciclo 1 ÷ M3) |
| Lixão ciclo 1 ÷ Lixão ciclo 0, casual | 1–4× | 1,9× (22,8 min) |
| Versão da loja (só o Lixão aberto): 2ª visita ao Lixão | 10–60 min | 31,0 min |
| Idem, níveis nos 3 primeiros min, 2ª ÷ 1ª | ≥ 1,15× | 4,5× |
| Anúncio a cada 5 min encurta o mundo 3 (casual / eficiente) | 10–40% / 5–40% | 10,4% / 8,2% |
| Proteger em toda birra encurta o mundo 1 (casual / lê o ganho) | 15–45% | 26,8% / 28,0% |
| Triturador nas compras de quem lê o ganho | ≤ 55% | 29,7% |
| Primeira melhoria ao alcance | ≤ 10 s | 3 s |
| Primeira troca de modelo / primeiro Bibopzi, casual | ≤ 6 / ≤ 12 min | 2,0 / 2,0 min |
| Maior espera entre compras, casual: mundo 1 / 2 / 3 | ≤ 60 s / 6 min / 8 min | 40 s / 2 min / 7,3 min |
| Mundo 1 dentro da primeira sessão | ≤ 0,3 h de relógio | 0,2 h |
| Mundo 3 em sessões (15 min na 1ª, depois 10 min a cada 3 h) | 18–72 h | 41,4 h |
| Idem, com anúncios | 12–60 h | 35,1 h |
| Volta depois de 2 h ou mais vale (mediana) | 20–45 min de jogo | 30 min |
| Idem, em melhorias mais baratas | ≥ 2 | 6,7 |

Por cenário (minutos ativos no mundo; entre parênteses, horas de relógio acumuladas quando há tempo fora; a 4ª visita é
o Lixão no ciclo 1):

| Cenário | Mundo 1 | Mundo 2 | Mundo 3 | Lixão, ciclo 1 |
|---|---|---|---|---|
| eficiente | 10,0 | 46,3 | 132,2 | 25,3 |
| eficiente com anúncio | 7,8 | 37,6 | 121,4 | 23,3 |
| casual | 12,2 | 46,2 | 115,5 | 22,8 |
| casual com anúncio | 9,8 | 38,0 | 103,4 | 20,3 |
| casual que protege | 9,0 | 34,7 | 90,4 | 18,1 |
| lê o ganho | 10,1 | 42,7 | 119,6 | 23,6 |
| lê o ganho e protege | 7,3 | 29,1 | 85,6 | 17,4 |
| sessões, casual | 12,2 (0,2 h) | 31,9 (9,7 h) | 97,5 (41,4 h) | 20,0 (47,7 h) |
| sessões, casual com anúncio | 9,8 (0,2 h) | 26,5 (9,6 h) | 88,3 (35,1 h) | 18,1 (41,4 h) |
| só o Lixão aberto (versão da loja), casual | 12,2 | — | — | 31,0 (2ª visita); 3ª visita 294,9 |

Ritmo: o primeiro parque sai na primeira sessão (~12 min, 10 Sementes = +20% de dinheiro para sempre); o segundo mundo
leva ~46 min ativos; o terceiro, ~2 h. O casual chega ao fim do mundo 3 com 120 Sementes ganhas (+240%), 2 Bibopzis
extras e o multiplicador no nível 2.

**Por que o mundo 3 tem a espera mais longa (8 min).** De zero, o Ferro-velho em ~2 h passa por uma parede entre os
níveis 50 e 100 das máquinas (o modelo seguinte custa muito mais que o anterior). Meta 2,5 milhões e valor × 9 dão 115
min ao casual com a maior espera em 7,3 min; o alvo do mundo 3 subiu para 8 min (o dos mundos 1 e 2 ficou em 60 s e 6
min). A máquina nova do Ferro-velho (Ímã, IR.5c) é o lugar de aliviar essa parede.

## 4. Anúncios e offline

- **2× ganho por 2 min**: dobra o dinheiro, não a limpeza (T7). Assistir de novo acumula até 4 min. No cenário "com
  anúncio" o jogador assiste um a cada 5 min de jogo; isso encurta o mundo 3 em ~10%. Limite de 20 por dia (UTC) e 5
  min de relógio entre um anúncio e a próxima oferta (`AdOffers`, igual no jogo e no simulador). O 2× não é salvo.
- **2× Sementes no parque (D18)**: um anúncio por parque, no próprio cartão, fora do limite diário (é um por parque).
- **Offline**: paga **só dinheiro** (T6), 25% da renda por até 2 h (no máximo 30 min de jogo), a partir de 60 s fora;
  o anúncio na volta dobra. O terreno não anda com o jogo fechado: o parque é sempre revelado com o jogador olhando.
  Com relógio para trás nada é creditado (regra do kit). Na volta o cartão "Enquanto você estava fora..." mostra o valor.

## 5. Save e migração (T23)

- Save **IR3**: `IR3:` + o laço (`W1;mundo;ciclo;sementes;ganhas;dobrou;loja×3;parques×3`) + `/` + o save do kit
  (`I1|...`, sempre na etapa 0: o terreno de um mundo é um só). Tudo validado ao carregar (versão, faixas, tamanho);
  um save recusado não muda nada.
- **Migração do IR2** (o save antigo, terrenos em série): o terreno antigo *s* vira o **Lixão no ciclo s**; dinheiro,
  níveis e a fração limpa ficam como estavam; cada terreno antigo *k < s* já limpo vira um parque do Lixão na galeria e
  rende as Sementes que o Lixão daria no ciclo *k* (10 no ciclo 0, 25 no 1, 62 no 2...). Nada se perde: quem já tinha
  limpado terrenos ganha Sementes por eles e continua de onde estava. Exemplo, o save do OPPO (terreno 3 antigo a 98%,
  níveis 50/51/52, 12 Bibopzis): Lixão ciclo 2 a 98%, os mesmos níveis e dinheiro, 35 Sementes (+70%), 2 parques.

## 6. O que fica em aberto

- **Versão da loja com só o Lixão**: enquanto a Praia e o Ferro-velho não têm arte (IR.5b, IR.5c), a versão da loja
  cicla o Lixão: a 3ª visita leva ~5 h ativas (ciclo 2). Com os três mundos abertos o ciclo 1 volta a ~20 min por mundo.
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
