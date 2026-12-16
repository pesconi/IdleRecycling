# Guia de estilo — Junk to Park (IdleRecycling)

Entrega IR.25, 2026-12-16. Segue o padrão de arte v2 do estúdio (`studiokit/docs/padrao-de-arte.md`, P1–P20) e o
processo de `pipeline-de-arte-e-ui.md` §1. Tudo aqui é próprio: nada copiado de obra existente. Os valores abaixo são os
da prova de estilo (`Assets/IdleRecycling/Editor/StyleProof*.cs`); o look escolhido pelo usuário (A ou B) fixa os
números marcados "A / B".

## 1. Frase de estilo e público

**"Brinquedo de papelão que vira parque": peças gordinhas de papelão e folha, contorno escuro quente, luz de cima à
esquerda, cor viva e alegre, o lixo virando verde."** Público: jogadores casuais de celular (8+), partidas curtas, uma
mão, retrato. O jogo precisa ler como produto comercial de loja, com identidade própria (reciclagem + parque).

## 2. Paleta (papéis fixos, P6)

| Papel | Hex (topo / face / base) | Uso |
|---|---|---|
| Tinta (contorno, texto sobre creme) | `#2B2620` (nunca preto puro) | contornos, texto, sombra de texto |
| Base (papelão/kraft) | `#EDBB7C` / `#D79C5C` / `#A96B3C` | barra de navegação, botões secundários, painéis |
| Ação (folha) | `#93EA62` / `#4CC14B` / `#2B8A3B` | JOGAR, "+", progresso, parque |
| Recurso (ouro) | `#FFE788` / `#FFC83A` / `#D9921D` | sementes, estrela de novidade, "JUNK" |
| Neutros | creme `#FFF4D8`, sombra do creme `#E7CB92` | cartões, rótulos |

No máximo 3 matizes saturados (verde, ouro, marrom kraft); o resto é neutro quente. Estado desligado: mesma peça a 60%
de brilho e cadeado (forma, não só cor).

## 3. Luz e sombra (P1, P10, P16)

- Luz de **cima e à esquerda** em tudo: brilho no alto, aro de luz nos lados voltados à luz, degrau mais escuro no
  fundo da peça (base), sombra suave projetada para baixo.
- Sombra suave: sprite com queda gaussiana, deslocada para baixo (10–18 px), ~55% de opacidade, tom marrom escuro.
- Contorno de tinta: A 6–7 px / B 8–10 px na tela de 1080 (≥ 2% da altura do elemento).
- Raio mínimo dos cantos 24; botões 56–72, painéis 48.

## 4. Materiais (lista fechada)

Papelão kraft (A: grão fino; B: ondulado de caixa de papelão, P17), creme de papel, folha verde, ouro de semente,
tinta. Nada de metal cromado, vidro ou madeira no menu.

## 5. Tipografia (P7)

- **Título e botões:** Baloo 2 ExtraBold (SIL OFL, `Assets/IdleRecycling/Fonts/Baloo2-OFL.txt`, registrada em
  `docs/licencas.md`).
- **Corpo:** Baloo 2 Medium/SemiBold (mesma família, SIL OFL, `Assets/IdleRecycling/Fonts/Baloo2-Body-OFL.txt`, registrada em
  `docs/licencas.md`; entrou na IR.26 com o ok do usuário na D36). Corpo e legendas usam SemiBold sobre cor e Medium sobre cartão.
- Cinco tamanhos na tela de 1080: título 400/250, botão principal 128, destaque 76–52, corpo 44–38, legenda 34.
- Título: face em degradê vertical, contorno de tinta, camada de sombra deslocada (8, −22) e, no B, aro creme externo.
  Contraste ≥ 4,5:1 (tinta sobre creme; branco com contorno de tinta sobre verde). Rótulo de botão ≤ 2 palavras.

## 6. Anatomia de botão e painel (P2, P3, P11, P13)

Cada peça = sombra · contorno de tinta · face com degradê · aro de luz · brilho · degrau-base mais escuro.
Botão principal ≥ 1,5× a altura de um item secundário (JOGAR 232 contra nav 144/176). Estados por forma: normal;
pressionado (escala 0,94, desce 10 px, sombra some, escurece); desligado (cinza + cadeado); novidade (estrela de ouro
no canto); bloqueado (cadeado). Toque ≥ 120 unidades de 1080, margem lateral 60, vão 24, tudo em múltiplos de 8.

## 7. Família de ícones (P8)

Uma família só: grade de 128 px, mesmo contorno de tinta (5–6 px), mesmo degradê e aro de luz, 24 ícones-base
planejados; já desenhados na prova: mundos (árvore), loja (sacola kraft com semente), equipe (cabeça de robozinho do
estúdio com antena de ouro), álbum (quadro com morro e sol), semente, engrenagem, "+", cadeado, estrela, folha.

## 8. Ganhos (P11, P12)

Toque: escala 0,92–0,96 com mola, brilho e som. Ganho de semente: contador que sobe com pulso e faíscas de ouro.
JOGAR respira devagar em repouso. Respeita "reduzir movimento". (Peças do kit K.38, ainda só especificadas.)

## 9. Bases para pedidos a IA (quando houver)

"Casual mobile game UI, chubby kraft-paper and leaf-green shapes, dark warm ink outline, soft top-left light, gradient
and gloss, bright cheerful park scene" — sem nome de artista, jogo ou personagem. Uso registrado em `docs/gasto-ia.md`
antes e depois. Até esta entrega nenhuma IA foi usada: tudo é desenhado por código.

## 10. Referências

Quadro de referência em [`referencias.md`](referencias.md).
