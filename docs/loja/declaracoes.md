# Declarações no Play Console — Junk to Park

Respostas para o usuário copiar em **Conteúdo do app**. Nada foi enviado. Escritas com o que o jogo faz (AdMob com UMP, a
telemetria do plugin de anúncios da T31, save local); o que depende do texto atual do formulário está marcado
**[conferir]**. A política correspondente é a [`privacidade.md`](privacidade.md).

## Segurança dos dados

| Pergunta | Resposta |
|---|---|
| O app coleta ou compartilha algum dos tipos de dados exigidos? | **Sim** |
| Todos os dados são criptografados em trânsito? | **Sim** **[conferir]** (os SDKs do Google usam HTTPS) |
| O app permite criar conta? | **Não** |
| Há um jeito de pedir a exclusão dos dados? | **Sim**: o e-mail da política **[conferir]** |

Tipos de dados (tudo o que não está na tabela: **não coletado**):

| Tipo | Coletado | Compartilhado | Obrigatório? | Finalidades | De onde vem |
|---|---|---|---|---|---|
| Localização aproximada | Sim | Sim | Sim | publicidade ou marketing; análise; prevenção de fraude | AdMob (endereço IP) |
| Atividade no app: interações com o app | Sim | Sim | Sim | publicidade ou marketing; análise; prevenção de fraude | AdMob (abertura do app, anúncios vistos e tocados) |
| Informações e desempenho: registros de falhas | Sim | Sim | Sim | análise | telemetria do plugin de anúncios (exceções) |
| Informações e desempenho: diagnóstico | Sim | Sim | Sim | publicidade ou marketing; análise; prevenção de fraude | AdMob e telemetria do plugin (tempo de cada chamada, versões, modelo do aparelho) |
| Dispositivo ou outros IDs | Sim | Sim | Sim | publicidade ou marketing; análise; prevenção de fraude | AdMob (ID de publicidade) e telemetria do plugin (um identificador) |

"Obrigatório" porque o jogador não tem no jogo uma opção que desligue toda a coleta (a telemetria não tem chave). O
processamento **não** é só temporário.

## As outras declarações

| Seção | Resposta |
|---|---|
| Política de privacidade | `https://jungledegree.com/junk-to-park/privacy/` (publicar antes) |
| Anúncios | **Sim**, o app contém anúncios |
| ID de publicidade | **Sim**, usa; finalidades: publicidade ou marketing, análise e prevenção de fraude |
| Acesso ao app | Todas as funções disponíveis sem acesso especial |
| Público-alvo | **13–15, 16–17 e 18+**; não atrai crianças de propósito. [I] O visual de desenho animado pode levar o Google a perguntar de novo |
| Classificação do conteúdo (IARC) | categoria Jogo; sem violência, medo, sexo, linguagem, drogas, apostas, compras nem interação entre usuários |
| Apps de notícias, governo, finanças, saúde | Não |
| Categoria da ficha | Jogos → Simulação |

## Teste fechado (12 testadores por 14 dias)

**Pelo que está registrado, não será exigido.** A regra vale para contas **pessoais** criadas depois de 13/11/2023
([página oficial](https://support.google.com/googleplay/android-developer/answer/14151465)), e a conta Play do estúdio é de
**organização** (JUNGLE DEGREE, LDA, registro do estúdio de 2026-11-24). Que ela não vale para organizações é dedução: a
página oficial só cita as pessoais. O Console dá a palavra final: se, em **Painel** do app, aparecer "Solicitar acesso à
produção" com o teste de 12 pessoas, pare e avise a sessão.
