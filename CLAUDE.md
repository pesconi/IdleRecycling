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
   Editor não aprova desempenho. **O desenho vem primeiro (D35, 2026-12-16):** a qualidade adaptativa baixa o que precisar
   (efeitos animados, sombras, camadas de fundo, resolução) em vez de podar a arte na origem; arte que não passa no gate
   nos 3 aparelhos nem no degrau mais baixo da adaptativa não entra.
   **O OPPO CPH2791 (D16)** fica para o que precisa de mão humana e para as medidas do dia a dia, com estes números como
   alarme (é compartilhado com outros jogos: só instalar e remover o nosso app): CPU principal p95 ≤ 11 ms, GPU p95 ≤ 11 ms
   na qualidade mínima, PSS 450 MiB sem anúncios (alarme, D30).
   **Qualidade adaptativa (D8, 2026-12-07):** a qualidade se ajusta a cada celular. No OPPO, em qualidade máxima, GPU p95 ≤ 22 ms
   (confirmada por 30 min seguidos jogando sem aquecer, dispensados em 2026-12-08); na mínima, GPU p95 ≤ 11 ms, com a folga de
   celular fraco medida por carga simulada (T21 em [`docs/decisoes.md`](docs/decisoes.md)). Os degraus baixam primeiro a
   resolução da cena (piso 70%) e depois sombras e contornos; o MSAA nunca é desligado e o HUD fica sempre na resolução cheia.
4. **Padrão de arte profissional do estúdio, versão 2** ([`padrao-de-arte.md`](../studiokit/docs/padrao-de-arte.md), checklist
   **P1–P20**; processo em [`pipeline-de-arte-e-ui.md`](../studiokit/docs/pipeline-de-arte-e-ui.md)): o alvo é o acabamento de
   um jogo mobile casual comercial atual, com identidade própria, e nada da lista "low-cost" em nada mostrado ao usuário.
   Degradê, brilho, bisel e sombra suave **valem no jogo todo** (D35); a restrição antiga de "dois tons sem degradê/brilho"
   (T52 do estúdio, v1) caiu. **Revisão visual** ([`revisao-visual.md`](../studiokit/docs/revisao-visual.md)): antes de mostrar
   qualquer arte ao usuário e antes da loja, as capturas do jogo a correr (4 formatos × 2 idiomas) passam por P1–P20 item a
   item e o registro vai em `docs/revisoes-visuais/AAAA-MM-DD-<entrega>.md`; sem revisão aprovada registrada o jogo não vai
   à loja. Protótipo de formas simples só existe dentro de uma sessão, para medir; **nunca é mostrado nem entregue**.
5. **Ferramentas externas (IA ou bibliotecas, pacotes de arte e som) são permitidas, sem teto fixo, por motivo e previsão
   (D35, 2026-12-16, que encerra o teto de 15 € da D29; regra do estúdio [`ferramentas-de-ia.md`](../studiokit/docs/ferramentas-de-ia.md)):**
   a meta é o melhor resultado pelo menor custo. **Cada gasto tem motivo** (item do checklist P1–P20 ou entrega),
   **previsão registrada antes** e **valor real registrado depois** em [`docs/gasto-ia.md`](docs/gasto-ia.md), uma linha por uso;
   o aviso ao usuário só vem quando o real passa bem da previsão, nos termos do arquivo do estúdio. **A licença é lida na fonte e
   registrada em [`docs/licencas.md`](docs/licencas.md) antes de qualquer arquivo entrar** no jogo; nenhuma chave, conta ou `.env` no
   repositório; nada copiado de obra existente (sem nome de artista, música ou personagem nos pedidos); o que é gerado por IA não se
   apresenta como feito à mão. **Criar conta, assinar ou pagar é sempre ato do usuário:** a sessão prepara o pedido com motivo e
   previsão. O que já sai de código do estúdio (fábricas do kit) continua repetível.
6. **Reuso só pelo pacote.** Nunca copiar C# ou assets de outro jogo (jogo de corrida, Runner vs Tower, match-3),
   nem os Bibopzis: o personagem do estúdio vem do kit (K.v4f). O que faltar no kit vira entrega `K.x` no `studiokit`,
   com o aceite de lá. **Peças de UI (pele 9-slice, shader de UI, tipografia de título, juice, ícones, menu principal, fundos,
   SFX de UI, ferramentas de captura e de arte, qualidade adaptativa de efeitos) vêm do kit: entregas K.35 a K.45**
   ([`studiokit/docs/plano-de-entregas.md`](../studiokit/docs/plano-de-entregas.md)); o jogo só escolhe paleta, estilo e conteúdo. O kit nunca cita este jogo; a lista de termos do jogo para o validador de isolamento fica aqui
   (`Assets/Editor/StudioKitIsolationTerms.txt`).
7. **Nada copiado de jogos existentes:** nome, arte, telas e textos são próprios (concorrentes de tema em P2).
8. **Nada de `Instantiate`/`Destroy` em runtime** para itens, efeitos ou UI dinâmica: tudo em pool pré-alocado ou em
   lote (`ItemFlow` do kit). Zero alocação por quadro nos laços quentes; sem `GetComponent`/LINQ por quadro.
9. `[SerializeField] private` em vez de campos públicos. Mover asset Unity sempre com o `.meta`.
10. **Economia como dado e medida:** todo número da economia fica em `LineTuning`; mudou um número, rode o simulador
    (`dotnet run --project Tools/economy-sim`) e mantenha o `check` PASS e o [`docs/economia.md`](docs/economia.md)
    atualizado. Saves (chaves e formato) preservados depois que existirem, salvo mudança aprovada. **A exceção D27
    (save descartável até a primeira versão publicada; regra do estúdio
    [`save-em-desenvolvimento.md`](../studiokit/docs/save-em-desenvolvimento.md)) TERMINOU em 2026-12-16**, com a
    publicação na Google Play (T61): a preservação do save voltou. Formato e chaves mudam só com migração e teste de
    compatibilidade; a próxima versão precisa de `versionCode` maior que 1. O OPPO é compartilhado: só se instala e remove
    o nosso app.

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
