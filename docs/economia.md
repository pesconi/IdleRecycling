# Economia — curva do terreno 1 ao 3

Entrega IR.1 (2026-12-06); refeita na IR.4c para o laço da decisão D4 (os Bibopzis trazem o lixo, o Montão faz birra) e
re-simulada na IR.4d com as distâncias da linha em U (D5), na IR.4e com o campo maior (D10: 8 áreas, viagem por área) e na
IR.4h com a birra nova e o ganho visível (D12, D13).
Decisões técnicas T4 a T7 e T12 em [`decisoes.md`](decisoes.md). Os números moram num lugar só,
[`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs), e as contas em
[`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs) (a linha) e
[`LineCrew.cs`](../Assets/IdleRecycling/Economy/LineCrew.cs) (a birra e os Bibopzis atingidos). O jogo e o simulador
([`Tools/economy-sim`](../Tools/economy-sim)) usam esses arquivos e as peças do kit (`IncrementalEconomy`,
`UpgradeDefinition`, `StageProgress`, `TimedMultiplier`, `OfflineEarnings`), compiladas da pasta do kit ao lado. A
curva desta página é, portanto, a que o jogo joga. As tabelas completas estão em [`economia/`](economia):

| Arquivo | O que tem |
|---|---|
| [`melhorias.csv`](economia/melhorias.csv) | custo do próximo nível, custo acumulado, modelo da máquina, itens por segundo e valor do item, nível a nível (máquinas até 120, Bibopzis até 40) |
| [`terrenos.csv`](economia/terrenos.csv) | quando cada terreno chega a 100% em cada cenário, com os níveis e a renda naquele momento |
| [`offline.csv`](economia/offline.csv) | cada volta do jogador nos cenários por sessões: quanto o offline pagou e quanto isso vale |
| [`linha-do-tempo.csv`](economia/linha-do-tempo.csv) | o jogador de referência a cada 30 s: terreno, % limpo, dinheiro, renda, o que as máquinas aguentam, o que os Bibopzis trazem, níveis |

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
- **Triturador** também dá valor: `valor = 1 × (1 + 0,1 × nível) × 1,25^modelo × 1,5^terreno`. Cada terreno novo
  (terreno 1 = índice 0) paga 50% mais por item.
- **Bibopzis**: comprados um a um, até 40 (8 aparecem trabalhando, o resto é número no HUD). Custo 30, × 2,4 a cada um.
- **Terreno limpo** conta itens: cada item que sai da linha soma 1. Meta do terreno *n*: `24.000 × 6^(n−1)` itens
  (24.000; 144.000; 864.000; 5,2 milhões). A barra para em 100% e o jogador toca para ver o parque; só então o próximo
  terreno começa (`StageProgress.TryAdvance`). Terreno novo ou save carregado: a birra recomeça calma.
- **Melhorias e dinheiro continuam de um terreno para o outro** (sem prestígio na v1).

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
| Calma entre birras | 80 s (70 até a IR.4c–IR.4b) |
| Aviso, arremesso | 3,5 s, 2,5 s |
| Protegeu a tempo: lixo dourado | × 2,5 por 15 s |
| Não protegeu: atingidos, conserto | 1 a cada 2 na rua (`hitOneIn = 2`), 30–60 s, sempre ≥ 1 trabalhando |
| Não protegeu: máquina soterrada | 20 s parada (`buriedRate = 0`), um toque desentope |
| Lixo perto depois da birra: duração, viagem | 15 s, 75% |
| Ganho médio no topo do HUD | últimos 10 s |

| Terrenos, offline e anúncio | Valor |
|---|---|
| Meta do terreno 1 | 24.000 itens |
| Meta, crescimento por terreno | × 6 |
| Valor do item, crescimento por terreno | × 1,5 |
| Offline: teto, eficiência, mínimo | 2 h, 25%, 60 s |
| Offline: anúncio na volta | × 2 |
| Anúncio 2×: duração, acúmulo máximo | 2 min, 4 min |
| Anúncio 2×: limite por dia (UTC), espaçamento | 20, 5 min de relógio desde o último |

Bibopzis no `melhorias.csv`: o segundo custa 30, o terceiro 72, o quarto 173; o oitavo 5.733; o nono 13.759.

## 3. Alvos e resultado

O **jogador de referência** é o casual: olha a tela a cada 20 s e compra as melhorias mais baratas que couberem; não
protege os Bibopzis nas birras. O **eficiente** compra no momento certo o plano que se paga mais rápido: é o mais rápido
possível e só tem piso. O **casual que protege** é o casual que toca "PROTEGER!" em toda birra. Desde a IR.4h (D12) há
também quem **lê o "+X/s"**: a cada 20 s compra a melhoria de maior ganho por segundo que couber (`BestGain`), com e sem
proteger. O casual e o que lê o ganho tocam "DESENTUPIR!" quando olham (a cada 20 s); o eficiente nunca. "Ativo" é tempo
com o jogo aberto; "relógio" inclui o tempo fora.

| Alvo (conferido por `Tools/economy-sim check`) | Faixa | Resultado |
|---|---|---|
| Terreno 1 a 100%, casual | 10–15 min | 12,2 min |
| Terreno 1, eficiente | 6–15 min | 10,0 min |
| Terreno 1, quem lê o ganho | 6–15 min | 10,1 min |
| Terreno 1 dentro da primeira sessão (15 min) | ≤ 0,25 h de relógio | 0,2 h |
| Terreno 2, casual (acumulado) | 20–40 min | 33,1 min |
| Terreno 3, casual (acumulado) | 60–120 min | 114,6 min |
| Terreno 3, eficiente | 40–120 min | 110,1 min |
| Terreno 3, quem lê o ganho | 40–120 min | 99,8 min |
| Anúncio a cada 5 min encurta o terreno 3 (casual / eficiente) | 10–35% / 5–35% | 10,6% / 10,0% |
| **Proteger em toda birra encurta o terreno 1, casual** (D13: "proteger é sentido") | 15–45% | 26,8% |
| **Idem, quem lê o ganho** | 15–45% | 28,0% |
| **Triturador nas compras de quem lê o ganho** (o "+X/s" não deixa uma máquina dominar) | ≤ 55% | 28,7% |
| Primeira melhoria ao alcance | ≤ 10 s | 3 s |
| Primeira troca de modelo, casual | ≤ 6 min | 2,0 min |
| Primeiro Bibopzi comprado, casual | ≤ 12 min | 2,0 min |
| Maior espera entre compras no terreno 1, casual | ≤ 60 s | 40 s |
| Maior espera entre compras até o terreno 3, casual | ≤ 6 min | 5,0 min |
| Terreno 3 em sessões (15 min na 1ª, depois 10 min a cada 3 h) | 12–48 h | 22,3 h |
| Idem, com anúncios durante o jogo e na volta | 8–40 h | 19,2 h |
| Volta depois de 2 h ou mais vale (mediana, terrenos 1–3) | 20–45 min de jogo | 30 min |
| Idem, em melhorias mais baratas | ≥ 2 | 9,1 |

Por cenário (minutos ativos até 100%; entre parênteses, horas de relógio quando há tempo fora):

| Cenário | Terreno 1 | Terreno 2 | Terreno 3 | Terreno 4 (fora dos alvos) |
|---|---|---|---|---|
| eficiente | 10,0 | 32,6 | 110,1 | 408,2 |
| eficiente com anúncio | 7,8 | 29,0 | 99,1 | 394,1 |
| casual | 12,2 | 33,1 | 114,6 | 388,2 |
| casual com anúncio | 9,8 | 29,5 | 102,4 | 372,7 |
| casual que protege | 9,0 | 25,5 | 83,6 | 284,6 |
| lê o ganho | 10,1 | 30,2 | 99,8 | 372,7 |
| lê o ganho e protege | 7,3 | 22,6 | 71,2 | 267,0 |
| sessões, casual | 12,2 (0,2 h) | 29,2 (6,5 h) | 79,1 (22,3 h) | 302,1 (92,0 h) |
| sessões, casual com anúncio | 9,8 (0,2 h) | 25,9 (6,4 h) | 71,7 (19,2 h) | 281,3 (85,7 h) |

Ritmo que isso dá: o primeiro parque sai na primeira sessão (~12 min); o segundo, na segunda sessão do dia; o
terceiro, no fim do primeiro dia. O segundo Bibopzi chega aos 2 min e a primeira máquina troca de modelo aos 2 min.

**Antes e depois da IR.4h (D13).** Com a birra antiga (atingido anda a 25% por 25 s), proteger encurtava o terreno 1 em
13,3%: pouco para ser sentido. Agora quem não protege perde Bibopzis para o conserto e uma máquina por 20 s, e quem
protege ganha 15 s de dourado: o casual que protege fecha o terreno 1 em 9,0 min em vez de 12,2 (−27%). Para o casual
que não protege não ficar lento demais, a calma subiu de 70 para 80 s e só metade dos desprotegidos é atingida; com isso
o casual ficou dentro dos alvos (12,2 / 33,1 / 114,6 min; eram 11,8 / 32,0 / 107,5). Até o terreno 4 (388 min ativos), o casual
que não protege soma 87 170 Bibopzi-segundos no conserto (em média ~3,7 dos seus Bibopzis fora) e 46 min de máquina
soterrada, tocando "DESENTUPIR!" 268 vezes (`conserto`, `soterrada`, `desentupiu` no resumo do simulador); o casual que
protege passa 49 min com lixo dourado e nada no conserto. Quem lê o "+X/s" divide as
compras entre as três máquinas (triturador 29%, funil e esteira o resto): o ganho visível não puxa tudo para o
triturador.

**Antes e depois da IR.4e** (mesmo simulador; o "antes" é a viagem única de 14 s com carga 14, refeita com
`dotnet run --project Tools/economy-sim -- check --set "tripSecondsByArea=14;14;14;14;14;14;14;14" --set baseLoad=14`,
que reproduz os números da IR.4d): terreno 1 casual 12,6 → 11,8 min; terreno 3 casual 104,7 → 107,5 min; primeira
melhoria ao alcance 6 → 3 s; primeira compra do casual 20 → 20 s (a primeira olhada dele) e do eficiente 31 → 7 s; a
maior espera até o terreno 3 sobe de 3 para 4,3 min (o fim de cada terreno, nas áreas longe), dentro do alvo de 6 min.
A primeira compra não ficou mais lenta.
No terreno 1 o casual chega a 8 Bibopzis (todos à vista) e alterna o gargalo entre as máquinas e os Bibopzis
(`linha-do-tempo.csv`, colunas `maquinas_aguentam` e `bibopzis_trazem`). Uma birra a cada ~76 s: cerca de 10 no
primeiro terreno.

## 4. Anúncios e offline

- **2× ganho por 2 min**: dobra o dinheiro, não a limpeza (T7). Assistir de novo acumula até 4 min. No cenário "com
  anúncio" o jogador assiste um a cada 5 min de jogo; isso encurta o terreno 3 em 10–12%. O efeito é pequeno de
  propósito: o anúncio ajuda, mas não é obrigatório para ver o próximo parque. Desde a IR.6 (T22) a oferta respeita um
  limite de 20 por dia (UTC) e 5 min de relógio entre um anúncio e a próxima oferta (`adDailyLimit`, `adSpacingSeconds`;
  a mesma classe `AdOffers` no jogo e no simulador). No jogo contínuo do simulador o limite só chega no terreno 4 (20
  anúncios em ~100 min): os terrenos 1–3 não mudaram e o terreno 4 com anúncio passou de 386,8 para 394,1 min (eficiente)
  e de 362,8 para 372,7 (casual). O botão "2×" fica ao lado do dinheiro: aparece quando a oferta vale e o anúncio está
  carregado; enquanto o 2× corre, mostra a contagem, e o "+X/s" do topo e dos botões já vêm dobrados. O 2× não é salvo:
  fechar o app o perde (como no simulador, ele não corre fora).
- **Offline**: paga **só dinheiro** (T6), 25% da renda por até 2 h (no máximo 30 min de jogo), a partir de 60 s
  fora. O anúncio na volta dobra (60 min de jogo). O terreno não anda com o jogo fechado: o parque é sempre revelado
  com o jogador olhando. Com relógio para trás nada é creditado (regra do kit). A renda offline é a da linha calma
  (sem birra). Na volta (abrir o app ou voltar de uma pausa longa) o dinheiro é pago na hora e o cartão "Enquanto você
  estava fora..." mostra o valor e quanto tempo os Bibopzis trabalharam, com "2× com anúncio" (fora do limite diário: é
  um por volta) e OK; fechar o app com o cartão aberto não perde nada.

## 5. O que fica em aberto (para a entrega de economia fina)

- **Terreno 4** já não é parede (~6,1 h ativas, ~3,7 dias em sessões), mas fica fora dos alvos. Caminhos, a medir na
  entrega de economia fina: metas por terreno como tabela (o `StageGoalCurve` do kit só faz série geométrica: seria
  uma entrega K), modelos novos de máquina a cada terreno, ou valor por terreno maior.
- **A birra (D13)**: se jogadores reais acharem pesada, os botões são a calma (`tantrumCalmSeconds`), quantos são
  atingidos (`hitOneIn`) e o conserto (`repairMinSeconds`/`repairMaxSeconds`); se acharem que proteger não compensa, o
  dourado (`goldValue`, `goldSeconds`). O alvo "proteger encurta o terreno 1 em 15–45%" segura os dois lados.
- **O "+X/s"** é o ganho com a linha calma: não conta a birra nem o dourado (é o que a compra muda na linha).
- **Jogadores reais** compram diferente dos robôs. Os alvos voltam a ser conferidos com o tempo do primeiro parque
  medido no aparelho.

## 6. Como rodar

Da raiz do repositório, com o `studiokit` ao lado (`C:\projects\games\studiokit`) e o .NET SDK 10:

```powershell
dotnet run --project Tools/economy-sim
```

Simula os nove cenários, imprime o resumo, reescreve `docs/economia/*.csv` e confere os alvos (código de saída 0 =
todos dentro). Só conferir, sem escrever: `dotnet run --project Tools/economy-sim -- check`. Testar um número sem
mexer no jogo (não grava nada): `dotnet run --project Tools/economy-sim -- --set terrainGoalGrowth=8` (qualquer campo
do `LineTuning`; listas com `;`, ex.: `--set tierLevels=10;25;50`). A saída é determinística: a mesma entrada dá os
mesmos CSV.
