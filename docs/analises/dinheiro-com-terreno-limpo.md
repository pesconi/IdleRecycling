# Dinheiro entrando com o terreno limpo (IR.32, D44)

**Pergunta do dono (2026-12-17):** com o cenário limpo e o botão "VER O PARQUE" na tela, os bibopzis continuam coletando lixo
invisível e o dinheiro continua subindo. Faz sentido?

## O que o código fazia (fatos, lidos em `LinePlay.Step`, `LineSession.Deliver`, `HelperCrew`)

1. `LineSession.IsParkReady` vale assim que o terreno chega a 100%. O jogo só para a linha quando o jogador aperta o botão
   (`LineGame.RevealPark` liga `party`). Entre os dois momentos a linha seguia viva.
2. A equipe continuava indo aos montes de lixo (`heapSpots`, pontos fixos do mundo): o lixo dos montes já não aparece com o
   terreno limpo, mas a corrida de busca/entrega seguia, e cada carga entrava no funil.
3. `LineSession.Deliver` sempre paga o dinheiro do fardo vendido; o que o terreno faz com a limpeza (`terrain.Add`) já está
   no teto e é só recortado. Resultado: dinheiro sem limpeza, de lixo que ninguém vê.

## Classificação

**Efeito colateral do estado "pronto para revelar", não regra de economia.** Nenhum número de `LineTuning` e nenhum formato
de save entram no conserto; o que muda é só o que a linha faz *entre* "terreno 100%" e "o jogador revela". Por isso foi
corrigido nesta entrega, sem ficha de decisão.

## Conserto

- `LinePlay.Step`: com `IsParkReady` (e fora da festa) a capacidade das máquinas passa a 0 e a equipe entra em modo de brincar
  (`HelperCrew.SetPlaying`): ninguém busca nem entrega lixo, nada é vendido, o dinheiro para.
- `HelperCrew`: no modo brincar os bibopzis passeiam, um fica de pé no banco e dois jogam bola, em lote (um laço sobre arrays
  planos, a bola é uma instância do mesmo lote de cargas, sem `Instantiate`/`Destroy`, sem alocação por quadro);
  movimento reduzido: ficam parados no lugar, sem bola.
- O ganho por segundo ("+X/s") saiu do HUD (`RecentRate` removido): era ruído e confundia com um botão.

## Fora do escopo (registrado)

O ganho offline (`LineSession.ComeBack`, dinheiro enquanto o app está fechado) não muda: é regra do jogo publicado (economia e
save), a decisão é do usuário. Não afeta o relato do dono (jogando, tela aberta).

## Verificação

`dotnet run --project Tools/economy-sim -- check` (nenhum número mudou) e EditMode (testes de `LinePlay`): ver `docs/economia.md`
e o Painel (IR.32).
