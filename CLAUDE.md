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
3. **Desempenho só é aprovado pelo gate 3× no aparelho de referência**, medido no jogo (limites do `CLAUDE.md` do
   studiokit: CPU principal p95 ≤ 11 ms, GPU p95 ≤ 11 ms, p95 ≤ 33,3 ms a 30 fps, < 5% de quadros > 50 ms,
   PSS ≤ 450 MB, sem alocação por quadro). O aparelho é confirmado na IR.3 (neste jogo, o OPPO CPH2791 pela D16;
   é compartilhado com outros jogos: só instalar e remover o nosso app). Compilar ou rodar no Editor não aprova
   desempenho. Arte bonita que não passa no gate não entra.
   **Exceção deste jogo, só para a GPU (decisão D8 do usuário, 2026-12-07):** a qualidade se ajusta a cada celular.
   No aparelho de referência, em qualidade máxima, GPU p95 ≤ 22 ms, confirmada por 30 min seguidos jogando sem
   aquecer a ponto de cair de velocidade (se cair, o teto baixa, ex.: 16 ms, até passar); na qualidade mínima,
   GPU p95 ≤ 11 ms (a folga 3× para celulares de entrada). Os degraus baixam primeiro a resolução da cena (piso 70%)
   e depois sombras e contornos; o MSAA nunca é desligado e o HUD fica sempre na resolução cheia. Os demais limites
   (CPU principal, quadro, picos, PSS, alocação) não mudam. Detalhes em [`docs/decisoes.md`](docs/decisoes.md).
   **Aparelho (D16, 2026-12-08, substitui a D9):** o gate oficial roda no **OPPO CPH2791**; o Xiaomi saiu. Como o
   OPPO é muito mais forte que um celular fraco, a folga é exigida nele por medida (T21 em [`docs/decisoes.md`](docs/decisoes.md)):
   na qualidade mínima, a GPU medida com o relógio no máximo precisa caber com folga de ~9× nos 33,3 ms de um celular fraco.
4. **Padrão de arte do estúdio desde a primeira versão** ([`padrao-de-arte.md`](../studiokit/docs/padrao-de-arte.md)):
   nada da lista "low-cost" em nada mostrado ao usuário. Protótipo de formas simples só existe dentro de uma sessão,
   para medir; **nunca é mostrado nem entregue**. Antes de mostrar, conferir as capturas contra a lista.
5. **Sem IA externa na arte nem no som:** imagens, modelos e áudio saem de código do estúdio (fábricas do kit),
   repetível; fonte, som ou imagem de terceiros só com a licença registrada.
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
    atualizado. Saves (chaves e formato) preservados depois que existirem, salvo mudança aprovada.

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
