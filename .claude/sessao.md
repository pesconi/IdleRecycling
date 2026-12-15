# Perfil de sessão — IdleRecycling

Usado pela skill global /maestro (modos abrir, fechar e orquestrador). Atualize quando o processo mudar. Regras do
repositório: `CLAUDE.md`.

## Abrir sessão
- Ler: `CLAUDE.md`; `docs/plano-de-entregas.md` (Painel, a entrega marcada como próxima e o "Prompt da próxima
  sessão"); `docs/decisoes.md` (Pendentes e as técnicas T*); `docs/economia.md` só se a entrega mexer na economia; no
  kit, `docs/jogo-novo.md` e o que a entrega citar.
- Mostrar: última entrega feita, a próxima, **em qual repositório ela escreve** (as `K.x` escrevem no `studiokit` e
  seguem o perfil e o aceite de lá), se ela exige o usuário (ficha, capturas, aparelho de gate) e se depende da K.v4f.
- Antes de editar: `git fetch`, `git pull --ff-only` e `git status` aqui (e no `studiokit` se a entrega for mexer
  nele); confirmar que nenhuma outra sessão escreve neste repositório e que nenhum Unity está com este projeto aberto
  (`Get-CimInstance Win32_Process -Filter "Name='Unity.exe'"` mostra a linha de comando de cada um); conferir a versão
  do kit em `studiokit/com.jungledegree.studiokit/package.json` (o kit sobe sem o jogo notar). Em modo maestro:
  mostrar o plano e seguir sem esperar.

## Fechar sessão
- Passagem: em `docs/plano-de-entregas.md` — Painel (próxima entrega, decisões e aceites pendentes, entrega feita
  riscada em "Feitas" com o resultado em uma linha), campo **Resultado** na entrega feita, uma linha no Histórico e o
  "Prompt da próxima sessão" (última seção) substituído pelo da entrega seguinte.
- Confirmação: pedir ao usuário; em modo maestro, automática.
- Commit: um por entrega, só com os arquivos dela, mensagem em inglês `game: <resumo> (IR.X)` ou
  `docs: <resumo> (IR.X)`, com a linha `Co-Authored-By` do agente. Nunca entram segredos, keystores, APKs/AABs,
  `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` do Unity.
- Reverter antes do commit: o que o Unity em batchmode reescrever sem ser da entrega (ver Aprendizados). Se o Unity
  injetar pacotes no `Packages/manifest.json`, volte ao manifest enxuto (T1).
- Push: `origin/main`, só fast-forward; nunca force-push.
- Lembretes: avisar quando a próxima entrega exigir o usuário (ficha D1 na IR.2; aparelho conectado e desbloqueado e
  capturas a partir da IR.3; sons na IR.4; D2 e D3 antes da loja).

## Maestro
- Branch de trabalho: main
- Plano: `docs/plano-de-entregas.md`; painel:
  `sed -n '/^## Painel/,/^---$/p;/^## Prompt da próxima sessão/,$p' docs/plano-de-entregas.md`
- Entrega: `sed -n '/^### IR\.X /,/^##/p' docs/plano-de-entregas.md` (troque X, ex.: `IR\.2`; para a dependência do
  kit, `K\.v4f`)
- Validação: a do campo **Aceite** da entrega e, com o Editor fechado (Unity 6000.6.7f1, sempre `-buildTarget Android`):
  `& 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' -batchmode -projectPath C:\projects\games\IdleRecycling -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.ConfigureAndQuit -logFile C:\temp\idlerecycling\configure.log`
  (compila e configura; `PASS configure` no log);
  EditMode com `-runTests -testPlatform EditMode -testResults C:\temp\idlerecycling\editmode.xml` (sem `-quit`);
  isolamento com `-executeMethod JungleDegree.StudioKit.Editor.EngineIsolationValidation.RunAndQuit` (`PASS engine
  isolation`); economia com `dotnet run --project Tools/economy-sim -- check` (`PASS economy targets`). Para
  documentação: conferir que todo link relativo entre os `.md` existe.
- Custo: **nenhum gasto e nenhuma conta nova**, salvo a fazenda de celulares do Google (D24): rodadas de ~US$ 1,25 (3 aparelhos)
  só nos marcos do plano, no máximo 3 por aparelho e uns US$ 4 por entrega que a use; passou disso, pare e peça. Liberado sem pedir ok: trabalho local — Unity em batchmode, `dotnet`
  sem baixar pacotes, arquivos em `C:\temp\idlerecycling`, páginas privadas de prévia para o usuário ver no celular e,
  a partir da IR.3, `adb` no aparelho de gate (só instalar, medir, capturar e remover o nosso app). Parar e perguntar:
  qualquer coisa no Play Console ou no AdMob, keystore ou senha, enviar build, publicar, comprar ou assinar algo,
  conta nova, application ID definitivo.
- Contexto: jogo mobile da Jungle Degree (estúdio de duas pessoas, sem prazo, sem anúncio pago): idle incremental
  de reciclagem em retrato, uma linha só à vista (funil → esteira → triturador → prensa → fardo) que limpa o terreno
  até virar parque, 4 melhorias (Funil, Esteira, Triturador, Bibopzis), sobre o studiokit (`C:\projects\games\studiokit`,
  pacote por `file:`). Nome provisório IdleRecycling. Fase atual: começo do guia de jogo novo (projeto e economia
  feitos; ficha de arte → cena de palco, que espera a K.v4f do kit → fatia jogável).
- Concluída quando: commit novo da entrega em `origin/main`, árvore limpa, e o Painel do
  `docs/plano-de-entregas.md` apontando a entrega seguinte com o prompt dela. Para uma `K.x`: commit da entrega em
  `origin/main` do `studiokit` **e** o commit de passagem aqui (`docs: K.x handoff, ...`).
- Decisões: `docs/decisoes.md` (pendentes em: seção "Pendentes" do mesmo arquivo).
- Revisor: fable
- Qualidade: além do padrão de `decisao.md` seção 5 — padrão de arte do estúdio desde a primeira versão (nada
  "low-cost" mostrado; formas simples só para medir dentro da sessão); desempenho só aprovado pela fazenda de celulares nos 3 aparelhos (D24; a memória é alarme, não limite, D30); nada de `Instantiate`/`Destroy` em runtime; zero alocação por quadro; economia só por `LineTuning`
  com o `check` do simulador PASS; reuso só pelo pacote (mudança no kit = entrega `K.x` no `studiokit`); `.meta`
  sempre junto.
- Canal: celular, com fichas autossuficientes (`~/.claude/skills/maestro/decisao.md`) e uma notificação a cada
  decisão; o usuário não acompanha as sessões.

## Aprendizados
- 2026-12-06 (IR.1): herdados dos outros jogos — no Git Bash, o `python` é o atalho da Microsoft Store e fica
  esperando (não chame; não há Python instalado para scripts); `sed` do Git Bash não casa `…`, então os comandos do
  painel usam só ASCII; heredoc longo com português pode falhar: escreva `.md` com a ferramenta de edição.
- 2026-12-06 (IR.1): o Unity abrindo uma pasta sem `ProjectSettings/` cria o projeto e **injeta pacotes padrão** no
  `Packages/manifest.json` (compras, analytics, timeline, IDE…) e uma pasta `Assets/Resources` vazia: volte ao
  manifest enxuto e rode a configuração de novo. Com o projeto versionado isso não se repete.
- 2026-12-06 (IR.1): o simulador compila o `Incremental` do kit e os arquivos de `Assets/IdleRecycling/Economy` fora do
  Unity; um campo novo com atributo do Unity que os substitutos do kit não cobrem precisa de um substituto em
  `Tools/economy-sim/GameAttributeShims.cs`. A saída do build fica em `%TEMP%\idlerecycling-economy-sim`.
- 2026-12-06 (IR.1): uma sessão aberta pelo maestro que só compartilha a pasta não pode gravar em `.claude/` (o hook
  recusa); o perfil foi gravado pela sessão do maestro a partir da pasta de notas.
- 2026-12-06 (IR.3–IR.4c): **aparelho de gate (Xiaomi sem chip)** — o MIUI não instala pelo cabo
  (`INSTALL_FAILED_USER_RESTRICTED`) nem aceita toques pelo adb: copie o APK para `/sdcard/Download/` com nome claro,
  confira com `adb shell ls -l` e `sha256sum` dos dois lados (dois builds diferentes podem ter o mesmo tamanho) e peça
  ao usuário para instalar pelo gerenciador de arquivos. No Git Bash, `export MSYS_NO_PATHCONV=1` antes de
  `adb push/shell` com caminho do aparelho (senão o caminho é reescrito e o push "funciona" no lugar errado).
- 2026-12-06 (IR.4): **o aceite no aparelho abre o app pelo ícone, sem argumentos**, olha a tela e toca num botão. A
  IR.4 passou no gate pelo adb com jogador automático e, aberta pelo ícone, ficou com tela preta e sem toque.
- 2026-12-06 (IR.4c): gate com birra: rode 80 s por janela (a birra vem a cada ~76 s) e leia todas as janelas
  (`adb logcat -d -s Unity | grep "DevTiming\] window"`); a janela 1 é a carga. GPU p95 já em 10,5–11,0 ms (limite 11):
  toda entrega de arte mede a GPU cedo (alavancas: MSAA, `-irRenderScale`). Zerar o save sem `pm clear`: abrir com
  `-e unity "'-irFresh'"`, mandar para a tela inicial (o pause grava) e conferir pelo ícone.
- 2026-12-06 (IR.4c): o kit vem por `file:` da pasta do studiokit; com uma sessão K editando o kit ao mesmo tempo, o
  Unity daqui compila o trabalho dela pela metade e pode reescrever materiais deste jogo. Confira
  `git -C ../studiokit status` antes de rodar o Unity.
- 2026-12-07 (IR.4d): **não rode o gate logo depois dos 15 min do jogador automático**: o celular aquece e o CPU
  principal sobe de ~7 para até 15 ms. Espere esfriar (ou meça o gate antes do primeiro parque). O MIUI também
  bloqueia `input keyevent` (HOME) pelo adb: para zerar o save, abra com `-irFresh` e mande o app para a tela inicial (o save só vai ao disco ao pausar;
  `am force-stop` perde o progresso, IR.4g); confira pelo ícone. Para medir a GPU por partes, um APK de diagnóstico com sondas
  temporárias (desligar objetos/renderizadores por argumento) responde em uma instalação; a ordem de desenho
  quase não muda a GPU do Adreno.
- 2026-12-07 (IR.4g, D9): **aparelho do dia a dia é o OPPO CPH2791** (serial `3B161Q017KU00000`); o gate oficial é
  no Xiaomi só nos marcos. O OPPO instala por `adb install` e aceita ir à tela inicial por
  `am start -c android.intent.category.HOME`; o logcat guarda só 256 KiB: `adb logcat -G 16M` antes de medir. Ele
  apaga a tela em 10 min e a tela de bloqueio com senha trava o trabalho: peça ao usuário "manter acordado" ou mande
  `input keyevent KEYCODE_WAKEUP` antes de cada rodada. GPU no OPPO só serve de alarme: compare com a tabela da T16
  (máxima ~14,5 ms, mínima ~4,9 ms); a relação com o Xiaomi não é linear.
- 2026-12-08 (marco, D16, T21): **o gate oficial é no OPPO**; o Xiaomi saiu. Scripts do marco em
  `C:\temp\idlerecycling\marco\` (`run.sh` uma rodada com relógios e temperatura, `gate.sh`, `long.sh` 30 min).
  O sistema prende o app em 60 qps de desenho, então tirar o teto de 30 qps não sobe o relógio da GPU; a folga do
  celular fraco é medida com `-irGpuLoad N` (só no APK de desenvolvimento: a cena desenhada N vezes por quadro; a
  passada em saturação, N=32, é o teto). **O Unity em batchmode com alvo Android reinicia o servidor do adb**: nunca
  compile durante uma medida no aparelho (era a causa das quedas do adb). Com `MSYS_NO_PATHCONV=1`, o `adb install`
  quer o caminho do Windows (`C:\temp\...`). Script longo precisa rodar separado do shell que o abre. A frequência da
  GPU não é legível; da CPU só `scaling_cur_freq`. A ~30 s de cada abertura o sistema move a thread principal para
  núcleos econômicos [I] (CPU principal da máxima 8–11 ms a 30 qps). Nunca `-irFresh` nem `pm clear`: o OPPO tem o
  save do usuário (`-irCleaned` não grava).
- 2026-12-08 (usuário): **lançar rápido** — empresa de uma pessoa, sem tempo para testes de grande estúdio. Sem rodadas
  repetidas nem testes longos além do necessário; gate oficial só antes da loja; página de aceite só quando muda o
  que o usuário vê. Os 30 min de calor foram dispensados (21–22 min já sem calor).
- 2026-12-09 (IR.5c): a entrega foi pausada pelo limite sem retomada gravada e a sessao seguinte refez o estado pelo
  diff: grave `.claude/retomada/` logo no começo. A página de aceite com imagens sai por arquivos
  (`publish_files`) e eles precisam estar na pasta de rascunho da sessão (de `C:\temp` o app recusa). Cada mundo é um
  prefab em `Resources/Worlds` (T26): depois de mexer na arte de um mundo, rode o configure para regravar os três.
- 2026-12-09 (IR.5e): sessão filha não grava em `.claude/` (nem a retomada): ela usa a pasta de notas compartilhada
  e o maestro copia. Séries longas no aparelho: tarefas em segundo plano do Bash morrem após ~35 min, use
  `nohup bash x.sh > x.out 2>&1 < /dev/null & disown`. `adb shell cat /sys/...` também precisa de
  `MSYS_NO_PATHCONV=1`. PSS sempre em MiB (`TOTAL PSS` ÷ 1024; KB ÷ 1000 dá ~3% a mais); o PSS é alarme (450 MiB no OPPO sem anúncios), não bloqueio (D30). Na rodada `-irGpuLoad 32` a
  CPU principal inclui as 31 passadas extras: a folga de CPU da T21 se lê nas janelas 2–5 da mínima sem carga. O OPPO
  chegou a sair do USB depois de um build do Unity (não só o adb reiniciado): confira `adb devices` antes de medir.
- 2026-12-14 (IR.8c): no aparelho, o cartão "enquanto você estava fora" aparece após ~1 min fora e cobre a barra de
  abas: toque em OK antes de tocar nas abas por adb. Tela nova modal sobre o HUD: o teste de encaixe e o `StageShots`
  precisam de `StageShots.HideCovered`. O configure regrava `Resources/Worlds` e o
  `ProjectSettings/AndroidResolverDependencies.xml`: restaure com `git checkout --` antes do commit.
- 2026-12-15 (IR.10, D24): **o desempenho é aprovado na fazenda do Google, em 3 faixas** (`docs/gate-fazenda.md`; o OPPO fica para
  mão humana e o dia a dia). O gcloud já está instalado e logado neste PC (projeto `jungledegree-testes-1`, bucket
  `jungledegree-testes-1-devicerun`). Comando da rodada em `docs/gate-fazenda.md`; ela leva ~12 min e escreve a saída só no fim
  (python em segundo plano, sem buffer: espere o arquivo ter a linha `exit`). O roteiro da corrida **não pode usar `-irTrouble`**
  (deixa a fábrica enterrada e sem renda): use a última máquina do mundo sobre o terreno sendo limpo e as borboletas. Antes de uma
  rodada cheia, uma corrida curta de um aparelho só (`--seconds 120`, ~US$ 0,15) com captura mostra se o roteiro anda.
  Memória (D30, 2026-12-15): não ponha `pss_max_mb` em `--criteria`; registre o PSS de cada faixa e compare com a última rodada.
  Python editando arquivo do repositório: abra com `newline=''` (senão o CRLF do Windows reescreve o arquivo inteiro).
