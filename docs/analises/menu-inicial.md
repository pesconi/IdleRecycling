# Análise: menu inicial no nível de jogo casual comercial (IR.22)

> **Atualizado em 2026-12-16 (IR.24):** D-A e D-B estão RESOLVIDAS e o teto de 15 € foi removido (D35: gasto por motivo e
> previsão; padrão de arte v2 do estúdio). O caminho **(d) continua válido**, agora com IA e pacote liberados por motivo e
> previsão. As entregas foram **renumeradas**: K.a/K.b viram **K.35 a K.38 e K.40 do estúdio** e IR.23–IR.27 viram **IR.25 em
> diante** (a IR.23 é a análise de anúncios), com a **revisão visual final** antes da loja 1.1. Onde o texto abaixo disser
> "teto", "exceção do padrão" ou "IA só como saída de emergência", vale esta nota; a seção 5 está atualizada.

Data: 2026-12-16. Entrega só de análise: nada mudou no jogo. Pedido do usuário: o menu inicial está "bem estranho"
e ele quer o acabamento de um casual comercial (botões gordinhos com gradiente, brilho e contorno; título em letras
3D arredondadas; fundo ilustrado; barra de recursos no topo; barra de navegação com ícones embaixo; JOGAR grande e
verde; painéis arredondados). As 4 imagens dele são só régua de **qualidade**; nada delas é copiado (regra 7:
nome, arte, telas e textos próprios). Esta sessão não as viu: usou a descrição do pedido.

Convenção: **[F]** = fato lido no código, no doc ou na captura `docs/ir15/sA1-painel.jpg` (painel da IR.15,
2026-12-15); **[I]** = inferência minha, a confirmar.

## 1. Resumo em 8 linhas

1. O menu atual **obedece ao padrão de arte do estúdio à risca** (dois tons, sem degradê, sem brilho especular,
   contorno de uma tinta) [F]. O alvo do usuário **contradiz esse padrão** no ponto do degradê e do brilho: isso é
   decisão dele (ficha **D-A**, seção 6), não técnica.
2. Por que parece "estranho": sem título, sem barra de recursos, sem navegação por ícones, fundo escuro apagado e
   todos os botões na mesma forma (seção 2).
3. Caminho recomendado: **mistura (d)**, 100% por código no começo: peles de botão/painel **assadas em sprites 9-slice
   por um gerador do kit** (gradiente, brilho e contorno dentro da textura), título por **preset TMP** (gradiente +
   contorno + sombra deslocada), fundo com as **pinturas do próprio jogo**, microinterações por **um `Update` em lote**.
4. IA paga fica como **opção** (fundo/ornamentos), não no caminho principal. Custo recomendado: **0,00 €**; se o
   usuário quiser IA: estimativa ≤ 4,50 € [I], sobram ≥ 10,50 € dos 15,00 €.
5. Entregas do kit **K.35 a K.38 e K.40** (estúdio) e 6 no jogo (IR.25 a IR.30); 1 rodada na fazenda no fim (~US$ 1,25 por rodada).
6. Desempenho: neutro ou melhor que hoje [I] (menos `Outline`/`Shadow` do uGUI, um atlas só), a provar na fazenda
   (A06, A36 5G, Pixel 9) e no OPPO; memória +2 a 5 MiB [I], bem abaixo dos alarmes.
7. Decisões do usuário: D-A (estilo: exceção do padrão só na interface), D-B (IA ou não), D-C (quando publicar a 1.1).
8. Nada do save muda (só apresentação); a atualização precisa de `versionCode` 2 (regra 10).

## 2. Diagnóstico: por que o menu atual parece "estranho"

Estado atual [F]: o painel inicial é uGUI (`HomeScreen`, `MenuHud`, montado por `MenuHudBuilder` no Editor, peças do
`UiBuilder`/`ClayUi` do kit). Ordem de cima para baixo na captura: pílula de sementes e engrenagem; grade da
pintura (8 peças, 5 cobertas por "?" escuro); nome da pintura; cartão creme "CAMADA 8 DE 24" com barra e JOGAR;
4 atalhos (MUNDOS, LOJA, EQUIPE, ÁLBUM); faixa de missão.

1. **Sem título nem identidade [F].** Nada no `HomeScreen` mostra o nome do jogo ou um logotipo. O primeiro olhar não
   diz "que jogo é este". Os casuais de referência abrem com o título como âncora.
2. **Hierarquia errada [F].** O elemento mais alto e maior é a grade da pintura (444 de altura), escura e cheia de
   "?"; o JOGAR (140 de altura) está no meio, dentro de um cartão creme, na mesma família visual dos atalhos.
   O botão principal não domina a tela.
3. **Uma forma só para tudo [F].** Todo botão sai de `UiBuilder.PillButton`: cápsula chapada, linha de tinta fixa de
   4 unidades, degrau de até 12 unidades; o único brilho (`ClayUi.AddGloss`) está na barra de progresso. JOGAR, os
   atalhos e a engrenagem diferem só em cor e tamanho. Falta o "gordinho": volume, gradiente, luz de cima, borda
   interna clara.
4. **Fundo apagado [F].** Uma película (`Veil`) com 97% de opacidade sobre a fábrica borrada; a pintura escolhida só
   aparece a 22%. Resultado: roxo/verde escuro e sem cenário. O alvo tem fundo ilustrado e vivo.
5. **Sem barra de recursos nem navegação [F].** Só as sementes (e sem "+") no topo; os atalhos são um bloco de
   botões de texto, não uma barra inferior de ícones. Ícones são pequenos (mapa, cadeado, retrato, quadro).
6. **Tipografia fina para o alvo [F].** Baloo 2 ExtraBold com contorno de 0,22 (SDF) e texto escuro em cartão
   claro; sem letra 3D, sem sombra deslocada, sem gradiente. Três tamanhos (padrão do estúdio) deixam os títulos de
   seção quase do tamanho do corpo.
7. **Feedback de toque pobre [F].** `ClayPress` só desce o botão e toca o clique; não há escala, brilho, pulsação do
   JOGAR nem estouro. Existe `HudPulse` (kit), mas é para números.
8. **Coerência: o menu é fiel ao padrão e destoa do mercado [I].** O problema não é um erro de execução: é que o
   padrão de 2026-12-04 (nascido de um jogo de corrida "low cost") foi escrito contra degradê e brilho, justamente
   o vocabulário dos casuais comerciais.

Também lido [F]: `padrao-de-arte.md` seção 3 ainda diz "sem IA externa"; foi **superado** pela
`ferramentas-de-ia.md` e pela D29 (teto de 15 €).

## 3. O alvo de qualidade, nas minhas palavras (sem copiar nada)

Traços a perseguir, com identidade própria de reciclagem/parque:
- botão grande e redondo com **gradiente vertical**, borda interna clara, brilho no alto e **degrau escuro** embaixo;
- **título** em letras grossas com contorno escuro, gradiente e sombra deslocada (efeito de volume). Ideia própria:
  "Junk" em tons de lata/metal e "Park" em verde-folha, com uma folha nascendo da letra;
- **fundo** colorido e vivo: o parque do mundo atual, claro, com leve vinheta;
- topo com **barra de recursos** (sementes e moedas, ícone + número + "+") e engrenagem;
- **navegação inferior** com 4 ícones e rótulo (Mundos, Loja, Equipe, Álbum), o item ativo destacado;
- **JOGAR** verde, o maior elemento, com pulsação suave e reflexo passando;
- painéis arredondados com moldura e cabeçalho em faixa; papel kraft/papelão como material de painel (combina
  com reciclagem e evita parecer cópia de um casual de doces).

## 4. Caminhos comparados

Critérios comuns: cobertura de idiomas pt/en (rótulos sempre texto TMP, nunca pintados na imagem; botões com
`enableAutoSizing`, já usado nos atalhos [F]); acessibilidade (contraste do texto ≥ 4,5:1 contra a face do botão,
alvo de toque ≥ 120 unidades, já garantido por `ExpandTouchTarget` [F], nada importante só por cor, animações
respeitam "reduzir movimento"); microinterações sem alocação por quadro.

### (a) Código + sprites 9-slice gerados pelo kit

- **O que é:** um gerador determinístico no kit desenha, em textura, faces de botão (gradiente, brilho, borda
  interna, contorno, degrau embutido) em N papéis de cor, painéis, pílula de barra, "chip" de recurso, faixa de
  cabeçalho e selo; empacota em **um atlas**. Mesma entrada, mesmos bytes (regra do estúdio).
- **Custo:** 0,00 €. **Licença:** nenhuma de terceiros (código do estúdio; Baloo 2 OFL já registrada [F]).
- **Desempenho/memória [I]:** substitui `Shadow`+`Outline` (o uGUI duplica os vértices do gráfico: 1 cópia por
  `Shadow`, 4 por `Outline`) por sprite assado: menos vértices e menos reconstrução de malha; um atlas de
  2048×2048 em ASTC 4x4 ocupa ~4 MiB (6x6: ~1,9 MiB). Nos 3 aparelhos da fazenda e no OPPO: neutro a melhor; a
  ser provado.
- **Esforço:** 2 entregas K + 3 a 4 no jogo. **No kit:** gerador de pele, microinterações, preset de título.
  **No jogo:** paleta, layout, ícones próprios, textos.
- **Risco:** o gerador exige iteração visual (olho do usuário). Mitigação: prova de estilo (IR.25) antes do resto.
- **Teto de qualidade:** alto para botões/painéis/título; **ilustração** (cenário, ornamentos) fica no que o motor
  renderiza (as pinturas do jogo).

### (b) Arte gerada por IA com teto de 15 €

- **O que é:** gerar fundo, título, ícones e molduras em imagem e importar.
- **Custo [I, preço por imagem não lido na fonte; o `youtubeGen` é a referência viva]:** hipótese de teto de
  0,03 a 0,17 € por imagem; ~26 chamadas (título 6, fundos 3×4, ornamentos 8) → **≤ 4,50 €**. Acumulado hoje 0,00 €
  [F, `gasto-ia.md`]; fica abaixo dos 10,50 € (70%); sobram **≥ 10,50 €**. Registrar a estimativa antes de cada
  chamada e o retrabalho como gasto.
- **Licença:** ler os termos de saída do provedor na fonte e registrar em `licencas.md` **antes** de importar;
  sem prompts com nomes de artistas, jogos ou personagens; credenciais C2PA preservadas; apresentar como "arte
  gerada por IA" nos créditos [F, regra 5].
- **Desempenho/memória [I]:** imagens grandes custam: fundo 1080×2400 em ASTC 6x6 ≈ 1,2 MiB cada, um carregado
  por vez; sem custo de CPU.
- **Riscos:** texto dentro da imagem não traduz e sai torto; estilo variável entre gerações destoa dos modelos 3D
  "figurinha"; nem 9-slice nem estados do botão saem prontos (botão = precisa de recorte e estados); política de
  divulgação de IA na loja [I]; a regra "nada de arte provisória" exige curadoria.
- **Esforço:** 2 a 3 sessões de curadoria, e a integração é igual à (a). Nada vai para o kit além do importador.

### (c) Pacote de UI de fonte confiável, licença lida na fonte

- **O que é:** pacote CC0 (por exemplo bibliotecas de UI/ícones com licença pública) ou da loja de assets do Unity.
- **Custo:** CC0 = 0 €; pacote pago [I] de ~20 a 60 €, **que passa do teto de 15 € e exige o ok do usuário** (a regra 5
  conta "bibliotecas" no teto).
- **Licença:** ler na fonte e registrar; termos de loja costumam permitir uso em jogo, mas proibir redistribuição
  do arquivo cru: cuidado com o repositório (que é do estúdio, privado?) [I, conferir].
- **Desempenho/memória:** PNGs de tamanho fixo, geralmente em atlas grande; mesmo ASTC de (a).
- **Riscos:** estilo genérico e igual ao de outros jogos (justamente a queixa de "cópia" que a regra 7 evita);
  não casa com os modelos 3D e com o robô; texto/ícone de terceiros em 2 idiomas pede retrabalho; dependência.
- **Esforço:** 1 a 2 sessões + o mesmo trabalho de layout da (a). Pouco vai para o kit.

### (d) Mistura (recomendada): (a) para a pele + fundo das pinturas do jogo + IA só se o usuário quiser

- Pele, título, barras, navegação e microinterações por (a), 0 €.
- Fundo: o parque do mundo, **renderizado pelo motor** (como já se fazem as pinturas, sem fonte externa e sem
  licença a registrar [F, T53]), claro, com vinheta leve; troca de variante pelo mesmo mecanismo de qualidade.
- Ornamentos que o código não alcança (folhas, estrelas, confete): desenhados por código no kit; **IA só como
  saída de emergência** e só com o ok do usuário (D-B).
- **Por que esta:** custo zero, repetível, funciona nos 2 idiomas, mantém o estilo do mundo 3D, é o único que cai
  inteiro no kit para os próximos jogos, e deixa o dinheiro do teto para áudio/outros usos.

## 5. Recomendação e entregas

**Caminho (d).** Numeração provisória; o maestro leva ao usuário antes de virar entrega oficial.

Ordem (renumerada em 2026-12-16): **K.35 → K.36 → K.37 → K.38 → K.40 (estúdio) → IR.25 (prova de estilo A/B, com `docs/style-guide.md` e
`docs/referencias.md`) → IR.26 (painel inicial) → IR.27 (telas internas) → IR.28 (ícones) → IR.29 (revisão visual final) → IR.30 (gate
na fazenda + AAB 1.1, `versionCode` 2) → [D-C]**. D-A e D-B já estão resolvidas (D35). A IR.25 só precisa dos K.35, K.37 e K.38 para a
prova; o K.40 (menu principal padrão) entra antes da IR.26. Pele, shader, tipografia, juice, ícones e fundos saem do kit (regra 6); o
formato exato de cada K.x é o do plano do `studiokit`.

### K.35 e K.36 (kit): pele 9-slice gerada por código e shader de UI (eram K.a)
- **Escreve no:** `studiokit`. Sem citar este jogo; segue o aceite de lá.
- **Faz:** gerador determinístico de sprites 9-slice (botão, painel, pílula de barra, chip de recurso, faixa de
  cabeçalho, selo) com gradiente vertical, borda interna, brilho e degrau, em papéis de cor do `UiRoleColors`;
  atlas único; estado "pressionado" e "desligado" como variações; opção de contorno em tinta única.
- **Aceite:** mesmos bytes em duas execuções; teste de que os 9-slice não esticam o canto; capturas de cada peça
  em 3 tamanhos; isolamento do kit PASS; vitrine de peças no `TestProject`.
- **Depende de:** nada. **Esforço:** 1 sessão grande.

### K.37, K.38 e K.40 (kit): tipografia de título, juice em lote e menu principal padrão (eram K.b)
- **Faz:** `UiJuice` (um MonoBehaviour com um `Update` percorrendo arrays pré-alocados: aperto com escala 0,94 e
  retorno com mola, pulsação ociosa do JOGAR 1,00→1,04 a ~1,2 s, reflexo que atravessa o botão por um filho
  `Image` dentro de `RectMask2D`, sem material novo, e brilho de toque pela cor do vértice), com `unscaledDeltaTime`,
  parada quando o objeto desativa e **modo "reduzir movimento"** (lê a escala de animação do sistema uma vez, na
  partida); fábrica de preset TMP de **título** (face em gradiente, contorno, sombra deslocada).
- **Aceite:** teste de zero alocação por quadro (`GC.Alloc` = 0 em 600 quadros com 10 botões registrados); com
  "reduzir movimento" o JOGAR não pulsa; título legível em pt e en nos 4 formatos.
- **Depende de:** K.35. **Esforço:** 1 sessão. Aceite e escopo finais: os de K.37, K.38 e K.40 no plano do estúdio.

### IR.25 (jogo): prova de estilo, só capturas
- **Faz:** o painel inicial nas 2 versões (A: dentro do padrão atual melhorado, 2 tons e contorno grosso; B:
  "doce", com gradiente e brilho) renderizado pelo motor, 4 formatos × 2 idiomas, com o título, a barra de
  recursos, a navegação inferior, o JOGAR grande e o fundo do parque. Página privada para o usuário escolher no celular.
- **Aceite:** capturas conferidas contra a lista "low-cost" do padrão de arte; nenhum botão fora da tela (`ScreenFit`);
  escolha do usuário registrada (D-A) no mesmo turno.
- **Também faz (docs do jogo):** `docs/style-guide.md` (estilo próprio do jogo: paleta, formas, luz, tipografia, regras de ícone) e
  `docs/referencias.md` (board de referência de qualidade: descrições, nada copiado, regra 7), feitos **antes** das capturas A/B.
  O registro de revisão visual (P1–P20) das capturas vai em `docs/revisoes-visuais/` antes de mostrá-las ao usuário. Com a D35, as duas
  versões podem usar IA e pacotes por motivo e previsão (`gasto-ia.md`, licença em `licencas.md`); a versão A deixa de ser "dois tons".
- **Depende de:** K.35, K.37, K.38 (e K.36 se a versão B usar o reflexo animado). **Esforço:** 1 sessão. Sem mudar o jogo publicado.

### IR.26 (jogo): painel inicial na pele escolhida
- **Faz:** reorganiza o `HomeScreen`: título no alto; barra de recursos com "+"; JOGAR como maior elemento, no centro
  óptico, com pulsação; cartão de camada mais enxuto; navegação inferior de 4 ícones com rótulo; grade da pintura
  menor e mais clara (as peças cobertas deixam de ser roxo escuro); fundo do parque do mundo.
- **Aceite:** `Validate` do `HomeScreen` e testes de encaixe (4 formatos × 2 idiomas) PASS; EditMode PASS;
  isolamento PASS; capturas lado a lado com a IR.15e; sem `Instantiate`/`Destroy`; nenhuma mudança de economia ou de
  save (`economy-sim check` PASS).
- **Depende de:** IR.25 e D-A. **Esforço:** 1 sessão.

### IR.27 (jogo): telas internas na mesma pele
- **Faz:** Mundos, Loja, Equipe, Ajustes e Álbum com painel e cabeçalho em faixa, botões da nova pele, ícones de
  navegação coerentes; botão "X" redondo; estados (comprável, bloqueado, novo) pela forma e não só pela cor.
- **Aceite:** igual à IR.26 nas 5 telas, 2 idiomas; textos longos do pt não cortam (auto-size).
- **Depende de:** IR.26. **Esforço:** 1 a 2 sessões.

### IR.28 (jogo): ícones e ornamentos
- **Faz:** conjunto de ícones desenhados por código (mundos, loja, equipe, álbum, sementes, moedas, "+", estrela de
  missão), confete/estouro no "Jogar" e na entrada de peça nova. Se D-B = IA: a curadoria acontece aqui, com
  `gasto-ia.md` e `licencas.md` antes de importar.
- **Aceite:** ícones legíveis a 1 cm; contraste ≥ 4,5:1 nos rótulos; licenças registradas se houver arte externa.
- **Depende de:** IR.26 (pode correr junto da IR.27 se tocarem arquivos diferentes). **Esforço:** 1 sessão.

### IR.29 (jogo): revisão visual final
- **Faz:** a revisão de [`revisao-visual.md`](../../../studiokit/docs/revisao-visual.md) em todas as telas, ícone, capturas e gráfico da
  loja, 4 formatos × 2 idiomas, P1–P20 item a item, registro em `docs/revisoes-visuais/`; conserta o que reprovar.
- **Aceite:** registro aprovado e o usuário vê as capturas no celular; sem isso a IR.30 não começa.
- **Depende de:** IR.27 e IR.28. **Esforço:** 1 sessão.

### IR.30 (jogo): gate e pacote da versão 1.1
- **Faz:** fazenda 3 de 3 (A06, A36 5G, Pixel 9; critério do jogo da regra 3: 30 qps, p95 ≤ 33,3 ms, < 5% > 50 ms,
  sem alocação por quadro, sem morte por memória), OPPO (CPU p95 ≤ 11 ms; GPU p95 ≤ 22 ms na máxima e ≤ 11 ms na
  mínima; PSS 450 MiB sem anúncios = alarme), AAB 1.1 com `versionCode` 2 pelo `Tools/store/build-signed-aab.ps1`
  (assinatura e envio do usuário), capturas novas da loja nos 2 idiomas.
- **Custo:** ~US$ 1,25 por rodada; esperado 1 rodada, no pior caso 3 (US$ 3,75), dentro do limite do perfil.
- **Aceite:** PASS nos 3 aparelhos; save aberto sem perda de uma versão 1.0 (teste de compatibilidade, T61).
- **Depende de:** IR.29. **Esforço:** 1 sessão. Enviar ao Play Console é do usuário (regra 2).

## 6. Decisões e fichas

**Técnicas (decididas pelo maestro/sessão, a registrar como T* quando entrarem no plano):**
- manter **uGUI** (o HUD, os testes de encaixe e o `UiBuilder` são uGUI; migrar para UI Toolkit custaria mais e
  não ajuda no alvo);
- pele **assada em atlas** e não `Shadow`/`Outline` em tempo de execução;
- fundo com **render do próprio motor**, carregado um por vez e descarregado ao fechar (como as pinturas [F]);
- microinterações em **um `Update` em lote**, sem biblioteca de tween e sem alocação;
- título do jogo como **texto TMP** (idiomas), igual ao nome da loja; o nome é D2, já publicado [F].

**Do usuário (3 fichas):**

### D-A — Estilo visual: abrir exceção no padrão de arte só para a interface? — **RESOLVIDA em 2026-12-16 (D35): sem exceção, o padrão v2 vale no jogo todo**
- **Contexto:** o padrão de arte (T52, decisão do usuário de 2026-12-04) proíbe degradê e brilho especular e exige
  dois tons com borda dura. O menu atual cumpre isso e o usuário o acha "estranho"; o alvo que ele mandou usa
  justamente gradiente e brilho. O mundo 3D do jogo (cenário, robôs, máquinas) é "figurinha" de dois tons.
- **Opção 1: exceção só na interface (menus, botões, painéis, título).** Gradiente suave e brilho nos botões; o
  mundo 3D segue no padrão. Risco: os dois estilos convivem; o menu "gordinho" pode destoar do jogo (mitigação:
  mesma paleta, mesmo contorno de tinta e a prova da IR.25 mostrando as duas versões lado a lado).
- **Opção 2: ficar dentro do padrão.** Versão A da IR.25: dois tons, contorno grosso, volume por degrau e
  sombra colorida, sem degradê. Risco: pode não chegar ao nível de acabamento pedido e o usuário continuar achando
  "chapado".
- **Opção 3: estilo doce também no mundo 3D.** Muda o jogo publicado inteiro; retrabalho grande e risco no
  desempenho. Não recomendo.
- **Recomendação: Opção 1,** decidida **depois de ver a IR.25** (as duas versões em capturas). Se o usuário já
  quiser decidir sem ver, a 1 é a escolha. Precisa de uma frase dele; o maestro atualiza `padrao-de-arte.md` (regra
  do estúdio, entrega K) com a exceção, sem citar este jogo.

### D-B — Fundo e ornamentos: só por código (0 €) ou também com IA? — **RESOLVIDA em 2026-12-16 (D35): o melhor resultado pelo menor custo, com motivo e previsão; IA e pacote não são proibidos**
- **Contexto:** o caminho recomendado já fecha o alvo sem IA: pele por código, fundo com o parque renderizado pelo
  motor, ornamentos desenhados por código. IA poderia dar cenário mais "pintado" e ornamentos mais ricos.
- **Opção 1: sem IA (0,00 €).** Repetível, sem licença nova, funciona nos 2 idiomas. Risco: ornamentos mais simples.
- **Opção 2: IA com orçamento fixo, por exemplo até 4,50 €** [I, a confirmar com o preço do provedor antes de
  chamar]; sobram ≥ 10,50 € dos 15 €. Risco: licença a ler na fonte, estilo que destoa do 3D, curadoria longa,
  gasto vira retrabalho; divulgação de IA na loja.
- **Opção 3: pacote pago de terceiros.** Provável custo acima do teto e estilo genérico; exige o ok do usuário
  para qualquer valor acima de 15 €. Não recomendo.
- **Recomendação: Opção 1;** reavaliar depois da IR.26, com capturas, se ainda faltar "vida" no fundo.

### D-C — Quando publicar a atualização 1.1?
- **Contexto:** o jogo está na produção (versão 1.0, `versionCode` 1). A mudança é só visual (save e economia
  intactos), mas o AAB e o envio são do usuário (regra 2). A IR.14 (modo infinito) segue ADIADA (D34).
- **Opção 1: 1.1 só com o visual novo,** assim que a IR.30 passar. Risco: uma atualização de loja só de visual
  (revisão do Google a cada envio; as capturas da loja precisam ser refeitas).
- **Opção 2: segurar até haver mais mudanças** (com dados da produção, ou a IR.14). Risco: a loja continua com o
  menu que o usuário não gosta.
- **Recomendação: Opção 1.** Decidir só no fim, com as capturas da IR.30 nas mãos.

## 7. Riscos e o que ficou fora

- **Não medi nada:** esta sessão não rodou o Unity nem a fazenda; todos os números de desempenho/memória são **[I]**
  e a prova é a IR.30 (e as medidas diárias no OPPO durante a IR.26/IR.27).
- A captura usada é a da IR.15 (2026-12-15); a IR.15e pode ter mudado pequenos detalhes do painel.
- Se a D-A for a Opção 2, K.a e K.b ainda servem (o gerador aceita "sem degradê").
- Conferir a lista "low-cost" do padrão de arte antes de mostrar qualquer captura ao usuário (item 5: "interface
  do programa", item 6: "ganho sem festa" são os mais prováveis de falhar no painel).
- Os 3 aparelhos da fazenda e o OPPO continuam sendo o árbitro: "arte bonita que não passa no gate não entra".
