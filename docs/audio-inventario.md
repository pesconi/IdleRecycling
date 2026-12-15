# Inventário do áudio atual (IR.16, fase A — 2026-12-15)

Ponto de partida da D29: tudo o que toca hoje no jogo, como foi feito, onde toca, volume e custo em memória e tamanho.
Fatos lidos no código e nos `.meta` em 2026-12-15 (commit `8a58258`); o que não foi medido está marcado **[I]**.

## Como é feito e tocado

- **Produção:** 100% síntese em código, sem amostras nem terceiros: [`Tools/audio/line_sounds.py`](../Tools/audio/line_sounds.py)
  sobre os blocos do kit (`studiokit/.../Tools~/audio/synth.py`, K.v4e), sementes fixas, saída repetível byte a byte
  (`py -3.13 -I Tools/audio/line_sounds.py Assets/IdleRecycling/Audio`). Instrumentos: ondas quadrada/serra/seno, ruído
  filtrado, "estalos de metal" sintéticos. É o som de console antigo que o usuário descreveu.
- **Formato dos arquivos:** WAV 16 bits mono 44,1 kHz (por exemplo `DumpGroove.wav` = 1.764.044 B = 20,0 s).
- **Importação na Unity** (`.meta`): Vorbis, qualidade 0,45, mono forçado, normalizar ligado, carga **CompressedInMemory**
  (fica comprimido na RAM e decodifica ao tocar), `preloadAudioData` ligado, 44,1 kHz.
- **Reprodução:** o `GameAudio` do kit (papéis fixos: moeda, clique, vitória…) mais os extras do jogo, via
  [`LineAudio.cs`](../Assets/IdleRecycling/Runtime/LineAudio.cs); ligação por
  [`StageAudio.cs`](../Assets/IdleRecycling/Editor/StageAudio.cs) (editor). Limite de 6 vozes simultâneas; volume de música 0,4;
  música e som silenciáveis separados em Configurações (IR.8c). A trilha só toca em jogo (`Playing`); no menu toca o parque.
- **Camada do mundo:** cada prefab de mundo carrega o próprio clipe de camada (`WorldSet.Layer`), então só o mundo mostrado
  fica em memória (T26). Toca em laço sobre o groove com volume 0,5.

## Música (4 faixas, todas em laço curto)

| Arquivo | Onde toca | O que é | Duração | WAV | Vol. |
|---|---|---|---|---|---|
| `DumpGroove.wav` | **Lixão**, em jogo (e base dos outros mundos) | groove de oficina, ré menor, 96 bpm, estalos de metal, baixo quadrado | 20,0 s | 1,76 MB | 0,4 (música) |
| `BeachBed.wav` | **Praia**, camada sobre o groove | mar em ondas longas, acordes longos e macios, gaivota; sem batida | 16 s, emenda cruzada | 1,41 MB | 0,5 (camada) |
| `ScrapBed.wav` | **Ferro-velho**, camada sobre o groove | vento na sucata, zumbido grave, batidas e correntes ao longe; sem batida | 16 s, emenda cruzada | 1,41 MB | 0,5 (camada) |
| `ParkLoop.wav` | **Menu / parque revelado** (depois da fanfarra) | parque, sol maior, 108 bpm | 17,8 s | 1,57 MB | 0,4 (música) |

Observações: (1) **os três mundos usam o mesmo groove**; só a camada muda, e sem batida. Não há música própria por mundo
(T28 deixou isso para depois do lançamento). (2) Laços de 16–20 s repetem dezenas de vezes por hora de jogo: é o ponto que o
usuário quer melhorar. (3) Ainda não há faixa para a tela inicial da IR.15 (hoje o menu toca o `ParkLoop`).

## Efeitos (22 clipes; os 10 do Kenney entraram na IR.16d, ver `licencas.md` e `audio-analise.md`)

| Arquivo | Quando toca (gatilho no código) | Vol. | WAV (B) |
|---|---|---|---|
| `Sold` | fardo vendido (papel Moeda, intervalo mínimo 0,12 s) | 0,55 | 17.682 |
| `Click` | todo toque de interface (papéis ButtonClick e ButtonBack) | 1,0 | 8.866 |
| `Buy` | melhoria comprada (também portão bom) | 0,8 | 25.420 |
| `Refused` | toque que o dinheiro não paga (portão ruim, perda) | 1,0 | 14.042 |
| `NewModel` | máquina troca de modelo | 0,91 | 46.050 |
| `NewHelper` | chega um Bibopzi ajudante | 1,0 | 35.420 |
| `Reward` | prêmio de anúncio ou achado (papel AdReward) | 0,85 | 46.462 |
| `Fanfare` | parque revelado (vitória) | 0,9 | 134.988 |
| `Bloom` | área que floresce (festa da área, IR.4b) | 1,0 | 33.006 |
| `Bonk` | lixo cai num Bibopzi (IR.4c) | 1,0 | 29.386 |
| `Grumble` | Montão (Lixão) perde o ânimo; também papel Derrota | 0,85 | 69.710 |
| `Tantrum` | aviso da birra do Montão (Lixão) | 0,85 | 282.284 |
| `Throw` | arremesso do Montão | 1,0 | 48.012 |
| `Tide` | aviso da birra do Marolão (Praia) | 0,85 | 282.284 |
| `Wave` | onda do Marolão quebra | 0,85 | 191.764 |
| `Gurgle` | Marolão perde o ânimo | 0,85 | 78.540 |
| `ScrapRumble` | aviso da birra do Ferrugão (Ferro-velho) | 0,85 | 282.284 |
| `ScrapRoll` | sucata rola e bate | 0,85 | 141.824 |
| `ScrapGrumble` | Ferrugão perde o ânimo | 0,85 | 79.630 |
| `DigOut` | "desentupir!" no Lixão (máquina solta) | 0,85 | 61.782 |
| `ShakeDry` | "desentupir!" na Praia | 0,8 | 39.732 |
| `HammerOut` | "desentupir!" no Ferro-velho | 1,0 | 14.832 |

`Buy`, `NewModel`, `NewHelper`, `Throw`, `Wave`, `ScrapRoll`, `DigOut`, `ShakeDry` e `HammerOut` também vibram o aparelho.

## Peso

- **Projeto:** 26 WAVs, 8,0 MB no total (música 6,2 MB; efeitos 1,8 MB), medido na pasta `Assets/IdleRecycling/Audio`.
- **No APK/AAB:** Vorbis q0,45 mono costuma ficar 5–10× menor que o WAV **[I, da medição do BlowsPerMinute; o AAB deste jogo ainda não
  existe]**. A conferir na fase B com um build real.
- **Efeitos do Kenney (IR.16d):** os 10 clipes somam 316.376 B de WAV (mono 44,1 kHz 16 bits; 0,30 MiB), contra 413.700 B dos sintetizados que trocaram: **−0,1 MiB** descomprimido. Com a música no pior caso (uma faixa por vez, 13,6 MB, T50), o áudio residente continua ~13,9 MB.
- **Memória (PSS):** sem anúncios, 416–444 MiB no OPPO (alarme 450, D30). O áudio atual cabe nesse número; qualquer faixa nova
  (maiores, por mundo, em estéreo) precisa **ser medida de novo**. Música por mundo só em *streaming* ou com 1 faixa carregada por vez.
- **Aprovações já dadas ao som atual:** IR.7 (som completo, OPPO PASS) e gate da fazenda IR.10 (A06, A36 5G, Pixel 9, PASS).
  Trocar a música obriga a repetir a medida no OPPO e, se o desempenho mudar, o gate da fazenda.

## O que a D29 pode trocar

1. **Música:** faixas novas feitas com ferramenta externa (teste em [`audio-teste-escuta.md`](audio-teste-escuta.md)), uma por mundo
   mais a da tela inicial, sem voz, em laço, no lugar de `DumpGroove`, camadas e `ParkLoop`.
2. **Efeitos:** só se o teste de escuta mostrar ganho; hoje nada diz que os 22 efeitos sintéticos sejam o problema principal.
   Alternativas gratuitas com licença lida estão em [`licencas.md`](licencas.md) (Kenney CC0 etc.).
3. **Ligações:** `LineAudio`/`StageAudio` já separam papéis e mundos; a troca de música por mundo pede só um clipe de música por
   prefab de mundo e a troca suave, sem `Instantiate`/`Destroy`.
