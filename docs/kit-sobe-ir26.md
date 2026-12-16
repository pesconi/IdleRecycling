# O que a IR.26 repetiu no jogo e deve subir ao `studiokit` (lista de K.x)

O kit não tem K.35–K.40 e K.42; a IR.26 levou a prova de estilo B para o jogo (Editor + `Runtime`). Esta sessão não edita o
`studiokit` (uma sessão escrevendo por repositório); a lista abaixo é o pedido para a sessão do kit. O kit nunca cita o jogo.

| Peça no jogo | Onde | Sobe como |
|---|---|---|
| Placas 9-slice (pintura, borda, bisel) e pintor de sprites | `Editor/HomeArt.cs` | K.35 pele 9-slice |
| Texto com tinta/aro/sombra (materiais TMP por camada) e fontes SDF | `Editor/StageFonts.cs`, `Fonts/*.mat` | K.37 tipografia de título |
| Bloco de título em duas linhas com folha e estrelas, escalável pela proporção da tela | `HomePanelBuilder.cs`, `HomeLayout.cs` | K.37 |
| Toque (escala 0,94), pulso de ganho com faíscas, respiração do PLAY, `Settle()` | `Runtime/PressFeedback.cs`, `HomeJuice.cs` | K.38 juice |
| Modo de movimento reduzido (`ReduceMotion`) | `Runtime/ReduceMotion.cs` | K.38 |
| Família de ícones do painel e da barra | `HomeArt.cs` | K.39 ícones |
| Barra de navegação ondulada, painel inicial em camadas | `HomePanelBuilder.cs` | K.40 menu |
| Enquadramento com zona do título e da pilha (`SetHome`, evento `Framed`, distância máxima) | `Runtime/PortraitFraming.cs` | K.42 / `PortraitFraming` do kit |
| Esconder o HUD de jogo sob o painel (`playLayer` com `CanvasGroup`) | `HomeScreen.cs`, `StageHud.cs` | K.40 |
| Falha conhecida: `ScreenFit.Paste` chama `Object.Destroy` em modo de edição | kit | correção em `ScreenFit` |

Fonte de corpo: Baloo 2 Medium/SemiBold (OFL) entrou no jogo; a licença está em `docs/licencas.md`.
