# M4 — pacote autocontido, instalador e fim do launcher Edge

**Data:** 08/12/2026 · **Status:** concluído · **Versão:** 1.0.0 · **Próxima etapa:**
assinatura de código com certificado de produção e publicação do download.

O M4 fechou a distribuição: o app Avalonia deixou de depender do build output e do
launcher do Edge. O build publica um executável autocontido, copia os sidecars para a
mesma pasta, gera um instalador por usuário e mantém um pacote portátil em ZIP. O
launcher antigo (`scripts/launcher/FreteLiquidoLauncher.cs`) foi removido; o comando
`scripts/build-portatil.ps1` virou um atalho para o build novo.

## O que foi entregue

- **Publish autocontido** — `FreteLiquido.exe` single-file, `win-x64`, com o runtime
  .NET 8 embutido. Não exige .NET na máquina de destino.
- **Sidecars empacotados** — BFF Node (`node\node.exe`), JRE enxuto gerado por `jlink`
  (`runtime\`), os dois JARs oficiais (`motores\`) e a base `calculadora-pro.db`.
- **Instalador Inno Setup** — instalação por usuário em
  `%LOCALAPPDATA%\Programs\FreteLiquido`, sem UAC; atalho no menu Iniciar, atalho
  opcional na área de trabalho, desinstalador em Aplicativos e um `AppId` estável para
  atualizações.
- **Pacote portátil** — a mesma pasta, com `LEIA-ME.txt` e `versao.txt`, pronta para
  rodar de qualquer diretório e para gerar ZIP.
- **Assinatura opcional** — `-Certificado` (PFX ou thumbprint) assina o executável e o
  instalador com `signtool`, usando timestamp. Sem certificado, o build avisa e produz
  um instalador não assinado.
- **Versão única** — a versão exibida no app vem do assembly, preenchido por
  `desktop/Directory.Build.props` e pelo `-p:Version` do publish. O instalador usa a
  mesma versão.

## Como gerar

```powershell
# pacote + instalador (e testes)
.\scripts\build-desktop.ps1

# só o pacote portátil
.\scripts\build-desktop.ps1 -SemInstalador

# pacote + ZIP (sem instalador)
.\scripts\build-portatil.ps1 -Zip

# assinatura, quando houver certificado
.\scripts\build-desktop.ps1 -Certificado C:\certs\frete-liquido.pfx -SenhaCertificado '...'
```

Saídas:

| Caminho | Conteúdo |
|---|---|
| `artefatos\FreteLiquido\` | pacote portátil com `FreteLiquido.exe` e sidecars |
| `artefatos\instalador\FreteLiquido-1.0.0-instalador.exe` | instalador por usuário |
| `artefatos\FreteLiquido-1.0.0-win-x64.zip` | ZIP do pacote, quando `-Zip` |
O build precisa de **SDK .NET 8**, **JDK 21+ com `jlink`**, **Node 20+** e **Inno Setup
6/7** (este último só quando o instalador não for pulado). Os JARs e a base precisam
estar compilados antes (`mvnw.cmd -DskipTests package` e o equivalente do
`simples-nacional`).

## Layout do pacote

```
FreteLiquido/
  FreteLiquido.exe        app Avalonia single-file, .NET 8 autocontido
  app/                    BFF Node + interface de referência + referências de diária
  motores/                api-regime-geral.jar / api-simples-nacional.jar
  calculadora/db/         calculadora-pro.db
  node/node.exe           Node 24 portátil
  runtime/                JRE enxuto (jlink), com java.exe
  licencas/               SORA e IBM Plex (OFL)
  LEIA-ME.txt             instruções, portas e remoção
  versao.txt              build, commit, Java, Node e estado da assinatura
  logs/                   criado em tempo de execução
```

O supervisor procura `runtime\bin\java.exe`, `node\node.exe`, `app\server.js`,
`motores\*.jar` e `calculadora\db\calculadora-pro.db` a partir da pasta do executável.
É por isso que o pacote funciona copiado para qualquer lugar, sem instalação.

## Verificação

| Item | Resultado |
|---|---|
| Build | 0 avisos, 0 erros |
| Testes | **43/43** (32 Core + 11 Desktop) + **95/95** no app web |
| Pacote | **246 arquivos · 362,6 MB**; `FreteLiquido.exe` com 43,5 MB |
| Instalador | **246,6 MB**, compilado com Inno Setup 6.7.3 |
| ZIP portátil | **264,9 MB** (`FreteLiquido-1.0.0-win-x64.zip`) |
| Instalação silenciosa | exit 0; arquivos em `artefatos\teste-instalacao` |
| Atalho do menu Iniciar | `Frete Líquido.lnk` apontando para o `FreteLiquido.exe` instalado |
| Partida em ambiente limpo | `PATH` só com `System32`, sem `DOTNET_ROOT`/`JAVA_HOME`; `/api/saude` OK em 36 s |
| Sidecars da instalação | `runtime\bin\java.exe` e `node\node.exe` dentro da pasta instalada |
| Desinstalação | remove EXE, atalho e chave `HKCU\...\Uninstall`; preserva `app\data\perfis.json` |
| Instância única | segunda execução ativa a primeira e sai com 0 (M3, mantido) |

![App instalado, tela Norte](../../docs/redesign/desktop-nativo/m4-instalado.png)

O teste de “ambiente limpo” foi feito com um processo iniciado por
`ProcessStartInfo` com o ambiente esvaziado e apenas `SystemRoot`, `SystemDrive`,
`TEMP`, `USERPROFILE`, `LOCALAPPDATA`, `APPDATA` e `PATH` do sistema. Não é uma VM
Windows nova; é a melhor simulação disponível nesta máquina. O instalador foi
exercitado de verdade: instalação silenciosa, abertura, saúde dos três serviços e
desinstalação.

## Assinatura

**O instalador desta rodada não está assinado.** Não há certificado de assinatura de
código nesta máquina (`Cert:\CurrentUser\My` está vazio) e o SmartScreen vai avisar.
O caminho para assinar já existe:

```powershell
.\scripts\build-desktop.ps1 -Certificado <thumbprint-ou-pfx> [-SenhaCertificado ...]
```

O script assina `FreteLiquido.exe` antes do Inno comprimir e o instalador depois de
pronto, com `signtool sign /fd SHA256 /tr <timestamp> /td SHA256`. Requer `signtool`
no PATH ou no Windows SDK. Para distribuir de verdade, falta o certificado EV/OV e a
publicação do binário assinado.

## Limites conhecidos

- **Sem atualização automática.** O `AppId` estável permite instalar por cima, mas não
  há verificador de versão nem download.
- **Instalação por usuário.** Para instalar em `Program Files` seria preciso elevar e
  ajustar a gravação de `app\data\perfis.json`; o fluxo atual é `LocalAppData`.
- **Dados preservados na desinstalação.** `app\data\perfis.json` (cenários) fica para
  trás de propósito; a pasta só desaparece se o usuário apagar.
- **Partida fria longa.** Os dois motores Spring Boot levam ~35–40 s na primeira
  abertura; a splash cobre o intervalo.
- **Single-file** extrai as bibliotecas nativas para um diretório temporário na
  primeira execução; alguns antivírus podem demorar na primeira varredura.
- **Sem assinatura de código** nesta rodada, como acima.
