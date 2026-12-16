# Análise: telas internas no nível do painel (IR.27b)

Entrega IR.27b, 2026-12-16. Motivo: o dono reprovou a IR.27 (D38 em [`../decisoes.md`](../decisoes.md)): "Tá muito
ruim e destoando totalmente do que fizemos na dashboard... as telas internas sofriam do mesmo problema da dashboard,
então precisam passar pelo mesmo processo de revamp." Este documento faz para as telas internas o que
[`menu-inicial.md`](menu-inicial.md) fez para o painel: diagnóstico tela a tela, régua
([`../referencias.md`](../referencias.md) e o checklist P1–P20 do estúdio) e **o que muda na estrutura**, não só na pele.
Base: as capturas da IR.27 (16 imagens, 8 telas × pt/en, `C:\temp\idlerecycling\shots-ir27`), vistas uma a uma.

## 1. Resumo

1. A IR.27 trocou a pele (placa, fonte, toque) **sobre os layouts antigos**. O problema era a composição, e ela ficou.
2. Todas as telas abrem uma **folha creme em tela cheia** que apaga a cena do parque: o painel aprovado vive da cena; as
   telas internas a escondem. É a maior causa do "destoando".
3. **Título pequeno e chapado** no alto (texto de tinta sobre creme); o painel tem título 3D em ouro/verde com contorno.
4. **Fechar com um "X" redondo** pequeno; o gênero usa voltar grande à esquerda do cabeçalho.
5. **Vazios grandes:** ajustes, álbum e mundos deixam metade da tela sem nada; a loja mostra **um item por vez** num quadro
   azul enorme.
6. **Texto claro sobre verde** nas abas e nos botões de lista (VER NA LOJA, NA EQUIPE): contraste ruim (P6/P7).
7. **Legendas minúsculas** (SEU, EM USO, TRAVADO, preço, "LIMPO 1 VEZ"): abaixo do mínimo de leitura no celular.
8. Recompensa (preço em sementes, ganho do aviso de volta, 2× COM ANÚNCIO) **sem o ouro do painel**.

## 2. Régua

- **Referências** (só descrições, [`../referencias.md`](../referencias.md)): nas telas internas dos casuais comerciais o
  fundo do jogo continua visível (escurecido ou desfocado), o cabeçalho tem título grande com contorno e o voltar à
  esquerda, as listas são de **cartões grandes com ilustração**, preço e botão de ação na cor do recurso, abas gordas
  com a selecionada destacada por cor e por forma, e itens bloqueados com cadeado e a condição escrita.
- **P1–P20** (padrão v2 do estúdio): os itens que as telas da IR.27 falham são P3 (uma ação dominante por tela), P4
  (título), P5 (fundo), P7 (tipografia legível), P9 (estrutura esperada), P13 (estados por forma), P18 (grade e vazio)
  e P19 (peças de loja); por isso P20 (prateleira) também falha.

## 3. Tela a tela: o que está ruim e o que muda na estrutura

Cada tela passa a usar o **mesmo esqueleto** (seção 11 do [`../style-guide.md`](../style-guide.md)): a cena do parque
atrás, escurecida e com brilho, um **cabeçalho** (voltar kraft + título 3D + barra de sementes quando a tela gasta
sementes), **um painel kraft em camadas** que ocupa o meio e um **rodapé de ação** quando há uma ação principal.

### 3.1 Loja / melhorias (abas CHAPÉUS, PINTURAS, ESPECIAIS, BÔNUS)

- **Hoje:** abas finas, a selecionada em verde com texto claro ilegível; um quadro azul-claro enorme com um boneco; nome e
  descrição pequenos; faixa de miniaturas com legendas minúsculas; COMPRAR/EM USO creme e plano. Um item por vez, sem
  ver o catálogo. Na aba pinturas, o quadro é um zoom da fábrica.
- **Muda na estrutura:** sai o "vitrine de um item + faixa de miniaturas"; entra a **lista de cartões** (todos os itens da
  aba visíveis, rolagem vertical). Cada cartão tem **ilustração grande à esquerda** (o boneco ou a lata de tinta), **nome
  e efeito** em corpo legível, **preço em ouro** e **ação à direita** (COMPRAR verde; USAR creme; EM USO com selo;
  TRAVADO com cadeado e a condição; MÁX em ouro). Abas viram **placas gordas**: a selecionada em ouro com texto de
  tinta (corrige o contraste), as outras em kraft com texto creme e contorno. A barra de sementes fica no cabeçalho,
  sempre visível. O item usado ganha destaque no topo da lista (cartão maior, "EM USO").

### 3.2 Álbum

- **Hoje:** grade 3×3 de "?" escuros, metade da tela vazia; ao abrir uma pintura, o quadro solto com USAR DE FUNDO verde e
  VOLTAR pequeno.
- **Muda na estrutura:** **progresso no alto** (PINTURAS FEITAS x/y com barra em ouro); as pinturas **agrupadas por mundo**
  (LIXÃO, PRAIA, FERRO-VELHO), cada mundo numa faixa com 3 **molduras grandes em retrato** (a pintura do mundo real, não
  um "?"). Pintura não feita: moldura com a pintura apagada e cadeado + PEÇAS x/y; feita: pintura viva com o nome; a
  escolhida como fundo: selo "FUNDO ATUAL" em ouro. Abrir uma pintura vira um modal com a pintura grande, nome em
  placa e o par de botões (USAR DE FUNDO verde, VOLTAR kraft) no rodapé.

### 3.3 Ajustes

- **Hoje:** 3 linhas com interruptor verde e texto claro, mais de 50% da tela vazia, rodapé minúsculo.
- **Muda na estrutura:** painel kraft **do tamanho do conteúdo**, centrado, com grupos (SOM, IDIOMA, MOVIMENTO) em cartões
  creme; cada linha com **ícone**, nome e interruptor gordo (ligado verde com bolinha creme; desligado cinza); o rodapé
  (versão, privacidade, créditos) vira uma linha de botões creme legíveis. O vazio é a cena, não papel.

### 3.4 Mundos

- **Hoje:** miniaturas soltas, textos minúsculos (LIMPO 1 VEZ, DE NOVO 5), JOGAR pequeno, mundo bloqueado só escurecido.
- **Muda na estrutura:** um **cartão grande por mundo** (largura cheia), com a pintura do mundo como ilustração, nome em
  placa, estado em selo (LIMPO 1× em ouro, DE NOVO) e JOGAR verde grande; o bloqueado com cadeado grande e a condição
  escrita. O mundo atual primeiro.

### 3.5 Equipe

- **Hoje:** quadro azul com 8 bonecos; CHAPÉU DA EQUIPE em miniaturas pequenas; lista de especiais com botões verdes de
  texto claro.
- **Muda na estrutura:** a equipe **sobre a cena** (os bonecos de pé sobre um tablado kraft, sem quadro azul); abaixo, os
  especiais como **cartões da loja** (mesmo componente da 3.1: ilustração, nome, efeito, ação). O chapéu da equipe vira
  um cartão com o chapéu atual e TROCAR.

### 3.6 Aviso de volta e cartão do parque

- **Hoje:** modais creme com título pequeno, ganho sem destaque e botões pequenos (2× COM ANÚNCIO ouro + OK/RECOMEÇAR verde).
- **Muda na estrutura:** modal de **recompensa**: título 3D em ouro no alto, ganho **enorme em ouro** com o ícone de
  semente e brilho atrás, o robozinho ou o parque como ilustração, e o rodapé com 2× COM ANÚNCIO (ouro, a ação dominante)
  e OK (kraft, secundária).

### 3.7 Peça nova

- **Hoje:** grade 2×4 com "?" em tinta e OK verde.
- **Muda na estrutura:** a **pintura do mundo** cortada em 8 peças, com as feitas visíveis e a nova com brilho e estrela;
  título 3D "PEÇA NOVA!", contador PEÇAS x/y e OK verde grande. Liga o modal ao álbum (é a mesma pintura).

## 4. Ordem e escopo

- **IR.27b (esta):** sistema das telas internas no [`../style-guide.md`](../style-guide.md) (seção 11) e **prova A/B** da
  loja e do álbum (as duas telas com mais conteúdo e as que mais falham), em 4 formatos × pt/en, com revisão P1–P20
  registrada antes de mostrar. Só capturas da prova (Editor), nada no jogo.
- **IR.27c (depois da escolha):** as 8 telas no jogo, na variante escolhida, substituindo o `InnerSkin` da IR.27.
  Reaproveitar o componente "cartão de lista" na loja, na equipe e nos mundos (uma peça, três telas).
- **Kit:** cabeçalho de tela interna, cartão de lista e abas são peças genéricas; vão para a lista de pedidos K.x
  ([`../kit-sobe-ir27.md`](../kit-sobe-ir27.md)) depois da escolha.

## 5. Riscos

- **Rolagem e desempenho:** lista de cartões com ilustração é mais pesada que a faixa de miniaturas; os cartões são
  pré-alocados (pool), sem `Instantiate` em runtime; o gate na fazenda (IR.30) mede.
- **Cena atrás:** desfocar a cena por GPU custa; a prova usa escurecimento em degradê (sem desfoque) e o desfoque, se
  entrar, fica com a qualidade adaptativa.
- **Texto pt/en:** nomes em inglês e português mais longos (FERRO-VELHO, SCRAPYARD) cabem pelo ajuste automático de
  tamanho; `CheckTexts` confere.
