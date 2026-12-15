# Gate de desempenho na fazenda de celulares — como rodar neste jogo (IR.10, D24, T40)

Regra do estúdio: [`../../studiokit/docs/gate-fazenda.md`](../../studiokit/docs/gate-fazenda.md). Regra 3 do [`CLAUDE.md`](../CLAUDE.md).
Os três aparelhos vêm de `studiokit/com.jungledegree.studiokit/Tools~/devicerun/farm-devices.json` (hoje fraco Galaxy A06
`a06-35`, médio Galaxy A36 5G `a36xq-35`, forte Pixel 9 `tokay-35`).

## Critério deste jogo (igual nos três)

30 quadros por segundo (`--fps 30`), quadro p95 ≤ 33,3 ms, < 5% de quadros > 50 ms, sem alocação por quadro, o app não fecha
nem morre por falta de memória. CPU e GPU só registradas. **Memória (D30, 2026-12-15): alarme, não bloqueio** — o PSS
(`pss_max_mb`) é registrado em cada rodada, fora do `--criteria`, e pode variar por faixa pela qualidade adaptativa; referência
de alarme: o que a fazenda mediu na última rodada (IR.13: A06 408, A36 343, Pixel 9 431 MiB) e 450 MiB no OPPO sem anúncios. A qualidade adaptativa é livre para baixar. **Lido nos números (T41):** quadro p95
≤ 36 ms (o teto de 30 qps dá 33,3–33,4 ms e o painel de 57 Hz do A06 dá 35,1 ms por quadro de 2 vsyncs) e alocação em ≤ 1
quadro por segundo medido, nenhum quadro > 256 KiB (o padrão que o jogo já tinha no OPPO).

## Roteiro da corrida

60 s de aquecimento + 6 min medidos (`--seconds 420`, `--warmup 60`; cabe nos 10 min com 1 min para abrir o app). O jogador
casual joga sozinho, com a última máquina do mundo e festas de borboletas sobre o terreno sendo limpo (os piores momentos
que o build de desenvolvimento sabe encenar), sem tocar no save, sem anúncios e sem trocar de mundo.

## Comando (uma vez por máquina o APK de teste; o app é o de desenvolvimento)

```powershell
python C:\Projects\games\studiokit\com.jungledegree.studiokit\Tools~\devicerun\build_test_apk.py
```

Build de desenvolvimento do jogo (Unity 6000.6.7f1, Editor fechado, Unity Hub aberto, `-WindowStyle Hidden`):

```powershell
Start-Process -Wait -WindowStyle Hidden 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' -ArgumentList '-batchmode','-projectPath','C:\projects\games\IdleRecycling','-buildTarget','Android','-executeMethod','JungleDegree.IdleRecycling.Editor.ProjectSetup.BuildAndroidDevAndQuit','-idleRecyclingApk','C:\temp\idlerecycling\ir10\app-dev.apk','-logFile','C:\temp\idlerecycling\ir10\builddev.log'
```

A corrida (gcloud do usuário já logado; o projeto vem da configuração dele):

```powershell
python C:\Projects\games\studiokit\com.jungledegree.studiokit\Tools~\devicerun\devicerun.py run `
  --app C:\temp\idlerecycling\ir10\app-dev.apk --test C:\temp\devicerun\devicerun-test.apk `
  --package com.jungledegree.junktopark.dev --devices weak,medium,strong --fps 30 --warmup 60 --seconds 420 --shots 90+300 `
  --label ir10-r1 --out C:\temp\idlerecycling\ir10\farm-r1 `
  --criteria "frame_p95_ms<=36,over_50_pct<5,alloc_frames<=360,alloc_max_frame_bytes<=262144,crashed==0"
```

Reprovou em um aparelho: `--devices <faixa>` só nele, `--label ir10-r2`, depois `r3`; vale 2 de 3. No máximo 3 rodadas por
aparelho. Custo: ~US$ 1,25 por rodada completa dos 3 (preço de hoje; muda depois de 30/04/2027, a conferir).
