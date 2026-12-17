# O que sobe para o kit — IR.32 (HUD limpo, botão sem costura, equipe que brinca)

Candidatos genéricos (sem termos do jogo) para o `studiokit`; esta sessão não edita o kit:

- **Costura no meio de botão pequeno (achado de código):** num sprite 9-slice, raio de canto maior que metade da altura faz as
  bordas fatiadas se sobrepor e o sprite dobra no meio; limitar o raio a `altura/2 − 1` na fábrica de placas. O brilho
  superior em crescente também não deve ter borda inferior dura: usar degradê que chega a zero.
- **Faixa informativa que não parece botão:** `Info(Image)` no `HudSkin`: sem sombra nem contorno, retângulo arredondado chapado
  de tinta translúcida, texto claro, `raycastTarget` desligado. Regra: só o que age tem placa em relevo.
- **Informação sem ação vira legenda:** texto puro sobre a cena (sem placa) para valores de leitura.
- **Botão de voltar ao menu em HUD de jogo** como pílula pequena (alvo ≥ 48 dp) fora da área de ação.
- **Estado "ocioso" da equipe:** modo de brincadeira por lote (passear, sentar, bola em dupla) com pontos como dado, sem
  `Instantiate`, e parado em movimento reduzido; a linha de produção para de aceitar trabalho quando não há mais o que fazer.
