# Teste de escuta: música feita com ferramenta externa (IR.16 fase A, D29)

**Objetivo:** o usuário gera, **na conta dele e no plano Free (custo 0,00 €)**, algumas faixas no stableaudio.com para compararmos
às de hoje (síntese em código, som de anos 80). Nada disto entra no jogo antes da escuta cega, da licença registrada e do ok dele.
A sessão não cria conta, não entra na conta dele e não gasta nada. Há uma página privada no celular com os mesmos passos
(link no relato da entrega). Método vindo do BlowsPerMinute (só lido; nada copiado de lá).

## O que gerar

| Faixa | Arquivo | Clima | Instrumentos (diferentes por mundo) |
|---|---|---|---|
| Lixão | `lixao-1.wav`, `lixao-2.wav` | oficina bem-humorada, groove constante que não cansa | marimba, baixo acústico em pizzicato, percussão metálica abafada |
| Praia | `praia-1.wav`, `praia-2.wav` | brisa, calma, balanço leve | ukulele, steel drum suave, escovinha, pad aberto |
| Ferro-velho | `ferro-velho-1.wav`, `ferro-velho-2.wav` | teimoso mas simpático, um pouco mais seco | vibrafone, guitarra limpa em notas curtas, baixo elétrico seco, batidinhas de bigorna |
| Tela inicial (IR.15) | `inicio-1.wav`, `inicio-2.wav` | acolhedor, esperançoso, convida a jogar | violão, glockenspiel, palmas leves, pad quente |

Duas tentativas por faixa = 8 gerações. Pela medida do BlowsPerMinute (50 créditos por mês no Free; 4 créditos por minuto) 8 minutos
de áudio custam cerca de 32 créditos, sobrando uns 18 para o teste de efeitos abaixo. **Se a conta mostrar outros números, vale o da tela:
pare ao chegar em 5 créditos e me diga quantos restavam.**

## Prompts prontos (em inglês, que o modelo entende melhor)

Cole um por geração, sem trocar palavras. Tamanho: o máximo que o Free permitir (60 s no BlowsPerMinute). Sem letra, sem voz.
Nunca escreva nome de artista, música ou jogo no pedido.

1. **Lixão:** `Relaxing instrumental loop for a casual idle game, 96 BPM, warm marimba melody, soft acoustic pizzicato bass, light muted metallic percussion like a friendly workshop, steady gentle groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end`
2. **Praia:** `Relaxing instrumental loop for a casual idle game, 88 BPM, ukulele chords, soft steel drum melody, brushed percussion, airy pad like a calm sea breeze, steady gentle groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end`
3. **Ferro-velho:** `Relaxing instrumental loop for a casual idle game, 100 BPM, vibraphone melody, clean electric guitar short plucks, dry electric bass, tiny anvil taps as percussion, slightly stubborn but friendly mood, steady groove that never gets tiring, no vocals, no drum fills, seamless loop, constant energy from start to end`
4. **Tela inicial:** `Warm welcoming instrumental loop for a casual mobile game home screen, 104 BPM, acoustic guitar, glockenspiel, soft hand claps, warm pad, hopeful and cozy, steady gentle groove, no vocals, no drum fills, seamless loop, constant energy from start to end`

Se a faixa sair com final que acaba ou entrada que cresce, **gere de novo com o mesmo texto** (conta como uma das duas
tentativas). Não "arrume" o arquivo.

## Efeitos curtos (opcional, só se sobrar crédito)

Primeiro olhe se o Stable Audio da sua conta tem opção de efeito sonoro ou modelo "SFX" (a página oficial dele cita um modelo "Small SFX",
mas **eu não consegui ler a página do plano Free: não sei se o site oferece isso nele**). Se tiver, 1 geração de cada, curta
(o menor tamanho que a tela oferecer):

- `sfx-moeda-1.wav` — `Short bright coin pickup sound for a casual game, a single soft metallic ding, clean, no reverb tail`
- `sfx-clique-1.wav` — `Soft UI button tap sound, very short, rounded wooden click, clean`
- `sfx-impacto-1.wav` — `Heavy dull thud of a trash bag hitting the ground, short, with a small metal clank`
- `sfx-conserto-1.wav` — `Quick friendly repair sound, two wrench taps and a small satisfying click, short`
- `sfx-premio-1.wav` — `Short cheerful reward jingle, three rising soft notes on a marimba, clean`

Se o site não tiver essa opção, avise: seguimos com os efeitos de hoje ou com uma biblioteca gratuita de licença lida (`licencas.md`).

## Onde salvar e nomes

- Pasta: `C:\temp\idlerecycling\audio-ia\` (fora do repositório; não vai para o Git).
- **Não corte, não renomeie por dentro, não converta, não normalize.** O arquivo original fica intacto (a ferramenta grava nele uma
  marca de origem; ver `licencas.md`). Só salve com o nome da tabela.
- Salve também `plano-free.png`: captura da tela do plano da conta mostrando "Free" e a linha de licença comercial (se existir).
- Crie `origem.txt` com: data, plano (Free), o prompt exato de cada arquivo e quantos créditos restaram.

## Pergunta ao suporte do Stable Audio (recomendado antes de qualquer faixa entrar no jogo)

Texto sugerido, em inglês, para enviar do e-mail da própria conta (guarde a resposta; esta sessão não envia nada por você):

> Hello. I am an indie game developer using a Stable Audio account on the Free plan. The plan page says it includes a commercial
> license. I would like to use the generated music inside a paid-or-ad-supported mobile game (Android). To fit the game, I would trim,
> loop and convert the WAV files to Ogg Vorbis, which does not keep the embedded content credential (C2PA) data. Is this allowed
> by your Terms of Service, and is the Free plan license valid for commercial game use? I will also credit the music as
> AI-generated in the game. Thank you.

## O que acontece depois (você não precisa fazer mais nada agora)

1. Você salva os arquivos e avisa "faixas prontas" (pode ser só isso ao maestro).
2. A sessão (fase B) mede cada faixa (se fecha em laço sem emenda, volume, tamanho, memória no OPPO) e monta uma **página de escuta
   cega** (novo × atual, sem dizer qual é qual) para você escolher.
3. Você escolhe; se for sim, a fase C liga a música no jogo, mede de novo e passa o gate.

Gasto até aqui: **0,00 €** de 15,00 € ([`gasto-ia.md`](gasto-ia.md)).
