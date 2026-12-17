# O que sobe para o kit — IR.33 (faixa única do HUD)

Candidatos genéricos (sem termos do jogo) para o `studiokit`; esta sessão não edita o kit:

- **Chip informativo no `HudSkin`:** fábrica `InfoChip(caption, width, height)` que cria o retângulo chapado (tinta translúcida,
  sem bisel, sombra nem contorno, `raycastTarget` desligado) com o texto dentro, em vez de legenda solta sobre a cena. A
  legenda sem fundo falhava em contraste (fundo claro × escuro); o chip resolve nos dois sem parecer botão.
- **Faixa de HUD de uma linha:** helper de layout que distribui, numa linha de altura fixa, um botão à esquerda, um chip logo
  depois e outro chip alinhado à ponta direita, recebendo larguras como dado e calculando a altura total do bloco inferior
  (faixa + barra + botões) para o resto da cena se ajustar.
- **Regra de apresentação:** "relevo = ação; chapado = informação" documentada no padrão de arte (P3/P9), com a captura
  de contraste claro/escuro como evidência obrigatória do item P6 para textos sobre a cena.
- **Roteiro do OPPO curto:** `timing.sh` (força-parada, `logcat -G`, janelas de 5 s com a primeira descartada, PSS por
  `dumpsys meminfo`) como script do kit para medição rápida de qualquer jogo.

- **Pose sentada + âncora de assento (pedido do dono, 2026-12-17):** o `BibopziStage` só tem Stand/Cheer/Run/Walk/Carry/Pick/
  Protect/Dizzy e o adesivo (`StickerInstanced`) é um quadrado voltado para a câmera, ancorado nos pés; um robô "no" banco é
  cortado pelo encosto (profundidade do quadrado inclinado). O kit precisa de uma pose Sit (quadril na altura do assento) e de
  um deslocamento de profundidade do adesivo (ex.: `depthBias` por figura) para ficar à frente do encosto. Até lá o jogo
  coloca o robô ao lado do banco.
