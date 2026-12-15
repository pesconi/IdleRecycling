# Passo a passo da loja — Junk to Park (só o usuário faz)

A sessão nunca entra no Play Console nem no AdMob, não aceita termos e não vê chave, senha nem ID real. Faça na ordem; os
comandos são para o PowerShell, na pasta `C:\projects\games\IdleRecycling`.

> **Antes do passo 4:** o AAB assinado só deve ser gerado depois da entrega IR.8d (menu atrás de um ícone e o Bibopzi atual
> na loja, pedido de 2026-12-15), que também roda o teste de desempenho do build final no celular (ainda não medido). Os
> passos 1 a 3 podem ser feitos já.

## 1. Publicar a página de privacidade

Copie a pasta [`site/junk-to-park/`](site/junk-to-park/privacy/index.html) para a raiz do site do estúdio (ao lado da do
Gigabolt) e abra <https://jungledegree.com/junk-to-park/privacy/> no celular. O botão dos Ajustes do jogo abre esse endereço.

## 2. Criar a chave de upload (uma vez)

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe' -genkeypair -v -keystore "$env:USERPROFILE\keys\junktopark-upload.jks" -alias upload -keyalg RSA -keysize 4096 -validity 10000
```

Antes, crie a pasta `keys` na sua pasta de usuário. Guarde o arquivo e a senha **também fora deste PC** (gerenciador de senhas
e uma cópia na nuvem): a formatação de 2026-12-14 já apagou uma chave de testes. Nunca dentro do repositório.

## 3. AdMob

1. No AdMob, crie o app **Junk to Park** (Android, ainda não publicado) e um bloco de anúncios **premiado**.
2. Em Privacidade e mensagens, crie a mensagem de consentimento (RGPD) e publique-a para este app.
3. Crie o arquivo `C:\projects\games\_privado\junktopark\admob-ids.json`, fora dos repositórios, com os dois IDs:

```json
{ "appId": "ca-app-pub-XXXXXXXXXXXXXXXX~XXXXXXXXXX", "rewardedUnitId": "ca-app-pub-XXXXXXXXXXXXXXXX/XXXXXXXXXX" }
```

## 4. Gerar o AAB assinado

Feche o Unity deste projeto e rode:

```powershell
powershell -ExecutionPolicy Bypass -File Tools\store\build-signed-aab.ps1 -Keystore "$env:USERPROFILE\keys\junktopark-upload.jks"
```

Ele pede as senhas sem mostrá-las e grava `C:\temp\idlerecycling\loja\JunkToPark-1.0-1.aab`. No fim mostra quem assinou: se
aparecer "Android Debug", não envie. Se o build falhar ou a janela for fechada no meio, não faça commit de nada: os seus IDs
podem ter ficado em arquivos do projeto (peça à sessão para restaurá-los). O arquivo `CHECK` gerado pela sessão é só para medir e **nunca** deve ser enviado.

## 5. Play Console

1. **Criar app:** Junk to Park, jogo, grátis, idioma padrão inglês (Estados Unidos). Os termos são você quem aceita.
2. **Conteúdo do app:** copie as respostas de [`declaracoes.md`](declaracoes.md).
3. **Ficha da loja:** textos de [`ficha/en-US.md`](ficha/en-US.md); adicione português (Brasil) com [`ficha/pt-BR.md`](ficha/pt-BR.md). Ícone,
   destaque e 7 capturas por idioma: pasta `C:\temp\idlerecycling\loja\graficos`.
4. **Teste interno:** envie o AAB, adicione o seu e-mail como testador e instale pelo link. Abra, jogue, veja um anúncio.
5. **Produção:** todos os países (D3), o mesmo AAB, enviar para revisão. Se o Console exigir teste fechado com 12 pessoas,
   pare e avise (ver o fim de `declaracoes.md`).
6. No AdMob, ligue o app à ficha da Play depois de publicado.
