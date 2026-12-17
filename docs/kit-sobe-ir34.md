# O que sobe para o kit — IR.34 (parque limpo sem botão)

Candidatos genéricos (sem termos do jogo); esta sessão não edita o kit:

- **Máquina de revelação `RevealFlow`** (hoje `ParkFlow`): estados Working/Beat/Celebrating/Playing, com tempos como dado,
  versão de movimento reduzido e `Skip`; eventos únicos (Reveal, Play). Serve a qualquer jogo que "termina" uma fase sem botão.
- **`ClickVeil`:** camada de toque transparente (`IPointerClickHandler`, não `Button`) para fechar cartões ao tocar fora,
  sem violar a checagem de margens/vãos do `ScreenFit`.
- **Texto que se encurta por regra:** helper que escreve a forma longa e, se `preferredWidth` passa do chip, a curta
  ("4/8"), sem alocação por quadro (buffers do `HudText`).
- **Captura de caso extremo:** poses com valor grande (14,4K, 1,2M) e rótulo longo como parte padrão da captura do kit.
- **Pose sentada (IR.35):** inalterado, ver [`kit-sobe-ir33.md`](kit-sobe-ir33.md); outra sessão a constrói no kit.
