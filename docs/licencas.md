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

## Baloo 2 Medium e SemiBold (fonte de corpo, D36, IR.26)

- **Autorização:** o usuário mandou baixar a fonte em 2026-12-16 ("B e baixar fonte", D36). Gasto 0,00 €.
- **Origem:** repositório oficial do autor, `github.com/EkType/Baloo2`, release `1.640`
  (`https://github.com/EkType/Baloo2/releases/download/1.640/Baloo2_1.640.zip`, 8 509 706 bytes, SHA-256
  `1f810c51d46a826294d2b9974db0a981a20b06bb629af4aab2f9687e15fd77c1`). Do zip só entram dois arquivos, estáticos e
  sem alteração (nada foi executado nem instalado): `Devanagari/Baloo2-Medium.ttf` e `Devanagari/Baloo2-SemiBold.ttf`
  (a pasta do script Devanágari traz também o alfabeto latino, que é o que o jogo usa; o jogo só gera o atlas das letras
  latinas e acentos do português).
- **Licença:** SIL Open Font License 1.1, copyright 2019 Ek Type (www.ektype.in), do `OFL.txt` do branch `master` do
  mesmo repositório (SHA-256 `71553532f1a32adcd610d11a79535fae28c56df4e3e877c5ae3b585633e36efc`); o texto é o mesmo da
  `Baloo2-OFL.txt` da ExtraBold, só muda a linha do copyright. Sem Reserved Font Name. Os arquivos vão sem mudança, então
  a licença segue junto ([`Assets/IdleRecycling/Fonts/Baloo2-Body-OFL.txt`](../Assets/IdleRecycling/Fonts/Baloo2-Body-OFL.txt)).
- **Conferência (SHA-256):**
  - `Baloo2-Medium.ttf`: `9cedaced49115a8287750f81138898fa13ae9b66059a99a8fd7a9dc8b48ac1ce` (664 080 bytes)
  - `Baloo2-SemiBold.ttf`: `d12984e4dddf94b94cd39167d79a49cb9a0e19a207666c752562cb482e6c55a3` (665 788 bytes)
- **No jogo:** atlas estáticos `Baloo2-Medium SDF.asset` e `Baloo2-SemiBold SDF.asset` (mesmo `SdfFontFactory` da ExtraBold),
  nada rasterizado em tempo de execução.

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
- Músicas: as quatro que o jogo tinha por síntese (`DumpGroove`, `ParkLoop`, `BeachBed`, `ScrapBed`) saíram na IR.16c, trocadas
  pelas faixas do Stable Audio abaixo; `line_sounds.py` escreve só os efeitos.

## Ferramentas externas de áudio (D29, IR.16 fase A) — leitura de 2026-12-15

**Estado: nenhum arquivo externo entrou no jogo.** A regra 5 do `CLAUDE.md` passou a permitir ferramenta externa com teto de 15,00 €
([`gasto-ia.md`](gasto-ia.md)) e licença lida na fonte. As linhas abaixo são o que as páginas oficiais diziam em 2026-12-15 (leitura
automática das páginas; citações curtas). Antes de qualquer faixa entrar, a linha do arquivo vai aqui com o plano, a data e a prova.

### Stable Audio (Stability AI), música em laço

- **Termos de Serviço** (`stability.ai/terms-of-service`, "Effective: September 30, 2026"): §4(a) "you own the Output (to the extent
  permitted by applicable law)", sujeito ao cumprimento dos Termos; as mesmas saídas podem sair parecidas para outras pessoas. Sem exigência
  de crédito nem limite de faturamento nos Termos. §3(b)(9) proíbe "represent or imply" que uma saída foi feita por humano. §3(b)(10)
  proíbe "knowingly remove, obscure, disable, or circumvent" marca d'água, credencial de conteúdo ou informação de procedência, "except
  as expressly permitted by Stability, the applicable documentation, or applicable law". Os Termos não falam de cortar, repetir nem converter
  o áudio gerado. §4(c): a Stability pode usar o conteúdo para melhorar o serviço, com opção de recusar.
- **Licença Comunitária** (`stability.ai/community-license-agreement`, "Last Updated: July 5, 2024") e `stability.ai/license`: grátis para quem
  fatura **menos de US$ 1 milhão por ano**; "You own any outputs"; "Powered by Stability AI" só quando se distribui os *modelos*. É a licença
  dos **pesos abertos** (rodar o modelo em casa); **não** é o contrato do plano do site. A página lista "Stable Audio 3.0" e "Small & Small SFX"
  (pesos abertos, otimizado para celular).
- **stableaudio.com (plano Free):** as páginas `/pricing` e `/terms` não trouxeram texto legível para a leitura automática (só o título);
  `/plans`, `/faq` e `/terms-of-use` deram 404. **Não li, portanto, na fonte, que o plano Free tem licença comercial.** A única evidência é a
  captura de tela do usuário no BlowsPerMinute ("Commercial license" e "Unlimited downloads" no Free; 50 créditos por mês, 4 por minuto de
  mix), que a sessão não viu. **Condição para entrar no jogo:** captura da página do plano feita pelo usuário (`plano-free.png`) e/ou a
  resposta do suporte (texto sugerido em [`audio-teste-escuta.md`](audio-teste-escuta.md)), arquivadas e citadas aqui.
- **Credencial de conteúdo (C2PA):** os Termos não usam a sigla, mas o §3(b)(10) a cobre. No BlowsPerMinute cada WAV gerado traz um bloco
  `C2PA` de 17.966 B (medido lá). Cortar, repetir e converter para Ogg Vorbis na Unity produz um arquivo **sem** o bloco; a Unity não o copia **[I]**.
  Caminho adotado (T49): guardar os originais intactos fora do repositório; perguntar ao suporte (a pergunta já cobre "converter e perder
  a credencial"); só usar no jogo se a resposta ou o texto oficial permitir; creditar "música gerada por IA" nos créditos do jogo; nunca
  dizer que é feita à mão. Se não houver permissão, a alternativa é rodar o modelo de pesos abertos localmente, o que pede outra leitura de licença.

### Efeitos sonoros curtos: alternativas lidas (nada baixado)

- **Kenney** (`kenney.nl/support`): "all game assets on the asset pages are public domain licensed (CC0)"; "Attribution is not required".
  Pacotes de áudio lidos: *Impact Sounds* (130 arquivos, CC0, 2019), *Interface Sounds* (100, CC0, 2020), *UI Audio* (50, CC0, 2012); outros
  (*Music Jingles*, *Digital Audio*, *RPG Audio*, *Casino Audio*, *Sci-fi Sounds*) listados, licença de cada um ainda não lida.
  Melhor encaixe (grátis, sem crédito). A conferir ao baixar: o arquivo de licença dentro de cada pacote e se os sons servem.
- **Sonniss GameAudioGDC** (`sonniss.com/gameaudiogdc`): grátis, "royalty free and commercially usable", "No attribution is required";
  pode ir "as part of your finished game, film, app", mas **não** revendido como efeitos sonoros avulsos; treino de IA proibido. O pacote
  de 2026 tem página própria, não lida.
- **Freesound** (`freesound.org/help/faq/`): licença por som. Só **CC0** serve sem crédito; CC BY exige crédito do autor; CC BY-NC não vale
  para jogo com anúncios. Cada som usado tem a própria linha aqui.
- **Pixabay** (`pixabay.com/service/terms`, atualizado em 2026-10-20): sem crédito, mas "cannot sell or distribute Content ... on a
  Standalone basis"; os Termos não dizem se arquivo dentro do app conta. **Não usar** sem resposta por escrito.
- **OpenGameArt:** página retornou 403; não lida; não usar.
- **ElevenLabs, efeitos** (`elevenlabs.io/sound-effects` e `/pricing`): plano Free só uso pessoal; uso comercial só em plano pago
  (Starter US$ 6 por mês, US$ 1 no primeiro mês; 30 mil créditos; efeito = 200 créditos por geração ou 40 por segundo). As duas páginas
  divergem na contagem (150 gerações no Starter na primeira) e os Termos de uso não foram lidos. O estúdio proíbe música da ElevenLabs em
  jogo até confirmação escrita ([`ferramentas-de-ia.md`](../../studiokit/docs/ferramentas-de-ia.md) seção 5). Mês de plano entra inteiro no
  teto. Só se o teste mostrar que os efeitos de hoje são o problema e as alternativas CC0 não servirem.

## Áudio externo: segunda leitura (IR.16 fase B, 2026-12-15)

- **Stable Audio, documentação oficial** (`docs.stability.ai/stable-audio.md`): "You own your outputs, and can distribute and
  commercialize them freely". A mesma documentação trata efeito sonoro como uma **etiqueta no pedido** ("TrackType: SFX"), não como
  um menu separado; modelos "Small SFX" existem. Custo em créditos do app web e duração mínima: **não achados** (os 8 créditos citados
  são da API). As páginas do app (stableaudio.com e /pricing) continuam ilegíveis, então a cobertura do **plano Free para uso comercial
  segue por confirmar** (captura do plano e resposta do suporte, T49). Nada novo entrou no jogo.
- **Kenney** (`kenney.nl/support`, lida em 2026-12-15): "all game assets on the asset pages are public domain licensed (CC0). You're
  free to use them, even in commercial projects"; atribuição não é exigida. As páginas dos pacotes mostram o selo CC0. Pacotes: Impact
  Sounds (130 arquivos), Interface Sounds (100), UI Audio (50), Digital Audio (60), Casino Audio (50, fichas e cartas), Sci-fi Sounds (70,
  motores), RPG Audio (50). Formato e tamanho de cada pacote só aparecem no download (ainda não baixado: depende de confirmação do usuário).
  Registrar o pacote exato e a data no momento de qualquer arquivo entrar.

### Kenney: tentativa de download (2026-12-15)
O usuário autorizou baixar Impact Sounds, Interface Sounds e Casino Audio (CC0) para fora do repositório. O site da Kenney entrega o link assinado pelo próprio botão, mas recusa o download por script (HTTP 403) e a navegação do painel foi negada; nada foi baixado e nenhuma restrição foi contornada. Os arquivos só entram depois de o usuário baixar os zips, de ler o `License.txt` de cada pacote e de registrar aqui pacote, data e arquivos usados.

### Stability: resposta do suporte sobre a C2PA (2026-12-15)
Fonte: e-mail do suporte da Stability (Joshua Lopez, stability.ai), 2026-12-15, 19:58, visto em captura pelo usuário. Citação: "Our terms of service prohibit intentional removal of the C2PA watermark. Editing your audio does not constitute intentional removal." Conclusão: cortar e converter para Vorbis é permitido; remover o bloco de propósito não. A resposta não cobre uso comercial no plano Free: segue por confirmar.

### Stable Audio (Free): uso comercial confirmado pelo usuário (2026-12-15)
Palavras do usuário: "Uso comercial já estava confirmado, não se preocupe com isso." Confirmado pelo usuário em 2026-12-15 para todos os jogos; a fonte original não foi vista pelo maestro nem por esta sessão. Regra do estúdio: `studiokit/docs/ferramentas-de-ia.md`. **Prova a anexar pelo usuário (captura do plano ou e-mail):** ________ (arquivo/data).

### Kenney Impact Sounds 1.0 (lido em 2026-12-15)
Pacote "Impact Sounds (1.0)", criado e distribuído por Kenney (www.kenney.nl), criação 19-12-2019; baixado pelo usuário em kenney.nl/assets/impact-sounds; extraído em `C:\temp\idlerecycling\sfx-kenney\impact-sounds\` (fora do repositório; 130 arquivos `.ogg` estéreo 44,1 kHz em `Audio\`). `License.txt` lido: **Creative Commons Zero (CC0)**, "free to use in personal, educational and commercial projects"; dar crédito à Kenney "is not mandatory". Nenhum arquivo entrou no jogo ainda; ao entrar, registrar aqui o nome do arquivo e a data. Interface Sounds e Casino Audio: ainda não baixados.

### Kenney Interface Sounds 1.0 e Casino Audio 1.1 (lidos em 2026-12-15)
- **Interface Sounds (1.0)**, Kenney (www.kenney.nl), criação 11-02-2020; `License.txt` lido: **CC0** (creativecommons.org/publicdomain/zero/1.0/). 100 `.ogg` em `C:\temp\idlerecycling\sfx-kenney\interface-sounds\Audio\` (fora do repositório).
- **Casino Audio (1.1)**, Kenney Vleugels (Kenney.nl); `License.txt` lido: **CC0**, "You may use these assets in personal and commercial projects". 55 `.ogg` (inclui `Preview.ogg`) em `C:\temp\idlerecycling\sfx-kenney\casino-audio\Audio\`.
- Baixados pelo usuário em kenney.nl e extraídos pela sessão do maestro; zips em `C:\temp\idlerecycling\audio-ia\kenney_*.zip`. Nenhum arquivo entrou no jogo; ao entrar, registrar aqui nome do arquivo e data.

## Músicas do jogo (Stable Audio, plano Free; IR.16 fase C, 2026-12-15)

Quatro faixas geradas pelo próprio usuário no Stable Audio (Stability AI), escolhidas por ele em escuta às cegas contra as
sintetizadas (D31). **Feitas por IA; o jogo não as apresenta como feitas à mão** (a tela de ajustes diz "música gerada por
IA (Stable Audio)", em pt e en). Regra do estúdio: [`ferramentas-de-ia.md`](../../studiokit/docs/ferramentas-de-ia.md), seção 7.
Uso comercial: confirmado pelo usuário em 2026-12-15 (ver acima; a prova ainda é dele anexar). Os originais (90 s, estéreo,
44,1 kHz) ficam fora do repositório, em `C:\temp\idlerecycling\audio-ia\` e `...\copias\`.

**C2PA:** cada original traz o bloco C2PA depois dos dados de áudio. O suporte da Stability (2026-12-15) disse que editar não é
remoção intencional; os arquivos do jogo são WAV novos, escritos só com as amostras de áudio, e a Unity os converte para Vorbis
no import. Nada aqui procura, copia ou apaga o bloco de propósito, e ninguém deve fazê-lo.

**Como saem:** [`Tools/audio/music_pack.py`](../Tools/audio/music_pack.py) com os pontos de [`music_tracks.json`](../Tools/audio/music_tracks.json)
(`py -3.13 -I Tools/audio/music_pack.py Assets/IdleRecycling/Audio`): corta o laço nos pontos de [`audio-analise.md`](audio-analise.md),
funde a emenda em 30 ms (potência igual), mistura para mono, ajusta o nível (alvo −19 LUFS integrados, teto de pico −3 dBFS, medido por
[`loudness.py`](../Tools/audio/loudness.py), BS.1770) e grava WAV de 16 bits a 44,1 kHz; mesmos bytes em duas rodadas.

| Arquivo | Onde toca | Original (prompt, 2026-12-15) | Laço |
|---|---|---|---|
| `MusicDump.wav` | Lixão | "Relaxing instrumental loop for a casual idle game, 96 BPM, warm marimba melody, soft acoustic pizzicato bass, light muted metallic percussion like a friendly workshop, steady gentle groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end" | 21,991–51,991 s do original: 30,0 s |
| `MusicBeach.wav` | Praia | "Relaxing instrumental loop for a casual idle game, 88 BPM, ukulele chords, soft steel drum melody, brushed percussion, airy pad like a calm sea breeze, steady gentle groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end" | 23,590–67,227 s: 43,6 s (r=0,92; salto da emenda 0,002 em escala 1, sem estalo medido) |
| `MusicScrap.wav` | Ferro-velho | "Relaxing instrumental loop for a casual idle game, 100 BPM, vibraphone melody, clean electric guitar short plucks, dry electric bass, tiny anvil taps as percussion, slightly stubborn but friendly mood, steady groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end" | 3,600–80,400 s: 76,8 s |
| `MusicHome.wav` | painel inicial e cartão do parque | "Warm welcoming instrumental loop for a casual mobile game home screen, 104 BPM, acoustic guitar, glockenspiel, soft hand claps, warm pad, hopeful and cozy, steady gentle groove, no vocals, no drum fills, seamless loop, constant energy from start to end" | 5,748–79,594 s: 73,8 s |

Gasto: 0,00 € (plano Free; ver [`gasto-ia.md`](gasto-ia.md)).

## Efeitos do jogo vindos da Kenney (CC0; IR.16d, 2026-12-15)

Dez efeitos escolhidos pelo usuário em escuta às cegas (D32, D33) entraram no jogo, **no lugar** dos sintetizados de mesmo nome.
Fontes: os três pacotes acima (CC0, `License.txt` lido; crédito não obrigatório). Cada arquivo é decodificado, cortado (silêncio do
início e do fim, fade de 6 ms), mixado em mono e nivelado por [`Tools/audio/effects_pack.py`](../Tools/audio/effects_pack.py) a partir de
[`Tools/audio/effects_kenney.json`](../Tools/audio/effects_kenney.json) (determinístico), e gravado em WAV 16 bits 44,1 kHz com o nome do
efeito (o validador do kit exige WAV). Dependência de construção, fora do jogo: `soundfile 0.13.1` num venv em `C:\temp\idlerecycling\ir16d\venv`.

| Arquivo no jogo | Pacote (versão) | Arquivo de origem | Data |
|---|---|---|---|
| `Bonk.wav` | Impact Sounds 1.0 | `impactWood_medium_000.ogg` | 2026-12-15 |
| `Refused.wav` | Impact Sounds 1.0 | `impactTin_medium_000.ogg` | 2026-12-15 |
| `DigOut.wav` | Impact Sounds 1.0 | `impactMining_000.ogg` | 2026-12-15 |
| `HammerOut.wav` | Impact Sounds 1.0 | `impactMetal_heavy_000.ogg` | 2026-12-15 |
| `Throw.wav` | Impact Sounds 1.0 | `impactPunch_heavy_000.ogg` | 2026-12-15 |
| `Click.wav` | Interface Sounds 1.0 | `click_001.ogg` | 2026-12-15 |
| `Buy.wav` | Interface Sounds 1.0 | `confirmation_001.ogg` | 2026-12-15 |
| `NewHelper.wav` | Interface Sounds 1.0 | `maximize_004.ogg` | 2026-12-15 |
| `NewModel.wav` | Interface Sounds 1.0 | `maximize_005.ogg` | 2026-12-15 |
| `Bloom.wav` | Casino Audio 1.1 | `chips-stack-3.ogg` | 2026-12-15 |

Os demais efeitos (`Sold`, `Grumble`, `Fanfare`, `Tantrum`, `Tide`, `Wave`, `Gurgle`, `Scrap*`, `ShakeDry`, `Reward`) continuam feitos aqui
(seção "Sons do jogo"); nessa seção, as dez linhas acima passam a valer só para o nome do arquivo, cuja origem agora é esta.

## IR.25 (2026-12-16): prova de estilo A/B do menu

Nenhum arquivo externo entrou. As placas, ícones, brilhos e sombras da prova são pintados por código (`Assets/IdleRecycling/Editor/StyleProof*.cs`, só Editor, fora do aplicativo) e a tipografia é a Baloo 2 ExtraBold já registrada acima (OFL). Fonte de corpo proposta para a IR.26: Baloo 2 Medium/SemiBold, mesma família e licença; só entra depois do ok do usuário para baixar o arquivo e do registro da fonte aqui.
