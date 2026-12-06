# Plano de entregas — IdleRecycling (nome provisório)

Origem: P1 (jogo idle próprio sobre o kit, 2026-11-22) e P2 (tema reciclagem, terreno que vira parque, 2026-12-06),
em [`decisoes.md`](decisoes.md#decididas). Motor: [`../../studiokit`](../../studiokit/README.md) (pacote
`com.jungledegree.studiokit`, lido pela pasta ao lado). Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`../../studiokit/docs/jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Economia em [`economia.md`](economia.md).
Uma entrega por sessão; cada entrega diz **em qual repositório escreve** e nenhuma roda junto com outra sessão que
escreva no mesmo repositório.

## Painel

- **Próxima entrega: IR.4 — fatia jogável (terreno 1).** Começa quando o usuário aprovar as capturas da IR.3 (o gate
  3× no aparelho já passou). Prompt no fim deste arquivo.
- **Aceite pendente da IR.3 (usuário):** olhar e aprovar as capturas na página privada
  https://claude.ai/artifact/8qGusd6prF6hgJjAoTc2HR. **Gate 3× PASS** no Xiaomi com MSAA 2× (GPU p95 9,8–10,0 ms; o 1º
  gate com MSAA 4× falhou na GPU com 14,5 ms); app removido e APK apagado do aparelho.
- **Pedido ao kit (K.x, novo):** os quatro chapéus da ficha D1 no `com.jungledegree.studiocast` (capacete de obra
  primeiro); até lá o Bibopzi usa o chapéu `base` com a pintura "Obra" (T9).
- **Pedido ao kit, junto da próxima entrega K:** pôr os termos deste jogo na lista de isolamento do `TestProject` do
  kit (T3; a lista do jogo é `Assets/Editor/StudioKitIsolationTerms.txt`).
- **Decisões pendentes do usuário:** D2 nome na loja e application ID, D3 mercado e idioma
  ([`decisoes.md`](decisoes.md#pendentes)). A D1 foi decidida (A, vilão Montão).
- **O que vai exigir o usuário:** aprovar as capturas da IR.3 (agora); instalar cada APK de teste pelo gerenciador de arquivos do Xiaomi (o MIUI sem
  chip não libera instalar pelo cabo);
  aparelho de gate conectado e desbloqueado em toda entrega; ouvir os sons na página de escuta (IR.4); D2 e D3 antes da
  loja.
- **Aceites pendentes:** IR.3 — capturas para aprovar (acima); o gate 3× passou.
- **Feitas:** ~~IR.1~~ projeto Unity sobre o kit (compila; EditMode e isolamento PASS), regras, plano e curva de
  economia dos terrenos 1–3 com simulador (`check` PASS) (2026-12-06). ~~IR.2~~ ficha de arte com 9 prévias por código
  do estúdio, revistas por um revisor independente, e a ficha D1 ao usuário (2026-12-06). ~~IR.3~~ cena de palco: a tela
  inteira parada no padrão de arte, nos 4 formatos, com APK de desenvolvimento; EditMode, isolamento e `check` PASS
  (2026-12-06; gate 3× PASS; aceite pendente: capturas).
- **Ordem:** ~~IR.1~~ → ~~IR.2~~ → ~~(K.v4f no kit)~~ → ~~IR.3~~ cena de palco (aceite pendente) → IR.4 fatia jogável (terreno 1 do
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

### IR.3 — Cena de palco (feita em 2026-12-06; gate 3× PASS; aceite pendente: capturas)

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
- 2026-12-06 — IR.3 feita: cena de palco, fonte, SDK de anúncios com ID de exemplo, APK de desenvolvimento (T9, T10);
  aceite pendente: capturas e gate 3× (instalação bloqueada no aparelho).
- 2026-12-06 — IR.3 gate 3× no aparelho: 1ª rodada com MSAA 4× falhou na GPU (14,5 ms); com MSAA 2× PASS (GPU p95
  9,8–10,0 ms). App removido e APK apagado; aceite pendente: capturas.

## Prompt da próxima sessão

### Prompt da IR.4

Só comece quando a IR.3 estiver aceita: capturas aprovadas pelo usuário (o gate 3× da IR.3 já passou com MSAA 2×;
números e comandos no Resultado da IR.3). O Xiaomi não instala pelo cabo: copie o APK para Downloads e peça ao usuário
para instalar pelo gerenciador de arquivos.

```text
Entrega IR.4 — Fatia jogável do IdleRecycling: o terreno 1 do começo ao fim (a "primeira versão").

LEIA PRIMEIRO: CLAUDE.md, .claude/sessao.md, o Painel e as seções da IR.3 e da IR.4 de docs/plano-de-entregas.md,
docs/decisoes.md (D1, P2, T1–T10), docs/economia.md e no kit (C:\projects\games\studiokit): docs/jogo-novo.md,
docs/padrao-de-arte.md e os READMEs do ItemFlow, do Incremental e do studiocast.

O QUE FAZER: sobre a cena de palco da IR.3, o lixo cai do Montão no funil e desce a linha (ItemFlow do kit, em lote),
as 4 melhorias com a curva da IR.1 (LineTuning), troca de modelo das máquinas nos níveis marcados, Bibopzis aparecendo
um a um, a barra até 100%, o Montão encolhendo e reagindo, o terreno vira parque com festa (estouro, número e som) e a
tela do próximo terreno. Save versionado (IncrementalSaveCodec do kit). Sons por síntese no tom do jogo.

ACEITE: primeiro parque medido no aparelho dentro da faixa da economia (10–15 min no jogador casual); capturas antes ×
depois; gate 3×; EditMode, isolamento e check PASS. Exige o usuário: jogar o terreno 1 no celular; ouvir os sons na
página de escuta; aparelho no gate.
```
