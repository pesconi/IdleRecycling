# O que sobe para o kit — IR.34b (parque limpo como vitrine)

Candidatos genéricos (sem termos do jogo); esta sessão não edita o kit:

- **`PortraitFraming.SolveShowcase`:** enquadramento de "vitrine" por dois pontos de chão (um preso à borda de baixo, outro à
  de cima), resolvido por bissecção da distância, com deslize suave entre enquadramentos (taxa como dado) e corte direto
  com movimento reduzido. Serve a qualquer jogo que mude a câmera de "jogo" para "mostrar o resultado".
- **Dado de enquadramento por mundo** (`WorldSet`): os dois pontos como campos serializados com padrão.
- **Estado "vitrine" na máquina de revelação** (`ParkFlow.Showcase`): sinal único para o HUD esconder tudo menos a saída.
- **HUD de modo único:** `SetShowcase` que esconde chips e move o botão de saída para o centro de baixo (tamanho como dado).
- **Captura de transição:** poses com `blend` (início, meio, fim) para revisar o deslize de câmera em imagens fixas.
- **Pose sentada (IR.35):** inalterado, ver [`kit-sobe-ir33.md`](kit-sobe-ir33.md).
