# Economia — curva do terreno 1 ao 3

Entrega IR.1 (2026-12-06). Decisões técnicas T4 a T7 em [`decisoes.md`](decisoes.md). Os números moram num lugar só,
[`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs), e as contas em
[`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs). O jogo e o simulador
([`Tools/economy-sim`](../Tools/economy-sim)) usam esses dois arquivos e as peças do kit (`IncrementalEconomy`,
`UpgradeDefinition`, `StageProgress`, `TimedMultiplier`, `OfflineEarnings`), compiladas da pasta do kit ao lado. A
curva desta página é, portanto, a que o jogo joga. As tabelas completas estão em [`economia/`](economia):

| Arquivo | O que tem |
|---|---|
| [`melhorias.csv`](economia/melhorias.csv) | custo do próximo nível, custo acumulado, modelo da máquina, itens por segundo e valor do item, nível a nível (máquinas até 120, Bibopzis até 8) |
| [`terrenos.csv`](economia/terrenos.csv) | quando cada terreno chega a 100% em cada cenário, com os níveis e a renda naquele momento |
| [`offline.csv`](economia/offline.csv) | cada volta do jogador nos cenários por sessões: quanto o offline pagou e quanto isso vale |
| [`linha-do-tempo.csv`](economia/linha-do-tempo.csv) | o jogador de referência a cada 30 s: terreno, % limpo, dinheiro, renda, níveis |

## 1. Como a linha rende

- **Uma moeda** (dinheiro). Cada item que sai da prensa vira um fardo vendido: `dinheiro/s = itens/s × valor do item`
  (× 2 enquanto o anúncio estiver ativo).
- **A linha anda no passo da máquina mais lenta**: `itens/s = min(funil, esteira, triturador) × (1 + 0,25 × Bibopzis)`.
  Uma máquina acima das outras não acelera nada; quem está no gargalo é a que pede melhoria (e é onde os Bibopzis
  aparecem trabalhando).
- **Cada máquina** rende `base + passo × nível` itens por segundo e **dobra** a cada troca de modelo, nos níveis
  10, 25, 50, 100, 150, 200 e 300. A troca é o momento visível de "máquina maior".
- **Triturador** também dá valor: `valor = 1 × (1 + 0,1 × nível) × 1,25^modelo × 2^terreno`. Cada terreno novo
  (terreno 1 = índice 0) paga o dobro por item.
- **Bibopzis**: até 8, comprados um a um; cada um soma 25% na linha inteira. O custo triplica (× 3,2) a cada um.
- **Terreno limpo** conta itens: cada item que sai da linha soma 1. Meta do terreno *n*: `5.000 × 14^(n−1)` itens
  (5.000; 70.000; 980.000; 13,7 milhões). A barra para em 100% e o jogador toca para ver o parque; só então o próximo
  terreno começa (`StageProgress.TryAdvance`).
- **Melhorias e dinheiro continuam de um terreno para o outro** (sem prestígio na v1).

Nomes no código (inglês, neutros): `Hopper` = Funil, `Belt` = Esteira, `Crusher` = Triturador, `Helpers` = Bibopzis.

## 2. Os números

| Melhoria | Custo do nível 1 | Custo × por nível | Itens/s no nível 0 | + por nível | Observação |
|---|---|---|---|---|---|
| Funil | 6 | 1,22 | 1,0 | 0,30 | dobra nos níveis 10, 25, 50, 100… |
| Esteira | 10 | 1,23 | 1,2 | 0,32 | idem |
| Triturador | 15 | 1,24 | 1,1 | 0,30 | idem; valor do item +10% por nível e × 1,25 por modelo |
| Bibopzis | 150 | 3,2 | — | — | até 8; cada um +25% na linha |

| Terrenos, offline e anúncio | Valor |
|---|---|
| Meta do terreno 1 | 5.000 itens |
| Meta, crescimento por terreno | × 14 |
| Valor do item, crescimento por terreno | × 2 |
| Offline: teto, eficiência, mínimo | 2 h, 25%, 60 s |
| Offline: anúncio na volta | × 2 |
| Anúncio 2×: duração, acúmulo máximo | 2 min, 4 min |

Exemplos do `melhorias.csv`: funil nível 10 custa 44 (acumulado 172) e rende 8 itens/s; nível 25 custa 865 e rende
34 itens/s; nível 50 custa 124.779 e rende 128 itens/s. Bibopzis: 150, 480, 1.536, 4.915… o oitavo custa 515.396.

## 3. Alvos e resultado

O **jogador de referência** é o casual: olha a tela a cada 20 s e compra as melhorias mais baratas que couberem. O
**eficiente** compra no momento certo o plano que se paga mais rápido (inclusive subir as três máquinas juntas quando
o gargalo é dividido): é o mais rápido possível e só tem piso. "Ativo" é tempo com o jogo aberto; "relógio" inclui o
tempo fora.

| Alvo (conferido por `Tools/economy-sim check`) | Faixa | Resultado |
|---|---|---|
| Terreno 1 a 100%, casual | 10–15 min | 11,8 min |
| Terreno 1, eficiente | 6–15 min | 8,2 min |
| Terreno 1 dentro da primeira sessão (15 min) | ≤ 0,25 h de relógio | 0,2 h |
| Terreno 2, casual (acumulado) | 20–40 min | 25,5 min |
| Terreno 3, casual (acumulado) | 60–120 min | 79,7 min |
| Terreno 3, eficiente | 40–120 min | 63,7 min |
| Anúncio a cada 5 min encurta o terreno 3 (casual / eficiente) | 10–35% / 5–35% | 12,8% / 10,8% |
| Primeira melhoria ao alcance | ≤ 10 s | 6 s |
| Primeira troca de modelo, casual | ≤ 6 min | 4,0 min |
| Primeiro Bibopzi, casual | ≤ 12 min | 8,0 min |
| Maior espera entre compras no terreno 1, casual | ≤ 60 s | 20 s |
| Maior espera entre compras até o terreno 3, casual | ≤ 6 min | 2 min |
| Terreno 3 em sessões (15 min na 1ª, depois 10 min a cada 3 h) | 12–48 h | 16,0 h |
| Idem, com anúncios durante o jogo e na volta | 8–40 h | 15,9 h |
| Volta depois de 2 h ou mais vale (mediana, terrenos 1–3) | 20–45 min de jogo | 30 min |
| Idem, em melhorias mais baratas | ≥ 2 | 22,6 |

Por cenário (minutos ativos até 100%; entre parênteses, horas de relógio quando há tempo fora):

| Cenário | Terreno 1 | Terreno 2 | Terreno 3 | Terreno 4 (fora dos alvos) |
|---|---|---|---|---|
| eficiente | 8,2 | 18,9 | 63,7 | 475,6 |
| eficiente com anúncio | 6,2 | 15,7 | 56,8 | 459,8 |
| casual | 11,8 | 25,5 | 79,7 | 512,6 |
| casual com anúncio | 9,4 | 21,2 | 69,5 | 492,4 |
| sessões, casual | 11,8 (0,2 h) | 22,9 (3,4 h) | 60,8 (16,0 h) | 457,0 (142,6 h) |
| sessões, casual com anúncio | 9,4 (0,2 h) | 19,6 (3,3 h) | 56,1 (15,9 h) | 438,4 (136,3 h) |

Ritmo que isso dá: o primeiro parque sai na primeira sessão (~12 min); o segundo, na segunda sessão do dia; o
terceiro, no fim do primeiro dia ou no começo do segundo. A primeira máquina troca de modelo aos 4 min e o primeiro
Bibopzi chega aos 8 min, antes do primeiro parque.

## 4. Anúncios e offline

- **2× ganho por 2 min**: dobra o dinheiro, não a limpeza (T7). Assistir de novo acumula até 4 min. No cenário "com
  anúncio" o jogador assiste um a cada 5 min de jogo; isso encurta o terreno 3 em 11–13%. O efeito é pequeno de
  propósito: o anúncio ajuda, mas não é obrigatório para ver o próximo parque. O limite diário e o espaçamento entre
  ofertas são da entrega de anúncios.
- **Offline**: paga **só dinheiro** (T6), 25% da renda por até 2 h (no máximo 30 min de jogo), a partir de 60 s
  fora. O anúncio na volta dobra (60 min de jogo). O terreno não anda com o jogo fechado: o parque é sempre revelado
  com o jogador olhando. Com relógio para trás nada é creditado (regra do kit).

## 5. O que fica em aberto (para a entrega de economia fina)

- **Parede no terreno 4.** Os alvos cobrem os terrenos 1–3. O terreno 4 leva ~8,5 h de jogo ativo (~6 dias em
  sessões): a meta cresce × 14 e a linha cresce devagar depois que os 8 Bibopzis estão comprados (o que acontece no
  terreno 3). Caminhos, a medir na entrega de economia fina: metas por terreno como tabela (o `StageGoalCurve` do kit
  só faz série geométrica: seria uma entrega K), mais Bibopzis liberados por terreno, modelos novos de máquina a cada
  terreno, ou valor por terreno maior.
- **Uma linha só**, sem custo de manutenção nem eventos: a v1 é isso; a economia fina mede se o meio do jogo
  (terrenos 3–5) precisa de um segundo motivo de compra.
- **Jogadores reais** compram diferente dos robôs. Os alvos voltam a ser conferidos na fatia jogável com o tempo do
  primeiro parque medido no aparelho.

## 6. Como rodar

Da raiz do repositório, com o `studiokit` ao lado (`C:\projects\games\studiokit`) e o .NET SDK 10:

```powershell
dotnet run --project Tools/economy-sim
```

Simula os seis cenários, imprime o resumo, reescreve `docs/economia/*.csv` e confere os alvos (código de saída 0 =
todos dentro). Só conferir, sem escrever: `dotnet run --project Tools/economy-sim -- check`. Testar um número sem
mexer no jogo (não grava nada): `dotnet run --project Tools/economy-sim -- --set terrainGoalGrowth=12` (qualquer campo
do `LineTuning`; listas com `;`, ex.: `--set tierLevels=10;25;50`). A saída é determinística: a mesma entrada dá os
mesmos CSV.
