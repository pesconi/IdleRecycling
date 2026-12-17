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
