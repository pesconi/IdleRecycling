# Retomada — IR.28 (ícones) — sessão lateral do maestro

Estado (2026-12-16): D40 e aceite da IR.27d registrados (feito). Ícones novos pintados por código em `StyleProof.Paint.cs`
(IconKind: Music, Sound, Vibration, Shield, Hat, Brush, Sparkle, Gift, Coin, Flag, Question, CrewBonus, CoinBonus), campos em
`StyleProof.cs` (exportados por `HomeArt` para `Assets/IdleRecycling/Art/Home`). Aplicados em `MenuHudBuilder` (ajustes, abas da
loja, bônus via `ShopScreen.bonusIcons`, álbum), `HomePanelBuilder` (missão = Flag), `StageHud.PaintingGrid` ("?" = Question),
`StageFonts.DrawIcon` (moeda/semente inline = sprites da família).
Configure PASS. Falta: capturar 4 formatos x pt/en em `C:\temp\idlerecycling\shots-ir28\`, olhar, corrigir; revisão
`docs/revisoes-visuais/2026-12-16-ir28.md`; `docs/kit-sobe-ir28.md`; artefato de aprovação; style-guide seção 7; linha em
`gasto-ia.md` (0,00); validações (EditMode 193, isolamento, economia); Painel (IR.28 feita, aceite pendente; prompt da IR.29);
reverter prefabs de mundo e Main.unity; commit `game: ... (IR.28)`; push ff.

## Estado final
Tudo feito: ícones, telas, capturas olhadas, revisão, kit-sobe, página de aprovação (artifact), validações (EditMode 193/193, isolamento PASS, economia PASS), Painel. Commit em main. Falta só o aceite do dono; depois IR.29.
