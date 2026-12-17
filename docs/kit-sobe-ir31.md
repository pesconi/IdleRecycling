# O que sobe para o kit — IR.31 (HUD do jogo, estilo B)

Candidatos genéricos (sem termos do jogo) para o `studiokit`; esta sessão não edita o kit:

- **`HudSkin`** (Editor): veste um botão/placa/balão de HUD com sprite fatiado + tint + sombra dupla, alvo de toque mínimo e
  `raycastPadding`; mesma peça para todos os estados (estado = tom da placa).
- **`HudPress`** (Runtime): escala 0,95 no toque, reposta em `OnDisable`, sem alocação.
- **Estado por tom, não por sprite:** placa creme tingida (paga/neutra/apagada) com texto de tinta; evita emenda de brilho
  de sprites de ação coloridos sob texto claro (achado desta entrega).
- **Balão que troca de lado:** `ShowSpeech` desce abaixo do personagem quando uma reserva do topo o aperta, com a cauda virada.
- **Pulso respeitando `ReduceMotion`** como padrão de qualquer destaque animado do HUD.
