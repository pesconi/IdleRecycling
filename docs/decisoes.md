# Registro de decisões — IdleRecycling (nome provisório)

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro. Ids: **P/D** = produto (usuário),
**T** = técnica ("técnica — decidida pelo maestro"; o usuário pode rever a qualquer momento). Protocolo das fichas:
`~/.claude/skills/maestro/decisao.md`. Decisões do motor: [`../../studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md)
(P1, T24 Incremental, T25 ItemFlow, T52 padrão de arte).

## Pendentes

Nenhuma ficha bloqueia a próxima entrega. Já se sabe que vão ao usuário, cada uma na sua hora:

| Id | Assunto | Quando | Bloqueia |
|---|---|---|---|
| D1 | Ficha de arte do jogo (vilão/alvo com rosto, paleta e luz do primeiro terreno, fonte, tom do som, público), com imagens | é a entrega IR.2 | a cena de palco (IR.3) |
| D2 | Nome na loja (sugestões do usuário: "Scrap Bots", "Trash to Park"; busca de marca e na loja antes) e application ID definitivo | antes da entrega de loja | a publicação |
| D3 | Mercado e idioma do lançamento (Brasil ou global; português e/ou inglês) | antes dos textos finais da fatia jogável | textos finais e loja |

## Decididas

### 2026-11-22 — P1 — Jogo incremental próprio sobre o kit — A (jogo novo) — usuário

Registrada no motor ([`studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md), P1). Ideia do Banco de Ideias
("Modo idle incremental: fábrica de minérios"): itens descem um percurso, passam por estações que aumentam o valor e
são vendidos no fim, com melhorias, estágios e anúncio recompensado de multiplicador. Opções: A — jogo novo,
repositório próprio sobre o studiokit; B — modo dentro de um runner; C — adiar. **Resposta do usuário: A.** Tema,
nome, visual, save e application ID são do jogo novo e não entram no kit; o repositório do jogo foi criado pelo
usuário.

### 2026-12-06 — P2 — Tema: reciclagem de lixo com a meta de limpar o terreno — usuário

Registrado no Banco de Ideias (artefato `e73dcb54-d481-40b7-ad92-a8fc9f6ee659`, documento `ideias/idle-fabrica-minerios`).
O jogo, como o usuário fechou (não reabrir):

- Tela vertical com tudo visível. Em cima o terreno com o monte de lixo; o lixo cai num funil e desce **uma linha
  só**: funil → esteira → triturador → prensa → fardo vendido. Embaixo o dinheiro e a barra "terreno limpo: X%".
- 1 moeda, 4 melhorias: **Funil** (mais lixo por segundo), **Esteira** (lixo anda mais rápido), **Triturador**
  (processa mais e cada fardo vale mais), **Bibopzis** (compra mais um robozinho do estúdio que trabalha na linha e
  tira o gargalo; aparecem um a um).
- Máquinas trocam de modelo e ficam visivelmente maiores/mais rápidas em níveis marcados (ex.: 10, 25, 50).
- Barra em 100% → o terreno vira parque, comemoração, próximo terreno (praia, rio, cidade…). É a progressão por
  estágios; **sem prestígio na v1**.
- Anúncios premiados: 2× ganho por 2 min e 2× ganhos offline.
- Fora da v1: separar por material, gemas, caminhões, gerentes, mapa da cidade, eventos.
- Diferencial contra Trash Tycoon, Garbage Tycoon e Idle Recycle (todos de gerir empresa por menus): linha única à
  vista, o antes e depois do terreno, os Bibopzis.
- Nome da loja ainda não decidido (sugestões: Scrap Bots, Trash to Park); "IdleRecycling" é o nome provisório interno.

### 2026-12-06 — T1 — Projeto Unity igual aos outros jogos do kit — técnica — decidida pelo maestro

Unity 6000.6.7f1 na raiz do repositório, URP com um renderizador, Android, retrato, só o Input System, SDK mínimo 26
(o mesmo do match-3 e do Runner vs Tower). Kit pela pasta ao lado (`file:../../studiokit/com.jungledegree.studiokit`,
0.29.0 nesta entrega) e o OpenUPM só para `com.google`. Manifest enxuto: o Unity, ao criar o projeto do zero, injeta
pacotes padrão (compras, analytics, timeline, IDE…); foram tirados. Assemblies: `JungleDegree.IdleRecycling`
(jogo), `.Economy` (números e contas da linha, sem `MonoBehaviour`), `.Editor` (configuração em batchmode) e `.Tests`
(EditMode). Configuração repetível por `ProjectSetup.ConfigureAndQuit` (rodar de novo não muda nada). Identidade
provisória: produto "IdleRecycling", application ID de desenvolvimento `com.jungledegree.idlerecycling.dev` (o
definitivo é a D2). Cena de entrada vazia (`Assets/IdleRecycling/Scenes/Main.unity`, só câmera e luz). O APK de
desenvolvimento, o SDK de anúncios com o App ID de exemplo público do Google e os templates do Gradle entram na cena de
palco (IR.3), a primeira entrega que roda no aparelho.

### 2026-12-06 — T2 — Nomes: código em inglês neutro, documentos em português — técnica — decidida pelo maestro

O código chama as melhorias pelo papel (`Hopper`, `Belt`, `Crusher`, `Helpers`); os documentos, os CSV e o jogo usam os
nomes do jogador (Funil, Esteira, Triturador, Bibopzis). Pastas e assemblies usam o nome provisório `IdleRecycling`;
trocar o nome da loja (D2) não obriga a renomear pastas (o application ID e o nome do produto ficam em
`GameIdentity`). Entregas numeradas `IR.x`; pedidos ao kit continuam `K.x` no plano do kit.

### 2026-12-06 — T3 — Lista de termos de isolamento — técnica — decidida pelo maestro

`Assets/Editor/StudioKitIsolationTerms.txt`, lida pelo `EngineIsolationValidation` do kit: nomes do jogo (provisório e
os candidatos da loja), o application ID, a pasta `Assets/IdleRecycling`, o tema em inglês e em português (lixo,
reciclagem, sucata, entulho, aterro, triturador, fardo, prensa…) e "tycoon" (concorrentes). Ficam fora, de
propósito: "recycled" e "garbage" sozinhos (o kit já usa no sentido de pool e de coletor de lixo da memória),
"conveyor"/"esteira"/"funnel" (papéis genéricos do `ItemFlow`) e o nome dos Bibopzis (personagem do estúdio, que vai
para o pacote de conteúdo do kit na K.v4f, não deste jogo). O `TestProject` do kit tem a própria lista com os termos de
todos os jogos; atualizá-la é escrever no repositório do kit: fica pedido para a próxima entrega K (anotado no plano).

### 2026-12-06 — T4 — Modelo da linha — técnica — decidida pelo maestro

A linha anda no passo da máquina mais lenta: `itens/s = min(funil, esteira, triturador) × (1 + 0,25 × Bibopzis)`.
Cada máquina rende `base + passo × nível` e dobra a cada troca de modelo (níveis 10, 25, 50, 100, 150, 200, 300). O
triturador soma capacidade e valor do item (+10% por nível, × 1,25 por modelo). Os Bibopzis (até 8, um a um) aceleram
a linha inteira; na tela, ficam onde está o gargalo. A prensa e o fardo são a saída visível da linha, não melhorias
(as 4 melhorias da P2). O terreno conta itens limpos; melhorias e dinheiro seguem de um terreno para o outro. Conta
em [`LineModel.cs`](../Assets/IdleRecycling/Economy/LineModel.cs), sem estado e sem alocação, sobre a
`IncrementalEconomy` do kit; números em [`LineTuning.cs`](../Assets/IdleRecycling/Economy/LineTuning.cs). Alternativa
descartada: Bibopzi que sobe só a máquina do gargalo até a seguinte (com as máquinas equilibradas não faria nada, e o
jogador não veria o efeito).

### 2026-12-06 — T5 — Curva de economia e alvos, medidos por simulação — técnica — decidida pelo maestro

Os números e os alvos estão em [`economia.md`](economia.md): primeiro parque em 10–15 min (dentro da primeira sessão),
terreno 2 em 20–40 min, terreno 3 em 60–120 min de jogo ativo (12–48 h de relógio jogando em sessões), primeira troca
de modelo antes de 6 min, primeiro Bibopzi antes de 12 min, nunca mais de 1 min sem compra no terreno 1. Medidos por
`Tools/economy-sim`, um programa .NET que compila os arquivos de economia do jogo e o `Incremental` do kit (a mesma
fonte que o Unity compila) e joga seis cenários determinísticos (casual, eficiente, com e sem anúncio, em sessões). O
`check` do simulador é parte da validação de toda entrega que mexer na economia. Sem protótipo visual: a simulação
mede o mesmo e não produz nada que possa ser mostrado como jogo. O terreno 4 em diante (parede em ~8,5 h ativas) fica
para a entrega de economia fina.

### 2026-12-06 — T6 — Ganhos offline pagam só dinheiro — técnica — decidida pelo maestro

Teto de 2 h, 25% da renda, mínimo de 60 s; o anúncio na volta dobra. A barra do terreno só anda com a linha à vista:
o jogador nunca volta e encontra o parque já revelado, e a festa acontece com ele olhando. Com 25% e 2 h, a volta vale
30 min de jogo (60 com anúncio) e, na mediana dos terrenos 1–3, mais de 20 melhorias das mais baratas. Alternativa
descartada: creditar a limpeza offline (com 50% o terreno inteiro se completava fora do jogo a cada volta).

### 2026-12-06 — T7 — Anúncio 2× dobra o dinheiro, não a limpeza — técnica — decidida pelo maestro

"2× ganho por 2 min" (P2) vale para o dinheiro; assistir de novo acumula até 4 min. Com um anúncio a cada 5 min de
jogo, o terreno 3 sai 11–13% mais cedo: ajuda sem ser obrigatório. Limite diário e espaçamento das ofertas ficam para
a entrega de anúncios.
