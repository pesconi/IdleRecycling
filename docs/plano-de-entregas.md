# Plano de entregas — IdleRecycling (nome provisório)

Origem: P1 (jogo idle próprio sobre o kit, 2026-11-22) e P2 (tema reciclagem, terreno que vira parque, 2026-12-06),
em [`decisoes.md`](decisoes.md#decididas). Motor: [`../../studiokit`](../../studiokit/README.md) (pacote
`com.jungledegree.studiokit`, lido pela pasta ao lado). Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`../../studiokit/docs/jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Economia em [`economia.md`](economia.md).
Uma entrega por sessão; cada entrega diz **em qual repositório escreve** e nenhuma roda junto com outra sessão que
escreva no mesmo repositório.

## Painel

- **Próxima entrega: IR.3 — cena de palco.** **Bloqueada** até o usuário responder a ficha D1 (pronta em
  [`decisoes.md`](decisoes.md#pendentes), imagens na página privada) **e** a K.v4f existir no kit. Prompt no fim deste
  arquivo.
- **Dependência do kit:** a cena de palco (IR.3) **espera a K.v4f** (o personagem do estúdio — os Bibopzis — como
  pacote de conteúdo no kit; ainda não feita, é a próxima do plano do kit). O jogo **não copia** os Bibopzis do jogo de
  corrida; se a ficha de arte ficar pronta antes, a IR.3 espera ou pede ao usuário para adiantar a K.v4f.
- **Pedido ao kit, junto da próxima entrega K:** pôr os termos deste jogo na lista de isolamento do `TestProject` do
  kit (T3; a lista do jogo é `Assets/Editor/StudioKitIsolationTerms.txt`).
- **Decisões pendentes do usuário:** **D1 ficha de arte — ficha pronta, esperando a
  resposta** (recomendação: A, vilão Montão; bloqueia a IR.3), D2 nome na loja e application ID, D3 mercado e idioma
  ([`decisoes.md`](decisoes.md#pendentes)).
- **O que vai exigir o usuário:** responder a D1 pelas imagens da página privada (agora); aparelho de gate conectado e
  desbloqueado e capturas para olhar (IR.3 em diante); ouvir os sons na página de escuta (IR.4); D2 e D3 antes da loja.
- **Aceites pendentes:** nenhum.
- **Feitas:** ~~IR.1~~ projeto Unity sobre o kit (compila; EditMode e isolamento PASS), regras, plano e curva de
  economia dos terrenos 1–3 com simulador (`check` PASS) (2026-12-06). ~~IR.2~~ ficha de arte com 9 prévias por código
  do estúdio, revistas por um revisor independente, e a ficha D1 ao usuário (2026-12-06).
- **Ordem:** ~~IR.1~~ → ~~IR.2~~ ficha de arte (D1 esperando o usuário) → (K.v4f no kit) → IR.3 cena de palco → IR.4 fatia jogável (terreno 1 do
  começo ao fim, a "primeira versão") → IR.5 terrenos 2–3 e economia fina → IR.6 anúncios premiados e offline → IR.7
  som completo, ícone e loja.

---

## Entregas

### IR.1 — Projeto, regras, plano de entregas e curva de economia (feita em 2026-12-06)

- **Repositório:** este.
- **Feito:** projeto Unity 6000.6.7f1 (URP, Android, retrato, Input System, kit por `file:`), assemblies
  `JungleDegree.IdleRecycling` (+ `.Economy`, `.Editor`, `.Tests`), cena de entrada vazia, configuração repetível
  (`ProjectSetup.ConfigureAndQuit`), lista de isolamento (T3), `CLAUDE.md`, perfil do maestro, este plano, registro de
  decisões (P1, P2, T1–T7) e a economia: modelo da linha, números, simulador e curva dos terrenos 1–3
  ([`economia.md`](economia.md)).
- **Aceite:** compila em batchmode; EditMode PASS; isolamento do kit PASS com a lista do jogo; `dotnet run --project
  Tools/economy-sim -- check` PASS; nada de cubo cinza entregue.
- **Resultado:** configuração em batchmode PASS (kit 0.30.0 na pasta ao lado), EditMode 7/7, isolamento do kit PASS
  com a lista do jogo, `check` da economia PASS (primeiro parque aos 11,8 min no jogador casual; terreno 2 aos 25,5;
  terreno 3 aos 79,7; 16 h de relógio jogando em sessões). Aberto para a IR.5: parede no terreno 4 (~8,5 h ativas).
  O perfil do maestro (`.claude/sessao.md`) foi escrito por esta entrega e gravado pela sessão do maestro (a pasta
  `.claude` não aceita escrita de sessão filha).

### IR.2 — Ficha de arte do jogo (D1) (feita em 2026-12-06; D1 esperando o usuário)

- **Repositório:** este (documento e prévias); nada no kit.
- **O quê:** uma página (`docs/ficha-de-arte.md`) com imagens de prévia feitas por código do estúdio (sem IA externa),
  no padrão de [`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md) e
  [`guia-de-estilo-figurinha.md`](../../studiokit/docs/guia-de-estilo-figurinha.md):
  - **vilão/alvo com rosto e corpo**: o monte de lixo do terreno não pode ser "um objeto" (padrão, seção 1, item 4):
    propor 2–3 caminhos (ex.: o monte é alguém, com cara e braços, que encolhe e reage a cada fardo; ou um dono do
    lixão com quina e acento quente);
  - as **pinturas e chapéus dos Bibopzis** neste jogo (ex.: macacão e capacete de obra), sem copiar os do jogo de
    corrida; as figuras finais vêm da K.v4f;
  - **as máquinas** (funil, esteira, triturador, prensa) e como mudam de modelo nos níveis 10/25/50 (silhueta, metal
    com chanfro e rebite, maior a cada modelo);
  - **paleta e luz do primeiro terreno** e o "depois" (o parque), lado a lado;
  - **fonte** (gorda, arredondada, licença livre registrada), **tom do som** e **público** (13+ com humor, sem cara de
    infantil na loja).
- **Aceite:** a ficha vai ao usuário pelo celular como D1 (`~/.claude/skills/maestro/decisao.md`), com as imagens numa
  página privada; a resposta é registrada em `decisoes.md`. Nenhuma prévia mostrada tem item da lista "low-cost"
  (padrão, seção 1).
- **Exige o usuário:** decidir a D1.
- **Resultado:** [`ficha-de-arte.md`](ficha-de-arte.md) com 9 prévias em [`ficha-de-arte/`](ficha-de-arte/) (três
  caminhos de vilão com três reações cada, as 4 máquinas nos modelos dos níveis 1/10/25/50, itens da linha, chapéus e
  pinturas dos Bibopzis, terreno 1 antes e depois, fonte e interface), feitas por `Tools/blender/` sobre a fábrica de
  modelos do kit (36 modelos, `run.sh` PASS determinístico; decisão T8). Conferidas contra a lista "low-cost" pela
  sessão e por um revisor independente (fable), que achou letras B/C trocadas, suporte de chapéu em cubo, árvores lisas,
  rosto pequeno no fim, duas esteiras na linha e fonte sem hash; tudo corrigido. Página privada para o celular:
  https://claude.ai/artifact/2ABgxBDKeiYyEa1RpYZraP. Ficha D1 completa em [`decisoes.md`](decisoes.md#pendentes).
  Para a IR.3: os modelos aprovados viram dados do jogo com orçamento de triângulos (o triturador do nível 50 tem ~24 mil
  na prévia); a fonte vem da origem com hash e licença ao lado.

### K.v4f — O personagem do estúdio como pacote de conteúdo (no `studiokit`; dependência)

- **Repositório:** `studiokit` (entrega do plano do kit, com o perfil e o aceite de lá). Este plano só registra o que
  o jogo precisa: o modelo, as figurinhas, os rostos, as pinturas e os chapéus do personagem do estúdio (os Bibopzis)
  como conteúdo do kit, para este jogo vestir sem copiar nada do jogo de corrida.
- **Junto:** os termos deste jogo na lista de isolamento do `TestProject` do kit (T3).

### IR.3 — Cena de palco

- **Repositório:** este. **Depende de:** IR.2 aprovada e K.v4f no kit.
- **O quê:** a tela vertical inteira, parada e sem jogo: o terreno 1 com o vilão/alvo da ficha, a linha completa
  (funil → esteira → triturador → prensa → fardo) modelada por script no padrão, um Bibopzi trabalhando, céu, chão e
  luz do terreno 1, a barra "terreno limpo" e o dinheiro com as peças de interface do kit e a fonte do jogo. Nada de
  forma padrão do programa. Entra aqui o que falta para rodar no aparelho: SDK de anúncios com o App ID de exemplo
  público do Google, templates do Gradle e o APK de desenvolvimento.
- **Aceite:** capturas nos enquadramentos fixos (tela inteira e recortes da linha e do terreno), conferidas contra a
  lista "low-cost"; `ScreenFit` nos 4 formatos de retrato; gate 3× no aparelho de referência; EditMode, isolamento e
  `check` da economia PASS.
- **Exige o usuário:** aparelho conectado e desbloqueado; olhar e aprovar as capturas.

### IR.4 — Fatia jogável: o terreno 1 do começo ao fim (a "primeira versão")

- **Repositório:** este. **Depende de:** IR.3 aprovada.
- **O quê:** o lixo cai e desce a linha (`ItemFlow` do kit), as 4 melhorias com a curva da IR.1, troca de modelo das
  máquinas nos níveis marcados, Bibopzis aparecendo um a um, barra até 100%, o terreno vira parque com festa
  (estouro, número e som) e a tela do próximo terreno. Save versionado (`IncrementalSaveCodec` do kit). Sons por
  síntese no tom do jogo.
- **Aceite:** primeiro parque medido no aparelho dentro da faixa da economia (10–15 min no jogador casual); capturas
  antes × depois; gate 3×; EditMode, isolamento e `check` PASS.
- **Exige o usuário:** jogar o terreno 1 no celular; ouvir os sons na página de escuta; aparelho no gate.

### IR.5 — Terrenos 2 e 3 e economia fina

- **Repositório:** este (e uma entrega K se a meta por terreno precisar virar tabela no kit).
- **O quê:** praia e rio (ou o que a ficha decidir) com fundo e luz próprios; resolver a parede do terreno 4
  ([`economia.md`](economia.md), seção 5); conferir a curva com o tempo medido na IR.4.

### IR.6 — Anúncios premiados e ganhos offline

- **O quê:** 2× ganho por 2 min e 2× offline pelos serviços do kit (`RewardedAdService`, `TimedMultiplier`,
  `OfflineEarnings`), com unidades de teste; limite diário e espaçamento das ofertas.
- **Exige o usuário:** nada de conta: as unidades reais são do usuário, na entrega de loja.

### IR.7 — Som completo, ícone e loja

- **O quê:** músicas e efeitos de todos os terrenos, ícone, gráficos da loja e AAB pelas ferramentas do kit
  (`Tools~/store`).
- **Exige o usuário:** D2 (nome e application ID), D3 (mercado e idioma), contas e envio ao Play Console (sempre dele).

## Histórico

- 2026-12-06 — IR.1 feita: projeto, regras, plano, decisões P1, P2, T1–T7 e curva de economia dos terrenos 1–3.
- 2026-12-06 — IR.2 feita: ficha de arte e 9 prévias por código (T8); ficha D1 levada ao usuário (recomendação A, vilão Montão).

## Prompt da próxima sessão

### Prompt da IR.3

Só comece quando: (1) a D1 estiver respondida em docs/decisoes.md (seção Decididas) e (2) a K.v4f existir no kit
(pacote `com.jungledegree.studiocast` no studiokit). Faltando uma das duas, pare e diga qual.

```text
Entrega IR.3 — Cena de palco do IdleRecycling.

LEIA PRIMEIRO: CLAUDE.md, .claude/sessao.md, o Painel e a seção da IR.3 de docs/plano-de-entregas.md,
docs/decisoes.md (a D1 respondida, P2, T1–T8), docs/ficha-de-arte.md (a arte aprovada) e no kit
(C:\projects\games\studiokit): docs/jogo-novo.md, docs/padrao-de-arte.md, docs/guia-de-estilo-figurinha.md, o README
do pacote e o do pacote de conteúdo do estúdio (K.v4f).

O QUE FAZER: a tela vertical inteira, parada e sem jogo: o terreno 1 com o vilão aprovado na D1, a linha completa
(funil → esteira → triturador → prensa → fardo) nos modelos do nível 1, um Bibopzi do kit trabalhando com o chapéu e a
pintura da ficha, céu, chão e luz do terreno 1, a barra "terreno limpo" e o dinheiro com as peças de interface do kit e
a fonte Baloo 2 ExtraBold (baixada de google/fonts ofl/baloo2 com hash e OFL.txt ao lado, registrada como no jogo de
corrida). Os modelos partem dos scripts de Tools/blender (T8), agora como dados do jogo com o validador de hash do kit e
orçamento de triângulos para o aparelho. Entra também o que falta para rodar no aparelho: SDK de anúncios com o App ID
de exemplo público do Google, templates do Gradle e o APK de desenvolvimento.

ACEITE: capturas nos enquadramentos fixos (tela inteira, recortes da linha e do terreno), conferidas contra a lista
"low-cost"; ScreenFit nos 4 formatos de retrato; gate 3× no aparelho de referência; EditMode, isolamento e check da
economia PASS. Exige o usuário: aparelho conectado e desbloqueado; olhar e aprovar as capturas.
```
