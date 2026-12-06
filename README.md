# IdleRecycling (nome provisório)

Jogo mobile da Jungle Degree: idle incremental em tela vertical. O lixo do terreno cai num funil e desce uma linha só
— funil → esteira → triturador → prensa → fardo vendido — até o terreno ficar limpo e virar parque. Quatro melhorias
(Funil, Esteira, Triturador e os Bibopzis, os robozinhos do estúdio) e um terreno novo a cada parque.

- Motor: pacote `com.jungledegree.studiokit`, lido de `C:\projects\games\studiokit` (os dois repositórios lado a lado
  em `C:\projects\games\`).
- Unity 6000.6.7f1, URP, Android, retrato. Cena de entrada: `Assets/IdleRecycling/Scenes/Main.unity`.
- Regras: [`CLAUDE.md`](CLAUDE.md). Plano: [`docs/plano-de-entregas.md`](docs/plano-de-entregas.md). Decisões:
  [`docs/decisoes.md`](docs/decisoes.md). Economia: [`docs/economia.md`](docs/economia.md).

Configurar o projeto (Editor fechado):

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' -batchmode -projectPath C:\projects\games\IdleRecycling -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.ConfigureAndQuit -logFile C:\temp\idlerecycling\configure.log
```

Simular a economia e conferir os alvos:

```powershell
dotnet run --project Tools/economy-sim
```
