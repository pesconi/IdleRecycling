# Plano de entregas — IdleRecycling (nome provisório)

Origem: P1 (jogo idle próprio sobre o kit, 2026-11-22) e P2 (tema reciclagem, terreno que vira parque, 2026-12-06),
em [`decisoes.md`](decisoes.md#decididas). Motor: [`../../studiokit`](../../studiokit/README.md) (pacote
`com.jungledegree.studiokit`, lido pela pasta ao lado). Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`../../studiokit/docs/jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Economia em [`economia.md`](economia.md).
Uma entrega por sessão; cada entrega diz **em qual repositório escreve** e nenhuma roda junto com outra sessão que
escreva no mesmo repositório.

## Painel

- **ORDEM (2026-12-17, pedido do dono, D48): IR.34c (vitrine do parque limpo COMPOSTA para a tela inteira, dois tratamentos A/B para o dono escolher) → IR.35 (pose sentada) → IR.30b (fazenda + AAB 1.1).** O dono reprovou a IR.34b (céu e fundo vazios ocupando metade da tela, robôs amontoados à esquerda).
- **ENTREGA (2026-12-17): IR.34c — vitrine composta A/B (D48) — EM ANDAMENTO.** Diagnóstico e desenho dos tratamentos A e B na retomada da entrega; arte por fábrica de código/Blender (0 € previstos).
- **ORDEM (2026-12-17, pedido do dono, D47): IR.34b (parque limpo como vitrine: tela inteira, câmera sem maquinário, só o botão SAIR embaixo) → IR.35 (pose sentada nos bancos) → IR.30b (fazenda + AAB 1.1).** O dono reprovou a IR.34 (botões tirados sem usar o espaço). Feita (abaixo).
- **ENTREGA (2026-12-17): IR.34b — parque limpo como vitrine: tela inteira, câmera sem maquinário, só o botão SAIR (D47) — FEITA, ACEITE PENDENTE:** [`revisoes-visuais/2026-12-17-ir34b.md`](revisoes-visuais/2026-12-17-ir34b.md) (P1–P20, capturas pt/en × 4 formatos de cada mundo + transição), [`kit-sobe-ir34b.md`](kit-sobe-ir34b.md). `ParkFlow.Showcase`, `PortraitFraming.SolveShowcase` (deslize com ease; corte com movimento reduzido), enquadramento como dado por mundo em `WorldSet`, HUD só com SAIR (≥ 48 dp). EditMode 198/198, isolamento e `check` do simulador PASS; economia e save intactos. OPPO não medido. Pendências visuais (robôs mais espalhados, céu amplo) na revisão. Próximas: IR.35, IR.30b.
- **ORDEM (2026-12-17, pedido do dono, D46): IR.34 (parque limpo sem botão "VER O PARQUE", HUD só com sair, faixa do HUD sem omissões) → IR.35 (integrar a pose sentada do kit nos bancos) → IR.30b (fazenda nos 3 aparelhos + AAB 1.1).** A fazenda e o AAB 1.1 NÃO rodam antes da IR.34/IR.35, porque mudam o HUD e a cena que o gate mede.
- **ENTREGA (2026-12-17): IR.34 — parque limpo sem botão "VER O PARQUE", HUD só com SAIR, faixa sem omissões (D46) — FEITA, ACEITE PENDENTE:** [`revisoes-visuais/2026-12-17-ir34.md`](revisoes-visuais/2026-12-17-ir34.md) (P1–P20, capturas pt/en × 4 formatos; OPPO não medido) e página privada de aprovação: https://claude.ai/artifact/KTnPYo492gcwMKku1SPj9T. Análise: [`analises/ver-o-parque.md`](analises/ver-o-parque.md); kit: [`kit-sobe-ir34.md`](kit-sobe-ir34.md). Aceite: o dono olha e aprova ou pede ajuste. Próxima: IR.35 (pose sentada), depois IR.30b.
- **ORDEM (2026-12-17, pedido do dono, D45): IR.33 (faixa única do HUD: MENU, dinheiro e camada legíveis e sem cara de botão) → IR.30b (fazenda nos 3 aparelhos + AAB 1.1).** A fazenda e o AAB 1.1 NÃO rodam antes da IR.33, porque ela muda o HUD que o gate mede.
- **ENTREGA (2026-12-17): IR.33 — faixa única do HUD: MENU, dinheiro e camada legíveis, sem cara de botão (D45) — FEITA, ACEITE PENDENTE:** [`revisoes-visuais/2026-12-17-ir33.md`](revisoes-visuais/2026-12-17-ir33.md) (P1–P20, capturas pt/en × 4 formatos, OPPO medido: GPU máx. 14,5–15,5 ms, mín. 4,6–5,1 ms, PSS 440–452 MiB) e página privada de aprovação: https://claude.ai/artifact/FSDTxPpWpipETjQYGJA1Xr. Aceite: o dono olha e aprova ou pede ajuste. Sem prova em imagem: botão 2× e "1,2M". Kit: [`kit-sobe-ir33.md`](kit-sobe-ir33.md). Próxima: IR.30b.
- **ORDEM anterior (2026-12-17, pedido do dono): IR.32 (HUD simplificado + botão de voltar ao menu; tela poluída, faixa de ganho/s, rótulo "CAMADA 1 LIMPA" e contador 0/8 parecem botões) → IR.30b (fazenda nos 3 aparelhos + AAB 1.1).** A fazenda e o AAB 1.1 NÃO rodam antes da IR.32, porque ela muda o HUD que o gate mede (sem gasto da fazenda).
- **ENTREGA (2026-12-17): IR.32 — HUD limpo, voltar ao menu, bibopzis brincando no terreno limpo, botão sem costura (D44) — FEITA, ACEITE PENDENTE:** [`revisoes-visuais/2026-12-17-ir32.md`](revisoes-visuais/2026-12-17-ir32.md); página privada https://claude.ai/artifact/T6kaQg3bLnqe6XtF8mbxhj. **Resultado:** saíram 0/8, placa da camada e ganho/s (informação virou legenda ou tarja sem relevo); botão MENU no jogo; terreno limpo para a linha e os bibopzis passeiam, sentam e jogam bola; a renda com terreno limpo era efeito colateral (a linha seguia aceitando trabalho entre o fim do lote e o toque em VER O PARQUE), corrigida sem mexer em economia nem save ([`analises/dinheiro-com-terreno-limpo.md`](analises/dinheiro-com-terreno-limpo.md)); costura dos botões = bordas 9-slice sobrepostas e brilho com borda dura em sprites pequenos, corrigida na fábrica para todos. EditMode 192/192, isolamento, configure, capturas e `check` PASS; gasto 0,00 €; kit em [`kit-sobe-ir32.md`](kit-sobe-ir32.md). **Não medido:** OPPO e fazenda (movimento P11/P12/P14 e P20). **PRÓXIMA:** IR.30b — fazenda nos 3 aparelhos + AAB 1.1.
- **ENTREGA (2026-12-17): IR.30 — gate de desempenho + AAB 1.1 — PARCIAL (OPPO medido; fazenda e AAB passam para a IR.30b depois da IR.32; login da fazenda segue pendente):** [`revisoes-visuais/2026-12-17-ir30.md`](revisoes-visuais/2026-12-17-ir30.md). **OPPO medido** (desbloqueado): protocolo histórico GPU máx. 14,4–17,4 ms (≤ 22), mín. 4,7–7,2 (≤ 11), CPU ≤ 9,3 (≤ 11), alocação no padrão; **PSS 449–463 MiB, acima do alarme de 450 (era 426–433 na IR.15e): registrado, a investigar, não bloqueia (D30)**; pior caso `-irWorld 2` com CPU 11,7–14,2. Movimento (P11/P12/P14) segue inferência; P20 passa na captura. **Fazenda NÃO rodou:** o gcloud pediu nova autenticação (`gcloud auth login`, ato do dono); gasto 0,00. **AAB 1.1 preparado:** `bundleVersion` 1.1 e `versionCode` 2 em `ProjectSettings`; save, economia e `LineTuning` intactos desde a 1.0 (diff conferido); notas de versão pt/en em [`loja/notas-de-versao-1.1.md`](loja/notas-de-versao-1.1.md). **O AAB assinado é gerado pelo dono** (`Tools\store\build-signed-aab.ps1`, passo 4 de [`loja/passo-a-passo.md`](loja/passo-a-passo.md)), só depois da fazenda 3 de 3. EditMode 193/193, isolamento, configure e `check` PASS. O app `com.jungledegree.junktopark.dev` ficou instalado no OPPO (a remoção foi bloqueada pelo modo automático). IR.31 aceita (D43). **PRÓXIMA:** terminar a IR.30 (rodar a fazenda depois do login), conferir PSS.

- **ENTREGA (2026-12-17): IR.31 — HUD do jogo a correr no estilo B (D42, pedido do dono: "Abre a IR.31", 2026-12-17) — FEITA e ACEITA ("Aprovo", D43, 2026-12-17):** [`revisoes-visuais/2026-12-17-ir31.md`](revisoes-visuais/2026-12-17-ir31.md): placas creme em estilo B, toque 136 un. (≥ 48 dp), balão do vilão fora do rosto em 16:9, cadeado nos bloqueados; EditMode 193/193, isolamento e `check` PASS, gasto 0,00 €; **desempenho no OPPO não medido** (saiu do USB após o build; APK dev pronto em `C:\temp\idlerecycling\ir31\app-dev.apk`); kit em [`kit-sobe-ir31.md`](kit-sobe-ir31.md). PRÓXIMA: IR.30 — gate na fazenda + AAB 1.1 (`versionCode` 2), que fica DEPOIS da IR.31. **IR.29 (revisão visual final) — FEITA, ACEITE PENDENTE:** [`revisoes-visuais/2026-12-16-ir29.md`](revisoes-visuais/2026-12-16-ir29.md): liberada com ressalvas; corrigido o balão de fala sobre as faixas do topo em 16:9; **não medidos** (OPPO com tela bloqueada): movimento P11/P12/P14, P20 na mão e PSS; HUD de jogo no estilo antigo é decisão do dono (proposta IR.31). Gasto 0,00 €. **Kit:** [`kit-sobe-ir26.md`](kit-sobe-ir26.md), [`kit-sobe-ir27.md`](kit-sobe-ir27.md), [`kit-sobe-ir27c.md`](kit-sobe-ir27c.md) e [`kit-sobe-ir28.md`](kit-sobe-ir28.md) (pedido de K.x; esta sessão não edita o `studiokit`).
- **IR.27c (2026-12-16): telas internas recompostas no estilo B (D39) — FEITA e ACEITA (D40).** Loja (4 abas), álbum, ajustes, mundos e equipe refeitos como a prova B da IR.27b: cabeçalho com voltar, título 3D e sementes; painel kraft; cartões de lista com figura, valor e ação em placa e estados por forma (comprar verde, sem saldo cinza com preço tijolo, em uso com selo, bloqueado, MÁX). `InnerFrame`/`InnerCards` (Editor) montam; `InnerSkin` pinta os três avisos (parque, volta ao jogo, peça nova), que não foram recompostos. Revisão P1–P20 em [`revisoes-visuais/2026-12-16-ir27c.md`](revisoes-visuais/2026-12-16-ir27c.md) com os limites conhecidos; página privada com as capturas (pt/en, 4 formatos). EditMode 193/193, isolamento PASS, `check` PASS, gasto 0,00 €. Economia e save não mudam.
- **IR.28 (2026-12-16): família de ícones — FEITA e ACEITA ("Aprovo, abre a IR.29", D41, 2026-12-16).** 13 ícones novos pintados por código (música, sons, vibração, escudo, chapéu, paleta, brilho, presente, moeda, bandeira, interrogação, robozinho+, moeda+), 25 na família, sem texto; aplicados em ajustes, abas e bônus da loja, álbum, missão, capas "?", placas de privacidade e na moeda/semente em texto (agora as da família). Revisão em [`revisoes-visuais/2026-12-16-ir28.md`](revisoes-visuais/2026-12-16-ir28.md); kit em [`kit-sobe-ir28.md`](kit-sobe-ir28.md); gasto 0,00 € (sem IA nem pacote, sem entrada em `licencas.md`). Economia e save intactos. Movimento e P20 seguem inferência.
- **IR.27d (2026-12-16): pendentes da IR.27c — FEITA e ACEITA ("Sim aprovado", D40, 2026-12-16).** Avisos (parque, volta ao jogo, peça nova) no estilo B, listas altas repartidas (`ListSpread`), faixa atrás do cabeçalho, placa de mundo bloqueado (não vista em captura [I]) e privacidade ancorada. Revisão em [`revisoes-visuais/2026-12-16-ir27d.md`](revisoes-visuais/2026-12-16-ir27d.md); kit em [`kit-sobe-ir27d.md`](kit-sobe-ir27d.md). Movimento e P20 seguem inferência (sem aparelho). IR.28 (ícones) segue depois do aceite.
- **IR.27b (2026-12-16): refação das telas internas pelo mesmo processo do painel — prova A/B FEITA, ACEITE PENDENTE.** Diagnóstico por tela em [`analises/telas-internas.md`](analises/telas-internas.md), sistema das telas internas na seção 11 de [`style-guide.md`](style-guide.md), prova A/B de loja e álbum (4 formatos × pt/en) com revisão P1–P20 em [`revisoes-visuais/2026-12-16-ir27b.md`](revisoes-visuais/2026-12-16-ir27b.md) e página privada para a escolha. Nenhuma outra tela foi refeita antes da escolha. Economia e save não mudam.
- **IR.27 (2026-12-16): telas internas no estilo B — NÃO ACEITA (D38: "Tá muito ruim e destoando totalmente do que fizemos na dashboard").** Trocou só a pele sobre os layouts antigos; a IR.27b refaz a composição. Loja/melhorias (abas, cartões, linhas, COMPRAR), álbum, ajustes, mundos, equipe, aviso de volta, cartão do parque e modal de peça nova: cartões viram placas B, botões viram placas (verde ação, ouro recompensa, creme), corpo em Baloo 2 SemiBold, toque 0,94 e entrada com `ReduceMotion`; `InnerSkin` (Editor) faz isso depois do kit montar a tela. Revisão P1–P20 em [`revisoes-visuais/2026-12-16-ir27.md`](revisoes-visuais/2026-12-16-ir27.md) e página privada com as capturas. EditMode 193/193 (dois testes defasados da IR.26 corrigidos), isolamento PASS, `check` PASS, gasto 0,00. OPPO: não medido (ver revisão).
- **IR.26 (2026-12-16): painel inicial no estilo B — FEITA e ACEITA ("Aprovo", D37, 2026-12-16).** D36 (escolha B e download da fonte), fonte Baloo 2 Medium/SemiBold com licença lida e registrada, painel portado (placas, título em dois blocos com zona livre em 16:9 por proporção da tela, toque 0,94, pulso de ganho, PLAY respira, movimento reduzido, textos pt/en), `HomeJuice`/`PressFeedback`/`ReduceMotion`, revisão P1–P20 em [`revisoes-visuais/2026-12-16-ir26.md`](revisoes-visuais/2026-12-16-ir26.md) e página privada com as capturas. EditMode 193/193, isolamento PASS, `check` PASS, gasto 0,00 €. **OPPO:** build de medida instalado e removido, mas o aparelho estava com a tela bloqueada, então **não há medida válida** (o PSS 207 MiB lido era da tela de bloqueio); repetir desbloqueado na IR.29/IR.30. Aberto: em 16:9 a cena fica um pouco menor e mais enevoada (distância máxima 1,8); movimento só se prova no aparelho.
- **IR.25 (2026-12-16): prova de estilo A/B do menu — CONCLUÍDA, aceite do usuário pendente** (escolher A ou B). `docs/style-guide.md`, `docs/referencias.md`, ferramenta de Editor `StyleProof` (`JungleDegree.IdleRecycling.Editor.StyleProof.RunAndQuit`, 22 capturas em `C:\temp\idlerecycling\shots-ir25\`), revisão P1–P20 em [`revisoes-visuais/2026-12-16-ir25.md`](revisoes-visuais/2026-12-16-ir25.md) (liberada como prova de estilo; abertos: fonte de corpo, 16:9 título sobre o personagem, juice só especificado). Gasto 0,00 €. Recomendação da sessão: B.
- **IR.24 (2026-12-16): padrão visual profissional e gasto sem teto (só documentos).** D35: acabou o teto de 15 € da D29; cada gasto tem motivo, previsão antes e real depois em [`gasto-ia.md`](gasto-ia.md); padrão de arte v2 do estúdio (checklist P1–P20, revisão visual) no `CLAUDE.md` (regras 3–6); D-A e D-B do menu RESOLVIDAS. Conta, assinatura e pagamento continuam do usuário.
- **IR.23 (2026-12-16): análise de anúncios pagos — CONCLUÍDA** (só pesquisa, nada gasto): veredito, conta e plano em [`analises/anuncios.md`](analises/anuncios.md); decisões A1–A4 do usuário nas fichas dele.
- **IR.22 (2026-12-16): análise do menu inicial — CONCLUÍDA** (pedido do usuário: acabamento de casual comercial; só documento): [`analises/menu-inicial.md`](analises/menu-inicial.md), com diagnóstico, 4 caminhos e fichas; **atualizada na IR.24**: D-A e D-B resolvidas, teto removido, entregas K.35–K.38/K.40 do estúdio e IR.25–IR.30 do jogo (as antigas IR.23–IR.27 foram renumeradas porque a IR.23 é a análise de anúncios).
- **IR.20 (2026-12-16): o Junk to Park está PUBLICADO na Google Play** (fato dito pelo usuário; https://play.google.com/store/apps/details?id=com.jungledegree.junktopark). Versão 1.0, `versionCode` 1, AAB `JunkToPark-1.0-1.aab` gerado por `Tools/store/build-signed-aab.ps1` e assinado com a chave de upload do usuário. **Publicada direto em produção (IR.21, dito pelo usuário em 2026-12-16):** o mesmo AAB serviu ao teste interno/externo e à produção; o estúdio é de uma pessoa só e essas etapas de teste não são obrigatórias para conta empresarial. **A exceção D27 (save descartável) terminou com a publicação:** formato e chaves do save passam a ser preservados, com migração e teste de compatibilidade (T61); próxima versão pede `versionCode` maior que 1. Entrega só de documentos. **Não informado pelo usuário** (não registrado aqui): países, ligação do AdMob à ficha e medida do AAB assinado no OPPO; a IR.14 segue ADIADA (D34), e os dados dela passam a vir da produção.
- **D30 (2026-12-15): a memória (PSS) deixa de ser limite fixo e vira alarme** — o jogo é aprovado pela fazenda de celulares nos 3 aparelhos (app não fecha, sem morte por falta de memória, 30 qps, p95 ≤ 33,3 ms, < 5% > 50 ms); a memória pode variar por faixa pela qualidade adaptativa. Regra 3 do `CLAUDE.md` e `gate-fazenda.md` reescritos; supera em parte a D20. Onde o plano diz "PSS ≤ 450" nas entregas feitas, é histórico.
- **IR.17 (2026-12-15): botão de atualização nunca mostra "+0/s" quando a compra ajuda.** Pedido do usuário com captura do OPPO. Era só formato (o kit arredonda para inteiro abaixo de 1000); economia sem erro. Feita: ganho com decimais abaixo de 10/s (T57). **IR.17b (2026-12-15):** número grande em português com vírgula ("1,79K"), T58. **Aceitas pelo usuário no OPPO em 2026-12-16 (IR.17 e IR.17b, IR.21).**
- **IR.16 (D29, 2026-12-15): áudio com ferramentas externas, antes da loja.** Pedido do usuário: o som sintético "ficou em uma qualidade de jogos antigos anos 80"; autorizada com teto de 15 € no total do jogo (regra 5 do `CLAUDE.md` trocada; [`gasto-ia.md`](gasto-ia.md), acumulado 0,00 €). **Fases A e B feitas; fase C (música no jogo) feita em 2026-12-15 (IR.16c):** 4 faixas em Vorbis mono, uma carregada por vez, troca suave, crédito nos ajustes; fazenda 3 de 3 e OPPO dentro do alarme. **Aceita pelo usuário em 2026-12-15** (ver a ordem decidida abaixo). **IR.16d (efeitos) feita em 2026-12-15:** os 10 efeitos do Kenney no jogo (T56), fazenda 3 de 3; **aceita pelo usuário em 2026-12-15**. Roda sem escrever nos mesmos arquivos da 15a.
- **Ordem decidida (2026-12-15, D26–D28, D34): IR.13 ✔ (aceita) → IR.15 ✔ (15a–15e; aceite do usuário na 15e em 2026-12-15, "IR.15 - A") → IR.16 áudio ✔ (16c música e 16d efeitos aceitas) → IR.17/17b ✔ (aceitas em 2026-12-16) → loja ✔ (publicada direto em produção, IR.20/IR.21; ver "Caminho até a loja" abaixo) → IR.14 (modo infinito) **ADIADA (D34)**, só com dados da produção e com o ok do usuário antes de economia/save. [ordem anterior, superada:
  IR.15 desenho (dashboard, puzzle, álbum; **desenho aceito, escolha A em 2026-12-15**) → implementação da IR.15 (15a–15e, a abrir) → loja (AAB assinado).]** D27: save dos aparelhos de
  teste descartável até a primeira versão publicada (regra 10 ajustada). IR.11 feita (`b1835da`), **ACEITA em 2026-12-15** ("Aprovo a IR.11").
- **Dois pedidos do usuário (2026-12-15), lançamento sem pressa: o AAB assinado só sai depois da IR.12 e da IR.11** ("não temos pressa de
  lançar, prefiro algo bem feito que renda pouco do que algo inacabado que não rende nada"). **IR.12 (D26, feita 2026-12-15, escolha FEITA: "C em duas entregas", 2026-12-15; antes: página https://claude.ai/artifact/KtqrYWpqUSu9HLUo4QKwtG):**
  desenho comparando duas direções para o progresso da limpeza ser perceptível (C híbrido: monte em camadas + modo infinito gerado;
  D só legibilidade), entrega só de desenho, nada muda no jogo. **IR.11 (D25, feita 2026-12-15, ACEITA em 2026-12-15 ("Aprovo a IR.11"; página https://claude.ai/artifact/P2UD1G79c9Uc7L9kZkn1wp e aprovar ou pedir ajuste de tamanho, cor ou posição):** Bibopzi atingido pelo chefe, só legibilidade (aro no golpe, relógio sobre cada atingido, faixa de retratos com contagem); economia intacta.

- **IR.10 feita (2026-12-15): gate de desempenho na fazenda de celulares, PASS nos 3 aparelhos** (D24, T40, T41; regra do estúdio
  em `studiokit` K.32). Rodada 2 (a primeira com o roteiro certo): **A06** quadro p95 35,25 ms (painel de 57 Hz: 2 vsyncs), PSS
  370 MB, 51 quadros com alocação; **A36 5G** 33,34 ms, 338 MB, 54; **Pixel 9** 33,37 ms, 418 MB, 51; nenhum fechou; quadros > 50 ms
  ≤ 0,06%. O A06 só fecha a conta no degrau mais baixo da qualidade adaptativa (GPU p95 24 ms). Detalhes na seção IR.10.
  **IR.8e feita (2026-12-15), **ACEITA em 2026-12-15 ("Aprovo os quatro"; usuário escolheu C1, T44)**; antes: A e B reprovadas; escolher ícone C1 ou C2 em https://claude.ai/artifact/Un6WzK822jrNiRT5F6tmqL (T43). Próximo: o AAB assinado, com o ícone escolhido** (a loja avança: os 3 celulares passaram). **Pendente do usuário:** aceite da IR.8d, e
  ler a T41 (o critério foi lido nos números: p95 ≤ 36 ms e alocação ≤ 1 quadro por segundo; ele pode rever).
- **IR.8d feita (2026-12-15), ACEITA em 2026-12-15 ("Aprovo a IR.8d")** (T39, `a463545`; gate curto no OPPO PASS, decisão do usuário de 2026-12-15). Menu atrás
  de um botão ☰; loja, equipe e ícone com o robô atual (retratos do kit, K.31); os quatro ajustes da IR.9; gráficos da loja
  e ícone refeitos. PSS sem anúncios 416/430/427 MiB; máxima GPU p95 15,3 ms; mínima 5,1 ms; carga 32 ~0,5 ms por passada.
  Página de aceite (privada): <https://claude.ai/artifact/PJWnrQ4CDFj71WxL9kGkDy>. **Pendente do usuário:** aprovar a IR.8d pelas
  capturas; **depois, o AAB assinado dele** (chave, Play Console, AdMob). **Entrega futura a decidir antes da loja:** regra de
  estúdio "gate na fazenda de celulares" (pedido do usuário, 2026-12-15; ver Pendentes em `decisoes.md`).

- **IR.9 feita (2026-12-15), ACEITA em 2026-12-15 ("Aprovo os quatro"; a chave de envio, o AdMob e o Play Console seguem do usuário, só depois da IR.15); antes: o pacote da loja** (T37, T38). Save migrado para
  `com.jungledegree.junktopark.dev`, AAB de conferência, privacidade, declarações, gráficos nos 2 idiomas e
  [passo a passo](loja/passo-a-passo.md). **O gate oficial não foi medido** (OPPO travado): é do aceite da IR.8d.
  **Próximo: IR.8d** (menu atrás de um ícone e o Bibopzi atual na loja; prompt no fim), depois o AAB assinado do usuário.
  Página de aceite (privada): <https://claude.ai/artifact/PNGc7hGEfPX4SzLSFMv9yj>.
  **Pendente do usuário:** conferir o progresso no app "Junk to Park Dev" e remover o antigo; publicar a página de
  privacidade; criar a chave; AdMob.

- **IR.8c feita (2026-12-14): menu e loja na proposta A** (D23, T36). Barra de quatro abas (MUNDOS, LOJA, EQUIPE,
  AJUSTES), loja em vitrine com a figura do item antes de comprar, equipe com quem trabalha e o chapéu, ajustes de
  música, sons e vibração. Preços e save sem mudança. EditMode 136/136, isolamento e economia PASS, capturas nos 4
  formatos e nos 2 idiomas. OPPO: alarme PASS (GPU p95 17,1 ms na máxima e 6,8 ms na mínima, CPU principal ≤ 9,4 ms); PSS sem anúncios 431–444 MiB nas repetições (uma leitura 451) e até 450 MiB com o menu aberto, folga pequena; progresso conferido depois de instalar e abrir pelo ícone. **IR.8c aceita** ("Aprovo a IR.8c, segue", 2026-12-14; página https://claude.ai/artifact/Sm6bPt3LaAxpZYaMSg3w6G). **Próximo: IR.9 — fecho da loja** (prompt no fim
  deste arquivo; a assinatura e o envio são do usuário).

- **Antes da loja, dois pedidos do usuário (2026-12-10):** **IR.8b** prensa evolutiva (5ª melhoria; prensa, fardo e
  caminhão mudando de modelo) e minijogo do conserto, aprovados em 2026-12-09 (D22) e perdidos na troca de maestro; e
  **IR.8c** menu e loja com o que se compra à vista (ficha D23 com propostas de tela). Ordem: ~~IR.8a~~ → ~~IR.8b~~ →
  ~~IR.8c~~ → ~~IR.9~~ → **IR.8d** (pedido de 2026-12-15) → o AAB assinado do usuário.
- **IR.8b aceita (2026-12-14): a Prensa e o minijogo do conserto** (T32–T35). A Prensa é melhoria nova
  (+5% por nível no valor) e ela, o fardo e o caminhão trocam de modelo nos níveis 10, 25 e 50; o conserto das birras
  virou toque no tempo certo (3 acertos). Os mundos 2 e 3 ficaram mais curtos (casual: Praia 49 → 44 min, Ferro-velho
  117 → 100) e o valor por ciclo subiu de × 15 para × 28. Save sem a Prensa carrega no nível 0; o do usuário foi
  conferido no OPPO. Alarme PASS (CPU principal até 11,3 ms em 3 janelas do Ferro-velho). PSS sem anúncios estava acima
  de 450 MB desde antes da entrega: os cartões-postais da galeria passaram a carregar só com ela aberta (T35), agora
  417–444 MB. **Não conferido:** a galeria no aparelho depois da T35, o gate 3× e os 30 min, o APK de release.
  **IR.8b aceita** ("Aprovo a IR.8b, segue", 2026-12-14; página <https://claude.ai/artifact/DqJmNn7VsxUZkvTrGuPkNP>). **Próximo: IR.8c.**

- **IR.8a feita (2026-12-14): os erros vermelhos do console sumiram** (T31). Faltava o módulo
  `com.unity.modules.unitywebrequest`, usado pela telemetria do plugin de anúncios. No OPPO, 5,5 min sem o erro e sem
  console; o APK de release também sem console. O aviso do AssetPackManager continua no logcat, inofensivo. EditMode
  121/121, isolamento e economia PASS. App reinstalado (chave de debug nova) com o save restaurado. **Para a IR.9:** a
  telemetria do plugin agora envia dados ao Google (formulário de segurança de dados e privacidade).

- **IR.8 feita (2026-12-09), ACEITA em 2026-12-15 ("Aprovo os quatro"); antes: o jogo em português e inglês** (T30). Todos os textos (HUD, falas dos 3
  vilões, cartões, loja, mundos) saem de `Resources/Texts/en.txt` e `pt.txt` pelo sistema da K.30; o jogo segue o idioma
  do celular (inglês para quem não usa português). Nomes em inglês: THE DUMP, THE BEACH, THE SCRAPYARD; vilões Big Heap,
  Big Swell e Big Rust (a ficha en-US da loja passou a nomeá-los). Configure (com `TextTableCheck`), EditMode 121/121
  (encaixe dos 4 formatos em cada idioma), isolamento e capturas PASS; gráficos da loja nos dois idiomas em
  `C:\temp\idlerecycling\store8\{en,pt}`. OPPO no pior momento, máxima: pt 9,0 / 17,5 ms e en 8,5 / 17,4 (CPU / GPU p95,
  IR.7: 8,6 / 16,3), 30,3 qps, PSS 540–564 MB com anúncios: sem piora. **Aceite pendente do usuário:** olhar as telas
  nos dois idiomas em <https://claude.ai/artifact/RVBa6RHu5JBvo5GU3C4CS3> e responder "Aprovo a IR.8" (ou o que trocar).
  **Próximo: IR.9 — fecho da loja** (prompt no fim deste arquivo; a assinatura e o envio são do usuário).

- **K.30 feita no kit (2026-12-09): textos por idioma, `studiokit` 0.37.0** (commit `5a5e896`, tag `v0.37.0`; T77 do
  kit). Um arquivo de texto por idioma (`@language xx` e `chave=valor`), o conjunto recusa chave faltando, idioma do
  celular com volta ao inglês, troca sem alocar, `TextBinding` por tela, `ScreenFit.CheckEveryLanguage` e a fonte
  assada com `SdfFontFactory.CharactersOf(set)` mais `TextTableCheck` (glifos). **Próximo: IR.8** (o jogo em português
  e inglês; prompt no fim deste arquivo) → **fecho da loja**.

- **IR.7 feita (2026-12-09), sem AAB: som completo, ícone com os Bibopzis e a ficha da loja "Junk to Park"** (T28).
  O conserto da máquina tem som próprio em cada mundo e o prêmio tem o seu; medido no OPPO com o som novo: PASS (GPU p95
  16,3 / 6,6 ms, PSS 424–437 MB sem anúncios, 547–554 com eles). O **ícone** é um quadro que o jogo desenha: um Bibopzi
  de chapéu de palha trazendo uma caixa, o Montão ao fundo. Gráficos da loja por script (7 capturas, a primeira com a
  equipe), e a ficha em inglês e português em [`loja/`](loja/ficha/en-US.md), conferida pelo kit. **Não feito:** o AAB e as
  capturas finais nos dois idiomas (o jogo ainda só fala português). **Próximo: K.30** (textos por idioma no kit) →
  **IR.8** (o jogo em português e inglês) → **fecho da loja** (AAB com `com.jungledegree.junktopark`, migração do save).
  **Pendência do usuário (no fecho da loja) — superada (IR.21):** o app foi publicado direto em produção, sem teste fechado;
  a assinatura e o envio são sempre dele. Página de aceite (privada):
  <https://claude.ai/artifact/2KjwGZevSionjLYJMnefNm>.

- **IR.5e feita (2026-12-09): gate oficial dos 3 mundos no OPPO e a IR.5c conferida no aparelho** (T27). Dois cortes
  de memória (malhas só na placa de vídeo; chapéus da loja carregados só quando vestidos) tiraram ~40 MB: **sem o
  sistema de anúncios o jogo cabe nos 450 MB** (426 / 435 / 435 MB). Gate 3× em cada ponta, nos 3 mundos: placa de
  vídeo ≤ 18,4 ms na máxima (limite 22) e ≤ 7,1 na mínima (11), folga de celular fraco 0,50–0,57 ms por passada (1,3)
  e 2,3–3,4 ms de CPU no relógio alto (3,7), 30,3 qps sem quadro > 50 ms, alocação igual. **Dois pontos foram ao
  usuário:** **D20** memória com o sistema de anúncios (545–550 MB parado, 568–572 depois de um anúncio, 702 com o
  anúncio na tela) e **D21** CPU principal na máxima 11,2–11,4 ms em 3 de 18 rodadas, quando o Android põe o jogo nos
  núcleos lentos. Conferência pelo ícone: o save do usuário abriu como estava e o MUNDOS mostra o Ferro-velho.
  **D20 e D21 decididas em 2026-12-09 ("A e A"): gate oficial aprovado** (450 MB sem o sistema de anúncios e ≤ 650 MB
  com ele fora do anúncio; CPU principal aprovada pela folga de celular fraco e pelos quadros, 11 ms como alarme e
  13 ms reprova). **IR.5c aceita** ("Aprovo a IR.5c", 2026-12-09). **Próximo: IR.7** (som, ícone e loja).

- **IR.5c feita (2026-12-09), falta só o OPPO: Ferro-velho, Ímã e Ferrugão** (T26). O Ferro-velho é o mundo 3 com
  chão, fundo, luz, lixo de metal e som próprios, revivendo área por área até virar jardim (cerca colorida, bancos,
  girassóis, cata-ventos); o **Ímã** entra na linha só ali (+4% no valor por nível e, do nível 25 em diante, +6% de
  ritmo na linha toda: alivia a parede dos níveis 50–100); o **Ferrugão** (do esqueleto do Montão) faz a birra da
  **sucata rolando**, que amassa uma máquina ("DESAMASSAR!"). A versão da loja vai Lixão → Praia → Ferro-velho → ciclo e
  o menu MUNDOS mostra o Ferro-velho aberto. Economia: mundo 3 em 117,2 min no casual, maior espera 380 s (alvo
  apertou de 8 para 7 min), meta 5,5 milhões de itens, `check` PASS. Save IR3 `W3` sem mudança. **Memória:** só o mundo
  mostrado fica carregado (prefabs em `Resources/Worlds`); antes disso o PSS no OPPO era 590–607 MB; o ganho **não foi
  medido**. EditMode 117/117, isolamento PASS, capturas nos 4 formatos conferidas, APK de desenvolvimento compilado.
  **Não feito (OPPO desconectado):** instalar por cima, alarme por ponta no pior momento do Ferro-velho, PSS e
  conferência pelo ícone; entram como primeiro passo do gate. Página de aceite (privada):
  <https://claude.ai/artifact/PxT82EcrKpTshAn1VfdRQQ>. **Próximo: IR.5e** (fecho da IR.5c no OPPO e gate oficial, antes da IR.7).

- **IR.5b aceita (2026-12-09, "Aprovo a IR.5b"): Praia, Lavadora, Marolão, menu de mundos e chapéus** (T25).
  A Praia é o mundo 2 com chão, céu, luz, lixo e música próprios, revivendo área por área (coqueiros, guarda-sóis,
  espreguiçadeiras, poça de maré, gaivotas); a **Lavadora** entra na linha só ali (o item lavado vale mais); o
  **Marolão** (do esqueleto do Montão) faz a birra da **onda**, que encharca uma máquina ("SECAR!"). Galeria virou
  **MUNDOS**: postal, vezes limpo, recorde em tempo ativo, Sementes de jogar de novo e "JOGAR"; recorde novo paga bônus
  uma vez por faixa. A versão da loja vai Lixão → Praia; o Ferro-velho aparece fechado. Loja: os 4 chapéus da K.27 em
  ordem, a equipe usa o escolhido. Economia: Praia 49,0 min no casual, `check` PASS. Save IR3 `W3` (W2/W1 carregam).
  EditMode 111/111, isolamento PASS, capturas nos 4 formatos. OPPO pelo ícone: o save do usuário virou `W3` sem perda
  (35 Sementes, níveis 50/51/52). Alarme no pior momento da Praia: GPU 17,4 / 7,8 ms (limites 22 / 11), CPU principal
  ≤ 10,1 ms, 30,3 qps sem picos. **Atenção:** PSS 591–597 MB (+~55 MB, chapéus e Praia [I]), para o gate antes da loja.
  Página de aceite (privada): <https://claude.ai/artifact/SQdJM9uKgzTV3f2fXGnLge>. **Próximo: IR.5c** (Ferro-velho).

- **IR.5a feita (2026-12-08): o laço da D18** (T23). Fim de mundo → cartão do parque com as Sementes, "2× com anúncio"
  e "recomeçar"; a fábrica recomeça do zero no próximo mundo aberto. Sementes dão +2% de dinheiro para sempre; loja
  (+1 Bibopzi no começo, dinheiro +25%) e galeria de parques (postal renderizado da própria cena) no botão à esquerda do
  dinheiro. Economia dos 3 mundos como dado: casual 12,2 / 46,2 / 115,5 min, o recomeço rende 1,2–3,1× mais níveis nos 3
  primeiros min, `check` PASS. A versão da loja abre só o Lixão (os outros entram com a arte na IR.5b/5c) e cicla nele;
  `-irAllWorlds` abre os três num build de desenvolvimento. Save IR3 com migração do IR2: o save do OPPO
  (terreno 3 antigo a 98%) virou Lixão ciclo 2, mesmos níveis e dinheiro, 35 Sementes e 2 parques na galeria. Alarme no OPPO: GPU 17,6 / 7,2 ms (limites 22 / 11); a CPU principal passou de 11 ms (até 12,3) depois de ~30 s, nos núcleos econômicos (T21, T23 [I]): fica para o gate antes da loja, junto do PSS.
  Página de aceite (privada): <https://claude.ai/artifact/AegVkxeA3tts5TwxDdeKX6>. **Próximo: IR.5b** (Praia e Lavadora).

- **IR.6 aceita (2026-12-08): anúncio 2× e ganho offline** (T22). Botão "2×" dourado ao lado do
  dinheiro (anúncio de teste do Google, 2× do dinheiro por 2 min, 20 por dia, 5 min entre ofertas) e o cartão "Enquanto
  você estava fora..." com "2× com anúncio". Conferido no OPPO pelo ícone com o save do usuário; alarme da GPU sem
  disparar. **Atenção para o gate antes da loja:** o SDK de anúncios leva o PSS a 524–539 MB (limite 450); a Unity
  continua em 391 MB (T22). Página de aceite (privada): <https://claude.ai/artifact/5RspEtJEtsPgRjSCQstLzg>.
  (O próximo passou a ser a IR.5a, pela D18.)
- **Marco feito (2026-12-08): gate oficial do terreno 1 no OPPO com folga para celular fraco** (D16, T21). Pior
  momento, 3× em cada ponta: máxima GPU p95 ≤ 17,1 ms (limite 22), mínima ≤ 6,1 (limite 11), mínima no relógio cheio
  ≤ 0,59 ms por passada (limite 1,3, ~25× de folga para um celular de entrada), automático sempre no degrau máximo;
  CPU principal ≤ 11,0 ms (no limite numa rodada, por núcleos econômicos [I]); quadros a 30,3 qps sem picos;
  PSS 391–419 MB (o salto de 266 MB era a memória da GPU entrando na conta, T21). 30 min no automático dispensados pelo usuário (prioridade é lançar rápido); a rodada longa de 22 min ficou no degrau máximo, a 29–31 °C, sem limite por calor. Save do usuário
  preservado e conferido pelo ícone.
- **IR.4h aceita (2026-12-08): clareza e birra** (D12, D13, D14; T20). Cada botão mostra quanto
  a compra rende agora ("+X/s") ou "NÃO AJUDA AGORA"; o topo mostra o dinheiro real por segundo. A birra custa e paga:
  protegeu a tempo, lixo dourado por 15 s; não protegeu, Bibopzis amassados na oficina (30–60 s) e uma máquina soterrada
  até um toque em "DESENTUPIR!"; nunca perde nível nem Bibopzi. O Montão fala em balão e vira uma ilha florida no parque.
  OPPO no pior momento (+ lixo dourado, máquina soterrada e oficina): GPU p95 16,0–16,1 ms na máxima e 5,4–5,7 na mínima, CPU
  principal ≤ 10,0 ms, alarme sem disparar. Save do usuário preservado (terreno 2, mesmo formato). Página de aceite
  (privada): <https://claude.ai/artifact/RSs8sxhQCRioM8FagufWw9>. **Aceite:** o usuário aprovou no OPPO ("Aprovo a IR.4h", 2026-12-08).
- **IR.4b ampliada aceita (2026-12-08): o terreno revive** (D6; D11 "A+"; T19). Cada área limpa
  traz a grama do meio para fora e as suas peças com um pulinho, e a festa discreta (D15: 2 borboletas pequenas que pousam na área e um som curto); um
  laguinho nasce com a área 5 e o lago grande fica para o "Ver o parque"; o fundo esverdeia e o céu fica azul com a
  limpeza. OPPO no pior momento (100% + birra + as 8 festas + a revelação), já com a D15: GPU p95 16,5–16,7 ms na máxima e
  6,0–6,2 na mínima (degrau novo sem tufos, canteiros e véu do cartão), CPU principal ≤ 8,3 ms, alarme sem disparar. **Atenção:** o
  PSS do OPPO subiu de ~266 MB para 403–451 MB de um dia para o outro com o mesmo código (causa achada no marco: a
  memória da GPU passou a contar, T21). Página de aceite (privada): <https://claude.ai/artifact/EbiDZ1f6gCbwfMCenpc6ea>. **Aceite:** o usuário aprovou no OPPO
  ("Aprovo a IR.4b", 2026-12-08).
- **IR.4f aceita (2026-12-07):** o usuário aprovou ("Aprovo a IR.4f"). Máquinas vivas (T18): funil que tosse a cada item, travessas andando
  na esteira, rolos do triturador girando com lixo dentro, placa e volante da prensa descendo no bloco, mesa de fardos
  2 × 2 × 2 entre a prensa e o caminhão, fardos pulando um a um. Alarme do OPPO sem disparar (máxima 15,7–15,8 ms,
  ×1,0 da IR.4e; mínima 5,2 ms). **Ajuste depois da primeira olhada do usuário:** sem a nuvem de poeira do funil; a
  tela mostra no máximo 2 itens/s (cada item vale vários; a esteira não lota mais) e o caminhão leva 12 fardos e vai e
  volta mais rápido (nenhum fardo some); só visual, economia igual (T18). Página de aceite (privada): <https://claude.ai/artifact/GtnTHCsm4UyJw99zkhMQUV>.
- **IR.4e aceita (2026-12-07):** o usuário aprovou ("Aprovo a IR.4e"). Campo maior com céu (D10 "B+", T17): linha
  presa logo acima do dinheiro, Montão 2,5 m para trás, 8 áreas, viagem por área; céu com montanhas por código do
  estúdio. Primeiro parque no OPPO em 13,48 min; alarme do OPPO sem disparar (máxima ×1,10, mínima ×1,07).
- **IR.4d aceita (2026-12-07):** o usuário aprovou ("Aprovo a IR.4d"); a **IR.4c fica aceita junto** (o laço dela
  está dentro da linha em U que o usuário jogou). A falta de folga da GPU virou a **D8** (qualidade adaptável).
- **IR.4g feita (2026-12-07):** qualidade adaptável (T16); no Xiaomi 9/9 gates PASS (máxima GPU ≤ 11,1 ms, mínima
  ≤ 7,7) e 30 min no automático sem cair de velocidade; no OPPO o alarme de referência (D9) e o build da loja.
- ~~Pendências curtas da IR.4g~~ (save no disco a cada 10 s e a cada compra; tela sem apagar): feitas na IR.4e
  (commit `fce6c3e`).
- **Regra do aceite no aparelho (aprendida na IR.4):** a conferência no celular sempre abre o app **pelo ícone, sem
  argumentos de lançamento**, olha a tela (captura) e toca num botão. Medir pelo adb com o jogador automático não basta:
  a IR.4 passou no gate com a tela preta e sem toque, e só o usuário viu.
- **IR.3 aceita** (A1): capturas aprovadas pelo usuário, gate 3× PASS com MSAA 2×. Sem aceite pendente.
- **Pedidos ao kit (K.x):** (1) os quatro chapéus da ficha D1 no `com.jungledegree.studiocast` (capacete de obra
  primeiro; até lá o chapéu `base` com a pintura "Obra", T9; é a K.27 do kit); ~~(2) movimentos do Bibopzi~~ feito
  como **K.26** (kit 0.31.0, studiocast 0.3.0, em uso desde a IR.4c, T12); ~~(3) termos deste jogo na lista de
  isolamento do `TestProject`~~ entraram na K.26; (4) `UiBuilder.Label` sem o `spriteAsset` dos ícones (o `Caption` põe;
  o jogo põe à mão nos números de ganho) e um `EventSystem` com o módulo do Input System montado pelo kit junto do
  canvas (o jogo monta o seu desde a correção da IR.4); (5) quadros de "carregar de costas" com a caixa visível (hoje
  ela some atrás do corpo; o jogo desenha a sua sobre os ombros, T13); (6) a **qualidade adaptável** da IR.4g
  (`QualityLadder` puro e o componente que lê o `FrameTimingManager` e aplica os degraus, T16) como peça genérica do
  kit, com os degraus e a lista de detalhes como dado de cada jogo (o kit nunca cita este jogo). (7) **acessórios por figura** no
  `studiocast` (algo preso a um ponto da figura animada, como costas e pés): a IR.5d desenha a mochila e o tênis como
  modelos do jogo em lote, presos à posição e ao rumo de cada Bibopzi (T24); serve também aos chapéus da K.27.
- **Decisões decididas recentes:** **D16** gate oficial no OPPO com folga para celular fraco (2026-12-08, substitui a D9); **D14** por que limpar, o Montão e os mapas (2026-12-08); **D11** o que o terreno limpo vira no mapa 1, "A+" (2026-12-07); **D10** campo maior com céu, "B+" (2026-12-07); 
  **D8** qualidade adaptável, GPU ≤ 22 ms na máxima e ≤ 11 ms na mínima (2026-12-07, supera a D7;
  [`decisoes.md`](decisoes.md#decididas)). **Pendentes do usuário:** D2 nome na loja e application ID, D3
  mercado e idioma ([`decisoes.md`](decisoes.md#pendentes)); **D20** e **D21** decididas em 2026-12-09 (A e A).
- **Aparelho de teste (D16, 2026-12-08, substitui a D9):** o **OPPO CPH2791** no dia a dia e no gate oficial, com
  os limites da T21 (a folga do celular fraco é medida no relógio cheio com `-irGpuLoad`). O Xiaomi saiu.
- **O que vai exigir o usuário:** o OPPO conectado e desbloqueado, com a tela sem
  apagar, em toda entrega; D2 e D3 antes da loja.
- **Aceites pendentes:** (nenhum de entrega; IR.13 aceita em 2026-12-15, "Aprovo IR.13"); da IR.9 só as ações do usuário (chave de envio, AdMob, Play Console; depois da IR.15). IR.7, IR.8, IR.9 e IR.8e aceitas em 2026-12-15 ("Aprovo os quatro"), a IR.11 também ("Aprovo a IR.11"). IR.8b e IR.8c aceitas em 2026-12-14. IR.5c, IR.5b, IR.5d e IR.5a aceitas em 2026-12-09; IR.6, IR.4h e IR.4b aceitas em 2026-12-08; IR.4c, IR.4d, IR.4e e IR.4f aceitas em 2026-12-07; a IR.4g não muda o que o
  usuário vê na máxima.
- **Feitas:** ~~IR.1~~ projeto Unity sobre o kit, regras, plano e curva de economia dos terrenos 1–3 com simulador
  (2026-12-06). ~~IR.2~~ ficha de arte com 9 prévias por código do estúdio e a ficha D1 ao usuário (2026-12-06).
  ~~IR.3~~ cena de palco no padrão de arte, nos 4 formatos, APK de desenvolvimento, gate 3× PASS, capturas aprovadas
  (2026-12-06, A1). ~~IR.4~~ fatia jogável do terreno 1 e correção da tela preta (2026-12-06; substituída pela D4).
  ~~K.26~~ (no kit) movimentos do Bibopzi. ~~IR.4c~~ laço da D4 com os movimentos do kit, primeiro parque em 13,75 min
  no celular, gate 3× PASS (2026-12-06; aceita em 2026-12-07). ~~IR.4d~~ linha em U, caminhão e arremesso do
  Bibopzi, primeiro parque em 14,85 min no celular, gate 3× PASS sem folga na GPU (2026-12-07; aceita em 2026-12-07).
  ~~IR.4g~~ qualidade adaptável (D8, T16), gate nas duas pontas e 30 min no Xiaomi, alarme do OPPO (2026-12-07).
  ~~IR.4e~~ campo maior com céu (D10, T17), primeiro parque em 13,48 min no OPPO (2026-12-07; aceita em 2026-12-07).
  ~~IR.4f~~ máquinas vivas e mesa de fardos (D6, T18), alarme do OPPO sem disparar (2026-12-07; aceita em 2026-12-07).
- **Ordem:** ~~IR.1~~ → ~~IR.2~~ → ~~(K.v4f no kit)~~ → ~~IR.3~~ → ~~IR.4~~ fatia jogável (substituída pela D4) →
  ~~(K.26 no kit)~~ movimentos do Bibopzi → ~~IR.4c~~ laço da D4 → ~~IR.4d~~ linha em U e arremesso (D5) →
  ~~IR.4g~~ qualidade adaptável (D8) → ~~IR.4e~~ campo maior com céu (D10) → ~~IR.4f~~ máquinas vivas (D6) →
  ~~IR.4b~~ ampliada: o terreno revive e céu com montanhas, só visual (D6; festa discreta, D15) → ~~IR.4h~~ clareza e
  birra (D12, D13, D14: ganho de cada melhoria; lixo dourado, conserto e máquina soterrada; falas do Montão) →
  ~~marco~~ gate do lote de arte no OPPO (D16, T21: folga para celular fraco) → **pela D17 (lançar rápido):**
  ~~IR.6~~ anúncios premiados e offline → **pela D18:** ~~IR.5a~~ o laço (recomeço, Sementes, loja, galeria, ciclo) → ~~IR.5d~~ equipe, loja e ganchos (D19: Mochila/Tênis, pinturas e especiais, missões, achados, birra ativa, ritmo) → ~~IR.5b~~ mundo 2 Praia (Lavadora) e menu de mundos (D19) → ~~IR.5c~~ mundo 3 Ferro-velho (Ímã; falta o OPPO) → **IR.5e** fecho da IR.5c no OPPO e gate oficial → IR.7 loja
  (gate oficial só antes dela). Temas e chefes próprios (D14) em atualizações depois do lançamento.

---

## Caminho até a loja

Ordem (D34, ajustada na IR.21): IR.17/17b ✔ → o que está abaixo → produção ✔ → IR.14 só com dados da produção. Lista conferida em `docs/loja/passo-a-passo.md`, `docs/loja/declaracoes.md` e `Tools/store/`; nada aqui é segredo.

**PUBLICADO em 2026-12-16 (IR.20):** https://play.google.com/store/apps/details?id=com.jungledegree.junktopark, versão 1.0 (`versionCode` 1), AAB `JunkToPark-1.0-1.aab` assinado com a chave de upload do usuário, informação dada por ele. O que resta abaixo da lista do usuário vale só para o que ele ainda não tiver feito; **Direto em produção (IR.21, dito pelo usuário em 2026-12-16):** o mesmo AAB `JunkToPark-1.0-1.aab` (código 1) foi usado para o teste interno/externo e para a produção; o estúdio é de uma pessoa só e essas etapas não são obrigatórias para conta empresarial. O que o usuário não disse (países, ligação do AdMob à ficha, medida do AAB assinado no OPPO) não foi informado.

**Do agente**
- **Save malformado `~P1:` (T54): FEITO na IR.18 (T59)** — o trecho malformado cai em álbum vazio e o resto do save fica.
- **Gate da fazenda D24 de marco: FEITO na IR.19 (T60)** — PASS nos 3 aparelhos na 1ª rodada; **medida T38 no OPPO: FEITA** com o SDK real e anúncios de teste (PSS acima do alarme, sem bloqueio); falta só, se o usuário quiser, a medida do AAB assinado com os IDs reais.
- **Revisão de segurança e `/simplify` finais: FEITOS na IR.19** (um defeito real em `GainNumber`, corrigido).
- **Nota do Firebase Test Lab:** desligamento em 2027-09-30; a migração do gate para o Developer Device Platform é pendência do estúdio, não bloqueia a loja.
- **Textos e arte da ficha:** já existem `docs/loja/ficha/en-US.md` e `pt-BR.md` (conferidos por `Tools/store/check_listing.py`) e os gráficos de `Tools/store/store_graphics.py`; **FEITO na IR.19:** textos com álbum e música, gráficos refeitos (8 capturas, a nova é `08-album`) em `C:\temp\idlerecycling\ir19\graficos`; copiar para `loja\graficos` na hora de subir. A página de privacidade está em `docs/loja/site/junk-to-park/`.

**Somente do usuário** (a sessão nunca entra no Play Console nem no AdMob, nem aceita termos; detalhes no `passo-a-passo.md`)
- Publicar a página de privacidade no site do estúdio (passo 1).
- Criar a **chave de upload** e guardá-la com a senha também fora deste PC (passo 2).
- **AdMob:** criar o app e o bloco premiado, a mensagem de consentimento e o arquivo de IDs fora dos repositórios (passo 3).
- ~~Rodar o script do **AAB assinado** com as senhas dele (passo 4).~~ **FEITO** (AAB 1.0, `versionCode` 1).
- **Play Console (app publicado em 2026-12-16):** criar o app, aceitar os termos, responder o conteúdo do app com `declaracoes.md`, ficha e gráficos, teste interno/externo com o mesmo AAB e produção (feito; o teste fechado de 12 testadores por 14 dias não foi exigido, IR.21). Ligar o AdMob à ficha depois de publicado (passo 6).

## Entregas

### IR.1 — Projeto, regras, plano de entregas e curva de economia (feita em 2026-12-06)

- **Repositório:** este.
- **Feito:** projeto Unity 6000.6.7f1 (URP, Android, retrato, Input System, kit por `file:`), assemblies
  `JungleDegree.IdleRecycling` (+ `.Economy`, `.Editor`, `.Tests`), cena de entrada vazia, configuração repetível
  (`ProjectSetup.ConfigureAndQuit`), lista de isolamento (T3), `CLAUDE.md`, perfil do maestro, este plano, registro de
  decisões (P1, P2, T1–T7) e a economia: modelo da linha, números, simulador e curva dos terrenos 1–3
  ([`economia.md`](economia.md)).
- **Aceite:** compila em batchmode; EditMode PASS; isolamento do kit PASS com a lista do jogo; `dotnet run --project
  Tools/economy-sim -- check` PASS; nada de cubo cinza entregue.
- **Resultado:** configuração em batchmode PASS (kit 0.30.0 na pasta ao lado), EditMode 7/7, isolamento do kit PASS
  com a lista do jogo, `check` da economia PASS (primeiro parque aos 11,8 min no jogador casual; terreno 2 aos 25,5;
  terreno 3 aos 79,7; 16 h de relógio jogando em sessões). Aberto para a IR.5: parede no terreno 4 (~8,5 h ativas).
  O perfil do maestro (`.claude/sessao.md`) foi escrito por esta entrega e gravado pela sessão do maestro (a pasta
  `.claude` não aceita escrita de sessão filha).

### IR.2 — Ficha de arte do jogo (D1) (feita em 2026-12-06; D1 esperando o usuário)

- **Repositório:** este (documento e prévias); nada no kit.
- **O quê:** uma página (`docs/ficha-de-arte.md`) com imagens de prévia feitas por código do estúdio (sem IA externa),
  no padrão de [`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md) e
  [`guia-de-estilo-figurinha.md`](../../studiokit/docs/guia-de-estilo-figurinha.md):
  - **vilão/alvo com rosto e corpo**: o monte de lixo do terreno não pode ser "um objeto" (padrão, seção 1, item 4):
    propor 2–3 caminhos (ex.: o monte é alguém, com cara e braços, que encolhe e reage a cada fardo; ou um dono do
    lixão com quina e acento quente);
  - as **pinturas e chapéus dos Bibopzis** neste jogo (ex.: macacão e capacete de obra), sem copiar os do jogo de
    corrida; as figuras finais vêm da K.v4f;
  - **as máquinas** (funil, esteira, triturador, prensa) e como mudam de modelo nos níveis 10/25/50 (silhueta, metal
    com chanfro e rebite, maior a cada modelo);
  - **paleta e luz do primeiro terreno** e o "depois" (o parque), lado a lado;
  - **fonte** (gorda, arredondada, licença livre registrada), **tom do som** e **público** (13+ com humor, sem cara de
    infantil na loja).
- **Aceite:** a ficha vai ao usuário pelo celular como D1 (`~/.claude/skills/maestro/decisao.md`), com as imagens numa
  página privada; a resposta é registrada em `decisoes.md`. Nenhuma prévia mostrada tem item da lista "low-cost"
  (padrão, seção 1).
- **Exige o usuário:** decidir a D1.
- **Resultado:** [`ficha-de-arte.md`](ficha-de-arte.md) com 9 prévias em [`ficha-de-arte/`](ficha-de-arte/) (três
  caminhos de vilão com três reações cada, as 4 máquinas nos modelos dos níveis 1/10/25/50, itens da linha, chapéus e
  pinturas dos Bibopzis, terreno 1 antes e depois, fonte e interface), feitas por `Tools/blender/` sobre a fábrica de
  modelos do kit (36 modelos, `run.sh` PASS determinístico; decisão T8). Conferidas contra a lista "low-cost" pela
  sessão e por um revisor independente (fable), que achou letras B/C trocadas, suporte de chapéu em cubo, árvores lisas,
  rosto pequeno no fim, duas esteiras na linha e fonte sem hash; tudo corrigido. Página privada para o celular:
  https://claude.ai/artifact/2ABgxBDKeiYyEa1RpYZraP. Ficha D1 completa em [`decisoes.md`](decisoes.md#pendentes).
  Para a IR.3: os modelos aprovados viram dados do jogo com orçamento de triângulos (o triturador do nível 50 tem ~24 mil
  na prévia); a fonte vem da origem com hash e licença ao lado.

### K.v4f — O personagem do estúdio como pacote de conteúdo (no `studiokit`; dependência)

- **Repositório:** `studiokit` (entrega do plano do kit, com o perfil e o aceite de lá). Este plano só registra o que
  o jogo precisa: o modelo, as figurinhas, os rostos, as pinturas e os chapéus do personagem do estúdio (os Bibopzis)
  como conteúdo do kit, para este jogo vestir sem copiar nada do jogo de corrida.
- **Junto:** os termos deste jogo na lista de isolamento do `TestProject` do kit (T3).

### IR.3 — Cena de palco (feita em 2026-12-06; gate 3× PASS; aceita em 2026-12-06, A1)

- **Repositório:** este. **Depende de:** IR.2 aprovada e K.v4f no kit.
- **O quê:** a tela vertical inteira, parada e sem jogo: o terreno 1 com o vilão/alvo da ficha, a linha completa
  (funil → esteira → triturador → prensa → fardo) modelada por script no padrão, um Bibopzi trabalhando, céu, chão e
  luz do terreno 1, a barra "terreno limpo" e o dinheiro com as peças de interface do kit e a fonte do jogo. Nada de
  forma padrão do programa. Entra aqui o que falta para rodar no aparelho: SDK de anúncios com o App ID de exemplo
  público do Google, templates do Gradle e o APK de desenvolvimento.
- **Aceite:** capturas nos enquadramentos fixos (tela inteira e recortes da linha e do terreno), conferidas contra a
  lista "low-cost"; `ScreenFit` nos 4 formatos de retrato; gate 3× no aparelho de referência; EditMode, isolamento e
  `check` da economia PASS.
- **Exige o usuário:** aparelho conectado e desbloqueado; olhar e aprovar as capturas.
- **Resultado:** cena `Assets/IdleRecycling/Scenes/Main.unity` refeita por `ProjectSetup.ConfigureAndQuit`: o Montão
  bravo, a linha do nível 1 (funil, esteira com garrafa, lata e caixa, triturador, prensa, fardo), os adereços do lote,
  um Bibopzi do `studiocast` 0.2.0 com a pintura "Obra" e sombra de contato, luz quente com sombras longas violeta
  (malha projetada no Editor), céu de poeira e o HUD (dinheiro em cápsula escura, barra "TERRENO LIMPO", 4 melhorias
  com preços de `LineTuning`) na Baloo 2 ExtraBold ([`licencas.md`](licencas.md)). Modelos por
  `Tools/blender/stage_models.py` (`run.sh` PASS determinístico; 45 108 triângulos de corpo, orçamento 60 mil), hash dos
  scripts e orçamentos conferidos no Unity. SDK de anúncios só com o App ID de exemplo público do Google, templates do
  Gradle resolvidos pelo EDM, APK de desenvolvimento de 50 MB (`BuildAndroidDevAndQuit`, `PASS android build`).
  Decisões T9 (chapéus) e T10 (técnica do palco). Capturas por `StageShots.CaptureAndQuit` (tela inteira nos 4
  formatos, folha dos 4 lado a lado, recortes do lote e da linha em dobro), `PASS shots` com `ScreenFit`
  (botões, grade e textos) nos 4 formatos; conferidas contra a lista "low-cost" pela sessão e por um revisor
  independente (fable), que apontou sombra de contato faltando, Bibopzi pequeno, cápsula de dinheiro clara (a ficha é
  escura), moeda colada no preço e uma emenda na borda do lote: corrigidos. Ficaram, para o olhar do usuário: madeira
  clara do nível 1 sobre a terra clara (cores da ficha), faixa de chão vazio sob a prensa nos celulares altos, poças
  sem contorno (como na ficha). EditMode 15/15, isolamento e `check` da economia PASS.
  **Gate 3× (1ª rodada, 2026-12-06, build `d1a2965`, MSAA 4×, escala 1,0):** instalado pelo usuário a partir de
  Downloads (o MIUI sem chip não libera "Instalar via USB"); três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir3-<n> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,4 qps, p95 33 ms, 0% > 50 ms, nada descartado; CPU principal p95 5,4–6,0 ms; render p95 1,4–1,6 ms; PSS
  240–243 MB; **GPU p95 14,4–14,6 ms: FALHA** (limite 11 ms). A única alocação é 4,2 KB num quadro por janela, a linha
  de log do próprio medidor [I].
  **Gate 3× (2ª rodada, 2026-12-06, build `47a8c3f`, MSAA 2×, escala 1,0, sem argumentos): PASS.** Instalado pelo
  usuário por cima, a partir de Downloads; o log do app confirma `[Boot] msaa=2 renderScale=1.00`; três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh msaa2-<a|b|c> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,36–30,37 qps, p95 33 ms, p99 34 ms, 0% > 50 ms, nada descartado; CPU principal p95 5,6–6,4 ms; render p95
  1,3–1,5 ms; **GPU p95 9,8–10,0 ms** (limite 11 ms); PSS 231–233 MB; alocação só os 4,2 KB num quadro por janela do
  medidor [I], gc+=0. A margem da GPU é de ~1 ms: a IR.4 (itens andando, efeitos) mede de novo e, se passar do limite,
  a primeira alavanca é `-irRenderScale` (o build de desenvolvimento aceita `-irMsaa`/`-irRenderScale` pelo
  `SCENE_EXTRA='-e unity "..."'` do script). Depois do gate: `adb uninstall com.jungledegree.idlerecycling.dev` e
  `adb shell rm /sdcard/Download/IdleRecycling-dev.apk` (feitos). Página privada:
  https://claude.ai/artifact/8qGusd6prF6hgJjAoTc2HR.

### IR.4 — Fatia jogável: o terreno 1 do começo ao fim (feita em 2026-12-06; substituída pela D4, aceite na IR.4c)

- **Repositório:** este. **Depende de:** IR.3 aprovada.
- **O quê:** o lixo cai e desce a linha (`ItemFlow` do kit), as 4 melhorias com a curva da IR.1, troca de modelo das
  máquinas nos níveis marcados, Bibopzis aparecendo um a um, barra até 100%, o terreno vira parque com festa
  (estouro, número e som) e a tela do próximo terreno. Save versionado (`IncrementalSaveCodec` do kit). Sons por
  síntese no tom do jogo.
- **Aceite:** primeiro parque medido no aparelho dentro da faixa da economia (10–15 min no jogador casual); capturas
  antes × depois; gate 3×; EditMode, isolamento e `check` PASS.
- **Exige o usuário:** jogar o terreno 1 no celular; ouvir os sons na página de escuta; aparelho no gate.
- **Resultado:** a cena da IR.3 virou jogo (`PlayScene` monta, `LineGame` dirige; decisão T11). O lixo sai do Montão,
  cai no funil e desce funil → esteira → triturador → prensa → pilha pelo `ItemFlowSimulation` do kit, desenhado em lote
  pelo `ToonInstanceDraw` do kit (corpo e contorno das mesmas instâncias); cada fardo vendido dá dinheiro e limpa o
  terreno (`LineSession.Deliver`, o mesmo modelo do simulador). As 4 melhorias com a curva de `LineTuning`; funil,
  esteira e triturador trocam de modelo nos níveis 10/25/50 (4 modelos cada, novos no `stage_models.py`); Bibopzis um
  a um até 8; o Montão preocupado aos 34%, derrotado aos 70%, encolhendo até 62%. O terreno tem 6 áreas e 60 peças de
  lixo solto que somem área por área (`TerrainAreas`, como dado, para a IR.4b trocar a arte). Aos 100%, "VER O PARQUE":
  o Montão afunda, confete, fanfarra e o cartão "TERRENO 1 VIROU PARQUE!" com "PRÓXIMO TERRENO". Save `IR1:` versionado
  (`IncrementalSaveCodec`), recusando save inválido sem mudar nada. Sons por síntese (`Tools/audio/line_sounds.py`,
  8 efeitos e 2 músicas, [`licencas.md`](licencas.md)) no `GameAudio` do kit; página de escuta privada:
  https://claude.ai/artifact/H6xAb7QnbNsyEPFTcrBhr1. Módulo de partículas do Unity no manifesto.
  **Capturas antes × depois** por `StageShots.CaptureAndQuit` em 5 poses (`antes`, `meio`, `fim`, `parque`, `tarde`
  com os últimos modelos e 8 Bibopzis), `PASS shots` com `ScreenFit` nos 4 formatos em todas; conferidas contra a lista
  "low-cost" pela sessão (corrigido: linha e lixo invisíveis pelo desenho instanciado errado, Bibopzis dentro das
  máquinas grandes, funil grande cobrindo o rosto do Montão). EditMode 26/26 (9 novos da linha: sessão, save, limpeza,
  lotes, texto do HUD), isolamento e `check` da economia PASS (`dotnet run --project Tools/economy-sim -- check`).
  **Primeiro parque no aparelho (2026-12-06):** APK de 66 MB instalado pelo usuário a partir de Downloads; aberto com
  `adb shell am start -n com.jungledegree.idlerecycling.dev/com.unity3d.player.UnityPlayerGameActivity -e unity
  "'-irFresh -irAutoplay'"`: `[Autoplay] park 1 at 742.3 s (12.37 min) levels=26/22/20/2` (faixa 10–15 min; simulador
  11,8 min, níveis 26/22/19/2). **Gate 3× PASS** (save com a linha cheia, níveis 26/22/20/2, terreno 2), três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir4-<a|b|c> com.jungledegree.idlerecycling.dev 20 10`:
  ritmo 30,36–30,38 qps, p95 33 ms, p99 34 ms, 0% > 50 ms, nada descartado; CPU principal p95 7,1–7,7 ms; render p95
  1,7–1,8 ms; **GPU p95 10,7–10,8 ms** (limite 11; margem de ~0,2 ms: a IR.4b mede de novo e a primeira alavanca é
  `-irRenderScale`); PSS 254–255 MB. Alocação: não por quadro, mas em 3–5 quadros por janela de 5 s (13–85 KB, um GC a
  cada ~10 s); a maior parte coincide com o save a cada 10 s [I] (a janela com save tem 85 KB, a sem tem 13 KB, dos quais
  4,2 KB são a linha do medidor). Fica para a IR.6 (que mexe no save para o offline) tirar a alocação do save.
  Depois da medida: save zerado no aparelho (aberto com `-irFresh` e mandado ao fundo pela tela inicial; o MIUI não
  deixa `pm clear` nem injetar teclas), APK apagado de Downloads, app **mantido instalado** para o usuário jogar.
- **Defeito no aceite e correção (2026-12-06):** aberto pelo ícone, o usuário viu a tela quase toda preta, "sem cor e
  relevo", e nenhum botão respondia. Reproduzido com `adb shell monkey -p com.jungledegree.idlerecycling.dev -c
  android.intent.category.LAUNCHER 1` e `screencap`; igual com argumentos de lançamento, ou seja, o APK sempre esteve
  assim: as medidas da sessão liam só o logcat e nunca olharam a tela. Três causas: (1) `StageScene.Build` criava a luz
  e a paleta do lote e depois abria a cena nova em modo único, que descarrega os assets sem referência: os dois
  `ScriptableObject` foram salvos na cena como referência vazia (desde a IR.3) e os aplicadores não punham luz nem cor
  no aparelho (as capturas do Editor aplicam a luz por conta própria e não viam isso); agora a cena nova vem primeiro e
  o build para se a referência sumir; (2) a cena não tinha `EventSystem`: nenhum toque chegava aos botões (o jogador
  automático compra sem tocar); entrou um com o `InputSystemUIInputModule` (o projeto só lê o Input System); (3) os
  números de ganho mostravam `<sprite name="coin">` cru (o `Label` do kit não põe os ícones; pedido K.x 4). Teste novo
  `TheSceneCarriesItsLightColoursAndTouchToTheDevice` lê a cena salva (luz, paleta, céu, um `EventSystem` com o módulo e
  ícones em todo texto). EditMode 27/27, isolamento e `check` PASS. Aberto pelo ícone depois da instalação: céu, cores e
  relevo de volta e a moeda nos números de ganho (captura conferida pela sessão). O toque pelo adb (`input tap`) é
  bloqueado pelo MIUI sem a opção "Depuração USB (configurações de segurança)", que é do usuário: o toque no aparelho
  fica coberto pelo teste da cena e pela próxima vez que o usuário jogar [I]. Primeiro parque de novo em 742,3 s (12,37
  min, níveis 26/22/20/2). **Gate 3× PASS** depois da correção (`scene-measure-run.sh ir4fix-<a|b|c>
  com.jungledegree.idlerecycling.dev 20 10 Autoplay`, aberto pelo launcher): ritmo 30,30 qps, p95 33 ms, 0% > 50 ms,
  nada descartado; CPU principal p95 5,3–6,7 ms; GPU p95 10,7–10,8 ms (igual: as cores não custam GPU); PSS 248–251 MB.
  App desinstalado e APK apagado de Downloads (D4 substitui a IR.4).

### IR.4c — Laço da D4: os Bibopzis carregam o lixo, o Montão faz birra (feita em 2026-12-06; aceita em 2026-12-07, junto da IR.4d)

- **Repositório:** este, em paralelo com o K.x de movimentos do Bibopzi no `studiokit`. **Depende de:** D4; o K.x para
  mostrar ao usuário (as regras e a economia podem andar antes, com os movimentos atuais como provisórios na sessão).
- **Origem:** D4 ([`decisoes.md`](decisoes.md#decididas)), que reabre a P2 e muda a T4 e a T5.
- **O que muda:** o jogo começa com 1 Bibopzi; os Bibopzis andam até o lixo do chão, pegam uma carga por viagem (cresce
  com as melhorias), levam ao funil e voltam; comprar Bibopzi põe mais um trabalhando à vista (até 8 visíveis, o resto
  como número). As máquinas decidem quanto a linha aguenta; os Bibopzis, quanto lixo chega a ela. O Montão não se joga
  mais no funil: de tempos em tempos faz birra (com aviso antes) e arremessa lixo pelo terreno, encolhendo; o jogador
  pode mandar os Bibopzis se protegerem com um toque; os atingidos ficam lentos por um tempo. Caras brava, preocupada e
  derrotada continuam. Save em formato novo. Economia refeita no simulador (`check` PASS, `economia.md` atualizada).
- **Aceite:** primeiro parque no aparelho na faixa do simulador; capturas; gate 3×; EditMode, isolamento e `check`
  PASS; **conferência pelo ícone, sem argumentos** (captura e um toque). **Exige o usuário:** jogar o terreno 1 e ouvir
  os sons (o aceite que era da IR.4); instalar o APK.
- **Resultado (2026-12-06):** decisão técnica T12 ([`decisoes.md`](decisoes.md)). **Laço:** `LineModel` com
  `itens/s = min(máquinas, Bibopzis × carga / viagem × trabalho)`; `LineCrew` (puro, em `Economy`) com a birra (calma
  70 s, aviso 3,5 s, arremesso 2,5 s), "PROTEGER!", atingidos a 25% por 25 s e o lixo perto depois da birra; save
  `IR2:` (o `IR1:` é recusado). **Economia** refeita no simulador com sete cenários (mais o casual que protege):
  `dotnet run --project Tools/economy-sim -- check` PASS — terreno 1 casual 12,6 min, eficiente 9,4; terreno 3 casual
  104,7 min; proteger em toda birra encurta o terreno 1 em 13,9%; [`economia.md`](economia.md) e os CSV atualizados.
  **Na tela:** `HelperCrew` move até 8 Bibopzis (o resto é número) em viagens com o tempo da economia, sempre do seu
  lado da linha, um ponto de despejo por Bibopzi em volta do funil; as figuras são o `BibopziStage` do kit na folha de
  movimentos (K.26: andar, pegar, carregar a caixa, proteger-se, tonto com estrelas; só o chapéu `base`, pintura
  "Obra"). `TantrumView`: 8 peças voam dos punhos do Montão (uma em cada atingido), ficam perto da linha e os Bibopzis
  as recolhem primeiro. Faixa da birra no céu acima do Montão e "PROTEGER!" acima do dinheiro. Sons novos por síntese
  (`Tantrum`, `Throw`, `Bonk`, [`licencas.md`](licencas.md)). O lixo entra pela boca do funil; os 8 palcos e sombras
  por número saíram. **Capturas** em 7 poses (as 5 da IR.4 mais `aviso` e `birra`), `PASS shots` com `ScreenFit` nos
  4 formatos, conferidas contra a lista "low-cost" (corrigido na sessão: a faixa cobria o Montão; Bibopzis amontoados
  no funil e um atravessando a esteira). EditMode 36/36, isolamento PASS.
  **No aparelho (2026-12-06):** APK de 66 MB instalado pelo usuário a partir de Downloads. **Pelo ícone, sem
  argumentos** (`adb shell monkey -p com.jungledegree.idlerecycling.dev -c android.intent.category.LAUNCHER 1` e
  `screencap`): céu, cores, relevo, HUD e o Bibopzi andando; o toque funcionou (o usuário comprou Funil e Bibopzi na
  hora: níveis subindo entre duas capturas). **Primeiro parque** (aberto com `-e unity "'-irFresh -irAutoplay'"`, lido
  no `adb logcat -s Unity`): `[Autoplay] park 1 at 825.0 s (13.75 min) levels=35/32/29/7` (faixa 10–15; simulador
  12,6 min, 35/32/28/7; o celular ~9% mais lento [I: o tempo dos itens na linha visível]). **Gate 3× PASS** com 80 s
  por rodada para pegar uma birra (save do fim do terreno 1, aberto pelo ícone), três vezes
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir4c-<a|b|c> com.jungledegree.idlerecycling.dev 80 10`:
  30,30 qps, p95 33 ms, p99 33 ms, 0% > 50 ms, nada descartado; CPU principal p95 5,3–5,6 ms; render p95 1,5–1,7 ms;
  **GPU p95 10,5–11,0 ms** (limite 11; janelas da birra 10,9; margem mínima: a IR.4b mede de novo e a primeira
  alavanca é `-irRenderScale`); PSS 253–260 MB. Alocação: não por quadro; 4–9 KB em 2 quadros por janela de 5 s (o
  save, como na IR.4) e 40 KB na janela da birra [I: textos da faixa]. Depois: save zerado (aberto com `-irFresh` e
  mandado à tela inicial; conferido pelo ícone: 1 Bibopzi, 0%), APK apagado de Downloads, app **mantido instalado**
  para o usuário jogar. **Fica para a IR.4b:** o passo das figuras nem sempre bate com o chão (viagem com o tempo da
  economia contra a velocidade sem deslizar do kit, `BibopziMoves.WalkSpeed`).

### IR.4d — Linha em U e arremesso do Bibopzi (feita em 2026-12-07; gate 3× PASS, sem folga na GPU; aceita em 2026-12-07)

- **Repositório:** este. **Depende de:** D5 e o ajuste do mesmo dia (duas fileiras em U, caminhão só visual).
- **Origem:** D5 ([`decisoes.md`](decisoes.md#decididas)), que reabre a P2 e a A1, e os pedidos do usuário sobre o
  Bibopzi ("fundamental": o lixo só entra no funil quando um Bibopzi o joga, com o arremesso visível; a caixa não some
  quando ele anda de costas).
- **O quê:** linha em U embaixo da tela — em cima, da esquerda para a direita, funil → esteira → triturador → esteira
  com curva de 180° (modelo novo por script, trechos retos do `ItemPath`); embaixo a prensa, os fardos e um caminhão
  (só visual, 1 modelo por script) que chega, carrega e sai; o dinheiro entra quando ele parte. Montão no alto, campo de
  lixo no meio; a birra só alcança o campo e os Bibopzis. "PROTEGER!", números de ganho e pontos de arremesso mudam de
  lugar; trocas de modelo nos níveis 10/25/50 cabendo na largura. Economia re-simulada com as distâncias novas.
- **Aceite:** EditMode, isolamento e `check` PASS (primeiro parque casual 10–15 min); capturas nos 4 formatos
  conferidas contra a lista "low-cost", numa página de prévia privada; primeiro parque no aparelho com o jogador
  automático; gate 3× com birra; conferência pelo ícone sem argumentos. **Exige o usuário:** instalar o APK, jogar o
  terreno 1, aprovar a disposição nova e ouvir os sons.
- **Resultado (2026-12-06):** decisão técnica T13 ([`decisoes.md`](decisoes.md)). **Disposição** em `PlayScene`
  (a direita da tela é o -x do Unity): fileira de cima em z 1,15 (funil 1,9, esteira 0,5, triturador -0,94, curva a
  partir de -1,3), de baixo em z 2,85 (prensa -0,45, caminhão estacionado em 1,75); máquinas a 0,8 da ficha. **Modelos
  novos** por script (`Tools/blender/stage_models.py`, varredura `sweep` em `ir_geometry.py`), determinísticos (rodam
  duas vezes): `belt_curve_1..4` 4.544/4.608/5.538/5.970 triângulos e `truck` 5.502. **Linha:** o lixo só entra pelo
  arremesso (`LineFlow.Feed`, estoque do funil de 6 s), um passo do jogo em `LinePlay.Step`; caminhão `TruckView`
  (6 fardos ou 6 s, dinheiro na saída). **Bibopzi:** arremesso em parábola até a boca do funil (`CrewTrip.Thrown`);
  caixa desenhada sobre os ombros quando ele anda de costas (pedido ao kit, K.x 5). **HUD:** "PROTEGER!" no lugar do
  dinheiro, ganhos sobre o caminhão. **Enquadramento:** 60% do que um celular mais alto mostra a mais vai para cima.
  **Economia:** viagem 14 s e carga 14 (distância média 3,3 m),
  `dotnet run --project Tools/economy-sim -- check` PASS — terreno 1 casual 12,6 min, eficiente 9,4;
  [`economia.md`](economia.md) e CSV atualizados. **Validação:** EditMode 41/41 (5 testes novos em `LinePlayTests`),
  isolamento PASS, `PASS shots` nas 7 poses e 4 formatos (`ScreenFit`), conferidas contra a lista "low-cost"
  (corrigido na sessão: linha espelhada na tela, caminhão cortado na borda, blocos triturados encavalados na curva).
  Prévia privada: <https://claude.ai/artifact/QisW3cAhddUKn4wUjbZqhq>. APK de 66 MB (sha256 `830514a6…`) copiado para
  `Downloads/IdleRecycling-IR4d.apk`.
- **No aparelho (2026-12-07, Xiaomi Mi 9T Pro):** **primeiro parque com o jogador automático em 14,85 min**
  (`[Autoplay] park 1 at 891.1 s`, níveis 35/32/28/7; aberto com `-irFresh -irAutoplay`; simulador 12,6 min, alvo
  10–15). **Gate 3× com birra: PASS** (APK com o HUD em overlay, T15, sha256 `8b43b6fc…`; a birra cai na janela 16,
  aos 76 s), três vezes com o celular frio
  `bash ../studiokit/com.jungledegree.studiokit/Tools~/scene-measure-run.sh ir4d-e-<a|b|c> com.jungledegree.idlerecycling.dev 80 10`
  e uma quarta depois de 10 min de jogador automático (`ir4d-e-quente`, níveis 27/24/21/5): 30,37–30,39 qps, p95 33
  ms, p99 34 ms, 0% > 50 ms, nada descartado; CPU principal p95 6,0–7,2 ms; PSS 254–261 MB; **GPU p95 10,4–10,7 ms
  fora da birra e 10,9–11,0 na birra** (limite 11; a primeira janela, ~12 ms, é a carga da cena e fica fora, como nas
  outras entregas). **Sem folga:** ficha D7. Alocação: não por quadro; 4–42 KB em 1–3 quadros por janela (o save).
- **Diagnóstico e correções** (APK descartável com sondas temporárias, nada versionado): a primeira rodada, logo depois
  dos 15 min do jogador automático, deu CPU principal p95 até 15 ms — o celular aquecido [I: frio, 6–7,4 ms]. GPU por
  partes (p95 das janelas 5–9): base 10,7–11,1; sem contornos 10,3–10,4; sem sombras 10,5–10,7; sem caminhão
  10,5–10,7; sem a curva 10,6–10,7. O APK com só a ordem de desenho (T14, imagem igual) deu 11,1–11,2 na birra: ganho
  ~0,05 ms [I: a GPU do aparelho já descarta o que fica escondido]. O HUD por cima da cena (T15, imagem igual) ganhou
  0,3 ms e fez o gate passar. Alavancas medidas para a D7 (pior janela, a birra, pelos argumentos do build de
  desenvolvimento, `-e unity "'-irRenderScale 0.92'"`): 95% 10,6; 92% 10,2; 90% 10,1; `-irMsaa 1` 8,0 ms.
- **Conferência pelo ícone** (sem argumentos, `monkey`): a cena abre com a linha em U andando, o caminhão e o HUD; o
  toque pelo adb segue bloqueado pelo MIUI (o toque fica no aceite do usuário). Depois: save zerado (aberto com
  `-irFresh`; pelo ícone: 0 moedas, terreno 0%, 1 Bibopzi), APK apagado de Downloads, app **mantido instalado**.
  Validação final: EditMode 42/42 (teste novo da ordem de desenho), isolamento PASS, `check` PASS, `PASS shots`. Depois
  da T15, de novo pelo ícone: HUD visível e save zerado (0 moedas, 0%).

### IR.4g — Qualidade adaptável (feita em 2026-12-07; gate nas duas pontas PASS no Xiaomi)

- **Repositório:** este (o componente nasce aqui e vai depois ao kit como `K.x`, pedido 6 do Painel). **Depende de:**
  D8 ([`decisoes.md`](decisoes.md#decididas)).
- **O quê:** o jogo mede o próprio desempenho e ajusta a qualidade em degraus, no build da loja também: primeiro a
  resolução da cena (100% até o piso de 70%), depois contornos e sombras mais simples; o MSAA nunca entra nos degraus e
  o HUD fica na resolução cheia. Sinal: o tempo da GPU pelo `FrameTimingManager` (estatísticas de quadro ligadas em todo
  build) e, se o aparelho não informar, o tempo do quadro. Histerese: desce rápido, sobe devagar, sem oscilar.
  Argumento de desenvolvimento e medição `-irQuality max|min|auto|N` para fixar o degrau. Não muda economia nem arte.
- **Aceite:** testes EditMode da decisão (descer, subir, histerese, sem sinal da GPU); gate no Xiaomi com janelas de
  80 s (birra): 3× na máxima (GPU p95 ≤ 22 ms e o resto da regra 3), 3× na mínima (GPU p95 ≤ 11 ms), 3× no automático,
  30 min seguidos no automático com temperatura, velocidade e degrau registrados; um build sem `DEVELOPMENT_BUILD`
  medido; abrir pelo ícone sem argumentos; capturas da mínima conferidas contra a lista "low-cost".
- **Exige o usuário:** instalar os APKs pelo gerenciador de arquivos.
- **Resultado (2026-12-07):** `QualityLadder` (puro), `AdaptiveQuality` e `StageQuality` (6 degraus: 100/90/80/70%,
  70% com contornos simples, 70% com contornos e sombras simples), estatísticas de quadro ligadas em todo build, app
  de medição sem `DEVELOPMENT_BUILD` (`ProjectSetup.BuildAndroidMeasurementAndQuit`); técnica e números na T16.
  EditMode 54/54 (11 da escada e o da cena), isolamento PASS, `check` PASS. **Xiaomi Mi 9T Pro** (primeiro APK): 3× máxima GPU p95
  10,9–11,1 ms (teto 22), 3× mínima 7,6–7,7 (teto 11), 3× automático 10,9 (fica no degrau 0); 30,4 qps, 0% > 50 ms,
  PSS 236–246 MB, CPU principal ≤ 7,3; 30 min seguidos no automático sempre no degrau 0, GPU p95 ≤ 12,0, bateria
  28–29 °C, CPU sem limite por calor, primeiro parque aos 14,85 min. Achado: `Array.Sort` alocava no juízo de cada
  janela; trocado por ordenação por inserção (teste `JudgingAllocatesNothing`). **OPPO** (D9, referência, APKs
  corrigidos instalados pelo `adb install`): máxima 14,1–14,5, mínima 4,8–4,9, automático 15,2, release 13,4 com
  `signal=gpu`; alocação de volta a 1–3 quadros por janela no dev e 0 no release. Pelo ícone, sem argumentos, os dois
  apps abrem a cena; o app de medição foi removido; o dev ficou instalado com o save zerado. Capturas da mínima:
  a cena fica um pouco mais suave e a cerca perde tinta e sombra; personagens, máquinas e caminhão mantêm a tinta;
  nada da lista "low-cost".

### IR.4e — Campo maior (feita em 2026-12-07; aceita em 2026-12-07)

- **Repositório:** este. **Depende de:** IR.4g (a qualidade adaptável) e a ficha curta da cena (abaixo).
- **Origem:** D6 ([`decisoes.md`](decisoes.md#decididas)), item 1, e o relatório `analise-melhorias-IR4d.md` (item 1 e o
  Adendo, na pasta de notas do maestro). Pedido do usuário depois de jogar a IR.4d: o campo dos Bibopzis é pequeno.
- **O quê:** a linha desce até perto do rótulo do dinheiro e o Montão, a cerca e o fundo do campo vão para trás, para o
  campo dos Bibopzis crescer (~50% mais fundo no mundo, ~40% mais na tela); viagem e carga reajustadas para o primeiro
  parque casual ficar em 10–15 min; o HUD não muda. Só no 16:9 a câmera se afasta e a linha aparece a ~88% (exceção
  técnica à T10, decidida pelo maestro). Pelo Adendo: descer a linha sozinha não aumenta o campo (desce a cena
  inteira); o mundo cresce para trás e é o mesmo em todo celular (a distância é economia). Recomendado: Montão 2,5 m
  para trás (fundo do campo z -4,5 → -7,0), `PortraitFraming` prendendo a borda de baixo da linha ao topo do HUD,
  `ThrowFrom`, `HeapSpots`, `LandingSpots`, áreas (6 → 8) e peças acompanhando, chão e cerca maiores por script, campo
  um pouco mais largo (±2,9 → ±3,6). Viagem por área numa tabela do `LineTuning` (cresce com a limpeza; o simulador lê a
  mesma tabela), corrigindo também o passo que desliza (pendência da IR.4c).
- **Aceite:** ficha curta ao usuário antes (cena com a linha mais baixa e o Montão mais longe; o 16:9 menor, saída b, ou
  o ganho pequeno, saída a), com capturas de prévia; capturas nos 4 formatos conferidas contra a lista "low-cost";
  EditMode, isolamento e `check` PASS com viagem e carga novas; primeiro parque no celular entre 10 e 15 min com o
  jogador automático; **alarme de regressão no OPPO** (D9: GPU e CPU p95 comparados com a proporção OPPO↔Xiaomi da
  T16; não aprova, só avisa; o gate oficial fica para o marco do lote de arte no Xiaomi) **nas duas pontas** da
  qualidade adaptável (D8, T16): 3× com
  `-irQuality max` (a arte nova pode usar a folga até 22 ms no Xiaomi) e 3× com `-irQuality min` (≤ 11 ms no Xiaomi),
  com birra; conferência pelo ícone.
- **Exige o usuário:** responder a ficha da cena; instalar o APK pelo gerenciador de arquivos; aprovar no celular.
- **Resultado (2026-12-07):** feita; aceita pelo usuário em 2026-12-07 ("Aprovo a IR.4e"). Ficha D10 respondida "B+" (com céu). T17 registra a
  técnica: enquadramento por conta fechada (linha presa ao topo do HUD em todo formato; só o 16:9 recua, câmera ×1,09,
  92%), campo 2,5 m mais fundo com 8 áreas (16:9 21,7 → 28,6% da tela; 19,5:9 17,8 → 25,0%), viagem por área
  (7,8 a 26,4 s, no passo das figuras) e carga 17, céu com montanhas (`backdrop_lot1`, ~6 900 triângulos, tinta nos
  detalhes da qualidade). Saves de 6 áreas carregam com 8 (teste). `check` PASS: terreno 1 casual 11,8 min, 1ª melhoria
  aos 3 s (era 6). EditMode 56/56, isolamento e capturas PASS. OPPO: primeiro parque 13,48 min; alarme sem disparar
  (GPU p95 máxima 15,8–15,9 ms, ×1,10; mínima 5,2 ms, ×1,07); pelo ícone sem argumentos, cena inteira e toque comprando.

### IR.4f — Máquinas vivas (feita em 2026-12-07; aceita em 2026-12-07)

- **Repositório:** este. **Depende de:** IR.4e (para não refazer capturas e gate com o campo velho).
- **Origem:** D6, item 2, e o relatório `analise-melhorias-IR4d.md` (item 2).
- **O quê:** peças móveis (funil que expele o lixo na esteira, lâminas do triturador, placa da prensa) e os fardos
  empilhando numa mesa até o caminhão vir buscar; sem regra nova. Recomendado no relatório (opção A): as peças que
  mexem saem como modelos à parte por script (rolos e engrenagens do triturador, placa e volante da prensa, rolos da
  esteira) e `LineMachines` as move num laço só sobre arrays planos, no ritmo da linha (lendo o `ItemFlowSimulation`),
  sem alocação; o funil "tosse" a cada item com o `Squash` e o `Puff` que já existem; mesa de fardos nova por script ao
  lado da prensa, de 3 lugares no chão para 2 × 2 × 2 = 8 empilhados, os fardos pulando para a caçamba um a um.
- **Aceite:** capturas com as peças em pose (ou vídeo curto na prévia), sincronia testada no EditMode, **alarme de
  regressão no OPPO** (D9: GPU e CPU p95 comparados com a proporção OPPO↔Xiaomi da T16; não aprova, só avisa; o gate
  oficial fica para o marco do lote de arte no Xiaomi)
  3× nas duas pontas, com birra, `check` PASS se o tempo do caminhão mudar, conferência pelo ícone.
- **Exige o usuário:** instalar o APK e aprovar no celular.
- **Resultado (2026-12-07):** feita como na T18. Peças à parte por script (`crusher_N_roller`, `crusher_4_gear`,
  `press_1_plate`, `press_1_screw`, travessas em lote, `bale_table`) movidas pelo `LineMachines` lendo o `LineFlow`
  (`PastFunnel`, `InCrusher`, `PressTop`); mesa de fardos 2 × 2 × 2 entre a prensa e o caminhão, acima das rodas dele;
  os fardos pulam um a um com a sua parte do valor. EditMode 61/61 (5 testes de sincronia novos), capturas nos 4 formatos
  e 30 quadros da linha trabalhando, isolamento e `check` PASS (economia sem mudança). OPPO: alarme sem disparar
  (GPU p95 máxima 15,7–15,8 ms, ×1,0 da IR.4e; mínima 5,2 ms; CPU principal ≤ 10,3 ms); pelo ícone sem argumentos,
  cena inteira e toque comprando. Nada no `StageQuality.Wire`. Ajuste pedido pelo usuário na primeira olhada (T18):
  sem poeira no funil, no máximo 2 itens/s na tela, caçamba de 12 e caminhão mais rápido; EditMode 63/63, OPPO máxima
  15,4 ms e mínima 5,0 ms. Página de aceite: <https://claude.ai/artifact/GtnTHCsm4UyJw99zkhMQUV>.

### IR.4b ampliada — O terreno revive (entrega de arte, só visual)

- **Repositório:** este (e uma entrega K no `studiokit` se faltar peça de arte no kit). **Depende de:** IR.4e e IR.4f
  (a arte é feita sobre as áreas do campo novo).
- **Ampliada pela D6, item 3:** cada área limpa troca terra por relva e revela flores, árvores, o lago e o que o mapa
  esconde, até mostrar no fim como o terreno era antes do lixo; céu com montanhas atrás do Montão; o mapa como dado.
  **Só visual**, sem ganho no jogo por agora. "Cada mapa diferente" fica para a IR.5, com ficha de tema antes. Ficha
  curta do mapa 1 revelado antes; se a GPU exigir menos nitidez, ficha ao usuário (relatório
  `analise-melhorias-IR4d.md`, item 3).
- **Origem:** A1 ([`decisoes.md`](decisoes.md#decididas)): jogabilidade primeiro, a melhoria visual numa entrega de arte
  própria, antes dos terrenos 2–3 (que já nascem nesse padrão).
- **O quê:** o terreno começa todo de terra e, **à medida que cada área é limpa, aquela parte ganha vida** (relva,
  flores, o lago), mostrando a restauração durante a limpeza e não só no fim; **atrás do Montão, um céu pintado com
  montanhas**, a beleza do mundo lá fora que se busca limpando. A IR.4 já deixou o terreno em 6 áreas cujo estado
  (0 suja, 1 limpa) segue a limpeza (`TerrainAreas`, `TerrainCleanup`, decisão T11): esta entrega só troca a arte de
  cada área e o fundo, em lote, sem componente por área. Modelos por script (`Tools/blender`), padrão de arte do
  estúdio, sem IA externa.
- **Aceite:** capturas antes × meio × depois mostrando as áreas ganhando vida e o fundo novo, conferidas contra a lista
  "low-cost"; `ScreenFit` nos 4 formatos; **alarme de regressão no OPPO** (D9: GPU e CPU p95 comparados com a
  proporção OPPO↔Xiaomi da T16; não aprova, só avisa; o gate oficial fica para o marco do lote de arte no Xiaomi) 3×
  nas duas pontas; EditMode, isolamento e `check` PASS.
- **Exige o usuário:** olhar e aprovar as capturas; aparelho no gate.
- **Resultado (2026-12-08):** decisões D11 ("A+") e T19 ([`decisoes.md`](decisoes.md)). O chão é uma grade com a cor de
  terra e a de grama por vértice (`LotRevival` monta, `TerrainRevival` mistura só quando a limpeza anda); árvores,
  arbustos, bancos, postes, tufos, flores, pedras do caminho, a cerca pintada e os dois lagos em lote, com pulinho; tocos
  e cerca quebrada somem com a área. Festa por área (borboletas em fila fixa + `Bloom.wav`), laguinho na área 5, fundo
  e céu que mudam com a limpeza, árvores e postes fora das rotas dos Bibopzis (teste), garrafa verde-azulada mais
  escura. `StageBudget` 140 000 (132 424 na tela mais pesada, 62 680 do parque). Último degrau da qualidade sem tufos,
  canteiros e véu do cartão. EditMode 67/67, capturas 0/25/50/75/100%, festa e parque nos 4 formatos, isolamento e
  `check` PASS. OPPO: máxima 15,0–15,9 ms, mínima 6,2–6,3 ms, CPU principal ≤ 8,0 ms; PSS a conferir no Xiaomi (T19).
  Conferência pelo ícone: cena inteira e toque comprando. Página de aceite: <https://claude.ai/artifact/EbiDZ1f6gCbwfMCenpc6ea>.

### IR.4h — Clareza e birra (D12, D13, D14)

- **Repositório:** este. **Depende de:** IR.4b (o parque onde o Montão vira canteiro).
- **O quê:** D12 = A, o ganho de cada compra no botão ("+X/s", "NÃO AJUDA AGORA"), o dinheiro real por segundo no topo
  e o gargalo piscando; D13 = A, a birra com custo e prêmio (lixo dourado ao proteger a tempo; conserto e máquina
  soterrada ao não proteger; nunca perde nível nem Bibopzi; sem birra offline), estado puro e simulado; D14 = A, as falas
  do Montão em balão e o Montão virando parte do parque. Temas e chefes dos terrenos 2–3 ficam para a IR.5.
- **Aceite:** `check` PASS com o alvo "proteger é sentido" e o triturador sem dominar quem lê o ganho; save do usuário
  preservado (formato igual, teste com um save como o dele); capturas conferidas contra a lista "low-cost"; alarme do
  OPPO no pior momento nas duas pontas; EditMode e isolamento PASS; o usuário jogar no OPPO pelo ícone.
- **Resultado (2026-12-08):** técnica na T20 ([`decisoes.md`](decisoes.md)), economia em
  [`economia.md`](economia.md). Feita: D12, D13 e D14 como pedido. Medida no OPPO (D9, `oppo-ir4h.sh`, `-irQuality max|min -irCleaned 0.99
  -irButterflies -irTrouble`, 3× em cada ponta): GPU p95 16,0–16,1 ms na máxima e 5,4–5,7 na mínima, CPU principal p95 ≤ 10,0 ms,
  30,3 fps, nenhum quadro > 50 ms, PSS 404–411 MB; alarme sem disparar. EditMode 79/79, isolamento PASS, `check` PASS.
  Save do usuário preservado (terreno 2, mesmo formato) e conferido pelo ícone. Página de aceite:
  <https://claude.ai/artifact/RSs8sxhQCRioM8FagufWw9>. Aceite pendente.

### Marco — gate do lote de arte no OPPO (D16, T21; antes no Xiaomi pela D9) — feito 2026-12-08

- **Repositório:** este. **Depende de:** IR.4e, IR.4f, IR.4b e IR.4h aceitas.
- **O quê:** o gate oficial (regra 3 com a D8 e a T21) no pior momento do terreno 1: 3× máxima (GPU p95 ≤ 22 ms),
  3× mínima (≤ 11 ms), 3× mínima no relógio cheio pela medida de carga `-irGpuLoad 32` (GPU ≤ 1,3 ms por passada,
  CPU principal ≤ 3,7 ms), 3× automático e 30 min seguidos no automático sem cair de velocidade por calor; o resto da
  regra 3 em todas; a causa do salto do PSS; conferência pelo ícone com o save do usuário.
- **Feito:** todos os limites passaram (números, fontes e o porquê de cada escolha na T21). A máxima teve uma rodada
  com a CPU principal em 11,2 ms na primeira série (causa: a thread vai para núcleos econômicos [I]) e a série
  repetida passou (até 11,0 ms, sem folga). Os 30 min no automático foram dispensados pelo usuário em 2026-12-08 (prioridade é lançar rápido): a rodada longa de 22 min (adb caiu) ficou no degrau 0, a 29–31 °C, sem limite por calor (T21). Código novo, só no APK de desenvolvimento: `GpuLoad`
  (medida de carga) e `MemoryReport` (contadores de memória do Unity); EditMode 80/80, isolamento PASS. Pendência:
  achar no Profiler as rajadas de ~1 KB/quadro (sem coleta) vistas desde a IR.4h.

### IR.5 — Os 3 mundos (D18: IR.5a laço — feita em 2026-12-08, aceita em 2026-12-09; IR.5d equipe, loja e ganchos — feita e aceita em 2026-12-09; IR.5b Praia — feita e aceita em 2026-12-09; IR.5c Ferro-velho — feita em 2026-12-09, conferida no OPPO na IR.5e)

- **D18 (2026-12-08) substitui a versão enxuta abaixo:** detalhes e texto aprovado em [`decisoes.md`](decisoes.md) (D18). IR.5a: recomeço da fábrica, Sementes e a loja delas, galeria de parques, ciclo depois do mundo 3, save com versão nova e migração, economia dos 3 mundos no simulador. IR.5b: mundo 2 Praia com a Lavadora e o chefe da onda. IR.5c: mundo 3 Ferro-velho com o Ímã e o chefe do entulho. Chapéus pela K.27 do kit.

- **Resultado IR.5a (2026-12-08, T23):** mundos, Sementes, loja, galeria e ciclo como dado em `LineTuning` e na lógica
  pura `WorldLoop`; cartão do parque com Sementes, "2× com anúncio" e "recomeçar"; botão das Sementes, loja e galeria
  (`SeedsHud`, postal renderizado da cena); save IR3 com migração do IR2 sem perda. Simulador `check` PASS (casual 12,2 /
  46,2 / 115,5 min). EditMode 96/96, isolamento e capturas PASS. OPPO pelo ícone: save do usuário convertido (Lixão ciclo
  2, 35 Sementes); "recomeçar" conferido sem gravar. Alarme: GPU sem disparar; CPU principal até 12,3 ms depois de ~30 s
  (núcleos econômicos [I]) e PSS com o SDK de anúncios ficam para o gate antes da loja. Página de aceite (privada):
  <https://claude.ai/artifact/AegVkxeA3tts5TwxDdeKX6>.
- **Resultado IR.5d (2026-12-09, T24, D19):** equipe de no máximo 8 Bibopzis e, depois, mochila e tênis em rodízio
  (modelos do jogo desenhados em lote nas figuras); loja de Sementes com abas (melhorias, pinturas das máquinas, chapéus
  vazia até a K.27, especiais Corredor / Carregador / Resistente); missões em cadeia na faixa do topo, achado dourado a
  cada 45–90 s, lixo da birra desviado no ar, primeira birra só depois da primeira vitória. Save IR3 `W2` com migração
  do `W1`. Simulador `check` PASS com o ritmo dos 10 primeiros minutos como alvo (marcos a cada ≤ 20 s; casual 10,6 /
  42,3 / 105,7 min). EditMode 106/106, isolamento e capturas nos 4 formatos PASS. OPPO pelo ícone: save do usuário convertido sem perda (35 Sementes, níveis 50/51/52, 8
  Bibopzis com mochila 5 e tênis 4); alarme sem disparar (GPU 17,2 / 7,4 ms, CPU principal ≤ 9,3 ms). Página de aceite
  (privada): <https://claude.ai/artifact/Wi8y8CQGLjdQgqzgHgzxxc>.
- **Para a IR.5b:** a Praia ganha arte e a Lavadora (melhoria nova: o save do kit carrega o save com menos melhorias);
  `worldsWithArt` sobe para 2 no `LineGame`, o postal da Praia entra em `SeedsHudBuilder.PostcardPaths[1]` e a viagem do
  mundo em `worldTripScales`; rodar o simulador e manter o `check`.
- **Resultado IR.5c (2026-12-09, T26):** Ferro-velho como `LotWorld` 3 (modelos por `Tools/blender/scrap_models.py`,
  sons por `Tools/audio/line_sounds.py`), Ímã (`WorldMachineKind.Magnet`: `magnetValueStep` 0,04, `magnetLiftStep` 0,06
  do nível `magnetLiftFrom` 25), Ferrugão com a birra `TantrumKind.Roll` e falas próprias, postal e `worldsWithArt = 3`.
  Meta do mundo 3 de 2,5 para 5,5 milhões de itens. Cada mundo virou um prefab em `Resources/Worlds` (`WorldSet`),
  carregado só quando é mostrado. Validação (2026-12-09): `PASS configure`; EditMode 117/117; `PASS engine isolation`;
  `dotnet run --project Tools/economy-sim -- check` → `PASS economy targets` (mundo 3 casual 117,2 min, eficiente
  121,8, maior espera 380 s, 54 níveis de Ímã); `StageShots.CaptureAndQuit` → `PASS shots`, capturas do Ferro-velho
  conferidas contra a lista "low-cost"; `BuildAndroidDevAndQuit` → APK em `C:\temp\idlerecycling\IdleRecyclingDev.apk`.
  **Sem aparelho:** `adb devices` vazio no fim da entrega; nada foi instalado nem medido com este código (as únicas
  medidas são as de antes da mudança de memória: PSS 589,9 MB no Lixão e 607,2 MB na Praia). O script do alarme está
  pronto em `C:\temp\idlerecycling\marco\gate-ferro.sh`.
  **No OPPO (IR.5e, T27):** instalada por cima com o save do usuário intacto; alarme do Ferro-velho GPU 18,1 / 7,7 ms;
  PSS com um mundo por vez 582–588 MB (ganho da T26 só ~10–20 MB; os cortes da IR.5e levaram a 545–550 com anúncios e
  426–435 sem); troca de mundo 17–28 ms; conferência pelo ícone feita.

- **D17 (2026-12-08):** os terrenos 2 e 3 reaproveitam o mapa do terreno 1 com outra paleta (céu, chão, Montão) e metas maiores; temas e chefes próprios (D14) ficam para atualizações depois do lançamento.

- **Repositório:** este (e uma entrega K se a meta por terreno precisar virar tabela no kit).
- **O quê:** praia e rio (ou o que a ficha decidir) com fundo e luz próprios; resolver a parede do terreno 4
  ([`economia.md`](economia.md), seção 5); conferir a curva com o tempo medido na IR.4.

### IR.6 — Anúncios premiados e ganhos offline (feita e aceita em 2026-12-08)

- **O quê:** 2× ganho por 2 min e 2× offline pelos serviços do kit (`RewardedAdService`, `TimedMultiplier`,
  `OfflineEarnings`), com unidades de teste; limite diário e espaçamento das ofertas.
- **Exige o usuário:** nada de conta: as unidades reais são do usuário, na entrega de loja.
- **Resultado (2026-12-08, T22):** botão "2×" ao lado do dinheiro (anúncio premiado, 2× do dinheiro por 2 min, contagem
  no botão, "+X/s" dobrados), 20 por dia e 5 min entre ofertas (`AdOffers`, chave de save própria; o save da linha não
  mudou); cartão "Enquanto você estava fora..." pago na volta (teto 2 h, 25%, sem birra) com "2× com anúncio". Só a
  unidade de teste do Google (`AdUnits.asset` vazio). EditMode 86/86, isolamento e `check` PASS (só o terreno 4 com
  anúncio mudou, pelo limite diário). OPPO pelo ícone, save do usuário preservado: cartão, anúncio de teste, 2× e o
  offline dobrado conferidos; alarme sem disparar na GPU (17,2 / 6,6 ms) e CPU (≤ 9,4 ms). **Aberto:** PSS 524–539 MB
  com o SDK de anúncios carregado (limite 450), para o gate antes da loja (T22). Página de aceite (privada):
  <https://claude.ai/artifact/5RspEtJEtsPgRjSCQstLzg>.

### IR.5e — Fecho da IR.5c no OPPO e gate oficial dos 3 mundos (feita em 2026-12-09)

- **O quê:** instalar a IR.5c no OPPO, alarme do Ferro-velho, PSS com um mundo por vez (T26), conferência pelo ícone e
  o aceite da IR.5c; depois o gate oficial 3× em cada ponta nos 3 mundos (D16, T21), com a CPU principal nos núcleos
  econômicos (T23) e o PSS (limite 450 MB; 590–607 MB antes da T26).
- **Exige o usuário:** o OPPO conectado, desbloqueado e com a tela sem apagar; o "Aprovo a IR.5c".
- **Aceite:** todos os limites do gate PASS, ou uma ficha ao usuário para o que não couber por causa do SDK de anúncios.
- **Resultado (2026-12-09, T27):** cortes de memória `dbc082a` (malhas sem cópia na CPU) e `af9af9a` (chapéus em
  `Resources/Hats`, carregados só quando vestidos); EditMode 117/117, isolamento e build PASS. PSS sem anúncios
  426 / 435 / 435 MB (≤ 450), com anúncios 545–550 (D20). Gate 27 rodadas: GPU, folga de celular fraco, quadros e
  alocação PASS nos 3 mundos; CPU principal da máxima 11,2–11,4 ms em 3 de 9 rodadas de máxima (D21). Comandos e tabela na T27.

### IR.7 — Som completo, ícone e loja (feita em 2026-12-09, sem AAB; aceita em 2026-12-15)

- **O quê:** músicas e efeitos de todos os terrenos, ícone, gráficos da loja e AAB pelas ferramentas do kit
  (`Tools~/store`).
- **Exige o usuário:** D2 (nome e application ID), D3 (mercado e idioma), contas e envio ao Play Console (sempre dele).
- **Resultado (2026-12-09, T28; feita sem AAB):** som que faltava (`8bdb575`: desentupir de cada mundo e o prêmio),
  medido no OPPO com o som novo (Lixão pior momento: GPU p95 16,3 / 6,6 ms, CPU 8,6 / 8,5, 30,3 qps, 0% > 50 ms; PSS
  424–437 MB sem anúncios e 547–554 com eles: PASS, `marco/ir7b.out`). **Ícone com os Bibopzis** (D2): quadro próprio
  do jogo (`StageShots.IconAndQuit`), um Bibopzi de chapéu de palha trazendo uma caixa, o Montão ao fundo; posto como
  ícone do aparelho pelo `ProjectSetup`. Gráficos da loja por `Tools/store/store_graphics.py` (7 capturas, a primeira
  com a equipe; destaque; ícone 512), em `C:\temp\idlerecycling\store7` até a IR.8. Ficha da loja em
  [`loja/ficha/en-US.md`](loja/ficha/en-US.md) e [`loja/ficha/pt-BR.md`](loja/ficha/pt-BR.md), `listing_check` PASS. Configure, EditMode,
  isolamento e build PASS. **Não feito:** o AAB (application ID da D2 e assinatura do usuário) e as capturas finais
  nos dois idiomas: ficam para o fecho da loja, depois da K.30 e da IR.8 (T29).

### K.30 — Textos por idioma (no `studiokit`; feita em 2026-12-09, kit 0.37.0)

- **Repositório:** `studiokit` (entrega do plano do kit, com o perfil e o aceite de lá; o kit nunca cita este jogo).
- **O quê (T29):** tabela de textos por chave em dados (um arquivo por idioma), idioma do celular com volta ao inglês,
  troca sem alocação por quadro, fonte do kit com os glifos do português e do inglês, conferência que falha com chave
  faltando e a conferência de encaixe (`ScreenFit`) rodando em cada idioma.
- **Junto:** o commit de passagem aqui (`docs: K.30 handoff, ...`).
- **Feito:** kit `5a5e896` (tag `v0.37.0`): assembly `JungleDegree.StudioKit.Texts` (`TextTable`, `TextSet`,
  `DeviceLanguage`), `TextBinding` e `ScreenFit.CheckEveryLanguage` na UI, `SdfFontFactory.CharactersOf` e
  `TextTableCheck` no Editor; `dotnet` 551/551, EditMode 814 (810 + 4 saltados), isolamento PASS. Modo de usar na
  seção K.30 do plano do kit.

### IR.8 — O jogo em português e inglês (D3, T29; feita em 2026-12-09, aceita em 2026-12-15)

- **O quê:** todos os textos do jogo na tabela da K.30 (HUD, falas dos vilões, cartões, loja, mundos), a tradução
  para o inglês (com os nomes dos vilões e dos mundos em inglês, conferidos contra a ficha da loja), as capturas nos 4
  formatos nos dois idiomas sem problema de encaixe, e os gráficos finais da loja nos dois idiomas
  (`Tools/store/store_graphics.py`), com a ficha conferida pelo `listing_check.py` do kit.
- **Exige o usuário:** o aceite da tradução (página de aceite com as telas nos dois idiomas).
- **Depois:** o fecho da loja (AAB com `com.jungledegree.junktopark` da D2, migração do save de `.idlerecycling.dev`
  em T nova, assinatura e envio pelo usuário; teste fechado de 12 testadores por 14 dias não foi exigido: publicado direto em produção, IR.21).
- **Resultado (2026-12-09, T30):** textos em `Assets/IdleRecycling/Resources/Texts/en.txt` (referência) e `pt.txt`,
  lidos por `GameTexts` (chave literal, sem alocar); frases com número por `HudText.Arg`/`Format`, vírgula decimal do
  idioma; rótulos fixos por `TextBinding`; idioma do celular (APK de desenvolvimento: `-irLanguage en`); sem escolha de
  idioma dentro do jogo na v1 e nenhuma chave de save nova. A fonte do palco é assada com `CharactersOf(set)`; a
  configuração falha com chave/marcador/glifo errado (`TextTableCheck`) e um teste confere as chaves citadas no código
  contra os arquivos nos dois sentidos. Configure PASS, EditMode 121/121 (encaixe dos 4 formatos em todas as poses nos
  dois idiomas), isolamento PASS; capturas PASS em `C:\temp\idlerecycling\shots8\{en,pt}`; gráficos da loja por idioma
  (`store_graphics.py` agora gera `en/` e `pt/`) em `C:\temp\idlerecycling\store8`; `listing_check` PASS (a ficha en-US
  nomeia Big Heap, Big Swell e Big Rust). OPPO, APK instalado por cima (save do usuário preservado), pior momento do
  Lixão em máxima, 80 s (`marco/oppo/ir8-*-max2/3`): pt 9,0 / 17,5 ms, en 8,5 / 17,4 (CPU / GPU p95), uma rodada pt
  aquecida 11,9 / 19,4 (núcleos lentos, D21: abaixo de 13), 30,3 qps, 0% > 50 ms, alocação 5–9 quadros por janela só
  no momento da revelação, PSS 540–564 MB (com anúncios, D20). Página de aceite:
  <https://claude.ai/artifact/RVBa6RHu5JBvo5GU3C4CS3>.

### IR.8b — Prensa evolutiva e minijogo do conserto (D22; feita e aceita em 2026-12-14)

- **Origem:** pedido do usuário aprovado em 2026-12-09 ("Fica assim", D22) e perdido na troca de maestro (o maestro
  daquele dia parou no limite antes de registrar; o nome IR.5e e o id D20 acabaram usados para outras coisas).
- **O quê:** (1) a **Prensa** vira o 5º botão de melhoria: cada nível compacta mais e o fardo vale mais (~+5% por nível,
  acertado no simulador; `check` PASS). Ela troca de modelo nos mesmos níveis das outras máquinas e no mesmo estilo
  (madeira com manivela → metal azul com rebites → faixas de segurança e giroflex → maior); o **fardo** acompanha, do verde
  com linhas amarelas a um padrão e cor novos a cada modelo; o **caminhão** também troca de modelo junto com a prensa.
  Nos 3 mundos. (2) **Minijogo do conserto:** "DESENTUPIR!" (e "SECAR!"/"DESAMASSAR!" dos outros mundos) abre sobre a máquina
  uma barra curta com um marcador que vai e volta e uma faixa verde; acertar arranca um pedaço (som e moedinhas) e a faixa
  diminui um pouco; 3 acertos limpam a máquina com um bônus pequeno; errar só pisca, sem castigo além do tempo; 3–5 s, um
  dedo. Lógica pura e testável; nada copiado de outro jogo.
- **Aceite:** validação do perfil (economia `check` PASS e `docs/economia.md`), textos novos nos dois idiomas (K.30),
  alarme no OPPO, página de aceite com a prensa, o fardo e o caminhão em cada modelo e o minijogo.
- **Resultado (2026-12-14):** feito como em T32–T35. `check` PASS, configure PASS, EditMode 133/133, APK de
  desenvolvimento, alarme no OPPO e PSS sem anúncios 417–444 MB. Página de aceite (privada): <https://claude.ai/artifact/DqJmNn7VsxUZkvTrGuPkNP>.

### IR.8c — Menu e loja com o que se compra à vista (D23; antes da loja)

- **Origem:** pedido do usuário em 2026-12-10, testando a IR.8 no OPPO: "sinto falta de um menu, uma loja que permita
  visualizar o que estamos comprando"; trocar de mundo pelo ícone da semente, dentro da loja, "não é a melhor forma".
- **O quê:** desenhar a navegação do jogo: um menu claro (mundos, loja, equipe/chapéus, ajustes) e uma loja que mostra o
  item antes de comprar (prévia renderizada do chapéu, da pintura, do bônus). Começa com a **ficha D23** ao usuário, com
  2–3 propostas de tela em capturas no padrão de arte; implementa a escolhida.
- **Aceite:** a escolha do usuário na D23, textos nos dois idiomas, encaixe nos 4 formatos, página de aceite.
- **Parte 1 (2026-12-14):** ficha D23 enviada ([`decisoes.md`](decisoes.md#pendentes)), capturas em
  <https://claude.ai/artifact/Cp8qRqyxxNzyau2uUDpxNV>. **Para implementar (técnica):** o retrato nítido do Bibopzi sai
  do modelo 3D detalhado do `studiocast` (`BibopziCast.ModelMesh(hat, "detail")` + `DressVinyl`, cor do corpo em
  `_TintColor`), não do adesivo ampliado (fica borrado); a barra da proposta A sobe o HUD ~134 unidades e o
  `PortraitFraming` vai de 1,09 para 1,25 em 16:9 (teto 1,3). O script dos mockups é descartável e não entrou no
  repositório.
- **Resultado (2026-12-14):** proposta A no jogo (T36): `MenuHud` e uma tela por aba no lugar do `SeedsHud`; figuras dos
  itens geradas pelo jogo (`Resources/Shop`). Validação verde; OPPO: alarme PASS (GPU p95 17,1 ms na máxima e 6,8 ms na mínima, CPU principal ≤ 9,4 ms); PSS sem anúncios 431–444 MiB nas repetições (uma leitura 451) e até 450 MiB com o menu aberto, folga pequena; progresso conferido depois de instalar e abrir pelo ícone. Aceite pendente: página https://claude.ai/artifact/Sm6bPt3LaAxpZYaMSg3w6G, responder "Aprovo a IR.8c".

### IR.8d — Menu atrás de um ícone e o Bibopzi atual na loja (pedido de 2026-12-15; antes do AAB assinado)

- **O quê:** ajuste da D23 pedido pelo usuário ([`decisoes.md`](decisoes.md), 2026-12-15): (1) no lugar da barra de quatro
  abas, um ícone pequeno que abre o menu com Mundos, Loja, Equipe e Ajustes (leitura do maestro); (2) a loja e a equipe
  mostram o modelo atual do Bibopzi, não o antigo (descobrir qual é o atual no `studiokit`; se faltar no kit, `K.x`).
- **Também (vistos na IR.9):** o ícone da loja tem o Bibopzi borrado e serrilhado (lista low-cost: refazer com o modelo atual,
  nítido); na captura dos mundos, "RECORDE -" parece campo vazio; a captura dos chapéus mostra "SEM CHAPÉU" com os demais
  travados (mostrar um chapéu vestido); "NÃO AJUDA AGORA" fica miúdo demais.
- **Depois dela:** refazer os gráficos da loja (`Tools/store/store_graphics.py`); só então o usuário gera o AAB assinado.
- **Aceite:** validação do perfil verde; capturas nos 2 idiomas conferidas; **gate oficial no OPPO, 3×, com PSS sem anúncios
  ≤ 450 MiB** (T38, adiado da IR.9), sobre um AAB de conferência novo; OPPO destravado e parado ~25 min.
- **Resultado (2026-12-15, T39 e o gate curto):** feito como em T39: Configure PASS, EditMode 145/145, isolamento e economia
  `check` PASS, capturas nos 2 idiomas conferidas. **Gate curto no OPPO, por decisão do usuário** ([`decisoes.md`](decisoes.md),
  2026-12-15; `C:\temp\idlerecycling\ir8d\gate\gate-curto.sh s1`, saída em `gate-curto-s1.out`), PASS na 1ª rodada de cada
  medida: PSS sem anúncios (`pssdev`, 3 mundos) 416/430/427 MiB (≤ 450); máxima release GPU p95 15,3 ms (≤ 22), CPU principal
  p95 5,8 ms, 0,0% de quadros > 50 ms, alocação 0 KB (dev: GPU 16,2–16,5, CPU até 10,8 ms); mínima release GPU p95 5,1 ms
  (≤ 11), CPU 6,5 ms; carga 32 na mínima GPU p95 16,0/16,7/16,0 ms nos 3 mundos = ~0,5 ms por passada (≤ 1,3). Sem queda de
  aparelho nem falha fatal. Os 3 apps de conferência saíram do OPPO (só `junktopark` e `.measure`); o app e o save do usuário
  ficaram. AAB de conferência com anúncios (PSS 453–465 MiB) é só informação. **Aceite pendente:** o usuário olhar as capturas.

### IR.8e — Ícone do app e da loja (pedido do usuário de 2026-12-15; antes do AAB assinado; aceita em 2026-12-15)

- **O quê:** refazer o ícone, que ficou fraco na IR.8d (palavras do usuário em [`decisoes.md`](decisoes.md)): **versão A** com o rosto
  do robô bem mais próximo e **versão B** com um símbolo de reciclagem, sem o personagem; cada uma conferida em 48, 72, 96 e 192 px.
  Vale para o ícone do app e o da loja (`Tools/store`).
- **Aceite:** página de aceite com as duas versões nos 4 tamanhos; o usuário escolhe. Só depois o ícone da ficha da loja vai à Play.
  Não entra na IR.10.
- **Resultado (2026-12-15), aceite pendente:** as duas versões geradas por código (`Tools/store/icon_face.py` + `store_icon.py`, T42),
  vistas em 48/72/96/192 px; página de aceite: https://claude.ai/artifact/7hVM8W1peheUGt2RkwUkJR. Nada aplicado ao jogo ainda:
  com a escolha, `store_icon.py ... apply a|b` + configure + ícone da ficha da loja (o envio à Play é do usuário).

- **IR.8e (2) — pedido de 2026-12-15 (palavras do usuário):** "Nenhum dos dois, ambos sem vida, talvez os dois juntos? o símbolo por trás dele sabe?"
  A e B reprovadas. **Versão C:** rosto do robô com o símbolo de reciclagem grande atrás, com vida (luz, brilho, sombra projetada, setas vivas,
  fundo com contraste, olhos marcantes); 48/72/96/192 px, máscara quadrada e redonda, fundo claro e escuro. **Feita (T43):** `Tools/store/icon_c.py`, variações C1 (verde/violeta) e C2 (ciano/vinho); página https://claude.ai/artifact/Un6WzK822jrNiRT5F6tmqL. Aceite pendente do usuário: escolher; depois `icon_c.py ... apply c1|c2` + configure.
- **IR.8e (3) — escolha do usuário (2026-12-15):** "C1". **Feito (T44):** C1 aplicado em `LauncherIcon*.png`, `store_graphics.py` passa a tirar o ícone da loja (512) dele; configure PASS, EditMode 145/145, isolamento PASS. **Aceite pendente do usuário:** o OPPO não estava conectado (`adb devices` vazio), então o ícone não foi visto no aparelho: ao instalar o próximo APK, olhar a gaveta e a tela inicial. O AAB assinado é o passo seguinte.

### IR.10 — Gate de desempenho na fazenda de celulares (D24; antes do AAB assinado)

- **Repositórios:** `studiokit` (K.32: regra do estúdio, modelos como dado, plano B) e este.
- **O quê:** o jogo adota o executor do kit (`DeviceRunRecorder`): a corrida liga o jogador casual, desliga anúncios, saves e
  sondas do dia a dia e termina sozinha; roteiro de 60 s de aquecimento + 6 min medidos; critério igual nos 3 aparelhos
  ([`gate-fazenda.md`](gate-fazenda.md), T40, T41); regra 3 do `CLAUDE.md` reescrita (D24).
- **Resultado (2026-12-15):** todos os aparelhos PASS na rodada 2. Sessões da fazenda: r1 `session-72b9275b…` (roteiro errado,
  as birras deixavam a fábrica enterrada com dinheiro 0: não conta), smoke no Pixel 9 e **r2 `session-798139d8-69b3-436b-8c09-f721cef12a58`**
  (pasta `C:\temp\idlerecycling\ir10\farm-r2`). Números da r2: A06 (SM-A065M) quadro p50 35,17 / p95 35,25 / máx. 175,8 ms,
  6 quadros > 50 ms, CPU principal p95 12,2 ms, GPU p95 24,0 ms (qualidade no degrau 6/6 desde o início), PSS 370,1 MB,
  alocação em 51 quadros (máx. 197 KB); A36 5G (SM-A366E) p95 33,34 ms, CPU 7,4 ms, GPU 16,6 ms, PSS 338,0 MB, 54 quadros; Pixel 9
  p95 33,37 ms, CPU 9,1 ms, GPU 10,8 ms, PSS 418,2 MB, 51 quadros (degrau 0/6 nos dois). Quadros medidos ≈ 10 200–10 800 por aparelho.
  Gasto estimado: ~US$ 2,7 (r1 completa, smoke de 100 s e r2 completa; a fazenda não informa o valor).
- **Para ler com cuidado:** (1) o critério aprovado dizia p95 ≤ 33,3 ms e "sem alocação por quadro"; a T41 lê como ≤ 36 ms
  (o A06 tem painel de 57 Hz) e ≤ 1 quadro com alocação por segundo; com o texto literal as três reprovam (r1: 35,3, 33,34 e
  33,41 ms). (2) O build da fazenda é o de desenvolvimento e sem anúncios: o PSS aqui (338–418 MB) não substitui o PSS sem anúncios do
  build final no OPPO (T38) nem o limite D20 com o SDK dos anúncios. (3) O A06 está no degrau mais baixo da qualidade
  adaptativa e a GPU dele fica em 24 ms: não há folga nele além do 30 qps; um quadro de 176 ms apareceu uma vez (6 quadros > 50 ms).
  (4) Não medidos: som e toque no aparelho fraco; o gate de 30 min no OPPO segue dispensado (2026-12-08).

### IR.12 — Progresso da limpeza perceptível: desenho C + D (D26; antes do AAB assinado; só desenho)

- **Origem:** pedido do usuário em 2026-12-15 ([`decisoes.md`](decisoes.md), D26). Resposta à ficha: "fazer a recomendação".
- **O quê:** entrega **só de desenho**, sem mudar economia, save nem comportamento: duas propostas para o usuário escolher, com a D
  como base de comparação. **C** (híbrido): em cada mundo, o monte de lixo grande e em camadas (o monte baixa de forma visível, barra e
  marco por camada) e, depois do mundo 3, o ciclo vira modo infinito com fases geradas por semente, curtas e crescentes.
  **D**: só legibilidade do que existe (submarcos dentro de cada uma das 8 áreas, "faltam X itens" e tempo estimado para o próximo
  marco, sem mexer em metas nem no save). Cada uma com imagens no padrão de arte, custo e risco (economia, save, memória, gate da fazenda).
- **Aceite:** página de aceite privada com as duas lado a lado, capturas, custo/risco e a recomendação; o usuário escolhe (nova ficha).
  Só depois vem a entrega de código (IR.13).
- **Resultado (2026-12-15, T45):** feita só como desenho; página https://claude.ai/artifact/KtqrYWpqUSu9HLUo4QKwtG. Recomendação: C em duas entregas, IR.13 (monte em camadas e barra por
  camada, sem mexer em economia nem save) e IR.14 (modo infinito, que muda economia e save e pede novo ok). Nenhum código de jogo mudou.

### IR.11 — Bibopzi atingido pelo chefe: legibilidade (D25; feita 2026-12-15, aceita em 2026-12-15)

- **Origem:** pedido do usuário em 2026-12-15 ([`decisoes.md`](decisoes.md), D25): o robô atingido fica perdido na tela e a faixa
  "N no conserto" não dá controle. Escolha: opção D da ficha ("D1 - opção D"), **só legibilidade, economia intacta**.
- **O quê:** destaque no impacto; marcador com relógio sobre cada Bibopzi atingido; faixa com os retratos do kit (K.31) e contagem
  individual de cada um. Sem mudar duração do conserto, anúncio, minijogo nem economia.
- **Aceite:** capturas nos 2 idiomas e nos 4 formatos; EditMode, isolamento e economia `check` PASS; memória (≤ 450 MiB) e gate
  na fazenda (D24) conferidos se a arte mudar; página de aceite.

### IR.9 — Fecho da loja (D2, D3; aceita em 2026-12-15, sem as ações do usuário)

- **O quê:** o AAB de lançamento com `com.jungledegree.junktopark` (D2), o build de desenvolvimento passando a
  `com.jungledegree.junktopark.dev` só com a migração do save de `com.jungledegree.idlerecycling.dev` (T nova; o save do
  usuário no OPPO não pode se perder), os IDs reais de anúncio entrando só por arquivo local fora do repositório, a página
  de privacidade e o formulário de segurança de dados preparados pelas ferramentas do kit (`Tools~/store`:
  `privacy_page.py`, `page_size_check.py`, `signed-aab.ps1`), o gate oficial do AAB no OPPO e o pacote da loja (ficha
  `docs/loja/`, gráficos de `store_graphics.py` nos dois idiomas) pronto para o usuário enviar.
- **Exige o usuário:** keystore e assinatura, contas e envio ao Play Console e ao AdMob (sempre dele); o teste fechado
  de 12 testadores por 14 dias não foi exigido (publicado direto em produção, IR.21).
- **Resultado (2026-12-15, T37, T38):** identidade `com.jungledegree.junktopark(.dev)`; save migrado e conferido no OPPO; AAB
  de conferência conferido (59,5 MB no arquivo, download 58 MB, versão 1.0 código 1, 16 KB PASS); privacidade, declarações,
  passo a passo e fichas prontos (`check_listing` PASS); gráficos nos 2 idiomas em `C:\temp\idlerecycling\loja\graficos`;
  revisão de segurança com os 2 achados corrigidos; configure, EditMode 145/145, isolamento e economia PASS. **Não feito:** o
  gate oficial (OPPO travado; passou para a IR.8d, T38).

### IR.13 — Monte de lixo em camadas, limpeza de cada camada clara (D26 opção C, parte 1 de 2; feita em 2026-12-15, ACEITA em 2026-12-15)

- **O quê:** em cada mundo o monte grande em camadas (~24 no Ferro-velho; número por mundo no desenho T45); cada camada com barra e marco, o monte baixa de forma visível, HUD "CAMADA 5 · 15%" sem tempo estimado. Metas existentes só se dividem em camadas; `LineTuning` como dado; `check` PASS. Save descartável (D27).
- **Aceite:** capturas de várias camadas nos 4 formatos e 2 idiomas; EditMode, isolamento e economia PASS; PSS e GPU no OPPO (PSS ≤ 450 MiB); gate da fazenda (regra "Custo"); página de aceite.
- **Resultado (2026-12-15, T47):** monte de 960 peças em camadas (Lixão 8, Praia 16, Ferro-velho 24), barra e linha "CAMADA n/total · %" por camada, aviso "CAMADA n LIMPA!", sem tempo estimado; economia intacta (`check` PASS); atalho `-irLayer N [fração]`. EditMode 152/152, isolamento e economia PASS. OPPO (dev, máxima): PSS 420/441/441 MiB, GPU p95 ~16,5 ms. **Pendente:** qualidade mínima no OPPO (aparelho saiu do USB) e fazenda D24 (`gcloud auth login` do usuário). Página: https://claude.ai/artifact/9nCc8GKZG1LjpSZckMtsZS


### IR.14 — Modo infinito (D26 parte 2) — **ADIADA (D34, 2026-12-15)**

- **ADIADA (D34):** usuário: "Sim, adiar", depois de perguntar se a ficha acrescenta ganho agora. Vem depois da publicação (IR.21: direto em produção, sem teste fechado), só com dados da produção (por exemplo parcela dos jogadores que chega ao fim do 3º mundo e ritmo de peças); aí se escreve a ficha detalhada. Pede o ok do usuário antes de economia e save.
- Fases geradas por semente, curtas e crescentes depois do mundo 3 (T45). Muda economia e save: **pede o ok do usuário antes** (confirmar no aceite da IR.13).

### IR.15 — Dashboard inicial, puzzle de progresso e motivo para jogar além dos 3 mundos (D28; DESENHO primeiro)

- Prompt no fim deste arquivo. O AAB assinado só sai depois dela.
- **Desenho feito (2026-12-15, só documentos; T48):** [`ir15-dashboard-puzzle.md`](ir15-dashboard-puzzle.md), imagens em `docs/ir15/`, página de
  aceite privada. Quatro caminhos: base (só dashboard), **A** pintura do parque (9 pinturas, peças das camadas da IR.13), **B** álbum sem fim
  (precisa da IR.14), **C** mural dos feitos. Recomendação: A agora, B depois da IR.14. **Escolha FEITA em 2026-12-15 (usuário: "escolho a A na IR.15"): A; id de pintura (mundo, variante, semente) no save para o B entrar depois da IR.14. 15a–15e a abrir; nada implementado.** As 6 respostas de detalhe foram **aprovadas em 2026-12-15** (usuário: "aprovo as 6 respostas da IR.15"): (1) caminho A, com id de pintura (mundo, variante, semente) no save; (2) o fundo escolhido vale no painel e atrás do palco (fundo do mapa/mundos fica para depois); (3) o painel substitui o menu ☰, e as 4 abas viram atalhos MUNDOS/LOJA/EQUIPE/ÁLBUM; (4) o jogo abre no painel a cada abertura, com um toque em JOGAR e ganho offline mantido; (5) 8 peças por pintura; (6) anúncio premiado fora da IR.15 (ficha à parte, se o usuário quiser). Prompts prontos no fim do arquivo; abrem depois que a IR.13 terminar (uma sessão escrevendo por vez) e antes da IR.14. **Aceite pendente: escolha do usuário** e as perguntas da
  página. Implementação em 5 blocos (15a–15e) só depois da escolha; o AAB assinado só depois dela.
- **15a FEITA (2026-12-15, T50; commit desta entrega):** painel inicial no lugar do menu ☰, abre a cada abertura do jogo; ÁLBUM aparece desligado até a 15d; PSS no OPPO sem anúncios 448 MiB com o painel aberto (419–422 jogando). **Próxima: 15b** (pinturas renderizadas do motor); cuidado com a folga de memória (2 MiB). Aceite do usuário só na 15e.
- **15b FEITA (2026-12-15, T51; commit desta entrega):** `PaintingCatalog` + camadas por peça em `LineTuning`, script repetível `StageShots.PaintingsAndQuit` e as 9 pinturas (3 mundos × manhã, entardecer, noite; ASTC 6x6, 768×1152, 384,6 KB cada) em `Resources/Paintings/`; o painel mostra a pintura da manhã inteira, carregada ao abrir e solta ao fechar. EditMode 157/157, simulador PASS; OPPO sem anúncios com a pintura 436–438 MiB estável e 455 de pico aos 30 s (antes 430–440 e 450–457: dentro do ruído); o corte de 15 MiB pedido não saiu e não bloqueia (D30). **15c FEITA (2026-12-15, T52; commit desta entrega):** `PaintingProgress` (peças por camadas limpas, variante a cada volta), save `P1` validado no formato `IR3`, chip "3/8", modal PEÇA NOVA e PINTURA COMPLETA, argumento `-irPainting`; da 4ª visita não há peça nova (T52); EditMode 177/177, simulador PASS, OPPO sem anúncios 449–451 MiB no jogo, 453–475 no painel (alarme, D30). **Próxima: 15d** (álbum e fundo).
- **15d FEITA (2026-12-15, T53; commit desta entrega):** tela ÁLBUM (grade 3×3, visualizador, USAR/TIRAR DE FUNDO), fundo atrás do palco (`StageBackdrop`, uma textura por vez, liberada ao trocar) e variante `_Small` das pinturas por faixa de aparelho na qualidade adaptativa; EditMode 178/178, simulador PASS; OPPO sem anúncios 434–457 MiB com o álbum aberto, 435–453 com o fundo ligado (alarme, D30). O fundo aparece só no lugar do céu (faixa acima das colinas). **Próxima: 15e** (gate da fazenda, limpeza, aceite).

### IR.16 — Áudio com ferramentas externas (D29; fases A, B e C; antes da loja)

- **Pedido (2026-12-15, usuário):** "o audio estava sendo gerado por nós e isso fez ficar em uma qualidade jogos antigos anos 80... veja o que estou fazendo no blowsPerMinute e veja como podemos alterar isso para cá." Autorização: "Autorizo a IR.16". Regra 5 trocada; teto 15 € no total; licença lida e registrada antes de qualquer arquivo entrar. Ver D29 e T49 em [`decisoes.md`](decisoes.md).
- **Fase A (feita em 2026-12-15, só documentos; nada em `Assets/` nem `Tools/`):** [`audio-inventario.md`](audio-inventario.md) (26 clipes, 8,0 MB, 4 músicas de 16–20 s, mesmo groove nos 3 mundos), [`audio-teste-escuta.md`](audio-teste-escuta.md) (roteiro e prompts; página privada no celular), [`gasto-ia.md`](gasto-ia.md), leitura de licença em [`licencas.md`](licencas.md) (a página do plano Free não foi legível: licença comercial e conversão sem a credencial C2PA dependem de captura e resposta do suporte, T49). **Gasto: 0,00 €.**
- **Aceite da fase A:** o usuário gera as faixas (Lixão, Praia, Ferro-velho, tela inicial da IR.15; 2 cada) no plano Free e as salva na pasta; envia a pergunta ao suporte.
- **Fase B (feita em 2026-12-15; escuta pendente do usuário):** 4 faixas de 90 s analisadas em [`audio-analise.md`](audio-analise.md): volume −14 LUFS, pico 0 dBFS, começam e terminam em fade (laço cortado: Lixão 30 s r=0,997; Praia 43,6 s r=0,92; Ferro-velho 76,8 s r=0,98; Início 73,8 s r=0,975); AAB não cresce [I]; memória: uma faixa por vez (~14 MB no pior). Página de escuta cega privada (nova × atual, 4 mundos). Efeitos: Kenney CC0 confirmado em `licencas.md`; Stable Audio trata SFX como etiqueta do pedido. **Aceite:** o usuário ouve e escolhe por mundo.
- **Decisão da música (D31, 2026-12-15):** a escuta cega deu 4 de 4 para as faixas novas. Entrada no jogo condicionada à licença do plano Free por escrito (T49).
- **Fase C (integração; LIBERADA em 2026-12-15: C2PA fechada pelo suporte e uso comercial confirmado pelo usuário, T49; prova a anexar depois):**
  1. Licença: a C2PA está resolvida (suporte, 2026-12-15: editar não é remoção intencional). Uso comercial do plano Free: confirmado pelo usuário em 2026-12-15 (sem prova vista; ele anexa depois). Citar em `licencas.md` e ver `studiokit/docs/ferramentas-de-ia.md`; registrar fonte e data de cada arquivo antes de copiá-lo para o repositório.
  2. Preparar fora de `Assets/` (script em `Tools/audio/`, determinístico): cortar cada faixa no laço de T50, fusão de 30 ms, normalizar para volume de jogo abaixo do teto, exportar Vorbis (q ~0,45 estéreo; testar mono).
  3. Importar com *streaming* ou carga sob demanda: **uma faixa carregada por vez**, troca suave entre mundos; zero alocação por quadro; sem `Instantiate`/`Destroy`; respeitar as opções de música e som da IR.8c.
  4. Mexer só em `Audio/`, `LineAudio`, `StageAudio` e `WorldSet`; coordenar com a IR.15 (uma sessão escrevendo).
  5. Medidas: PSS no OPPO sem anúncios (alarme 450 MiB, D30) e fazenda nos 3 aparelhos (D24); quadro p95 ≤ 33,3 ms e 0 alocação; tamanho do AAB; escuta de emenda do laço no aparelho.
  6. Riscos: Praia com r=0,92 (emenda audível?); pico em 0 dBFS (clipe ao somar com efeitos); memória do Ferro-velho (13,6 MB); C2PA: não remover de propósito (a conversão não conta); efeitos Kenney exigem os zips baixados pelo usuário.
  7. Registrar fonte, licença e data de cada arquivo em `licencas.md` antes de entrar; gasto 0,00 €.
  - **Efeitos (D32, 2026-12-15):** escuta 1 (Impact): novo ganhou em 5 de 6; entram `Bonk`, `Refused`, `DigOut`, `HammerOut`, `Throw`; **`Tantrum` mantém o sintetizado**. Escuta 2 (Interface e Casino, 7 eventos) aguarda o usuário.
  - **Prompt da sessão da fase C:** "Entrega IR.16 fase C: integrar a música do Stable Audio (D31, T50; originais em `C:\temp\idlerecycling\audio-ia\copias\`, laços em `audio-analise.md`). Leia `docs/plano-de-entregas.md` (IR.16), `docs/audio-analise.md`, T49/T50 e a regra 5. Faça os passos 2 a 7 acima: Vorbis, uma faixa por vez, troca suave, opções da IR.8c, zero alocação, sem `Instantiate`/`Destroy`; meça OPPO e fazenda; confira a emenda da Praia de ouvido; só uma sessão escreve no repositório e a IR.15 não pode estar escrevendo em `Audio/`. Gasto 0,00 €."
- **Fase C feita (IR.16c, 2026-12-15; escuta pendente do usuário):** [`music_pack.py`](../Tools/audio/music_pack.py) corta, funde (30 ms) e normaliza (−19 LUFS, teto −3 dBFS) as 4 faixas para `Assets/IdleRecycling/Audio/Music*.wav` (Vorbis mono pela Unity); `LineAudio` troca por duas fontes (1,2 s) conforme painel/mundo, respeitando música silenciada; faixa, volume e pontos são dados (`WorldSet`, `music_tracks.json`); crédito pt/en nos ajustes; licença por faixa em `licencas.md`; T55. Medidas: fazenda 3 de 3 (A06 393, A36 349, Pixel 9 440 MiB; p95 35,2/33,3/33,4 ms), OPPO PSS 433–445 MiB, GPU p95 ~20 ms, APK +0,6 MB; gasto 0,00 €. **Aceite:** o usuário ouve no OPPO.
- **Ordem:** antes da loja; depois ou junto da 15a, sem escrever nos mesmos arquivos (a IR.16 só mexe em `Audio/`, `LineAudio`, `StageAudio` e `WorldSet` na fase C).

### IR.16d — Integrar os efeitos escolhidos (D32, D33; depois da IR.16c; antes da loja)

- **Decisão do usuário (escutas cegas 1 e 2, 2026-12-15):** entram 10 efeitos do Kenney (CC0); `Tantrum`, `Sold` e `Reward` mantêm o sintetizado (D32, D33). Só abre **depois da IR.16c** (música), que escreve em `Audio/`, `LineAudio`, `StageAudio` e `WorldSet`; uma sessão escrevendo por vez.
- **Tabela evento → arquivo** (candidatos `_000`/numerados já ouvidos; fontes em `C:\temp\idlerecycling\sfx-kenney\<pacote>\Audio\`; zips em `C:\temp\idlerecycling\audio-ia\kenney_*.zip`):

| Evento | Atual (s) | Pacote | Arquivo | Duração |
|---|---|---|---|---|
| `Bonk` | 0,29 | impact-sounds | `impactWood_medium_000.ogg` | 0,33 s |
| `Refused` | 0,20 | impact-sounds | `impactTin_medium_000.ogg` | 0,16 s |
| `DigOut` | 0,40 | impact-sounds | `impactMining_000.ogg` | 0,94 s |
| `HammerOut` | 0,46 | impact-sounds | `impactMetal_heavy_000.ogg` | 0,17 s |
| `Throw` | 1,35 | impact-sounds | `impactPunch_heavy_000.ogg` | 0,65 s |
| `Click` | 0,08 | interface-sounds | `click_001.ogg` | 0,10 s |
| `Buy` | 0,29 | interface-sounds | `confirmation_001.ogg` | 0,29 s |
| `NewHelper` | 0,41 | interface-sounds | `maximize_004.ogg` | 0,42 s |
| `NewModel` | 0,78 | interface-sounds | `maximize_005.ogg` | 0,53 s |
| `Bloom` | 0,43 | casino-audio | `chips-stack-3.ogg` | 0,37 s |

- **Prompt da sessão da IR.16d:** "Entrega IR.16d: integrar os 10 efeitos do Kenney escolhidos pelo usuário (D32, D33; tabela acima em `docs/plano-de-entregas.md`). Ordem: (1) `git fetch`, `git pull --ff-only`; confirme que a IR.16c está concluída e que nada mais escreve em `Audio/`. (2) **Licença antes do arquivo:** releia o `License.txt` de cada pacote (CC0; já registrado em `docs/licencas.md`) e acrescente lá, para cada arquivo que entra, nome, pacote, versão e data; só então copie o `.ogg` para `Assets/IdleRecycling/Audio/` com o `.meta`. Nenhum zip no repositório. (3) **Importação:** clipes curtos, `Decompress On Load`, mono (forçar mono no importador; efeitos curtos não precisam de estéreo), sem streaming; **igualar o volume** ao do efeito atual de cada evento (a escuta usou volume igualado pela página; use o RMS dos WAVs atuais como alvo e registre o ganho de cada um em `docs/audio-analise.md`); cortar o silêncio inicial e aplicar queda curta no fim se houver estalo. `DigOut` (0,94 s) pode ser cortado se o gesto for mais curto. (4) **Código:** troque só o mapa evento → clipe no `LineAudio`/`StageAudio` (e a geração de áudio do `StageAudio`/`Tools/audio/line_sounds.py` deixa de gerar os 10 WAVs substituídos; os WAVs de `Tantrum`, `Sold`, `Reward` e dos demais continuam). Sem `Instantiate`/`Destroy` em runtime; reaproveite os `AudioSource` do pool que já existe; zero alocação por quadro; sem `GetComponent`/LINQ por quadro. **Respeite as opções da IR.8c:** som silenciado e vibração desligada continuam valendo para os novos clipes (a vibração dos eventos que já vibram não muda). (5) **Memória:** some o tamanho descomprimido dos 10 clipes (mono 44,1 kHz 16 bits; estimativa dos 10 abaixo de 1 MiB) e registre; some também à da música (T50: uma faixa por vez, 13,6 MB no pior caso). (6) **Validação:** testes do projeto, build, `check` do simulador não muda (sem economia). Medida no OPPO (instalar e remover só o nosso app; PSS sem anúncios, CPU e GPU p95 contra o alarme de `CLAUDE.md`, regra 3) e, por ser marco do áudio inteiro, uma rodada na fazenda de celulares com o roteiro de `docs/gate-fazenda.md` (só se o plano pedir naquele ponto; senão, registre que falta). (7) **Aceite pelo ouvido:** o usuário joga no OPPO e confirma que os 10 efeitos soam bem em jogo (a escuta cega foi fora do jogo); peça o aceite com o passo exato. (8) Atualize `docs/audio-inventario.md`, `docs/licencas.md`, `docs/plano-de-entregas.md` (marcar a IR.16d e o Histórico) e `docs/decisoes.md` (T novo para o volume e a importação). Um commit por entrega: `game: integrate Kenney effects (IR.16d)`. Sem segredos; nada ao Play Console/AdMob."
- **Fica sem mudar:** `Tantrum`, `Sold` e `Reward` (sintetizados); `Fanfare` e os ruídos contínuos de máquina (sem equivalente no Kenney); o dinheiro gasto em IA continua 0,00 € (os efeitos Kenney são gratuitos).
- **Aceite:** os 10 efeitos tocam nos eventos certos, respeitam som silenciado e vibração, licenças registradas antes da entrada, medida do OPPO dentro do alarme e o usuário confirma pelo ouvido no aparelho.
- **Feita (2026-12-15, T56):** 10 clipes entram; `Audio/` ficou com 316 KB para esses (−0,1 MiB); testes, isolamento e simulador PASS; fazenda `ir16d-r1` PASS nos 3 (A06 35,2 ms/387 MiB, A36 5G 33,3 ms/348 MiB, Pixel 9 33,4 ms/437 MiB; sem passar de 450). **Falta (usuário):** instalar `C:\temp\idlerecycling\ir16d\app-dev.apk` no OPPO só depois de terminar a música (troca o app de teste) e seguir o roteiro da página; a medida do OPPO (CPU/GPU/PSS) roda então.

### IR.17 — Ganho do botão de atualização com decimais (2026-12-15)

- **Pedido (2026-12-15, usuário, com captura do OPPO):** "como um incremento não produz nenhuma melhoria pra ganho financeiro? fica mostrando 0/s..." (Funil NV 3, Triturador NV 3 e Prensa NV 0 mostravam "+0/s" em verde.)
- **Diagnóstico (sonda fora do repositório, `LineModel.Gain` sobre o estado da captura, Lixão, funil/esteira/triturador 3, 2 Bibopzis, prensa 0):** Funil +0,39/s, Triturador +0,57/s, Prensa +0,37/s (todos ajudam); Esteira e Bibopzis 0 (corretamente "NÃO AJUDA"). Erro de formato, não de economia: o `IncrementalNumberFormat` do kit faz `Floor` para inteiro abaixo de 1000. Nenhum número nem fórmula mudou.
- **Feita:** `GainNumber` (jogo) formata abaixo de 10/s com 1 casa (2 abaixo de 1/s), vírgula em pt e ponto em en; de 10 para cima segue o kit. `HudText.AppendGain` usa os buffers existentes (sem alocação por quadro). Ganho abaixo de 0,01 continua "NÃO AJUDA" (T57). Testes 180/180, simulador `check` PASS, configure e isolamento PASS. OPPO (dev APK): Funil "+0,39/s", Triturador "+0,57/s", Prensa "+0,37/s", Esteira e Bibopzis "NÃO AJUDA", texto cabe no botão; sem relevância nova para memória (nenhuma arte ou alocação mudou). Captura em inglês não foi tirada no aparelho (o caminho en está nos testes: "0.37"); fazenda não rodada (não é marco).
- **Aceite:** o usuário abre o app de teste no OPPO e confere que os botões que ajudam mostram o ganho com decimais e os que não ajudam seguem "NÃO AJUDA". **ACEITO em 2026-12-16 (dito pelo usuário; IR.21), junto com a IR.17b ("1,7K" em pt, "1.7K" em en).**
- **Fica para depois (fora do escopo, kit intocado):** em pt, números com K/M (ex.: "1.79K") saem com ponto porque `HudText.AppendShort` não passa a marca decimal do idioma ao kit.

## Histórico
- 2026-12-17 — IR.31 (game): HUD do jogo no estilo B (`HudSkin`, `HudPress`, placas creme, estado por tom, toque 136, balão abaixo do vilão em 16:9, cadeados); D42; revisão P1–P20 em `revisoes-visuais/2026-12-17-ir31.md`; OPPO não medido; IR.30 (fazenda + AAB 1.1) segue depois do aceite.
- 2026-12-17 — IR.32 (game): HUD limpo (sem 0/8, camada e ganho/s em placa), botão MENU, bibopzis brincando com o terreno limpo e linha parada, costura dos botões corrigida (`StyleProof.Paint`); D44; revisão em `revisoes-visuais/2026-12-17-ir32.md`; OPPO e fazenda não medidos; IR.30b segue.
- 2026-12-17 — IR.33 (game): faixa única do HUD (MENU, dinheiro e camada na mesma linha, chips chapados legíveis sem parecer botão); D45; revisão em `revisoes-visuais/2026-12-17-ir33.md`; OPPO medido.
- 2026-12-17 — IR.34 (game): parque limpo sem botão (máquina `ParkFlow`, auto-revelação), HUD só com SAIR, faixa com camada sempre visível; D46; revisão em `revisoes-visuais/2026-12-17-ir34.md`.
- 2026-12-16 — IR.27b (game, só Editor): reprovação da IR.27 registrada (D38); diagnóstico das telas internas, sistema na seção 11 do style guide, prova A/B de loja e álbum (`StyleProof.RunInnerAndQuit`, 4 formatos × pt/en, `ScreenFit` sem problemas), revisão P1–P20 e página privada para a escolha; corrigida a sombra das placas da prova, que cobria a face. Sem IA, sem pacote, 0,00 €; economia e save intocados; aceite pendente (A ou B).
- 2026-12-16 — IR.27 (game): telas internas no estilo B (`InnerSkin`, placas, Baloo 2, toque e movimento reduzido), revisão P1–P20, página de aprovação; aceite da IR.26 registrado (D37);
- 2026-12-16 — IR.26 (game): painel inicial real no estilo B (fonte de corpo Baloo 2, placas, título com zona livre em 16:9, juice e movimento reduzido), revisão P1–P20 e página de aprovação; 193/193, isolamento e `check` PASS; medida no OPPO pendente (aparelho bloqueado); lista de K.x em `kit-sobe-ir26.md`.
- 2026-12-16 — IR.25 (game, só Editor): prova de estilo A/B do menu inicial (4 formatos × pt/en, `ScreenFit` sem problemas), style-guide, board de referências, revisão visual registrada e página privada para o usuário escolher. K.35/K.37/K.38 não existiam no kit; prova feita no jogo por código. Sem IA, sem pacote, 0,00 €; jogo publicado, economia e save intocados.
- 2026-12-16 — IR.24 (docs): decisão D35 do dono do estúdio: padrão visual profissional (v2, P1–P20, revisão visual) e fim do teto de gasto (por motivo, previsão e real); `CLAUDE.md` regras 3–6 reescritas; D29 (teto) superada; D-A e D-B do menu resolvidas; `gasto-ia.md` em tabela de previsão × real; entregas do menu renumeradas IR.25–IR.30. O texto "sem teto" do `studiokit` ainda não estava commitado (`f89fda8`); as regras do jogo apontam para o arquivo do estúdio sem repetir números. Nenhum código, nenhum gasto.
- 2026-12-16 — IR.21: IR.17 (ganho com decimais, "+0,39/s") e IR.17b (vírgula decimal, "1,7K" em pt, "1.7K" em en) ACEITAS no OPPO (dito pelo usuário); o mesmo AAB `JunkToPark-1.0-1.aab` (código 1) serviu ao teste interno/externo e à produção, e o app foi publicado direto em produção (estúdio de uma pessoa só; teste não obrigatório para conta empresarial). Só documentos; a IR.14 segue ADIADA (D34), com dados da produção. Não informado: países, ligação do AdMob à ficha, medida do AAB assinado no OPPO.
- 2026-12-16 — IR.20: Junk to Park PUBLICADO na Google Play (relato do usuário; versão 1.0, `versionCode` 1, AAB assinado com a chave de upload); D27 (save descartável) encerrada, save preservado com migração e teste de compatibilidade (T61); `CLAUDE.md` regra 10 e `loja/passo-a-passo.md` atualizados; só documentos, gasto 0.
- 2026-12-15 — IR.19: gate de marco da loja. Revisão final achou e corrigiu um defeito em `GainNumber` (9,999999999 virava ":"); ficha com álbum e música e 8ª captura `08-album`; **fazenda D24 PASS nos 3 aparelhos na 1ª rodada**; T38 no OPPO com SDK real (anúncios de teste): CPU 8,3 ms, GPU 17,5 ms (máx.) / 9,5 ms (mín.), PSS 485–521 MiB (alarme D30, sem bloqueio) (T60)
- 2026-12-15 — IR.18: parte `~P1:` malformada, truncada, com hex inválido ou fundo fora da faixa cai em álbum vazio e mantém o resto do save (T59, pendência da T54); testes 193/193, configure, isolamento e `check` PASS; economia intocada.- 2026-12-15 — IR.17b: `AppendShort` passa a marca decimal do idioma (pt "1,79K", en "1.79K"), todos os textos de número passam por ele (T58); testes 181/181, configure, isolamento e simulador PASS; APK dev instalado no OPPO (sem captura: o aparelho estava em uso); aceite pendente do usuário.
- 2026-12-15 — D34: IR.14 (modo infinito) ADIADA a pedido do usuário ("Sim, adiar"); retoma com dados (da produção, após a IR.21); seção "Caminho até a loja" escrita; só documentos, gasto 0.
- 2026-12-15 — IR.17: ganho do botão de atualização com decimais abaixo de 10/s (T57); era formato, economia sem erro; testes 180/180, `check` PASS; aceite pendente no OPPO (aceito em 2026-12-16, IR.21).
- 2026-12-15 — IR.16d: os 10 efeitos do Kenney no jogo (WAV derivado do .ogg por `effects_pack.py`, nível calibrado, normalização da Unity desligada; T56); testes 178/178, isolamento e simulador PASS; fazenda 1 rodada (`ir16d-r1`): A06 p95 35,2 ms PSS 387 MiB, A36 5G 33,3 ms 348 MiB, Pixel 9 33,4 ms 437 MiB, os 3 passaram; OPPO não medido (app de teste da música preservado); aceite pelo ouvido pendente do usuário.
- 2026-12-15 — IR.16 fase C (IR.16c): música do Stable Audio no jogo (4 faixas, troca suave, crédito), T55; fazenda 3 de 3, OPPO dentro do alarme; escuta no OPPO pendente do usuário.
- 2026-12-15 — IR.16: escuta cega 2 dos efeitos, 5 de 7 novos (D33); `Sold` e `Reward` ficam sintetizados; nova entrega IR.16d (integrar os 10 efeitos) escrita, só depois da IR.16c.
- 2026-12-15 — IR.16: escuta cega dos efeitos (Impact) 5 de 6 para os novos (D32); `Tantrum` fica sintetizado; escuta 2 pendente.
- 2026-12-15 — IR.16 fase B: escuta cega 4 de 4 para as faixas novas (D31), análise e laços (T50), página de escuta; fase C preparada no plano, condicionada à licença do plano Free; efeitos Kenney: download recusado a script, o usuário baixa os zips.
- 2026-12-15 — IR.16 fase A feita (D29, T49): regra 5 trocada (teto 15 €), inventário do áudio, roteiro e página de teste de música no Stable Audio Free, licença lida; gasto 0,00 €; aceite pendente: o usuário gera as faixas.
- 2026-12-15 — Aceites do usuário registrados: IR.11 ("Aprovo a IR.11") e IR.7, IR.8, IR.9, IR.8e ("Aprovo os quatro"); da IR.9 ficam do usuário a chave de envio, o AdMob e o Play Console, só depois da IR.15.
- 2026-12-15 — Aceite da IR.8d ("Aprovo a IR.8d") e escolha da IR.12 ("C em duas entregas") registrados.
- 2026-12-15 — IR.13 feita (T47) e ACEITA ("Aprovo IR.13, modo infinito fica para depois da IR.15"): monte de 960 peças em camadas por mundo, HUD por camada; OPPO mínima GPU p95 9,6 ms, PSS 421–426 MiB; fazenda D24 PASS nos 3 (A06, A36 5G, Pixel 9). Ordem nova: IR.15 (15a–15e) → IR.14 → loja.


- 2026-12-15 — IR.15 desenhada (T48): 4 caminhos (base, A pintura, B álbum sem fim, C mural), mockups, custo e risco, página de aceite; escolha do usuário pendente.
- 2026-12-15 — IR.15a feita (T50): painel inicial substitui o menu ☰ e abre a cada abertura (mundos, loja, equipe, ajustes como destinos; ÁLBUM desligado até a 15d); EditMode 152/152, simulador PASS, capturas pt/en em 4 formatos, OPPO sem anúncios 448 MiB (painel) e 419–422 MiB (jogando).
- 2026-12-15 — IR.15b feita (T51): 9 pinturas renderizadas do motor (3 mundos × 3 luzes, ASTC), catálogo de dados e carregador sob demanda no painel; EditMode 157/157, simulador PASS, OPPO sem anúncios 436–438 MiB estável com a pintura (dentro do ruído do antes).
- 2026-12-15 — IR.15c feita (T52): peças reveladas, save `P1` e modal de peça nova/pintura completa; da 4ª visita sem peça nova; EditMode 177/177, simulador PASS, OPPO sem anúncios 449–451 MiB jogando.
- 2026-12-15 — IR.15d feita (T53): álbum, fundo escolhível atrás do palco e pinturas `_Small` por faixa de aparelho; EditMode 178/178, simulador PASS, OPPO 434–457 MiB (álbum) e 435–453 (fundo).
- 2026-12-15 — IR.15e feita (T54): limpeza e revisão de segurança sem achados, fazenda D24 PASS nos 3 na 1ª rodada, OPPO dentro dos alarmes, sem alocação por quadro; aceite do usuário pendente (painel, peça, álbum, fundo).
- 2026-12-15 — D26 decidida ("C em duas entregas"), D27 (save descartável) e D28 (IR.15) registradas; IR.13 aberta; IR.11 feita (`b1835da`), aceite pendente.

- 2026-12-15 — IR.12 feita (T45), aceite pendente: propostas C (monte em camadas + fases infinitas) e D (só legibilidade) com capturas do motor, custo e risco; recomendação C em duas entregas (IR.13, IR.14). Nada do jogo mudou.
- 2026-12-15 — D25 e D26 registradas (pedidos do usuário: legibilidade do Bibopzi atingido, IR.11; progresso da limpeza perceptível, IR.12). O AAB assinado espera as duas (lançamento sem pressa). IR.12 aberta (só desenho).
- 2026-12-15 — IR.8e feita, aceite pendente (T42): ícone em duas versões (A rosto do robô, B símbolo de reciclagem) gerado por código, conferido em 48/72/96/192 px; página de aceite; nada aplicado até o usuário escolher.
- 2026-12-15 — IR.10 feita (D24, T40, T41; K.32 no kit 0.37.1): gate na fazenda PASS nos 3 aparelhos (A06, A36 5G, Pixel 9) na rodada 2; a regra 3 do estúdio e do jogo agora é a da fazenda. Próximo: o AAB assinado do usuário.
- 2026-12-15 — IR.8d: gate curto no OPPO PASS (decisão do usuário); página de aceite publicada; pedido "gate na fazenda de celulares" registrado como entrega futura. Próximo: aceite da IR.8d, depois o AAB assinado.
- 2026-12-15 — K.31 feita no kit (`399bf65`, studiocast 0.7.0): retratos do Bibopzi atual. IR.8d feita no código (T39,
  `a463545`); gate no OPPO interrompido (aparelho saiu do USB): continua pelo prompt no fim.
- 2026-12-15 — IR.9 feita (T37, T38): save migrado, AAB de conferência, gráficos e privacidade; gate adiado para a IR.8d;
  aceite pendente. Pedido do usuário vira a IR.8d. Próximo: IR.8d.
- 2026-12-14 — IR.9 bloco 1 (T37): identidade da loja, build do AAB, privacidade e passo a passo; IR.8c aceita.
- 2026-12-14 — IR.8c feita (T36): menu e loja na proposta A; aceite pendente. Próximo: IR.9.
- 2026-12-14 — D23 decidida: proposta A (barra de abas e loja em vitrine).
- 2026-12-14 — IR.8c parte 1: ficha D23 (3 propostas de menu e loja) enviada ao usuário.
- 2026-12-14 — IR.8b aceita pelo usuário ("Aprovo a IR.8b, segue").
- 2026-12-14 — IR.8b feita (T32–T35): Prensa com 4 modelos (fardo e caminhão junto), minijogo do conserto e o corte de
  memória dos cartões-postais; aceite pendente. Próximo: IR.8c.
- 2026-12-14 — IR.8a feita (T31): módulo UnityWebRequest no manifest, console sem erros no OPPO, save restaurado depois
  da troca de chave de debug. Próximo: IR.8b.
- 2026-12-09 — IR.8 feita (T30): o jogo em português e inglês pelo idioma do celular, capturas e gráficos da loja nos
  dois idiomas, OPPO sem piora; aceite da tradução pendente. Próximo: IR.9 (fecho da loja).
- 2026-12-09 — K.30 feita no kit (0.37.0, `5a5e896`): textos por idioma. Próximo: IR.8 → fecho da loja.
- 2026-12-09 — IR.7 feita sem AAB (T28): som que faltava, ícone com os Bibopzis (quadro próprio do jogo), gráficos da
  loja por script e a ficha "Junk to Park" em inglês e português. Próximo: K.30 (textos por idioma no kit) → IR.8 →
  fecho da loja.
- 2026-12-09 — IR.5c aceita ("Aprovo a IR.5c"); D20 e D21 decididas (A e A): gate oficial dos 3 mundos aprovado.
- 2026-12-09 — IR.5e feita (T27): IR.5c conferida no OPPO; cortes de memória (malhas, chapéus); gate oficial 3× nos 3
  mundos PASS menos dois pontos levados ao usuário (D20 memória com anúncios, D21 CPU nos núcleos lentos).
- 2026-12-09 — IR.5c feita (T26): Ferro-velho, Ímã e Ferrugão; um mundo por vez na memória; validação verde e
  capturas conferidas. OPPO desconectado: instalação, alarme, PSS e conferência pelo ícone ficam para a sessão do gate.
- 2026-12-09 — IR.5a aceita pelo usuário ("Aprovo").
- 2026-12-09 — IR.5d aceita ("Aprovo", no OPPO). K.27 aberta no kit (chapéus e, se couber, acessórios de costas e pés).
- 2026-12-09 — IR.5d feita (T24): equipe de 8 com mochila e tênis, loja com pinturas e especiais, missões, achados e
  birra ativa (D19); save `W2` com o save do usuário preservado; aceite pendente.
- 2026-12-08 — IR.5a feita (T23): laço da D18 (recomeço da fábrica, Sementes, loja, galeria, ciclo), save IR3 com a
  migração conferida no OPPO pelo ícone (terreno 3 antigo → Lixão ciclo 2, 35 Sementes); aceite pendente.

- 2026-12-06 — IR.1 feita: projeto, regras, plano, decisões P1, P2, T1–T7 e curva de economia dos terrenos 1–3.
- 2026-12-06 — IR.2 feita: ficha de arte e 9 prévias por código (T8); ficha D1 levada ao usuário (recomendação A, vilão Montão).
- 2026-12-06 — IR.3 feita: cena de palco, fonte, SDK de anúncios com ID de exemplo, APK de desenvolvimento (T9, T10);
  aceite pendente: capturas e gate 3× (instalação bloqueada no aparelho).
- 2026-12-06 — IR.3 gate 3× no aparelho: 1ª rodada com MSAA 4× falhou na GPU (14,5 ms); com MSAA 2× PASS (GPU p95
  9,8–10,0 ms). App removido e APK apagado; aceite pendente: capturas.
- 2026-12-06 — IR.3 aceita (A1): capturas aprovadas; restauração visual e paisagem viram a IR.4b, depois da IR.4.
- 2026-12-06 — IR.4 feita: fatia jogável do terreno 1 (T11), primeiro parque no aparelho em 12,4 min, gate 3× PASS
  (GPU p95 10,7–10,8 ms); aceite pendente: o usuário jogar o terreno 1 e ouvir os sons.
- 2026-12-06 — IR.4 corrigida: tela preta e sem toque quando aberta pelo ícone (luz e paleta perdidas na cena, sem
  EventSystem); gate 3× PASS de novo; D4 decidida pelo usuário (Bibopzis carregam, Montão faz birra): IR.4 substituída,
  próximas K.x (movimentos do Bibopzi) e IR.4c; app removido do aparelho.
- 2026-12-06 — K.26 feita no kit (movimentos do Bibopzi, kit 0.31.0, studiocast 0.3.0). IR.4c feita: laço da D4
  (T12) com os movimentos do kit, economia refeita (`check` PASS), primeiro parque no celular em 13,75 min, gate 3× PASS
  (GPU p95 10,5–11,0 ms); app instalado com o save zerado; aceite pendente: o usuário jogar o terreno 1 e ouvir os sons.
- 2026-12-06 — IR.4d (código): linha em U embaixo com caminhão (D5, T13), lixo só pelo arremesso do Bibopzi, caixa
  visível de costas, economia re-simulada (`check` PASS); EditMode 41/41, capturas nos 4 formatos; APK em Downloads
  esperando o usuário instalar para medir no aparelho.
- 2026-12-07 — IR.4d no aparelho: primeiro parque em 14,85 min; a GPU na birra passou do limite (11,1–11,2 ms);
  ordem de desenho T14 (ganho ~0) e HUD por cima da cena T15 (−0,3 ms, imagem igual): gate 3× PASS e uma rodada quente,
  GPU até 11,0 ms, sem folga; ficha D7 (nitidez cheia agora, 92% como reserva) ao usuário; app instalado com o save
  zerado. D6 registrada no plano: IR.4e campo maior → IR.4f máquinas vivas → IR.4b ampliada → IR.5.
- 2026-12-07 — IR.4c e IR.4d aceitas; D8 decidida (qualidade adaptável, 22/11 ms). IR.4g feita: qualidade adaptável
  (T16), gate nas duas pontas e 30 min no Xiaomi PASS; D9 decidida (OPPO no dia a dia com alarme relativo, gate
  oficial no Xiaomi só nos marcos); números do OPPO lado a lado na T16; app de medição removido, dev com save zerado.
- 2026-12-07 — IR.4e: correção curta (save no disco a cada 10 s e a cada compra, tela sem apagar; `fce6c3e`); ficha
  D10 ao usuário com capturas de prévia, resposta "B+"; campo maior com céu e montanhas, viagem por área, T17; OPPO:
  primeiro parque 13,48 min e alarme sem disparar. Aceite do usuário pendente.
- 2026-12-07 — IR.4e aceita ("Aprovo a IR.4e"). IR.4f feita: máquinas vivas e mesa de fardos (T18), EditMode 61/61,
  alarme do OPPO sem disparar nas duas pontas, conferência pelo ícone; página de aceite publicada; aceite pendente.
- 2026-12-07 — IR.4f, primeira olhada do usuário: tirar a poeira do funil, esteira abarrotada, fardos sumindo com a
  mesa cheia. Ajuste só visual (T18): no máximo 2 itens/s na tela, caçamba de 12, caminhão mais rápido; aceite pendente.
- 2026-12-07 — IR.4f aceita. IR.4b: ficha D11 ao usuário com prévia por código; resposta "A+" (festa, laguinho no meio,
  fundo e céu com a limpeza, densidade pela medida).
- 2026-12-08 — IR.4b feita (T19): o terreno revive área por área com festa; OPPO no pior momento sem alarme (máxima
  15,0–15,9 ms, mínima 6,2–6,3 com o degrau novo, CPU ≤ 8,0); PSS do OPPO 403–451 MB no segundo dia, a conferir no
  Xiaomi; página de aceite publicada; aceite pendente. Próximo: o marco do Xiaomi.
- 2026-12-08 — D15 na IR.4b: a festa da área tem 2 borboletas menores que pousam na grama limpa (T19); OPPO máxima
  16,5–16,7 ms, mínima 6,0–6,2, sem alarme; save do usuário preservado; aceite pendente.
- 2026-12-08 — IR.4h feita (T20): "+X/s" e "NÃO AJUDA AGORA" nos botões, dinheiro real por segundo, birra com
  lixo dourado, oficina e máquina soterrada, falas do Montão e o canteiro dele no parque; `check` PASS, EditMode 79/79;
  OPPO máxima 16,0–16,1 ms, mínima 5,4–5,7, sem alarme; save do usuário preservado; página de aceite publicada; aceite pendente.
- 2026-12-08 — IR.4b aceita: o usuário aprovou no OPPO ("Aprovo a IR.4b").
- 2026-12-08 — IR.4h aceita: o usuário aprovou no OPPO ("Aprovo a IR.4h").
- 2026-12-08 — D16 (gate oficial no OPPO). Marco feito: gate do terreno 1 no OPPO com a T21 revista (folga ~25×
  pela medida de carga, a linearidade falhou e o teto é a passada em saturação); todos os limites PASS; PSS explicado
  pela memória da GPU; 30 min no automático dispensados pelo usuário (a rodada de 22 min ficou no degrau 0, sem limite por calor); save do usuário preservado.
- 2026-12-08 — IR.6 aceita ("Aprovo a IR.6"). O usuário pediu 3 mundos na v1, com reset da fábrica entre mundos e novidade em cada um (máquinas, tipos de melhoria, chefes, skins): a IR.5 enxuta da D17 fica em revisão pela D18.
- 2026-12-08 — D17 (lançar rápido: IR.6 → IR.5 enxuta → IR.7). IR.6 feita: anúncio 2× e ganho offline (T22), conferidos
  no OPPO pelo ícone com o save do usuário; alarme da GPU sem disparar; PSS 524–539 MB com o SDK de anúncios fica para o
  gate antes da loja; aceite pendente.

## Prompt da próxima sessão

### Prompt da IR.35 — pose sentada nos bancos (depois da IR.34)

> Projeto IdleRecycling. Siga CLAUDE.md e `.claude/sessao.md`; leia o Painel e [`kit-sobe-ir33.md`](kit-sobe-ir33.md). Entrega IR.35: integrar a pose sentada que o kit passou a oferecer (outra sessão a constrói no `studiokit`; não editar o kit) para os bibopzis sentarem nos bancos do parque durante o brincar (`HelperCrew.playing`), sem cortar no encosto. Revisão P1–P20 com capturas, página de aprovação privada, validações (EditMode, isolamento, economia).

### Prompt da IR.30b — gate na fazenda + AAB 1.1 (depois da IR.35)

> Projeto IdleRecycling. Siga CLAUDE.md e `.claude/sessao.md`; leia o Painel e [`gate-fazenda.md`](gate-fazenda.md). Entrega IR.30b: rodar o gate nos 3 aparelhos da fazenda com o HUD da IR.33 (o login do gcloud é ato do usuário; se faltar, registrar e parar) e fechar o AAB 1.1 com `versionCode` 2 (assinatura e envio à Play são do usuário). Medir também o OPPO se a tela estiver destravada (só instalar por cima, nunca limpar dados).

### Prompt da IR.29 — revisão visual final

> Projeto IdleRecycling (Jungle Degree). Siga CLAUDE.md e `.claude/sessao.md`. Leia o Painel, [`style-guide.md`](style-guide.md) e [`revisoes-visuais/2026-12-16-ir28.md`](revisoes-visuais/2026-12-16-ir28.md). Entrega IR.29: revisão visual final do jogo todo (painel, jogo a correr, 5 telas internas, 3 modais, ícones) por P1–P20 item a item, capturas 4 formatos × pt/en olhadas, correção do que reprovar, OPPO desbloqueado para o que for de mão (só instalar e remover o nosso app), registro em `docs/revisoes-visuais/AAAA-MM-DD-ir29.md`; sem revisão aprovada o jogo não vai à loja. Sem economia nem save. Depois IR.30 (gate na fazenda + AAB 1.1, `versionCode` 2). Commit `game: … (IR.29)` em `main`.

### Sem prompt de sessão pendente (histórico: estado antes da IR.24)

**O jogo foi publicado na Google Play em 2026-12-16 (IR.20); o save agora é preservado (T61).** A IR.13 está feita e aceita (fazenda D24 PASS). **IR.17/17b (aceitas em 2026-12-16), IR.18 e IR.19 feitas; o que resta da loja é só do usuário (ver "Caminho até a loja"); a IR.14 (modo infinito, muda economia e save) está ADIADA (D34) até haver dados da produção (publicado direto, sem teste fechado, IR.21) e pede o ok do usuário.**

A IR.11 está feita e aceita. A IR.10 está feita (gate na fazenda PASS). A IR.8e foi aceita (ícone C1) e a IR.8d também foi aceita; depois vem o **AAB assinado** (do usuário: chave,
Play Console, AdMob). Se a arte ou o desempenho mudarem antes da loja, repetir a fazenda pelo
[`gate-fazenda.md`](gate-fazenda.md) (uma rodada por aparelho; reprovou, mais duas e vale 2 de 3).

### Prompt da IR.15 (DESENHO primeiro; só depois da IR.13 e da IR.14)

Entrega IR.15 (D28): desenhe, sem implementar, propostas para (1) um dashboard inicial ao abrir o jogo, com a fase atual e acesso a configurações, mapas e loja; (2) um progresso que libera peças de um puzzle, cujo puzzle completo vai a um álbum ou vira fundo escolhível do mapa; (3) um motivo para jogar além dos 3 mundos. Capturas pelo motor no padrão de arte, custo e risco (memória ≤ 450 MiB, save, gate da fazenda) e recomendação; página de aceite privada para o usuário escolher. Só depois da escolha vem a implementação, e só depois dela o AAB assinado.

### Blocos de implementação da IR.15 (desenho aceito: A; abrem depois da IR.13, em ordem 15a → 15e; a IR.14 vem depois da 15e)

Cada prompt é autossuficiente. Cada bloco deixa o jogo rodando e commitado; o aceite do usuário é no 15e. Contexto comum a todos:

> Projeto IdleRecycling (Jungle Degree; Unity 6000.6.7f1, Android retrato). Siga CLAUDE.md e `.claude/sessao.md`; leia o Painel deste plano, [`ir15-dashboard-puzzle.md`](ir15-dashboard-puzzle.md) (desenho aceito: caminho A, pintura do parque), a T48 e a D28 em `decisoes.md`, e os mockups em `docs/ir15/`. Decisões do usuário (2026-12-15): 9 pinturas = 3 mundos × luz (manhã, entardecer, noite), 8 peças cada, peças vindas das camadas da IR.13 (Lixão 1 camada/peça, Praia 2, Ferro-velho 3; números em `LineTuning`, sem economia nova); id de pintura = (mundo, variante, semente) para o álbum sem fim entrar depois da IR.14; o painel inicial **substitui o menu ☰** (atalhos MUNDOS, LOJA, EQUIPE, ÁLBUM, engrenagem para ajustes) e abre a cada abertura do jogo com um toque em JOGAR (ganho offline mantido); o fundo escolhido vale no painel e atrás do palco; anúncio premiado fora. Regras fixas: padrão de arte do estúdio (nada low-cost; sem IA externa; arte só de código do estúdio, repetível; nada copiado de outro jogo), sem `Instantiate`/`Destroy` em runtime (pools), zero alocação por quadro, `[SerializeField] private`, lógica pura testável em `Economy`, textura de pintura comprimida e carregada só com painel/álbum aberto (padrão T35), PSS sem anúncios no OPPO ≤ 450 MiB (medir com `-irNoAds`, OPPO só instalar e remover o nosso app), save de teste descartável (D27) mas formato versionado e validação de entrada, simulador `dotnet run --project Tools/economy-sim -- check` PASS, EditMode verde. Uma sessão escrevendo por repositório; git conforme o CLAUDE.md global (main, pull --ff-only, push fast-forward); um commit por bloco, `game: <resumo> (IR.15x)`, só os arquivos do bloco. Nada de segredos; nunca Play Console/AdMob. Capturas pelo motor (script de Editor temporário) conferidas contra a lista low-cost antes de mostrar. Ao fim, atualizar só a seção IR.15 do plano, uma linha no Histórico e uma entrada T nova com o que mediu.

#### Prompt da 15a — Painel inicial (sem puzzle ainda)

Entrega IR.15a: Pré-requisito: IR.13 concluída e commitada. Crie o painel inicial como sobreposição do palco já carregado (não é cena nova): semente, engrenagem (ajustes), cartão com o mundo atual, "CAMADA N DE M · %" e barra (dados da IR.13), botão JOGAR, atalhos MUNDOS/LOJA/EQUIPE/ÁLBUM (ÁLBUM aparece desativado até o 15d), faixa da missão. Ele abre a cada abertura do jogo (com ganho offline como hoje) e substitui o ☰: as 4 telas atuais (D23) viram destinos dos atalhos, sem perder função; remova o ícone ☰ e o código que ficar morto. Deixe o espaço da pintura no topo com a arte do mundo atual (postal já existente, carregado só com o painel aberto) para o 15b/15c preencherem. Textos em pt e en. Validação: testes, simulador PASS, capturas pt/en em 3 proporções (16:9, 19,5:9, 21:9) com área segura, medida de PSS no OPPO sem anúncios (painel aberto e fechado) e de frame no jogo. Deixa pronto: jogo roda com o painel novo, sem puzzle. Sem aceite do usuário aqui (vai no 15e).

#### Prompt da 15b — Ferramenta de renderização e textura sob demanda das 9 pinturas

Entrega IR.15b: Pré-requisito: 15a commitado. Crie o script de Editor repetível que renderiza do motor o parque limpo de cada mundo em 3 luzes (manhã, entardecer, noite: troque a luz/tint e a cor do ambiente, não filtro de imagem) em retrato ~2:3, sem HUD, e grava 9 imagens em `Assets/IdleRecycling/Resources/Paintings/` com importação comprimida (ASTC, ~768×1152 [I]; meça o tamanho real e o PSS). Defina `PaintingCatalog` (dado, pura, testável): id (mundo, variante, semente), nome pt/en, peças=8, camadas por peça por mundo (em `LineTuning`). Crie o carregador de textura sob demanda (carrega ao abrir painel/álbum, libera ao fechar, sem alocação por quadro) e mostre a pintura inteira, ainda sem peças, no espaço do painel. Entregue as 9 capturas lado a lado contra o padrão de arte; se alguma luz ficar feia ou ilegível, ajuste a luz e regere (arte que não passa não entra). Validação: testes do catálogo, simulador PASS, PSS no OPPO sem anúncios com painel aberto (alvo: ≤ +1 MiB [I]; relate o medido), tamanho do APK. Deixa pronto: 9 pinturas reais carregáveis e catálogo de dados.

#### Prompt da 15c — Peças, save e modal de peça nova

Entrega IR.15c: Pré-requisito: 15b commitado. Lógica pura `PaintingProgress` (em `Economy`, sem Unity, testes): peças ganhas = camadas limpas ÷ camadas por peça, por (mundo, variante); a variante avança a cada volta ao mundo (1ª manhã, 2ª entardecer, 3ª noite, depois repete a noite ou segue o desenho da T48: registre a decisão); peças em bits. Save versionado `P1` (id mundo/variante/semente, bits das peças, fundo escolhido) anexado ao formato atual com validação de entrada (campos fora de faixa viram padrão); como o save de teste é descartável (D27), sem migração, mas deixe o formato final documentado em `economia.md`. Interface: o painel mostra a pintura com peças reveladas e as demais como silhuetas escuras com "?"; chip "3/8" com miniatura ao lado da linha de camada no HUD do jogo; modal "PEÇA NOVA! 4 DE 8" ao limpar a camada que dá a peça (em pool, sem alocação por quadro, sem bloquear o jogo mais que um toque); ao completar, modal "PINTURA COMPLETA" (botões USAR DE FUNDO e VER NO ÁLBUM, ainda ligados só ao fundo). Argumento de linha de comando de teste para colocar o jogo numa pintura/peça (validado, sem tocar no save real). Validação: testes, simulador PASS, capturas dos estados (0, 3, 8 peças, modal), PSS e frame no OPPO, sem alocação por quadro. Deixa pronto: o puzzle funciona de ponta a ponta no painel e no jogo, sem álbum.

#### Prompt da 15d — Álbum e fundo escolhível

Entrega IR.15d: Pré-requisito: 15c commitado. Tela ÁLBUM: grade de 9 pinturas (mundo × luz), feitas como miniatura, em andamento (peças) e bloqueadas (silhueta, "???"), toque abre a pintura grande; botão USAR DE FUNDO (marca "FUNDO ✓"). O fundo escolhido aparece no painel e atrás do palco (camada de fundo do jogo/UI, uma textura por vez, carregada sob demanda, liberada ao trocar; sem fundo, o comportamento atual). Mapa/mundos fica fora. Miniaturas pequenas e comprimidas ou geradas da própria textura sem nova alocação por quadro; só uma pintura grande em memória por vez. Textos pt/en. Habilite o atalho ÁLBUM do painel. Validação: testes, simulador PASS, capturas pt/en, PSS no OPPO sem anúncios com álbum aberto e com fundo ligado atrás do palco (≤ 450 MiB; se passar, pare e reduza a resolução da textura antes de seguir) e frame no jogo com fundo ligado. Deixa pronto: toda a função da proposta A, faltando só o gate e o aceite.

#### Prompt da 15e — Medida final, fazenda de celulares e aceite do usuário

Entrega IR.15e: Pré-requisito: 15a–15d commitados. Rode a revisão de limpeza (`/simplify`) e `/security-review` no que mudou; remova código morto. Meça no OPPO sem anúncios (PSS com alarme de 450 MiB, CPU p95 ≤ 11 ms, GPU p95 ≤ 11 ms na mínima; tudo alarme, não aprovação: a aprovação é a fazenda, D30) e rode o gate da fazenda de celulares nos 3 aparelhos pelo [`gate-fazenda.md`](gate-fazenda.md) (uma rodada por aparelho; reprovou, mais duas e vale 2 de 3; a `gcloud auth login` é do usuário: se faltar, registre como pendente e diga o passo exato). Jogue o fluxo completo por script/argumentos: abrir no painel, ganhar peças, completar uma pintura, usar de fundo, voltar ao painel. Gere capturas finais pt/en e a página de aceite privada (mockups reais do motor, medidas, o que ficou de fora). Registre a T com números medidos e comandos. Aceite do usuário: ele confere o painel, o ganho de peça, o álbum e o fundo no OPPO ou pelas capturas. Depois do aceite, o AAB assinado segue pelo plano (a IR.14 foi adiada, D34).

**Feita em 2026-12-15 (T54), aceite do usuário pendente** (painel, ganho de peça, álbum, fundo; ficha do fundo A/B na página de aceite). Fazenda D24: PASS nos 3 na 1ª rodada (A06, A36 5G, Pixel 9); OPPO: mínima GPU p95 6,9 ms, PSS 426–433 MiB; sem alocação por quadro; revisão de segurança sem achados.

### Prompt da IR.30 — gate na fazenda + AAB 1.1

> Projeto IdleRecycling (Jungle Degree). Siga CLAUDE.md e `.claude/sessao.md`. Leia o Painel, `docs/gate-fazenda.md` e [`revisoes-visuais/2026-12-16-ir29.md`](revisoes-visuais/2026-12-16-ir29.md). Entrega IR.30: gate de desempenho na fazenda do Google nos 3 aparelhos (A06, A36 5G, Pixel 9) com o build de desenvolvimento, registro das rodadas, e AAB 1.1 com `versionCode` 2 (save preservado, D27 terminou). Nunca enviar nada ao Play Console. Sem segredos. Commit `game: … (IR.30)` em `main`.
