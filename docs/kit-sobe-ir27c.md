# O que a IR.27c repetiu no jogo e deve subir ao `studiokit` (lista de K.x)

Complementa [`kit-sobe-ir27.md`](kit-sobe-ir27.md). Esta sessão não edita o `studiokit`; o kit nunca cita o jogo.

| Peça no jogo | Onde | Sobe como |
|---|---|---|
| Moldura de tela interna: cabeçalho (placa de voltar, título 3D, chip de recurso) e painel kraft com corpo útil | `Editor/InnerFrame.cs` | K.35 / K.43 menu: `InnerFrame.Build` como "tela interna" padrão |
| Cartão de lista: poço com figura, nome, nota, pílula de preço e placa de ação por estado (comprar, sem saldo, usar, em uso, travado, máximo) | `Editor/InnerCards.cs`, `Runtime/ShopScreen.cs` (5 cartões em pool) | K.35 cartão de lista + K.38 estados de oferta |
| Rótulo de placa que se ajusta à largura (`Fit`, margem de aro) | `InnerCards.Label` | K.37 tipografia: rótulo de botão com autoajuste |
| Cartão de interruptor (ícone, nome, placa liga/desliga) para ajustes | `MenuHudBuilder.Settings` | K.35 |
| Cartão de mundo (postal grande, texto, JOGAR) | `MenuHudBuilder.Worlds` | só do jogo; o que sobe é o cartão de lista |
