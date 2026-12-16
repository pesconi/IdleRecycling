# O que a IR.27 repetiu no jogo e deve subir ao `studiokit` (lista de K.x)

Complementa [`kit-sobe-ir26.md`](kit-sobe-ir26.md). Esta sessão não edita o `studiokit`; o kit nunca cita o jogo.

| Peça no jogo | Onde | Sobe como |
|---|---|---|
| Pós-processo que troca cartões e botões do `UiBuilder` por placas 9-slice (tira `Shadow`/`ClayPress`, aplica sprite, sombra suave, toque) | `Editor/InnerSkin.cs` | K.35 pele 9-slice: opção do `UiBuilder` para aceitar um conjunto de placas em vez do barro |
| Placa pequena dourada (recompensa), além de ação e creme | `StyleProof.cs` (`SmallGold`) | K.35 |
| Entrada ao abrir a tela (`BeginWhenShown`) e `Settle()` que prepara antes | `Runtime/HomeJuice.cs` | K.38 juice |
| Troca de placa forte/suave em botões de estado (`Face`) | `Runtime/MenuHud.cs` | K.38 |
| Sombra de botão por dois `Shadow` do uGUI, que seguem o layout (um irmão dimensionado na montagem ficou errado em botões com layout) | `InnerSkin.Soften` | K.35 |
| Passe que dá `spriteAsset` a todo TMP da tela (camadas "Shadow" ficavam sem) | `HomePanelBuilder.cs` | K.37 tipografia de título |
