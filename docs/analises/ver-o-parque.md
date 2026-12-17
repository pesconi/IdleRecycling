# Análise — o botão "VER O PARQUE" (IR.34, D46)

Pedido do dono (2026-12-17): tirar o botão; ao limpar o terreno a troca do chefão acontece sozinha, os robôs comemoram e
brincam no parque; depois de limpo some tudo que é upgrade e fica um botão só para voltar ao painel inicial, onde se escolhe
outro mapa; até o jogador sair, os robôs seguem brincando.

## O que o botão fazia (lido no código antes da mudança)

Com 100% do terreno (`LineSession.IsParkReady`) a linha parava e o HUD mostrava a pílula "VER O PARQUE". O toque disparava
`LineGame.RevealPark`. O efeito, um a um, e o destino de cada um:

| Efeito do toque | Destino |
|---|---|
| Som de toque do botão | some com o botão (não há toque); a fanfarra do parque continua |
| Equipe em festa (`crew.SetParty`) | **mantido**, agora automático: festa curta, depois os robôs brincam (`SetPlaying`) |
| Vilão sai/vira morador do parque | **mantido** (mesmo código, disparado pela máquina de estados) |
| Confete | **mantido**; pulado com movimento reduzido (`ReduceMotion.Active`) |
| Fanfarra e fala do vilão (`parkLine`) | **mantidos** |
| Cartão do parque (sementes, recorde, 2× com anúncio) | **mantido**, mas aberto só quando o jogador toca em "SAIR" (ver abaixo) |
| `FinishWorld`: sementes, cartão-postal, próximo mundo | **inalterado**, no mesmo ponto (saída) |

Nada disso toca economia (`LineTuning`), formato ou chaves do save, nem a progressão publicada: **não há ficha de decisão**.

## Novo fluxo

Máquina pura `ParkFlow` (testável sem Unity): `Working → Beat (1,4 s) → Celebrating (4,5 s) → Playing (sem limite)`.
Com movimento reduzido: 0,3 s e 1,5 s. `Step(dt, clean, reducedMotion)` devolve `Reveal` uma vez (dispara os efeitos) e
`Play` uma vez (equipe para de festejar e passa a brincar). `Skip` antecipa a revelação (saída antes do fim da pausa).
Voltar a ter lixo reinicia a máquina.

HUD de parque limpo: upgrades, barra, 2× e missão somem; sobram o botão **SAIR** (o antigo MENU, ≥ 48 dp, estilo B), o
dinheiro e "PARQUE LIMPO" como chips informativos. **SAIR** abre o cartão do parque (sementes/recorde/2×); o botão do cartão
"SAIR DO PARQUE" executa `FinishWorld` e volta ao painel inicial, que oferece escolher outro mundo e marca o concluído.
Toque fora do cartão o fecha e devolve ao parque com os robôs (camada de toque transparente `ClickVeil`, não é `Button`, para
não entrar na checagem de margens/vãos do `ScreenFit`).

## Bug do inglês em 16:9

A faixa do IR.33 escondia o chip da camada em 100% e a pílula (600×72) encostava na faixa, colando MENU em "VER O PARQUE".
Corrigido por construção: sem pílula; o chip da camada nunca some (em parque limpo mostra "PARQUE LIMPO"); se o texto não
cabe, encurta por regra ("4/8", "8 OK!"). Teste de layout automático: `StageTests.TheHudFitsTheFourPortraitShapesInEveryPoseAndLanguage`
cobre 4 formatos × pt/en em todas as poses, incluindo `camada-alta` (14,4K) e `dinheiro-grande` (1,2M).
