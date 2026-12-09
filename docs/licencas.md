# Licenças de terceiros

Registro do que entra no jogo e não foi feito aqui. Cada item diz de onde veio, em que versão fixa, como conferir os
bytes e o que a licença pede. Nada entra sem linha aqui (regra 5 do `CLAUDE.md`).

## Baloo 2 ExtraBold (fonte da interface, D1, IR.3)

- **Origem:** repositório oficial do Google Fonts, `github.com/google/fonts`, pasta `ofl/baloo2`, commit fixo
  `c13390277dfb1fcc7415d84ef7ef9cfc1e52f8c1`. Copyright 2019 The Baloo 2 Project Authors (github.com/EkType/Baloo2).
- **Licença:** SIL Open Font License 1.1, texto em
  [`Assets/IdleRecycling/Fonts/Baloo2-OFL.txt`](../Assets/IdleRecycling/Fonts/Baloo2-OFL.txt) (junto da fonte, como a
  OFL pede). A fonte não tem Reserved Font Name: a versão derivada pode manter o nome.
- **O que fizemos com ela:** a fonte oficial é variável (`Baloo2[wght].ttf`, peso 400–800). O script
  [`Tools/fonts/baloo2_extrabold.py`](../Tools/fonts/baloo2_extrabold.py) confere o SHA-256 dos arquivos baixados,
  fixa o eixo de peso em 800 com o instanciador do fontTools 4.59 e grava a fonte estática com datas fixas. Duas
  execuções dão os mesmos bytes (conferido em 2026-12-06:
  `py -3 -I Tools/fonts/baloo2_extrabold.py C:\temp\idlerecycling\font-src Assets/IdleRecycling/Fonts`, duas vezes).
- **Conferência (SHA-256):**
  - `Baloo2[wght].ttf` baixado: `d47a6852548059b1db49a1319d06d499d546c3fa2237cf9eee9c43c8abb025c2`
  - `OFL.txt` baixado e `Baloo2-OFL.txt`: `ad09b05dc8bc678c9daf7c4c5f7ef1f55e5726127f4330b2e98e40b9dffcb860`
  - `Baloo2-ExtraBold.ttf` gerado: `dc26f2d042fb950d826bb786242fbcb72d59ba8686a0ce88e5c11d866f6e3402`
  - A configuração (`StageFonts.Problems`) e o teste EditMode `FontAndLicenceAreTheRegisteredFiles` conferem os dois
    hashes do projeto.
- **No jogo:** o `SdfFontFactory` do kit gera um atlas estático (`Baloo2-ExtraBold SDF.asset`) com ASCII e os acentos
  do português. Nada é rasterizado em tempo de execução.

## TextMesh Pro Essential Resources (IR.3)

- **Origem:** pacote `com.unity.ugui` 2.6.0 da Unity (`Package Resources/TMP Essential Resources.unitypackage`),
  escrito em `Assets/TextMesh Pro/` pela configuração (`AndroidSetup.EnsureTmpEssentials`, só quando falta) e
  versionado.
- **Licença:** Unity Companion License, a mesma do pacote: uso livre em projetos feitos com o Unity.
- **Fonte incluída:** `LiberationSans.ttf` (reserva padrão do TMP), sob a SIL OFL 1.1, texto em
  `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`. O jogo escreve com a Baloo 2.

## Google Mobile Ads SDK e External Dependency Manager (IR.3)

- **Origem:** `com.google.ads.mobile` 11.6.0 e `com.unity.external-dependency-manager` 2.1.0, versões fixas no
  `Packages/packages-lock.json`, trazidos pelo kit. As bibliotecas Android (play-services-ads 25.5.0, UMP 4.0.0 e as
  androidx que o SDK pede) são resolvidas pelo Gradle no build e escritas por nome no
  `Assets/Plugins/Android/mainTemplate.gradle`; nenhuma biblioteca é versionada.
- **Licença:** plugin Unity do SDK sob Apache 2.0 (`LICENSE.md` do pacote); EDM sob a Unity Companion License (o
  `LICENSE.md` dele); o SDK Android segue os termos do Google Mobile Ads, que o usuário
  aceita no AdMob na entrega de anúncios. Nada foi aceito nem enviado ao AdMob.
- **App ID:** só o ID **público de exemplo** do Google para Android (`ca-app-pub-3940256099942544~3347511713`,
  developers.google.com/admob/android/test-ads), conferido pelo teste `TheAdsSdkCarriesGooglesSampleAppIdOnly`. O ID
  real é do usuário e entra só na entrega de anúncios.

## Sons do jogo (feitos aqui, IR.4 e IR.4c)

Não são de terceiros: saem do script do jogo [`Tools/audio/line_sounds.py`](../Tools/audio/line_sounds.py), por síntese
sobre os blocos do kit (`studiokit/com.jungledegree.studiokit/Tools~/audio/synth.py`, K.v4e): só matemática, sem
amostras, sem áudio de terceiros, sem serviço de fora, sementes fixas. Duas execuções dão os mesmos bytes (conferido em
2026-12-06: `py -3.13 -I Tools/audio/line_sounds.py Assets/IdleRecycling/Audio` e de novo numa pasta à parte,
`cmp` igual). Licença: do estúdio. Arquivos em `Assets/IdleRecycling/Audio/`:

- Efeitos: `Sold.wav` (fardo vendido), `Click.wav` (toque), `Buy.wav` (melhoria comprada), `NewModel.wav` (máquina
  troca de modelo), `NewHelper.wav` (chega um Bibopzi), `Grumble.wav` (o Montão perde o ânimo), `Refused.wav` (toque
  que o dinheiro não paga), `Fanfare.wav` (o parque é revelado); da IR.4c (birra do Montão, D4): `Tantrum.wav` (o
  aviso da birra), `Throw.wav` (o arremesso), `Bonk.wav` (lixo cai num Bibopzi). Os da IR.4c conferidos do mesmo jeito
  em 2026-12-06 (os oito anteriores e as músicas saíram com os mesmos bytes).
  Da IR.4b (festa da área, D11): `Bloom.wav` (farfalhar de folhas e duas notas suaves subindo uma quinta, sem sino);
  gerado em 2026-12-07, os outros saíram com os mesmos bytes.
  Da IR.5b (Praia, D18): `Tide.wav` (o Marolão puxa a maré: ressaca funda, bolhas e o rosnado molhado), `Wave.wav` (a
  onda vem e quebra: arrancada, estouro da arrebentação e a espuma voltando) e `Gurgle.wav` (o Marolão perde o ânimo,
  rosnado borbulhante e um respingo); gerados em 2026-12-09, os anteriores saíram com os mesmos bytes (`cmp` igual).
  Da IR.5c (Ferro-velho, D18): `ScrapRumble.wav` (o Ferrugão arma a birra: ronco metálico subindo, sucata se mexendo,
  correntes), `ScrapRoll.wav` (a sucata rola e bate: rolar pesado acelerando até o estouro) e `ScrapGrumble.wav` (o
  Ferrugão perde o ânimo: dobradiça enferrujada rangendo sobre um rosnado, uma lata que assenta); gerados em
  2026-12-09, os anteriores saíram com os mesmos bytes (md5 igual em duas rodadas).
  Da IR.7: o "desentupir!" com a voz de cada mundo — `DigOut.wav` (Lixão: duas pazadas no lixo e o estalo da máquina
  solta), `ShakeDry.wav` (Praia: a máquina sacode a água, gotas espirrando), `HammerOut.wav` (Ferro-velho: três
  marteladas na chapa e o painel voltando) — e `Reward.wav` (prêmio de anúncio ou achado: arpejo maior em notas
  quadradas sobre um sopro, sem sino); gerados em 2026-12-09, os 22 anteriores saíram com os mesmos bytes (md5 igual).
- Músicas: `DumpGroove.wav` (groove de oficina no lixão, ré menor, 96 bpm) e `ParkLoop.wav` (parque, sol maior,
  108 bpm), em laço sem emenda. Da IR.5b: `BeachBed.wav` (camada da Praia sobre o groove: o mar respirando em ondas
  longas, os acordes de ré menor do groove longos e macios, sem batida, e de vez em quando uma gaivota; 16 s em laço com
  emenda cruzada). Da IR.5c: `ScrapBed.wav` (camada do Ferro-velho: vento na sucata, um zumbido grave em ré e lá, batidas
  e correntes ao longe, sem batida; 16 s em laço com emenda cruzada).
