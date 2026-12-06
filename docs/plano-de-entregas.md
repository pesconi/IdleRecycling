# Plano de entregas — IdleRecycling (nome provisório)

Origem: P1 (jogo idle próprio sobre o kit, 2026-11-22) e P2 (tema reciclagem, terreno que vira parque, 2026-12-06),
em [`decisoes.md`](decisoes.md#decididas). Motor: [`../../studiokit`](../../studiokit/README.md) (pacote
`com.jungledegree.studiokit`, lido pela pasta ao lado). Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`../../studiokit/docs/jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Economia em [`economia.md`](economia.md).
Uma entrega por sessão; cada entrega diz **em qual repositório escreve** e nenhuma roda junto com outra sessão que
escreva no mesmo repositório.

## Painel

- **Próxima entrega: IR.4b — restauração visual e paisagem (arte).** Começa quando o usuário aceitar a IR.4 (jogar o
  terreno 1 no celular e ouvir os sons). Prompt no fim deste arquivo.
- **Aceite pendente da IR.4 (usuário):** jogar o terreno 1 no Xiaomi (o app `com.jungledegree.idlerecycling.dev` está
  instalado e com o save zerado; depois da aprovação a sessão seguinte o remove) e ouvir os sons na página privada
  https://claude.ai/artifact/H6xAb7QnbNsyEPFTcrBhr1. Já medido pela sessão: primeiro parque do jogador casual em
  12,4 min no aparelho (faixa 10–15) e gate 3× PASS (GPU p95 10,7–10,8 ms, margem de ~0,2 ms).
- **IR.3 aceita** (A1): capturas aprovadas pelo usuário, gate 3× PASS com MSAA 2×. Sem aceite pendente.
- **Pedidos ao kit (K.x):** (1) os quatro chapéus da ficha D1 no `com.jungledegree.studiocast` (capacete de obra
  primeiro; até lá o chapéu `base` com a pintura "Obra", T9); (2) `BibopziStage` com contagem visível e posições em
  tempo de execução num palco só (hoje a cena guarda um palco por número de ajudantes, T11); (3) junto da próxima
  entrega K, os termos deste jogo na lista de isolamento do `TestProject` do kit (T3; a lista do jogo é
  `Assets/Editor/StudioKitIsolationTerms.txt`).
- **Decisões pendentes do usuário:** D2 nome na loja e application ID, D3 mercado e idioma
  ([`decisoes.md`](decisoes.md#pendentes)).
- **O que vai exigir o usuário:** jogar o terreno 1 e ouvir os sons (agora); instalar cada APK de teste pelo gerenciador
  de arquivos do Xiaomi (o MIUI sem chip não libera instalar pelo cabo); aparelho de gate conectado e desbloqueado em
  toda entrega; aprovar as capturas da IR.4b; D2 e D3 antes da loja.
- **Aceites pendentes:** IR.4 — jogar o terreno 1 e ouvir os sons (acima).
- **Feitas:** ~~IR.1~~ projeto Unity sobre o kit, regras, plano e curva de economia dos terrenos 1–3 com simulador
  (2026-12-06). ~~IR.2~~ ficha de arte com 9 prévias por código do estúdio e a ficha D1 ao usuário (2026-12-06).
  ~~IR.3~~ cena de palco no padrão de arte, nos 4 formatos, APK de desenvolvimento, gate 3× PASS, capturas aprovadas
  (2026-12-06, A1). ~~IR.4~~ fatia jogável: o terreno 1 do começo ao fim no celular (2026-12-06; aceite pendente:
  jogar e ouvir).
- **Ordem:** ~~IR.1~~ → ~~IR.2~~ → ~~(K.v4f no kit)~~ → ~~IR.3~~ → ~~IR.4~~ fatia jogável (aceite pendente) → IR.4b
  restauração visual e paisagem (cada área limpa ganha relva, flores e o lago; céu pintado com montanhas atrás do
  Montão) → IR.5 terrenos 2–3 e economia fina → IR.6 anúncios premiados e offline → IR.7 som completo, ícone e loja.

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

### IR.3 — Cena de palco (feita em 2026-12-06; gate 3× PASS; aceita em 2026-12-06, A1)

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
- **Resultado:** cena `Assets/IdleRecycling/Scenes/Main.unity` refeita por `ProjectSetup.ConfigureAndQuit`: o Montão
  bravo, a linha do nível 1 (funil, esteira com garrafa, lata e caixa, triturador, prensa, fardo), os adereços do lote,
  um Bibopzi do `studiocast` 0.2.0 com a pintura "Obra" e sombra de contato, luz quente com sombras longas violeta
  (malha projetada no Editor), céu de poeira e o HUD (dinheiro em cápsula escura, barra "TERRENO LIMPO", 4 melhorias
  com preços de `LineTuning`) na Baloo 2 ExtraBold ([`licencas.md`](licencas.md)). Modelos por
  `Tools/blender/stage_models.py` (`run.sh` PASS determinístico; 45 108 triângulos de corpo, orçamento 60 mil), hash dos
  scripts e orçamentos conferidos no Unity. SDK de anúncios só com o App ID de exemplo público do Google, templates do
  Gradle resolvidos pelo EDM, APK de desenvolvimento de 50 MB (`BuildAndroidDevAndQuit`, `PASS android build`).
  Decisões T9 (chapéus) e T10 (técnica do palco). Capturas por `StageShots.CaptureAndQuit` (tela inteira nos 4
  formatos, folha dos 4 lado a lado, recortes do lote e da linha em dobro), `PASS shots` com `ScreenFit`
  (botões, grade e textos) nos 4 formatos; conferidas contra a lista "low-cost" pela sessão e por um revisor
  independente (fable), que apontou sombra de contato faltando, Bibopzi pequeno, cápsula de dinheiro clara (a ficha é
  escura), moeda colada no preço e uma emenda na borda do lote: corrigidos. Ficaram, para o olhar do usuário: madeira
  clara do nível 1 sobre a terra clara (cores da ficha), faixa de chão vazio sob a prensa nos celulares altos, poças
  sem contorno (como na ficha). EditMode 15/15, isolamento e `check` da economia PASS.
  **Gate 3× (1ª rodada, 2026-12-06, build `d1a2965`, MSAA 4×, escala 1,0):** instalado pelo usuário a partir de
  Downloads (o MIUI sem chip não libera "Instalar via USB"); três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir3-<n> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,4 qps, p95 33 ms, 0% > 50 ms, nada descartado; CPU principal p95 5,4–6,0 ms; render p95 1,4–1,6 ms; PSS
  240–243 MB; **GPU p95 14,4–14,6 ms: FALHA** (limite 11 ms). A única alocação é 4,2 KB num quadro por janela, a linha
  de log do próprio medidor [I].
  **Gate 3× (2ª rodada, 2026-12-06, build `47a8c3f`, MSAA 2×, escala 1,0, sem argumentos): PASS.** Instalado pelo
  usuário por cima, a partir de Downloads; o log do app confirma `[Boot] msaa=2 renderScale=1.00`; três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh msaa2-<a|b|c> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,36–30,37 qps, p95 33 ms, p99 34 ms, 0% > 50 ms, nada descartado; CPU principal p95 5,6–6,4 ms; render p95
  1,3–1,5 ms; **GPU p95 9,8–10,0 ms** (limite 11 ms); PSS 231–233 MB; alocação só os 4,2 KB num quadro por janela do
  medidor [I], gc+=0. A margem da GPU é de ~1 ms: a IR.4 (itens andando, efeitos) mede de novo e, se passar do limite,
  a primeira alavanca é `-irRenderScale` (o build de desenvolvimento aceita `-irMsaa`/`-irRenderScale` pelo
  `SCENE_EXTRA='-e unity "..."'` do script). Depois do gate: `adb uninstall com.jungledegree.idlerecycling.dev` e
  `adb shell rm /sdcard/Download/IdleRecycling-dev.apk` (feitos). Página privada:
  https://claude.ai/artifact/8qGusd6prF6hgJjAoTc2HR.

### IR.4 — Fatia jogável: o terreno 1 do começo ao fim (feita em 2026-12-06; aceite pendente: jogar e ouvir)

- **Repositório:** este. **Depende de:** IR.3 aprovada.
- **O quê:** o lixo cai e desce a linha (`ItemFlow` do kit), as 4 melhorias com a curva da IR.1, troca de modelo das
  máquinas nos níveis marcados, Bibopzis aparecendo um a um, barra até 100%, o terreno vira parque com festa
  (estouro, número e som) e a tela do próximo terreno. Save versionado (`IncrementalSaveCodec` do kit). Sons por
  síntese no tom do jogo.
- **Aceite:** primeiro parque medido no aparelho dentro da faixa da economia (10–15 min no jogador casual); capturas
  antes × depois; gate 3×; EditMode, isolamento e `check` PASS.
- **Exige o usuário:** jogar o terreno 1 no celular; ouvir os sons na página de escuta; aparelho no gate.
- **Resultado:** a cena da IR.3 virou jogo (`PlayScene` monta, `LineGame` dirige; decisão T11). O lixo sai do Montão,
  cai no funil e desce funil → esteira → triturador → prensa → pilha pelo `ItemFlowSimulation` do kit, desenhado em lote
  pelo `ToonInstanceDraw` do kit (corpo e contorno das mesmas instâncias); cada fardo vendido dá dinheiro e limpa o
  terreno (`LineSession.Deliver`, o mesmo modelo do simulador). As 4 melhorias com a curva de `LineTuning`; funil,
  esteira e triturador trocam de modelo nos níveis 10/25/50 (4 modelos cada, novos no `stage_models.py`); Bibopzis um
  a um até 8; o Montão preocupado aos 34%, derrotado aos 70%, encolhendo até 62%. O terreno tem 6 áreas e 60 peças de
  lixo solto que somem área por área (`TerrainAreas`, como dado, para a IR.4b trocar a arte). Aos 100%, "VER O PARQUE":
  o Montão afunda, confete, fanfarra e o cartão "TERRENO 1 VIROU PARQUE!" com "PRÓXIMO TERRENO". Save `IR1:` versionado
  (`IncrementalSaveCodec`), recusando save inválido sem mudar nada. Sons por síntese (`Tools/audio/line_sounds.py`,
  8 efeitos e 2 músicas, [`licencas.md`](licencas.md)) no `GameAudio` do kit; página de escuta privada:
  https://claude.ai/artifact/H6xAb7QnbNsyEPFTcrBhr1. Módulo de partículas do Unity no manifesto.
  **Capturas antes × depois** por `StageShots.CaptureAndQuit` em 5 poses (`antes`, `meio`, `fim`, `parque`, `tarde`
  com os últimos modelos e 8 Bibopzis), `PASS shots` com `ScreenFit` nos 4 formatos em todas; conferidas contra a lista
  "low-cost" pela sessão (corrigido: linha e lixo invisíveis pelo desenho instanciado errado, Bibopzis dentro das
  máquinas grandes, funil grande cobrindo o rosto do Montão). EditMode 26/26 (9 novos da linha: sessão, save, limpeza,
  lotes, texto do HUD), isolamento e `check` da economia PASS (`dotnet run --project Tools/economy-sim -- check`).
  **Primeiro parque no aparelho (2026-12-06):** APK de 66 MB instalado pelo usuário a partir de Downloads; aberto com
  `adb shell am start -n com.jungledegree.idlerecycling.dev/com.unity3d.player.UnityPlayerGameActivity -e unity
  "'-irFresh -irAutoplay'"`: `[Autoplay] park 1 at 742.3 s (12.37 min) levels=26/22/20/2` (faixa 10–15 min; simulador
  11,8 min, níveis 26/22/19/2). **Gate 3× PASS** (save com a linha cheia, níveis 26/22/20/2, terreno 2), três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir4-<a|b|c> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,36–30,38 qps, p95 33 ms, p99 34 ms, 0% > 50 ms, nada descartado; CPU principal p95 7,1–7,7 ms; render p95
  1,7–1,8 ms; **GPU p95 10,7–10,8 ms** (limite 11; margem de ~0,2 ms: a IR.4b mede de novo e a primeira alavanca é
  `-irRenderScale`); PSS 254–255 MB. Alocação: não por quadro, mas em 3–5 quadros por janela de 5 s (13–85 KB, um GC a
  cada ~10 s); a maior parte coincide com o save a cada 10 s [I] (a janela com save tem 85 KB, a sem tem 13 KB, dos quais
  4,2 KB são a linha do medidor). Fica para a IR.6 (que mexe no save para o offline) tirar a alocação do save.
  Depois da medida: save zerado no aparelho (aberto com `-irFresh` e mandado ao fundo pela tela inicial; o MIUI não
  deixa `pm clear` nem injetar teclas), APK apagado de Downloads, app **mantido instalado** para o usuário jogar.

### IR.4b — Restauração visual e paisagem (entrega de arte)

- **Repositório:** este (e uma entrega K no `studiokit` se faltar peça de arte no kit). **Depende de:** IR.4 aceita.
- **Origem:** A1 ([`decisoes.md`](decisoes.md#decididas)): jogabilidade primeiro, a melhoria visual numa entrega de arte
  própria, antes dos terrenos 2–3 (que já nascem nesse padrão).
- **O quê:** o terreno começa todo de terra e, **à medida que cada área é limpa, aquela parte ganha vida** (relva,
  flores, o lago), mostrando a restauração durante a limpeza e não só no fim; **atrás do Montão, um céu pintado com
  montanhas**, a beleza do mundo lá fora que se busca limpando. A IR.4 já deixou o terreno em 6 áreas cujo estado
  (0 suja, 1 limpa) segue a limpeza (`TerrainAreas`, `TerrainCleanup`, decisão T11): esta entrega só troca a arte de
  cada área e o fundo, em lote, sem componente por área. Modelos por script (`Tools/blender`), padrão de arte do
  estúdio, sem IA externa.
- **Aceite:** capturas antes × meio × depois mostrando as áreas ganhando vida e o fundo novo, conferidas contra a lista
  "low-cost"; `ScreenFit` nos 4 formatos; gate 3× no aparelho; EditMode, isolamento e `check` PASS.
- **Exige o usuário:** olhar e aprovar as capturas; aparelho no gate.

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
- 2026-12-06 — IR.3 feita: cena de palco, fonte, SDK de anúncios com ID de exemplo, APK de desenvolvimento (T9, T10);
  aceite pendente: capturas e gate 3× (instalação bloqueada no aparelho).
- 2026-12-06 — IR.3 gate 3× no aparelho: 1ª rodada com MSAA 4× falhou na GPU (14,5 ms); com MSAA 2× PASS (GPU p95
  9,8–10,0 ms). App removido e APK apagado; aceite pendente: capturas.
- 2026-12-06 — IR.3 aceita (A1): capturas aprovadas; restauração visual e paisagem viram a IR.4b, depois da IR.4.
- 2026-12-06 — IR.4 feita: fatia jogável do terreno 1 (T11), primeiro parque no aparelho em 12,4 min, gate 3× PASS
  (GPU p95 10,7–10,8 ms); aceite pendente: o usuário jogar o terreno 1 e ouvir os sons.

## Prompt da próxima sessão

### Prompt da IR.4b

Só comece quando a IR.4 estiver aceita: o usuário jogou o terreno 1 no celular e ouviu os sons (números do gate e do
primeiro parque no Resultado da IR.4). O Xiaomi não instala pelo cabo: copie o APK para Downloads e peça ao usuário
para instalar pelo gerenciador de arquivos.

```text
Entrega IR.4b — Restauração visual e paisagem do IdleRecycling (entrega de arte).

LEIA PRIMEIRO: CLAUDE.md, .claude/sessao.md, o Painel e as seções da IR.4 e da IR.4b de docs/plano-de-entregas.md,
docs/decisoes.md (A1, D1, T8, T10, T11), a ficha de arte da IR.2 e no kit (C:\projects\games\studiokit):
docs/padrao-de-arte.md e docs/jogo-novo.md.

O QUE FAZER: o terreno começa todo de terra e, à medida que cada área é limpa, aquela parte ganha vida (relva, flores,
o lago), mostrando a restauração durante a limpeza e não só no fim; atrás do Montão, um céu pintado com montanhas, a
beleza do mundo lá fora. A IR.4 já deixou 6 áreas cujo estado segue a limpeza (TerrainAreas/TerrainCleanup, T11): só
trocar a arte de cada área e o fundo, em lote, modelos por script (Tools/blender), sem IA externa.

ACEITE: capturas antes × meio × depois com as áreas ganhando vida e o fundo novo, conferidas contra a lista "low-cost";
ScreenFit nos 4 formatos; gate 3× no aparelho; EditMode, isolamento e check PASS. Exige o usuário: aprovar as
capturas; aparelho no gate.
```
