# Análise: anúncios pagos para o Junk to Park (IR.23)

Data: 2026-12-16. **Só análise:** nada foi gasto, nenhuma conta criada, nada enviado a plataforma. Fato lido no repositório
= **[F]**; inferência = **[I]**; número de fora vem com fonte e data. Pesquisa feita em 2026-12-16; os números de mercado são
**faixas de blogs e relatórios de fornecedores, não medidas do nosso jogo**.

## 1. Veredito (leia só isto se tiver pressa)

1. **Anunciar agora, para ganhar dinheiro, não fecha a conta.** Com anúncio premiado como única receita [F], um jogador
   rende na ordem de **R$ 0,15 a R$ 0,60 no total**; instalar um jogador custa mais que isso em qualquer mercado (seção 4).
   Mesmo no Brasil, a faixa mais barata, o anúncio devolve só ~10–25% do que custa [I].
2. **Mas ainda vale um teste pequeno, pelo dado e não pelo lucro**, e só depois de três coisas grátis (seção 6): olhar
   a retenção que a loja já mede, ajustar ficha e menu inicial, e ter uma forma mínima de medir.
3. **Formato: vídeo vertical curto (15–20 s) primeiro; playable não agora.** Playable custa dias de trabalho, só roda
   em algumas redes e só vale quando um vídeo já provou que o jogo converte (seção 5).
4. **Primeiro teste: no máximo 100 €, Google Ads (campanha de app, instalações), Brasil, 10 dias.** Parar ou seguir
   por números definidos antes (seção 6). Não passar de 300 € sem os sinais bons.
5. **Antes de pagar, de graça:** aguardar a retenção real da Play Console, pedir avaliação no jogo (se ainda não existe [I]),
   melhorar a ficha (experimento de ficha), divulgar em comunidades e com criadores pequenos.

## 2. O que o jogo já tem e já mede

- [F] Jogo idle de uma linha (funil → esteira → triturador → prensa → fardo), 3 mundos, álbum, música por mundo. Publicado
  na Play em 2026-12-16, versão 1.0, mundo todo, português e inglês (D3, T61). Preço: grátis com anúncios.
- [F] **Anúncio: só premiado (rewarded)**, via `RewardedAdService` do kit: botão "2×" (2 min, acumula até 4, máx. 20 por dia,
  5 min de espaçamento), "2× Sementes" no cartão do parque (um por parque) e "2× no ganho offline" na volta
  (`economia.md` §4, T22). **Não há intersticial nem banner** [F: nenhuma menção em `decisoes.md`/fichas; [I] confirmar no código].
- [F] **Medição própria: nenhuma.** O `Packages/manifest.json` não tem Firebase nem analytics; o jogo só liga o AdMob (com UMP)
  e a telemetria do plugin de anúncios. A Unity Analytics está desligada. O kit tem um `FirebaseAnalyticsSink` opcional
  (`studiokit` T22), mas **não está ligado neste jogo**, e ligá-lo muda a política de privacidade e a Segurança dos dados.
- [F] O que já existe sem código novo: **Play Console** (instalações, desinstalações, retenção D1/D7/D30 por coorte, ANR/crashes,
  conversão da ficha e de onde vêm as visitas) e **AdMob** (receita, eCPM e impressões por país, ARPDAU aproximado).
- [F] Duração do jogo (`economia.md`): 1º parque em ~11 min (~7 min com os ganchos); 2º mundo ~44 min; 3º ~1,5 h; sessões de
  15 min e voltas a cada 3 h levam ~29–38 h de relógio até o mundo 3. Bom para retenção de idle; **a 1ª sessão já entrega um parque**.
- [F] Público declarado: 13–15, 16–17 e 18+; **não** é app para crianças (`loja/declaracoes.md`). Isso evita as regras
  Families, mas **a segmentação dos anúncios deve ficar em 18+** (ou ≥ 13 com cuidado) [I].
- [F] Orçamento de IA para arte/som: teto de 15 € no total, acumulado 0,00 € (`gasto-ia.md`). **Gasto de anúncio é outra
  conta (dinheiro do estúdio), não conta no teto de IA.** Vídeo gerado por IA conta no teto e pede ok.

## 3. Opções de canal (estúdio de uma pessoa, caixa quase zerado)

| Canal | Orçamento mínimo prático | Custo por instalação (CPI) | Risco | Exige | Veredito |
|---|---|---|---|---|---|
| **Google Ads, campanha de app (instalações)** | A regra do Google: orçamento diário ≥ **50× o CPI-alvo** (CPI €0,20 → €10/dia), deixar rodar ≥ 10 dias sem mexer | Brasil/LATAM baixo; EUA alto (tabela abaixo) | Médio: gasta o orçamento todo mesmo sem retorno; público amplo sem controle fino | Conta Google Ads, YouTube p/ vídeo, ligar à Play; conversão "instalar" vem da Play sem SDK | **Melhor primeira opção** |
| TikTok Ads (promoção de app) | Mínimos oficiais: > US$ 50/dia na campanha e > US$ 20/dia no grupo; lote de 7 dias ≈ US$ 140+ | Em geral barato por clique, mas qualidade de jogador baixa em idle [I] | Alto para nosso caixa: piso diário alto, exige criativo "nativo" | Conta, pixel/SDK para otimizar além de instalar | Depois, se o vídeo funcionar |
| Meta (Facebook/Instagram) | Sem piso rígido pesquisado; na prática ~US$ 10–20/dia por conjunto [I] | Médio | Alto: otimização de instalação de app pede o SDK da Meta (privacidade) [I] | SDK ou parceiro de medição | Não agora |
| Unity Ads / AppLovin / Mintegral / ironSource | Unity: "sem mínimo duro", recomendado alto (guia da Unity cita US$ 1.500 de aprendizado num exemplo dos EUA); Mintegral/AppLovin: mínimo não encontrado | Variável; fonte de playable | Alto: gasto grande para aprender; rede exige conta de anunciante e criativos | Medição de atribuição (SDK/MMP) | Não para caixa pequeno |
| **Criadores/influenciadores pequenos** | Do grátis a ~50–100 € por vídeo [I] | Imprevisível | Médio: sem garantia; transparência de divulgação paga | Chave de teste não há; só link da Play | **Bom complemento barato** |
| **Comunidades** (Reddit de jogos idle/incrementais, Discord, grupos BR de jogos mobile, itch/Product Hunt não se aplica a app Android) | 0 € | 0 € | Baixo, mas regras de autopromoção por comunidade; spam derruba a conta | Texto honesto e um vídeo | **Faça já** |
| **ASO (ficha da Play) e experimentos de ficha** | 0 € | — | Baixo | Tráfego mínimo para testar | **Faça já** |
| Pré-registro / "Destaque" da Play | — | — | — | Pré-registro só antes de lançar (já passou); destaque é convite da Google | Não aplicável |

**Referências de custo (blogs de 2026; Android; não é nosso jogo):**
- Casual/puzzle Android, mercados de topo: US$ 1,20–3,00; Idle RPG: US$ 2–5 ([Playio, set/2026](https://blog.playio.co/mobile-game-cpi-benchmarks-2026)).
- Por região, casual Android ([Playio](https://blog.playio.co/mobile-game-cpi-benchmarks-2026)): EUA US$ 1,50–3,50; Reino Unido/Canadá/Austrália US$ 1,00–2,50; Europa Ocidental US$ 0,60–1,50; **LATAM US$ 0,15–0,60**; Sudeste Asiático US$ 0,20–0,60; Índia US$ 0,08–0,30. **Nenhuma das duas fontes tem número só do Brasil** [F].
- Média global de jogos US$ 0,56, +30% no ano; Android 40–60% mais barato que iOS ([Adjust 2026 via FoxData, 24/04/2026](https://foxdata.com/en/blogs/2026-mobile-game-user-acquisition-cost-benchmarks-how-much-should-you-spend/); Playio). Hybrid-casual Android global US$ 0,54 → 0,95 (2024→2025).
- Retenção D1 média global de jogos 27% (Adjust 2026 via FoxData); mediana GameAnalytics D1 ~22%, D7 ~3,4–3,9%, D30 ~0,7% ([GameAnalytics 2026](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game)); meta citada: D1 ≥ 30%, D7 ≥ 15–18% (FoxData). Sem benchmark só de idle com anúncio premiado [F].
- eCPM de vídeo premiado, EUA Android: ~US$ 16 no T4/2024 ([Appodeal](https://appodeal.com/the-mobile-ecpm-report-updated-q4-2024-view)); Brasil: sem número confiável encontrado, mercados emergentes bem abaixo [I: US$ 3–6].

## 4. A conta (cenários de 100, 300 e 500 €)

**Premissas [I], todas para verificar no AdMob/Play Console do próprio jogo:**
- CPI: **Brasil € 0,15–0,30** (faixa LATAM da Playio, convertida; o Brasil real pode ficar acima ou abaixo); EUA € 1,50–3,00.
- Impressões premiadas por jogador ativo por dia: **1,5–3** (botão 2× opcional, limite 20/dia; quem vê o jogo como "preciso" assiste mais).
- eCPM premiado: Brasil € 3–6; EUA € 12–16.
- ARPDAU = impressões × eCPM/1000 → **Brasil € 0,005–0,018; EUA € 0,02–0,05.**
- Dias ativos de um instalado nos 30 dias: com D1 25%, D7 6%, D30 1,5% ≈ **2,5 dias** (inclui o dia da instalação); central; com D1 35% / D7 10% ≈ 3,5 dias.
- Receita por instalação (LTV30) = dias × ARPDAU: **Brasil € 0,01–0,05 (central € 0,03); EUA € 0,05–0,17.**

| Orçamento | Brasil: instalações (€0,15–0,30) | Brasil: receita (central) | Prejuízo | EUA: instalações | EUA: receita |
|---|---|---|---|---|---|
| 100 € | 330–660 | ~€ 10–20 | −€ 80 a −90 | 33–65 | ~€ 3–10 |
| 300 € | 1.000–2.000 | ~€ 30–60 | −€ 240 a −270 | 100–200 | ~€ 10–30 |
| 500 € | 1.700–3.300 | ~€ 50–100 | −€ 400 a −450 | 170–330 | ~€ 20–55 |

**Ponto de equilíbrio (payback): precisaria LTV ≥ CPI.** No Brasil, com LTV € 0,03 e CPI € 0,15, o retorno é ~20%: **não fecha**.
Para fechar precisaria de ~5× mais retorno por jogador (por exemplo ARPDAU € 0,03 **e** 7 dias ativos), o que não se
espera de um jogo com só anúncio premiado e D7 mediano. [I] Honestamente: **anúncio pago aqui é marketing, não investimento
com retorno.** O que pode compensar: (a) as primeiras centenas de instalações dão **avaliações e dados de retenção**, que ajudam
a posição na busca da Play; (b) um teste revela **o D1/D7 real**, que decide se o jogo merece mais dinheiro; (c) um jogo com
D7 ≥ 15% [FoxData] melhoraria a conta em ~2,5× mas ainda não a fecha com anúncios só premiados.

**Sinais para decidir (por teste de 100 €, ~10 dias):**
| Sinal | Bom (seguir) | Neutro | Ruim (parar) |
|---|---|---|---|
| CPI real (Google Ads) | ≤ € 0,20 | € 0,20–0,35 | > € 0,35 |
| D1 (Play Console, coorte paga) | ≥ 30% | 22–30% | < 22% |
| D7 | ≥ 8% | 4–8% | < 4% |
| Anúncios premiados por jogador/dia (AdMob) | ≥ 2 | 1–2 | < 1 |
| Falhas (ANR/crash) | < 1% | 1–2% | > 2% |
Seguir (mais 200 €) só se **D1 e D7 em "bom"** e CPI ≤ € 0,25. Em qualquer outro caso: parar, corrigir o jogo e **não** repetir
o teste com a mesma ficha/criativo.

## 5. Formato do anúncio

| Formato | Custo e esforço (solo) | Onde roda | Quando faz sentido |
|---|---|---|---|
| **Vídeo vertical 15–20 s** | € 0 (gravação do jogo + edição gratuita); 1–2 dias | Google Ads (via YouTube), TikTok, Meta, Unity | **Agora** |
| **Playable** (mini-jogo HTML5, ≤ ~5 MB, às vezes ≤ 512 KB) | Estúdios cobram US$ 2–8 mil por unidade ([Admiral Media, nov/2026](https://admiral.media/playable-ads/cost/), fornecedor, tomar com cautela); solo: dias de código HTML5 do zero porque nosso jogo é Unity pesado (build ~58 MB) [I] | Unity Ads, AppLovin, Mintegral e outras redes; Google Ads aceita ativo HTML5 [I, conferir no momento] | Só depois de um vídeo provar o gancho; **não é a melhor aposta com caixa zerado** |
| **Imagens/screenshots e vídeo da ficha** | € 0; já existem 8 capturas por idioma (`loja/ficha`) | Ficha da Play; Google Ads usa como ativos | **Sempre** (é o ASO) |
**Veredito:** vídeo; um playable de 20 s (arrastar lixo → cai no funil → vira fardo → parque) só quando houver retorno
real e um orçamento de 1.000 € ou mais [I]. A prova da ideia pode ser **um vídeo que já se parece com um playable**.

**Como fazer barato:**
- Gravar no OPPO com `adb shell screenrecord --size 1080x1920 --bit-rate 12000000 /sdcard/Movies/a.mp4` (máx. 180 s por clipe;
  `adb pull`) e o app **Junk to Park** instalado, sem outros jogos do aparelho (é compartilhado). Gravar sem o HUD de depuração.
- Editar com ferramenta gratuita (FFmpeg, DaVinci Resolve ou CapCut grátis; **conferir a licença de cada um e de qualquer
  trilha**), recortar para 15–20 s, legenda grande nas 3 primeiras palavras (a maioria vê sem som), música do próprio jogo.
- **Música/sons do jogo:** são faixas do Stable Audio (plano Free, conta do usuário) e Kenney (CC0) — ver `licencas.md`; antes de
  usar a música em anúncio, **reler o contrato do plano usado** (a nota da `licencas.md` diz que o contrato do plano do site
  não é o dos pesos abertos). Se houver dúvida, usar só os sons de efeito CC0 da Kenney.
- **IA de vídeo (ferramenta disponível: geração de vídeo por IA):** não recomendo para o anúncio. Mostrar cena que o jogo não
  tem é **anúncio enganoso** (política da Play e do Google Ads; seção 7) e arte "diferente do jogo" derruba a conversão e
  as avaliações. Se quiser, só para uma **vinheta de 2 s** (logotipo) ou fundo; custo estimado ~€ 1–4 por clipe de 8 s
  [I, cotar antes de chamar], contando no teto de 15 €, com ok do usuário.
- **Esperar o menu inicial:** a sessão `analise-menu-inicial` (documento `docs/analises/menu-inicial.md`, pode não existir)
  pode mudar a primeira tela. **O vídeo não deve mostrar o menu atual:** começa **dentro do jogo, na linha em andamento**, e o
  fim mostra o parque e o ícone da loja. Assim sobrevive a qualquer menu novo. A ficha da Play (capturas) deve esperar essa
  análise antes de mexer no que mostra o menu.

**Roteiro (3 variações de 15–20 s, vertical, sem citar outros jogos nem copiar estilo de marca):**
1. **"Do lixo ao parque"** — 0–3 s: monte de lixo enorme, texto "Isso vira um PARQUE?" · 3–12 s: toque no funil, esteira
   trabalha, fardos saem, terreno limpa em time-lapse (acelerado 4×) · 12–17 s: grama, árvores, banco aparecem · 17–20 s: ícone
   do jogo + "Junk to Park — jogue grátis".
2. **"Os Bibopzis no trabalho"** — 0–3 s: close do Bibopzi se atrapalhando com o chefe Montão ("O Montão fez birra!") ·
   3–10 s: toque no momento certo no minijogo de conserto, ganho dobra com o "2×" · 10–17 s: lavadora/ímã dos mundos novos ·
   17–20 s: chamada.
3. **"Só uma linha, tudo à vista"** — 0–3 s: tela dividida: antes (lixão cinza) e depois (parque), texto "20 minutos" ·
   3–15 s: melhoria comprada → número sobe → próximo mundo desbloqueia · 15–20 s: chamada para instalar.
Regras de gancho: **o movimento começa no quadro 1**, o texto aparece nos 2 s iniciais, nada que o jogo não faz, sem "grátis
para sempre" se houver compras, sem falsas barras de progresso.

## 6. O plano recomendado (um só)

**Fase 0 — de graça, antes de qualquer euro (sugestões, não são entregas oficiais):**
- **0a. Ler os números reais** (dia 7 após a publicação, ~2026-12-23): Play Console → instalações, retenção D1/D7, ANR, nota; AdMob →
  impressões premiadas por jogador, eCPM por país. **Aceite:** planilha/linha em `decisoes.md` com os 6 números da seção 4.
- **0b. Ficha:** rodar um **experimento de ficha** (Play Console, "Store listing experiments", [Google](https://play.google.com/console/about/customstorelistings/)):
  testar título/ícone/1ª captura; com pouco tráfego usar A/B/B. Esperar o menu inicial novo antes de refazer capturas. **Aceite:**
  um teste rodado ou o motivo de não rodar (tráfego baixo).
- **0c. Avaliação no jogo:** conferir se o jogo pede avaliação (`ReviewManager`/API da Play) após um momento bom (parque completo);
  se não, entrega pequena. Avaliações ≥ 4,0 sobem a conversão da ficha [I]. **Aceite:** diálogo aparece 1× depois do 1º parque, não antes.
- **0d. Comunidades e criadores:** 1 post honesto (vídeo + link), em 2–3 comunidades de idle/incremental e de jogos mobile em português,
  seguindo as regras de cada uma; 5 criadores pequenos (<10 mil), só o link da Play. **Aceite:** posts feitos
  (feito pelo usuário), instalações do dia registradas na Play Console por origem.

**Fase 1 — medição mínima (só se a Fase 0 mostrar D1 ≥ 22%):**
- **1a.** A Play Console e o AdMob bastam para o 1º teste; **não ligar Firebase agora** (muda a privacidade/declarações). Para o
  2º passo, decisão A3 abaixo.

**Fase 2 — o teste (sugestão, só com o ok das fichas A1 e A2):**
- Google Ads, campanha de app para **instalações**, Android, **Brasil**, **orçamento total 100 €**, diário ~10 € por 10 dias,
  lance por CPI-alvo € 0,20, criativos: 3 vídeos (seção 5), 4–6 capturas da ficha e os textos dos 2 idiomas, público
  adulto; **sem mexer 10 dias** (aprendizado). Parar antes se o gasto passar de 100 € ou se houver anúncio reprovado.
- **Aceite do teste:** tabela da seção 4 preenchida com números reais; decisão "parar/seguir" registrada no mesmo dia.

**O que é do usuário (eu não faço):** criar a conta do Google Ads, ligar à Play, informar cartão/pagamento, definir orçamento e país,
subir o vídeo ao YouTube, postar nas comunidades, aceitar termos. Nada disso será feito por sessão.

## 7. Políticas e riscos

- **Anúncio enganoso:** a política de promoção de apps da Play proíbe texto ou imagem enganosos para provocar o download
  e responsabiliza o desenvolvedor pelas redes que usa ([política](https://support.google.com/googleplay/android-developer/answer/9899004)). **Só mostrar o que o jogo faz.**
- **Google Ads:** os anúncios de app também precisam cumprir os requisitos de [anúncios de app](https://support.google.com/adspolicy/answer/6258274); **conteúdo do
  anúncio deve combinar com a classificação** (jogo sem violência/apostas/compras: manter assim).
- **Crianças:** o jogo **não** é Families; não segmentar menores de 13 e não usar visuais que atraiam crianças de propósito no texto
  do anúncio. [I] O visual de desenho animado pode ser lido como "atrai crianças" pelo Google; evitar "para crianças".
- **Privacidade:** usar só a atribuição da Play (instalação) para o 1º teste, sem SDK novo; qualquer SDK de medição novo pede
  atualizar `loja/privacidade.md` e a Segurança dos dados (decisão A3).
- **Fraude/tráfego inválido:** não clicar nos próprios anúncios, nem pedir a amigos; o AdMob pode suspender a conta.
- **Memória:** o jogo passa dos 450 MiB com anúncios no OPPO (T38) e o celular fraco pode matar o app; instalações vindas de
  anúncios no Brasil caem em aparelhos modestos [I]. **Olhar ANR/crashes por modelo antes e depois do teste.**

## 8. Decisões do usuário (fichas)

### A1 — Gastar dinheiro em anúncios agora? Quanto?
- **Contexto:** caixa quase zerado; a conta (seção 4) mostra retorno de ~10–25% no Brasil; não há medição própria além da loja.
- **Opção A (recomendada): esperar 7 dias e a Fase 0, depois um teste único de até 100 €.** Risco: perde ~1 semana de impulso de
  lançamento. Ganho: o teste já usa D1/D7 reais e ficha melhor.
- **Opção B: testar já com 100 €.** Risco: gasto sobre ficha e menu que vão mudar; dado ruim se o menu mudar.
- **Opção C: não gastar; só Fase 0.** Risco: crescimento lento; custo zero.
- **Recomendação: A.** Dinheiro irreversível: **só o usuário decide e paga.**

### A2 — País do teste
- **Opções:** (1) **Brasil** (mais barato, idioma do jogo já em português, ARPDAU baixo, retorno ~10–25%); (2) **EUA/Reino Unido**
  (CPI 5–10× maior: 100 € dá ~30–65 instalações, estatisticamente inútil); (3) Portugal (mercado pequeno; amostra curta).
- **Recomendação: Brasil.** Risco: amostra de aparelhos modestos e receita menor; mitigação: olhar ANR por modelo.

### A3 — Medição de eventos (Firebase/atribuição)
- **Contexto:** hoje só Play Console e AdMob. Eventos próprios (sessões, mundo alcançado, anúncio visto) ajudariam, mas o
  Firebase muda a privacidade e a ficha de Segurança dos dados (já cobre AdMob).
- **Opções:** A) nada agora (recomendado); B) ligar o `FirebaseAnalyticsSink` do kit com consentimento (esforço pequeno, mas
  atualiza `privacidade.md`, declarações e um build novo, `versionCode` 2); C) um parceiro de atribuição (custo, SDK).
- **Recomendação: A para o 1º teste; B só se o teste for "bom".**

### A4 — Vídeo por IA (custo no teto de 15 €)
- **Opções:** A) sem IA, só gravação do jogo (recomendado); B) vinheta de 2–4 s por IA (~€ 1–4, estimado, sem cotar); C) vídeo inteiro por IA (risco de
  enganar, ~€ 10+ para pouco clipe).
- **Recomendação: A.** O vídeo real é o que o jogo entrega.

## 9. Fontes (acessadas em 2026-12-16)

- [Playio — CPI de jogos 2026 (2/set/2026)](https://blog.playio.co/mobile-game-cpi-benchmarks-2026); [FoxData — custo de aquisição 2026 (24/abr/2026)](https://foxdata.com/en/blogs/2026-mobile-game-user-acquisition-cost-benchmarks-how-much-should-you-spend/)
- [GameAnalytics — benchmarks 2026](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game); [Appodeal — eCPM T4/2024](https://appodeal.com/the-mobile-ecpm-report-updated-q4-2024-view)
- [Google Ads — melhores práticas de campanhas de app](https://support.google.com/google-ads/answer/14104492); [lances em campanhas de app](https://support.google.com/google-ads/answer/12073727)
- [TikTok — orçamentos](https://ads.tiktok.com/help/article/budget); [Google Play — experimentos de ficha](https://play.google.com/console/about/customstorelistings/)
- [Admiral Media — custo de playables](https://admiral.media/playable-ads/cost/); [Unity — lançar campanha de UA](https://unity.com/resources/ua-manager-guide-to-launching-unity-ads-campaigns)
- [Play — promoção de apps](https://support.google.com/googleplay/android-developer/answer/9899004); [Google Ads — requisitos de anúncios de app](https://support.google.com/adspolicy/answer/6258274)

**Limites desta análise:** não há CPI só do Brasil nem ARPDAU de idle com anúncio premiado em fontes abertas; Meta, AppLovin e
Mintegral não tiveram o mínimo confirmado; as premissas [I] da seção 4 são para ser trocadas pelos números da Play Console/AdMob.
