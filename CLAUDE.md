# IdleRecycling — regras do repositório

Jogo mobile da Jungle Degree: idle incremental de reciclagem em tela vertical, uma linha só (funil → esteira →
triturador → prensa → fardo vendido) que limpa o terreno até ele virar parque (P2). Nome provisório interno
"IdleRecycling"; o nome da loja é a decisão D2. Unity 6000.6.7f1, URP, Android, retrato, sobre o pacote
`com.jungledegree.studiokit` (`C:\projects\games\studiokit`, lido pela pasta ao lado). Leia o Painel de
[`docs/plano-de-entregas.md`](docs/plano-de-entregas.md) antes de trabalhar. Decisões em
[`docs/decisoes.md`](docs/decisoes.md); economia em [`docs/economia.md`](docs/economia.md); perfil de sessão do maestro
em [`.claude/sessao.md`](.claude/sessao.md). O guia do estúdio para jogo novo manda na ordem das entregas:
[`studiokit/docs/jogo-novo.md`](../studiokit/docs/jogo-novo.md).

## Regras do estúdio (inegociáveis)

1. **Sem segredos no repositório:** nada de keystores, `signing.properties`, senhas, tokens, chaves, contas de
   serviço nem IDs reais de AdMob/Play. Nunca ler, imprimir nem versionar esses arquivos.
2. **Nunca enviar nada ao Play Console nem ao AdMob**, nem clicar/aceitar termos neles. Isso é sempre do usuário.
3. **Desempenho é aprovado na fazenda de celulares do Google, em 3 faixas (fraco, médio e forte)** — D24 do usuário,
   2026-12-15, que substitui o gate 3× no OPPO ([`studiokit/docs/gate-fazenda.md`](../studiokit/docs/gate-fazenda.md); os modelos
   são **dado** em `studiokit/.../Tools~/devicerun/farm-devices.json`: hoje A06 `a06-35`, A36 5G `a36xq-35`, Pixel 9 `tokay-35`).
   Uma rodada por aparelho; reprovou = mais duas e vale 2 de 3; só nos marcos (antes da loja, e quando o plano pedir);
   corrida de no máximo 10 min; a loja só avança depois de passar nos 3. **Critério deste jogo**, igual nos 3: 30 quadros
   por segundo, quadro p95 ≤ 33,3 ms, < 5% de quadros > 50 ms, sem alocação por quadro, o app não fecha nem morre por falta de
   memória; CPU e GPU só registradas (os limites de ms abaixo são do OPPO); a qualidade adaptativa é livre para baixar.
   **Memória é alarme, não limite fixo (D30, 2026-12-15, regra do estúdio para os jogos mobile):** o PSS é medido e
   registrado em cada rodada e o jogo é aprovado pela fazenda nos 3 aparelhos; o uso de memória pode variar por faixa de
   aparelho pela qualidade adaptativa. Referências de alarme: 450 MiB no OPPO sem anúncios; por faixa, o que a fazenda mediu
   na última rodada (IR.13: A06 408, A36 343, Pixel 9 431 MiB). Passou da referência: investigar e registrar, sem bloquear.
   O build da fazenda é o de desenvolvimento (a alocação só se mede nele), cujo PSS difere do de release e sem anúncios: o PSS
   do build final com os anúncios reais continua medido no OPPO (T38; celular fraco pode matar o app por memória só com o SDK
   de anúncios, então o fraco é conferido com ele antes da loja). Roteiro e comando em [`docs/gate-fazenda.md`](docs/gate-fazenda.md). Compilar ou rodar no
   Editor não aprova desempenho. Arte bonita que não passa no gate não entra.
   **O OPPO CPH2791 (D16)** fica para o que precisa de mão humana e para as medidas do dia a dia, com estes números como
   alarme (é compartilhado com outros jogos: só instalar e remover o nosso app): CPU principal p95 ≤ 11 ms, GPU p95 ≤ 11 ms
   na qualidade mínima, PSS 450 MiB sem anúncios (alarme, D30).
   **Qualidade adaptativa (D8, 2026-12-07):** a qualidade se ajusta a cada celular. No OPPO, em qualidade máxima, GPU p95 ≤ 22 ms
   (confirmada por 30 min seguidos jogando sem aquecer, dispensados em 2026-12-08); na mínima, GPU p95 ≤ 11 ms, com a folga de
   celular fraco medida por carga simulada (T21 em [`docs/decisoes.md`](docs/decisoes.md)). Os degraus baixam primeiro a
   resolução da cena (piso 70%) e depois sombras e contornos; o MSAA nunca é desligado e o HUD fica sempre na resolução cheia.
4. **Padrão de arte do estúdio desde a primeira versão** ([`padrao-de-arte.md`](../studiokit/docs/padrao-de-arte.md)):
   nada da lista "low-cost" em nada mostrado ao usuário. Protótipo de formas simples só existe dentro de uma sessão,
   para medir; **nunca é mostrado nem entregue**. Antes de mostrar, conferir as capturas contra a lista.
5. **Ferramentas externas (IA ou bibliotecas) para arte e som são permitidas, com teto e licença (D29, 2026-12-15; regra do
   estúdio [`ferramentas-de-ia.md`](../studiokit/docs/ferramentas-de-ia.md)):** o **teto é de 15 euros no total do jogo**
   (não por uso), registrado em [`docs/gasto-ia.md`](docs/gasto-ia.md), uma linha por uso; **estimar antes de cada chamada paga**;
   passou de 70% (10,50 €): avisar no mesmo relato; chamada que passaria de 100%: parar e pedir o ok; **só o usuário sobe o
   teto**. **A licença é lida na fonte e registrada em [`docs/licencas.md`](docs/licencas.md) antes de qualquer arquivo entrar**
   no jogo; nenhuma chave, conta ou `.env` no repositório; nada copiado de obra existente (sem nome de artista, música ou
   personagem nos pedidos); o que é gerado por IA não se apresenta como feito à mão. O que já sai de código do estúdio
   (fábricas do kit) continua repetível. Conta, assinatura ou compra: só o usuário.
6. **Reuso só pelo pacote.** Nunca copiar C# ou assets de outro jogo (jogo de corrida, Runner vs Tower, match-3),
   nem os Bibopzis: o personagem do estúdio vem do kit (K.v4f). O que faltar no kit vira entrega `K.x` no `studiokit`,
   com o aceite de lá. O kit nunca cita este jogo; a lista de termos do jogo para o validador de isolamento fica aqui
   (`Assets/Editor/StudioKitIsolationTerms.txt`).
7. **Nada copiado de jogos existentes:** nome, arte, telas e textos são próprios (concorrentes de tema em P2).
8. **Nada de `Instantiate`/`Destroy` em runtime** para itens, efeitos ou UI dinâmica: tudo em pool pré-alocado ou em
   lote (`ItemFlow` do kit). Zero alocação por quadro nos laços quentes; sem `GetComponent`/LINQ por quadro.
9. `[SerializeField] private` em vez de campos públicos. Mover asset Unity sempre com o `.meta`.
10. **Economia como dado e medida:** todo número da economia fica em `LineTuning`; mudou um número, rode o simulador
    (`dotnet run --project Tools/economy-sim`) e mantenha o `check` PASS e o [`docs/economia.md`](docs/economia.md)
    atualizado. Saves (chaves e formato) preservados depois que existirem, salvo mudança aprovada. **Exceção (D27,
    2026-12-15; regra do estúdio [`save-em-desenvolvimento.md`](../studiokit/docs/save-em-desenvolvimento.md)):** até a
    primeira versão publicada na loja, inclusive teste fechado ou aberto com gente de fora, o save dos aparelhos de teste
    é descartável: pode apagar, reinstalar sem backup, mudar chaves e formato sem migração ou gerar um save de teste (a
    validação de entrada continua). O OPPO é compartilhado: só se instala e remove o nosso app. A regra de preservar
    volta antes da loja.

## Padrão de qualidade (maestro)

Todo código aqui é **limpo, escalável e seguro** (`~/.claude/skills/maestro/decisao.md`, seção 5):
- limpo: responsabilidades separadas, sem duplicação, nomes claros, sem código morto;
- escalável: números, terrenos e ajustes como dados; extensão **por lote**, nunca por unidade (arrays planos, um
  `Update` percorrendo arrays, não um componente por item);
- seguro: validar toda entrada externa (saves, argumentos de linha de comando); dependências de fonte confiável e com
  versão fixa; permissões mínimas.

A lógica da economia é pura e testável sem Unity (`Assets/IdleRecycling/Economy` compila também no simulador).
Decisões técnicas são da sessão, registradas em [`docs/decisoes.md`](docs/decisoes.md) ("técnica — decidida pelo
maestro"). Produto, dinheiro ou algo irreversível vai ao usuário como ficha, na seção "Pendentes" do mesmo arquivo.

## Git e sessões

- Trabalhar **direto em `main`**; não criar branches nem worktrees sem pedido do usuário.
- Início de sessão: `git fetch`, `git pull --ff-only`, `git status`. Divergiu: parar e avisar.
- Push só fast-forward; nunca force-push nem reescrever histórico publicado.
- **Uma sessão escrevendo por repositório** (aqui e no `studiokit`).
- **Um commit por entrega**, só com os arquivos dela; mensagem em inglês `game: <resumo> (IR.X)` ou
  `docs: <resumo> (IR.X)`, com a linha `Co-Authored-By` do agente. Nunca entram segredos, APKs/AABs, `Library/`,
  `Temp/`, `Logs/`, `UserSettings/` nem `*.csproj` gerados pelo Unity (o do simulador, em `Tools/`, entra).
- **Fatos vs inferências:** o que não foi lido no código ou medido é marcado como inferência ([I]); números de
  simulação e de aparelho vêm com o comando que os gerou.
