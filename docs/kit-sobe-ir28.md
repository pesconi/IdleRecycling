# O que sobe para o kit — IR.28 (ícones, K.39)

Candidatos genéricos (sem termos do jogo) para o `studiokit`, por entrega `K.x` quando o dono pedir (ícones = K.39):

- **Pintor de ícones por formas** (`IconCanvas` + formas `Circle/Box/Ellipse/Ring/Union/Cut/Tilted`): peça de Editor que
  pinta um ícone de 128 px por partes, cada uma com o mesmo contorno de tinta, degradê e aro de luz de cima à esquerda,
  paleta injetada (`Palette`). Já era candidato desde a IR.26; agora com 25 ícones de prova de uso.
- **Exportador de folha de ícones para PNG** (`HomeArt.Ensure`): grava cada sprite pintado como PNG idempotente com borda e
  importador certos (sem churn de importação), para o jogo carregar arquivos e não pintar em tempo de execução.
- **Ícones inline do TMP vindos da família:** `SdfFontFactory.BuildIconSheet` lendo os sprites pintados (amostragem
  bilinear) em vez de desenhar um segundo estilo por pixel; moeda e semente do texto = as do HUD.
- **Conjunto genérico de ícones de UI:** nota, alto-falante, celular vibrando, escudo, chapéu, paleta, brilho, presente,
  bandeira, interrogação, distintivo "+" sobre outro ícone (`BadgePlus`), moeda. Nomes neutros, sem termos do jogo.
- **Aba com ícone sobre o rótulo** (placa de aba + ícone 60 px + rótulo ajustado) e **plaquinha de link com ícone à
  esquerda**: padrões de composição para o kit de telas internas.
- **Capa de peça com ícone** (`PaintingGrid` recebendo o sprite do "?") em vez de glifo de texto.
