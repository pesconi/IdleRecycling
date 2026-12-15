# Análise das 4 faixas geradas no Stable Audio (IR.16 fase B, 2026-12-15)

Originais (fora do repositório): `C:\temp\idlerecycling\audio-ia\` (4 WAV, 44,1 kHz estéreo 16 bits, 90 s, 15,9 MB cada).
Cópias de trabalho renomeadas em `copias\` (os originais não foram alterados). Scripts e números: scratchpad da sessão
(`analise.py`, `loop2.py`; Python 3 com numpy e scipy; sem ffmpeg nem codificador Vorbis na máquina).

| Arquivo | Pedido (mundo) | Duração | Volume integrado | Pico | Começo / fim |
|---|---|---|---|---|---|
| `lixao` | 96 BPM, marimba | 90 s | −14,0 LUFS | 0,0 dBFS | entra no volume; **fim em fade (−45 dB)** |
| `praia` | 88 BPM, ukulele | 90 s | −14,0 LUFS | 0,0 dBFS | entra baixo (−19 dB); fim em fade |
| `ferro-velho` | 100 BPM, vibrafone | 90 s | −14,0 LUFS | 0,0 dBFS | entra baixo (−23 dB); **termina em silêncio** |
| `inicio` | "Warm welcoming", 104 BPM pedido | 90 s | −14,0 LUFS | 0,0 dBFS | entra e termina em fade |

- Todas chegam normalizadas em −14 LUFS com pico em 0 dBFS (sem folga): no jogo elas entram **abaixo do teto** (ganho de
  volume ~ −4 a −8 dB) e a mixagem com os efeitos precisa ser conferida no aparelho.
- O arquivo **não repete sozinho** (começa e termina em fade): o laço tem de ser cortado no meio. Os 90 s não servem como laço.

## Melhor ponto de laço (busca por correlação do trecho antes e depois do corte; fino a 1 amostra; fusão de 30 ms)

| Mundo | Início | Fim | Duração do laço | Compassos de 4 tempos | Correlação |
|---|---|---|---|---|---|
| Lixão | 21,991 s | 51,991 s | **30,0 s** | 12 | **0,997** (emenda inaudível esperada) |
| Praia | 23,590 s | 67,227 s | 43,6 s | 16 | 0,923 (aceitável; confirmar de ouvido) |
| Ferro-velho | 3,600 s | 80,400 s | 76,8 s | 32 | 0,983 |
| Tela inicial | 5,748 s | 79,594 s | 73,8 s | 32 | 0,975 |

O tempo gerado bate com o pedido nos 4 (os cortes caem em compassos inteiros). Pedido de 104 BPM da tela inicial idem.
Sem novas gerações: o laço sai por **corte**, sem gastar créditos.

## Peso e memória (previsão [I]: sem codificador Vorbis aqui, não medido)

- Vorbis q0,45 estéreo ≈ 100–130 kbps [I]: Lixão ≈ 0,4 MB, Praia ≈ 0,6 MB, Ferro-velho ≈ 1,1 MB, Início ≈ 1,0 MB; total ≈ 3,1 MB
  (hoje as 4 músicas pesam 6,2 MB em WAV; o AAB comprimido tem tamanho [I] menor que isso). **O AAB não cresce.**
- Carregadas descomprimidas (PCM 16 bits estéreo): 5,3 + 7,7 + 13,6 + 13,0 ≈ **40 MB** se as quatro ficarem na memória. Regra para a
  fase C: **uma faixa carregada por vez** (ou *streaming* para as longas), mono se a escuta aceitar (metade), com a nova faixa carregada
  antes da troca. Previsão: +14 MB no pior mundo, a medir no OPPO (alarme de 450 MiB, D30) e na fazenda.
- **C2PA:** cada WAV traz um bloco `C2PA` de 17.966 bytes depois dos dados. Apenas registrado. A conversão para Vorbis o descarta
  como efeito da conversão; ver a condição da T49 antes de qualquer faixa entrar.

## Escuta cega

Página privada com 12 s por mundo (6 s do fim do laço + 6 s do começo: o ponto de volta fica aos 6 s), A e B sem rótulo, nova
contra a atual, volume igualado em −18 LUFS. A "atual" é uma aproximação: Lixão = DumpGroove; Praia = DumpGroove + BeachBed;
Ferro-velho = DumpGroove + ScrapBed; Tela inicial = ParkLoop (camadas somadas em volume igual, mono duplicado, laço de 20 s).
Os trechos são só para a escuta; nada entra em `Assets/`.

## Efeitos: candidatos do Kenney Impact Sounds (CC0; 2026-12-15, fase B)

Todos `.ogg` estéreo 44,1 kHz; duração lida do cabeçalho Ogg. O pacote tem 5 variações (`_000` a `_004`) de cada som. Escuta cega (nova contra atual, volume igualado na página): https://claude.ai/artifact/9hyN2WPgXjWUg5g3kw1Hvq

| Evento do jogo | Atual (WAV, s) | Candidato (`_000`) | Duração | Observação |
|---|---|---|---|---|
| Lixo cai num Bibopzi (`Bonk`) | 0,29 | `impactWood_medium_000` | 0,33 s | alternativas: `impactSoft_medium`, `impactPlank_medium` (0,78 s) |
| Toque recusado (`Refused`) | 0,20 | `impactTin_medium_000` | 0,16 s | alternativa: `impactGeneric_light` (0,14 s) |
| Desentupir, Lixão (`DigOut`) | 0,40 | `impactMining_000` | 0,94 s | longo; cortar no jogo se preciso |
| Desentupir, Ferro-velho (`HammerOut`) | 0,46 | `impactMetal_heavy_000` | 0,17 s | alternativas: `impactMetal_medium`, `impactPlate_heavy` (0,49 s) |
| Arremesso do Montão (`Throw`) | 1,35 | `impactPunch_heavy_000` | 0,65 s | alternativa: `impactSoft_heavy` (0,51 s) |
| Aviso da birra (`Tantrum`) | 3,20 | `impactBell_heavy_000` não; escolhido `impactPlate_heavy_000` | 0,49 s | o atual é longo (3,2 s); ver se um golpe curto serve |
| Desentupir, Praia (`ShakeDry`) | 0,45 | `impactWood_light` / `impactPlank_medium` | — | fora da escuta; sem candidato forte |

Fora do Impact (esperam Interface Sounds e Casino Audio): moeda (`Sold`), clique (`Click`), prêmio (`Reward`, `Fanfare`), compra (`Buy`), festa de camada e pintura (`Bloom`, `NewModel`, `NewHelper`). Máquinas contínuas (`ScrapRoll`, `Grumble`) não têm equivalente no Impact. Ogg já é Vorbis, então entra no Unity sem reencode; tamanho do trio de golpes: poucos KB cada (5–12 KB) [lido dos arquivos].

## Efeitos: candidatos do Interface Sounds e Casino Audio (CC0; 2026-12-15)

Escuta cega 2 (atual contra novo, 7 eventos): https://claude.ai/artifact/8PvDcy9UmzdxhC9aHWTz6R. Duração lida do cabeçalho Ogg; formato `.ogg` (Interface: mono ou estéreo, Casino: estéreo; 44,1 kHz).

| Evento (atual, s) | Candidato | Duração | Pacote |
|---|---|---|---|
| Moeda, fardo vendido (`Sold`, 0,20) | `chip-lay-1` | 0,17 s | Casino |
| Clique de interface (`Click`, 0,08) | `click_001` | 0,10 s | Interface |
| Compra (`Buy`, 0,29) | `confirmation_001` | 0,29 s | Interface |
| Prêmio (`Reward`, 0,53) | `confirmation_002` | 0,54 s | Interface |
| Peça nova, ajudante (`NewHelper`, 0,41) | `maximize_004` | 0,42 s | Interface |
| Peça nova, modelo (`NewModel`, 0,78) | `maximize_005` | 0,53 s | Interface |
| Camada ou pintura que floresce (`Bloom`, 0,43) | `chips-stack-3` | 0,37 s | Casino |

Alternativas: moeda `chips-collide-1..4` (0,22–0,26 s), `chip-lay-2/3`; clique `select_003..5` (0,38 s), `toggle_001` (0,14 s), `tick_004`; prêmio `confirmation_004` (0,49 s) ou `question_001`; recusa `error_001/002` (0,16 s), `error_008` (0,14 s). `click_002..005` têm 0,01 s (curtos demais). Sem equivalente: `Fanfare` (parque revelado, 1,53 s), os ruídos de máquina e as ondas. As três sinais curtos de interface podem ser trocados sem mexer na música.

## Efeitos do Kenney no jogo: corte e ganho de cada clipe (IR.16d, 2026-12-15)

Comando: `C:\temp\idlerecycling\ir16d\venv\Scripts\python Tools/audio/effects_pack.py Assets/IdleRecycling/Audio` (dados em
[`effects_kenney.json`](../Tools/audio/effects_kenney.json); venv só de construção, com `soundfile 0.13.1`, numpy e scipy). Alvo: o RMS que o
efeito sintetizado tinha **depois da normalização de pico da Unity** (era assim que tocava). Ganho = o que leva ao alvo, limitado pelo pico
(teto −1 dBFS, com limitador suave que deixa até +3 dB acima). Onde o alvo não se alcança, o volume do evento (`StageAudio`) sobe até 1,0.
Importação com a normalização **desligada** (`StageAudio.KeepLevel`), para o nível do arquivo valer.

| Clipe | Origem | Duração (origem → jogo) | Ganho aplicado / pedido (dB) | RMS no arquivo (alvo) dBFS | Volume antes → agora |
|---|---|---|---|---|---|
| `Bonk` | impactWood_medium_000 | 0,333 → 0,333 s | +3,0 / +4,8 | −20,3 (−17,8) | 0,75 → 1,0 |
| `Refused` | impactTin_medium_000 | 0,159 → 0,159 s | +3,0 / +13,3 | −18,7 (−7,6) | 0,6 → 1,0 |
| `DigOut` | impactMining_000 | 0,937 → 0,700 s (corte) | +3,1 / +3,4 | −16,4 (−15,9) | 0,8 → 0,85 |
| `HammerOut` | impactMetal_heavy_000 | 0,168 → 0,168 s | +2,9 / +7,1 | −18,5 (−13,4) | 0,8 → 1,0 |
| `Throw` | impactPunch_heavy_000 | 0,649 → 0,544 s | +3,0 / +5,4 | −14,6 (−11,8) | 0,8 → 1,0 |
| `Click` | click_001 | 0,100 → 0,100 s | +3,4 / +10,9 | −24,0 (−15,6) | 0,7 → 1,0 |
| `Buy` | confirmation_001 | 0,290 → 0,288 s | 0,0 / 0,0 | −11,3 (−11,3) | 0,8 → 0,8 |
| `NewHelper` | maximize_004 | 0,418 → 0,401 s | +2,9 / +5,5 | −12,3 (−9,5) | 0,85 → 1,0 |
| `NewModel` | maximize_005 | 0,526 → 0,522 s | +1,5 / +1,5 | −15,1 (−15,0) | 0,9 → 0,91 |
| `Bloom` | chips-stack-3 | 0,374 → 0,374 s | +3,2 / +19,4 | −26,5 (−10,1) | 0,8 → 1,0 |

Limite: sons de ataque curto e silêncio depois (`Refused`, `Click`, `Bloom`) têm pico alto e RMS baixo; igualar o RMS pediria ganho que
estoura o pico. Eles ficam abaixo do efeito antigo em energia média, apesar do pico igual; se soar baixo no ouvido, o ajuste é o ganho
em `effects_kenney.json` (mais limitador) ou trocar por outro candidato da escuta.
