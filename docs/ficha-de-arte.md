# Ficha de arte — IdleRecycling (nome provisório) — decisão D1

Entrega IR.2 (2026-12-06). Pedida pelo guia do estúdio para jogo novo
([`jogo-novo.md`](../../studiokit/docs/jogo-novo.md), seção 2, ponto 4) antes da primeira cena: quem é o vilão, que
pinturas e chapéus do herói aparecem, paleta e luz do primeiro mundo, fonte, tom do som e público. Segue o
[padrão de arte](../../studiokit/docs/padrao-de-arte.md) e o [traço figurinha](../../studiokit/docs/guia-de-estilo-figurinha.md)
do kit. O jogo é o da decisão P2 ([`decisoes.md`](decisoes.md#decididas)): tela vertical, uma linha só (funil → esteira
→ triturador → prensa → fardo), o terreno vira parque. **Status: proposta; vai ao usuário como a D1** (ficha em
[`decisoes.md`](decisoes.md#pendentes)).

Todas as imagens saíram de código do estúdio, sem IA externa (seção 8). São **prévias para decidir**: o desenho final no
jogo usa os shaders do kit, que seguem as mesmas regras; os Bibopzis não aparecem porque o modelo deles chega pela
K.v4f (seção 3).

## 1. O vilão: o monte de lixo é alguém (três caminhos)

O padrão proíbe "vilão que é um objeto" (seção 1, item 4). Os três caminhos têm rosto, corpo, quina e acento quente, e
cada imagem mostra as três reações que acompanham a barra "terreno limpo": **cheio e bravo → na metade e preocupado →
no fim e derrotado**.

| Caminho | Quem é | Como reage | Imagem |
|---|---|---|---|
| **A — Montão** (recomendado) | O próprio monte de lixo, com olhos, sobrancelhas, boca de dentes e braços de lixo; um cone de trânsito laranja na cabeça é o acento quente. Cinza-ardósia frio, lixo colorido espetado no corpo. | Encolhe a cada fardo vendido (a barra é ele); bravo com punhos para cima → mãos na cabeça → caído, o cone no chão. | [`vilao-a.png`](ficha-de-arte/vilao-a.png) |
| **B — Barão Urubu** | Um urubu dono do lixão, de cartola com faixa laranja e bico laranja (acentos quentes), penas roxo-escuras, gola clara, sentado no monte. | Aponta mandão de cima do monte → asas na cabeça → no chão, a cartola caída, o monte pequeno. | [`vilao-b.png`](ficha-de-arte/vilao-b.png) |
| **C — Caçambão** | Uma caçamba de lixo viva: a tampa é a sobrancelha, a boca tem dentes, olhos amarelos brilhando lá dentro (acento quente), braços de cano com garras, rodinhas. O monte ao lado é o que ela cospe. | Cospe lixo com raiva → tampa escancarada de susto → quase fechada, braços largados; o monte ao lado encolhe. | [`vilao-c.png`](ficha-de-arte/vilao-c.png) |

Por que A: é o único em que **o vilão e a meta são a mesma coisa** — o jogador vê o rosto encolher a cada fardo, sem
precisar explicar nada; é um personagem só para animar (corpo de bolha amassável, que o kit já move por código); e lê
bem a 1 cm. O B (urubu) tem mais personalidade e pode voltar como chefe de um terreno mais adiante; o C (caçamba) lembra mais "objeto
com olhos" e perde o rosto quando a tampa fecha.

## 2. As máquinas e as trocas de modelo (níveis 1, 10, 25, 50)

[`maquinas.png`](ficha-de-arte/maquinas.png): linhas = funil, esteira, triturador, prensa; colunas = modelo do nível
1, 10, 25 e 50 (a mesma escala na linha, para ver o crescimento).

- **Nível 1:** madeira com cintas de metal, manivela (feito à mão, "começo de lixão").
- **Nível 10:** metal azul-aço com aro chanfrado e rebites.
- **Nível 25:** faixas amarelo-e-preto de segurança, giroflex laranja, escada, cano de escape, manômetro.
- **Nível 50:** maior e dobrado — dois pares de rolos no triturador, chaminé e engrenagens, dois pistões e tanques na
  prensa, arcos na esteira, motores vibradores e grade no funil.

Cada troca muda a **silhueta**, não só a cor, e cada modelo é visivelmente maior que o anterior (P2). Os níveis 100,
150, 200 e 300 da economia (decisão T4) seguem a mesma regra na entrega de terrenos (IR.5). Os itens que descem a
linha (garrafa, lata, caixa, saco, pneu) e o fardo que sai da prensa estão em
[`itens-da-linha.png`](ficha-de-arte/itens-da-linha.png).

## 3. Os Bibopzis neste jogo: chapéus e pinturas

[`bibopzis-chapeus-pinturas.png`](ficha-de-arte/bibopzis-chapeus-pinturas.png). O personagem do estúdio chega pela K.v4f
(pacote de conteúdo do kit); este jogo só escolhe **o que ele veste**, sem copiar nada do jogo de corrida. Na prévia os
chapéus estão num pedestal de loja, do tamanho da cabeça dele, e as pinturas são latas de tinta (a cor do corpo na lata,
o detalhe na tampa).

- **Chapéus:** capacete de obra (o padrão da linha), boné com aba, capacete de mineiro com lanterna, chapéu de palha de
  jardineiro (destravado quando o primeiro terreno vira parque). Cada chapéu toma as duas cores da pintura.
- **Pinturas (corpo / detalhe):** Obra laranja `#FF8A2B` / azul-marinho `#2E4A7A`; Reciclagem verde `#3DBE6B` /
  amarelo `#FFD23F`; Uva roxo `#8E5BD6` / menta `#7FE0C4`; Tomate vermelho `#E8483F` / creme `#FFE3B0`. Saturadas
  (heróis), longe do azul-aço das máquinas e do cinza do vilão.
- Um Bibopzi novo aparece com a pintura seguinte da lista; os chapéus marcam o terreno.

## 4. Paleta e luz: o terreno 1 antes e depois

[`terreno-antes.png`](ficha-de-arte/terreno-antes.png) e [`terreno-depois.png`](ficha-de-arte/terreno-depois.png),
no enquadramento vertical do jogo (a faixa de baixo fica para o dinheiro, a barra e os botões, que entram na IR.3).

| | Antes: o lixão | Depois: o parque |
|---|---|---|
| Chão | terra `#9B8263`, poças `#6F7368`, pneus, latas, tocos, cerca torta | grama `#7DB462`, árvores de copa em tufos, caminho de pedras `#E2CFA4`, lago `#5FB8E0` com pedras e vitórias-régias onde estava o monte |
| Céu (o céu em faixa do kit, `SkyGradientScreen`) | neblina quente de poeira `#E9CFA3` → `#C9C4B6` | azul limpo `#CDEBF2` → `#6FB4E3` |
| Luz | sol mais baixo e quente; sombra violeta longa | sol alto e neutro; sombra violeta curta |
| Vilão | Montão `#5A6870` com o cone `#FF7A2F` | some (vira o lago) |
| Linha | azul-aço `#5E7F96`, chassi `#34475A`, segurança `#F2B33D` | igual: a linha fica |

Regras do padrão aplicadas: fundo a 60–70% da saturação dos personagens; um terreno novo troca fundo e luz, não a cor
dos personagens; no máximo três coisas saturadas na tela (Bibopzis, o acento do vilão e o dinheiro); sombra colorida,
nunca cinza; três materiais só (plástico nos heróis e no lixo, metal nas máquinas, papel/madeira no cenário).

## 5. Fonte e interface

[`fonte-e-interface.png`](ficha-de-arte/fonte-e-interface.png): **Baloo 2 ExtraBold**, gorda e arredondada, licença
**SIL Open Font License 1.1** (uso comercial e embutir no app permitidos; a licença vai junto da fonte; não se vende a
fonte sozinha). É a fonte que o estúdio já usa, com o procedimento de licença pronto: origem `github.com/google/fonts`,
pasta `ofl/baloo2`, com o hash do arquivo e do `OFL.txt` conferidos na IR.3 e o crédito "FONT: BALOO 2 (SIL OFL 1.1)"
nos ajustes. Três tamanhos só: o número do ganho (dourado, só para prêmio), o texto de botão e valor, o rótulo da barra;
branco com contorno de tinta e sombra. Peças do kit: pílula com degrau e linha de tinta (ação principal verde; anúncio
premiado dourado), cápsula do dinheiro e barra "terreno limpo".

Alternativa, se o usuário quiser uma letra própria deste jogo: **Fredoka** (também OFL 1.1, mais redonda); custa baixar
e registrar a licença na IR.3.

## 6. Tom do som

Por síntese, como manda o padrão (código do estúdio, sem amostras de terceiros), feito na IR.4 e ouvido pelo usuário na
página de escuta do kit:

- **Lixão:** groove de oficina, médio-lento (~96 batidas por minuto), baixo gordo, percussão de metal sintetizado
  (batidas em chapa, molas), sem sino nem xilofone (proibidos num jogo 13+).
- **Parque:** a mesma base mais aberta e clara, cordas dedilhadas sintetizadas, passarinhos de síntese; a troca de
  terreno se ouve.
- **Efeitos:** "nhac" metálico do triturador, "tchunc" grave da prensa, venda do fardo com moeda e estouro, resmungo do
  vilão em voz inventada (sem palavras), festa do parque com fanfarra curta.

## 7. Público

13+ com humor: o vilão tem cara de vilão (rabugento, não fofo), os Bibopzis têm atitude, o lixo é exagerado e
engraçado, nada de cara infantil na loja (cores claras e rosto fofo leem-se como "para crianças"). A vitrine da loja
mostra o antes × depois do terreno, que é o diferencial contra os concorrentes de gestão por menus (P2).

## 8. Como as prévias foram feitas (repetível)

- **Modelos:** [`Tools/blender/ficha_models.py`](../Tools/blender/ficha_models.py) sobre
  [`ir_geometry.py`](../Tools/blender/ir_geometry.py) (formas chanfradas, torno, bolhas, tubos; sem modificadores),
  gravados como dados simples pela fábrica de modelos do kit (`Tools~/blender/simple_mesh.py`); o `run.sh` do kit
  roda duas vezes e confere que os dados saem iguais (`PASS: data written and deterministic`, 36 modelos).
- **Imagens:** [`Tools/blender/ficha_render.py`](../Tools/blender/ficha_render.py), Blender 5.3 em modo sem tela:
  dois tons com borda dura e sombra violeta, brilho pequeno no plástico e no metal, contorno de tinta `#2A2233` (nunca
  preto puro) grosso por fora, luz de cima e da esquerda, sombra de contato no chão.
- **Fonte na prévia:** o script recusa qualquer arquivo que não seja a Baloo 2 ExtraBold registrada pelo estúdio (SHA-256
  `73e6a48f…e29d3e2`, a instância de peso 800 da `google/fonts`, OFL 1.1); nada é copiado para o repositório. O arquivo
  do jogo vem da origem, com hash e licença ao lado, na IR.3.
- Os dados dos modelos ficam fora do repositório (`C:\temp\idlerecycling\ficha\models`); as imagens e os scripts que as
  geram entram juntos. Os modelos do jogo (IR.3) partem dos aprovados aqui e ganham orçamento de triângulos para o
  aparelho (o triturador do nível 50 tem ~24 mil triângulos na prévia; no jogo terá bem menos) [I].

Comandos (Git Bash, na raiz do repositório):

```bash
../studiokit/com.jungledegree.studiokit/Tools~/blender/run.sh Tools/blender/ficha_models.py C:/temp/idlerecycling/ficha/models "[ficha]"
IR_FONT=<caminho da Baloo2-ExtraBold.ttf> "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/blender/ficha_render.py
```

## 9. Conferência contra a lista "low-cost" (padrão, seção 1)

| Item proibido | Nas prévias |
|---|---|
| 1. Forma padrão do programa | nenhuma: tudo chanfrado, com detalhe secundário (rebite, cinta, faixa, remendo); copas e pedras em tufos irregulares |
| 2. Cor chapada sem luz | dois tons com borda dura e contorno de tinta em tudo; a interface é plana de propósito (peças do kit) com linha de tinta e degrau |
| 3. Personagem sem rosto nem atitude | os três vilões têm olhos com brilho, sobrancelhas e três reações; o Montão encolhe até ~56% e o rosto ainda lê; os Bibopzis vêm da K.v4f |
| 4. Vilão que é um objeto | nenhum caminho: o monte (A), o urubu (B) e a caçamba (C) são alguém |
| 5. Interface do programa | fonte do jogo com contorno e sombra, pílula com degrau, cápsula, barra |
| 6. Ganho sem festa | o número do ganho dourado salta com moeda; estouro e som entram na IR.4 |
| 7. Som de biblioteca ou infantil | nenhum som nesta entrega; o tom (seção 6) exclui sino e xilofone |
| 8. "Depois a gente arruma" | as prévias não vão para o jogo: a IR.3 refaz os modelos aprovados no motor, com gate 3× |

Conferência feita pela sessão e revista por um revisor independente (modelo fable), que apontou: letras B/C trocadas,
suporte de chapéu em cubo, árvores lisas, rosto pequeno demais no fim, duas esteiras na linha e a fonte lida de outro
jogo sem hash. Tudo corrigido antes de levar ao usuário; as asas do urubu (caminho B, não recomendado) seguem simples.
