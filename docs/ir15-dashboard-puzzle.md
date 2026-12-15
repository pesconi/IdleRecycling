# IR.15 — Dashboard inicial, puzzle de progresso e motivo para jogar além dos 3 mundos (D28, só desenho)

Nada de `Assets/`, `Tools/`, economia nem save mudou. Imagens em [`docs/ir15/`](ir15/), feitas por script (Python/PIL) a partir
de **capturas e postais reais do motor** (`Postcard_*.png`, capturas da IR.8d); a interface é redesenhada só para mostrar a ideia,
a final sai dos geradores do jogo no padrão de arte. Variações de luz (manhã/entardecer/noite) nas imagens são **filtro de cor
de simulação**; na entrega final cada uma é uma renderização do motor com a luz trocada. Aceite: página privada (link no plano).

## Quatro caminhos

| | Base | A — Pintura do parque | B — Álbum sem fim | C — Mural dos feitos |
|---|---|---|---|---|
| Ideia | só a tela inicial | cada visita a um mundo = 1 pintura de 8 peças | cada fase infinita gera 1 foto/pintura por semente | cada mundo tem um mural de 8 feitos variados |
| Peças vêm de | — | camadas da IR.13 (Lixão 1 camada/peça, Praia 2, Ferro-velho 3) | camadas da fase infinita (IR.14) | camadas, missões, achados, recorde, parque |
| Conteúdo | 0 | 9 pinturas (3 mundos × manhã/entardecer/noite) ≈ 7,7 h ativas [I] | ilimitado | 3 murais (+ variantes depois) |
| Depende | IR.13 | IR.13 | IR.13 + IR.14 (muda economia e save) | IR.13 + contadores novos no save |
| Motivo além dos 3 mundos | nenhum além da IR.14 | álbum para completar; fim em 9 | sem fim | colecionar feitos; fim em 3 |

Todos têm a mesma **tela inicial** (dashboard): semente, engrenagem (ajustes), pintura/foto em andamento, "CAMADA N DE M · %", JOGAR,
atalhos MUNDOS / LOJA / EQUIPE / ÁLBUM (A, B). O menu ☰ de hoje passa a ser este painel; as 4 abas viram atalhos.

## Arte (regra 5 e 7)
- As pinturas são **renderizações do motor do parque limpo** (mesmo caminho dos postais da T35: script de Editor repetível, sem IA externa,
  sem nada copiado de outro jogo). Sustentável: 3 base × 3 luzes = 9; mais enquadramentos/estações = dezenas, cada uma custa uma rodada
  de renderização, não arte nova.
- B: a "foto" é do **parque do próprio jogador** (semente + variante de luz/props), guardada como (mundo, variante, semente), não como imagem;
  reconstruída ao abrir o álbum. Risco: render em tempo de execução (pico de alocação/memória) → fazer só no álbum, uma por vez [I].
- Nenhum protótipo de formas simples é mostrado; as peças bloqueadas aparecem como silhuetas escuras com "?".

## Custo e risco (números com [I] são estimativa, não medida)
- **Memória (PSS sem anúncios no OPPO 441–445 MiB, alarme 450, D30):** a pintura só existe na memória com o painel/álbum aberto, em textura
  comprimida pequena (ASTC 768×1152 ≈ 0,2 MB [I]); sem compressão seriam 4–6 MB: proibido. O painel é sobreposição do palco já carregado,
  não uma cena nova. Meta: ≤ +1 MiB com o painel aberto, 0 durante o jogo. A medir no OPPO antes do aceite da implementação.
- **Gate da fazenda:** o painel e o álbum são UI estática (sem alocação por quadro); rodar de novo os 3 aparelhos no marco antes da loja.
  Chip de progresso no HUD: texto + miniatura em cache.
- **Save:** campo novo versionado (`P1`): para cada pintura (mundo, variante, semente, peças em bits, fundo escolhido). Até a primeira
  versão na loja o save é descartável (D27), mas o formato final já nasce com versão e validação de entrada. A id (mundo, variante,
  semente) deixa o B entrar depois sem trocar o formato.
- **Economia:** nenhuma (A, C, base). B depende da IR.14. Peças são dado em `LineTuning` (camadas por peça), simulador `check` PASS.
- **Anúncio premiado:** poderia dar "peça extra" (opcional); **não decidido aqui**.
- **Volume [I]:** base ≈ 1 tela; A ≈ painel + álbum + modal de peça + ferramenta de renderização + 9 imagens (~0,2 MB cada); B ≈ A + gerador por
  semente + paginação; C ≈ A + 8 contadores de feitos por mundo.
- **Risco de produto:** A termina em 9 (depois só IR.14); C pede mais contadores e pode virar lista de tarefas; B é o mais caro e o mais longo.

## Plano de implementação (se A)
15a painel inicial (substitui o ☰; atalhos; "camada N de M") → 15b ferramenta de renderização das 9 pinturas e textura sob demanda →
15c peças ligadas às camadas da IR.13 + save `P1` + modal "peça nova" + chip no HUD → 15d álbum + fundo escolhível → 15e medida no OPPO,
gate da fazenda, aceite. Cada bloco deixa o jogo rodando.

## Recomendação (a escolha é do usuário)
**A agora, com a id (mundo, variante, semente) já no save, e B como atualização depois da IR.14**: A é barata, cabe antes da loja e já
dá o motivo de colecionar; B reaproveita o painel e o álbum. A "base" só vale se a prioridade for a data da loja. C não é recomendada
(contadores novos, parte do que ela premia já aparece em missões).
