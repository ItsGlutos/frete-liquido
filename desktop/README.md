# Frete Líquido — desktop

> **Status (08/12/2026): M4 concluído.** O app Avalonia agora é distribuído como
> executável autocontido com os sidecars na mesma pasta e instalador por usuário. A
> janela continua com o tema escuro/magma gerado de [`design/tokens.json`](../design/tokens.json),
> fontes empacotadas e as telas **Norte**, **Horizonte**, **Comparador** e **Memória**
> falando com os endpoints oficiais. Decisão na [ADR 002](docs/adr-002-ui-nativa.md);
> checkpoints em [M0](docs/m0-nativo.md), [M1](docs/m1-nativo.md),
> [M2](docs/m2-nativo.md), [M3](docs/m3-nativo.md) e [M4](docs/m4-nativo.md).

> **Transparência.** CBS/IBS vêm dos motores publicados pela Receita Federal —
> [regime regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) (1.7.2) e
> [Simples Nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional) (1.0.2),
> ambos MIT. O Frete Líquido é independente, sem vínculo ou endosso da Receita. O diálogo
> **Sobre e licenças** (topo e menu da bandeja), o `LEIA-ME.txt` e o `versao.txt` do pacote repetem
> a origem e as versões; os avisos completos estão em `LICENSE`, `THIRD_PARTY_NOTICES.md` e
> `TRANSPARENCY.md`. Ver [TRANSPARENCY.md](../TRANSPARENCY.md).

![Norte com toolbar de arquivo](../docs/redesign/desktop-nativo/m3-norte.png)

## O que está pronto

- **Norte** — o formulário à direita e o resultado à esquerda: diferença vs. hoje (mensal e
  anual), bruto, crédito por tributo, custo/caixa/crédito do mês, recomendação do motor,
  preço-teto, piso e a série mensal em barras. Tudo em cima de `POST /api/norte`.
- **Tema escuro/magma** — Sora nos títulos, IBM Plex Sans no texto e IBM Plex Mono nos números,
  todos empacotados em `Assets/Fontes` (sem rede, sem fonte do sistema). Painéis de 14–18 px,
  fio de 1 px, sem sombra e com o magma reservado para decisão, crédito e foco.
- **Assíncrono de verdade** — cada alteração espera 280 ms, cancela a consulta anterior e só
  aplica a última resposta. O resultado antigo fica visível com o selo “resultado anterior”, e a
  falha mostra a mensagem do BFF com “Tentar de novo”.
- **Motores publicados pela Receita e sidecars** — o supervisor reaproveita serviços saudáveis ou sobe o BFF
  Node e os dois Java em `127.0.0.1`, com portas alternativas, logs e Job Object para não deixar
  processo órfão.
- **Horizonte** — crédito efetivo por marco e efeito no caixa por R$ 100 mil em `/api/reforma`,
  em paralelo com a diferença ano a ano (ΔCusto, ΔCaixa, ΔCrédito, preço-teto e certeza) de
  `/api/norte`. Se o norte falhar, a série é reconstruída e sinalizada.
- **Comparador** — três transportadoras no mesmo trecho, com diárias e regimes diferentes,
  ranking por custo líquido e trilho bruto/líquido em `/api/comparar`. O vencedor ganha borda,
  selo magma e cap de 2 px; o link abre a Memória.
- **Memória** — recibo nativo do Norte: cenário consultado, base 2026, composição do crédito por
  tributo, ΔCusto/ΔCaixa/ΔCrédito, preço-teto, série anual, avisos, premissas e a resposta JSON.
  Não usa mais `/api/simular` no caminho nativo.
- **Arquivos e sessão** — salvar/abrir cenário (`frete-liquido.cenario`, versão 1), exportar um
  relatório JSON com Norte, Horizonte e Comparador, aviso flutuante de sucesso/erro, bandeja,
  instância única e atalhos `Ctrl+1…4`, `Ctrl+S`, `Ctrl+O`, `Ctrl+E` e `F5`.
- **Distribuição** — `FreteLiquido.exe` single-file .NET 8 autocontido, Node portátil, JRE gerado
  por `jlink`, JARs e banco na mesma pasta. Instalador Inno Setup por usuário, atalho no menu
  Iniciar, atalho opcional na área de trabalho e desinstalador. O launcher do Edge foi removido.

## Design system

Os tokens são a fonte da verdade única para web e desktop:

```
design/tokens.json
   ├─ app/public/tokens.css                         (variáveis CSS)
   └─ desktop/src/FreteLiquido.Desktop/Temas/Cores.axaml  (pincéis e famílias XAML)
```

```powershell
# na raiz do repositório
.\scripts\gerar-tokens.ps1
.\scripts\gerar-tokens.ps1 -Conferir
```

`Cores.axaml` é gerado; não edite à mão. A tipografia, os componentes e o layout ficam em
`Temas/Tipografia.axaml` e `Temas/Controles.axaml`, que consomem os pincéis e as famílias geradas.

## Como fala com os motores

| Tela | Endpoint | Estado |
|---|---|---|
| Norte | `POST /api/norte` | nativo, assíncrono, com recomendação e preço-teto |
| Horizonte | `POST /api/reforma` + `POST /api/norte` | nativo, assíncrono, duas leituras em paralelo |
| Comparador | `POST /api/comparar` | nativo, assíncrono, com trilho bruto/líquido |
| Memória | `POST /api/norte` | recibo nativo da mesma resposta da Norte |
| Saúde | `GET /api/saude` | usado pelo supervisor antes de abrir a janela |

O BFF Node e os motores Java continuam sendo processos separados; o desktop fala HTTP com eles em
`127.0.0.1`. Eliminar os sidecars exigiria reescrever as regras fiscais oficiais (4–6 meses), fora
do escopo desta migração.

## Arquivos, bandeja e atalhos

- **Salvar/abrir cenário** — o toolbar do painel “Cenário” grava e lê `*.json` com o envelope
  `frete-liquido.cenario` (versão 1). O leitor valida valor, modalidade, operação, UF, ano, regime
  da pagadora, mês e dias antes de aplicar.
- **Exportar relatório** — `frete-liquido.relatorio` (versão 1) com metadados, cenário, resposta do
  Norte e, se ainda corresponderem ao cenário atual, Horizonte e Comparador.
- **Bandeja** — fechar a janela a esconde; o ícone reabre e o menu tem “Abrir Frete Líquido” e
  “Sair”. Com o app já aberto, uma segunda execução só ativa a primeira janela e sai.
- **Atalhos** — `Ctrl+1` Norte, `Ctrl+2` Horizonte, `Ctrl+3` Comparador, `Ctrl+4` Memória,
  `Ctrl+S` salvar, `Ctrl+O` abrir, `Ctrl+E` exportar, `F5` recalcular.

O caminho nativo não chama mais `POST /api/simular`; a Memória usa a resposta de `/api/norte` que
já alimenta a Norte.

## Rodar

Para desenvolver: **.NET SDK 8.0+** e, para subir os sidecars, **Node 20+** e
**JDK 21+**. Para gerar a distribuição: **Inno Setup 6/7**.

```powershell
cd desktop

dotnet build FreteLiquido.sln
dotnet test tests/FreteLiquido.Core.Tests
dotnet test tests/FreteLiquido.Desktop.Tests
dotnet run --project src/FreteLiquido.Desktop
```

Para gerar o pacote e o instalador (a partir da raiz, com os JARs já compilados):

```powershell
.\scripts\build-desktop.ps1

# só o pacote portátil, ou pacote + ZIP
.\scripts\build-desktop.ps1 -SemInstalador
.\scripts\build-portatil.ps1 -Zip
```

As saídas ficam em `artefatos\FreteLiquido\` e
`artefatos\instalador\FreteLiquido-<versão>-instalador.exe`. O instalador é por
usuário e não pede elevação. Sem certificado, ele sai **não assinado**; veja
[M4](docs/m4-nativo.md#assinatura).

Com os serviços de desenvolvimento no ar, o app reaproveita as portas 5180/8080/8082. Para uma
partida fria em portas alternativas:

```powershell
dotnet run --project src/FreteLiquido.Desktop -- `
  --porta 5198 --motor 18080 --motor-simples 18082
```

Opções: `--porta`, `--motor`, `--motor-simples` e `--sem-servicos` (exige os serviços já no ar).
Logs em `logs/app.log`, `logs/motor-regular.log` e `logs/motor-simples.log`.

### Verificação visual

As capturas do M3 são da janela real em 1725 × 953 (monitor a 125%); a do M4 é do app
aberto a partir da instalação. As capturas `m1-*` e `m2-*` são das rodadas anteriores:

| Arquivo | Tela |
|---|---|
| `m1-nativo.png` | Norte, topo |
| `m1-nativo-rolado2.png` | Norte, gráfico e CTA |
| `m1-horizonte.png` | Horizonte no M1 (referência da evolução) |
| `m1-comparador.png` | Comparador no M1 (referência da evolução) |
| `m1-memoria.png` | Memória |
| `m1-simples.png` | Norte no Simples Nacional |
| `m1-erro-validacao.png` | valor inválido, resultado anterior sinalizado |
| `m1-janela-minima.png` | layout na largura mínima (1240 px) |
| `m2-horizonte.png` | Horizonte nativo: herói, diferença e tabela |
| `m2-horizonte-meio.png` | Horizonte: tabela ano a ano e crédito por marco |
| `m2-horizonte-fim.png` | Horizonte: efeito no caixa, insight e rodapé |
| `m2-comparador.png` | Comparador nativo com trilho bruto/líquido |
| `m3-norte.png` | Norte com o toolbar de arquivo |
| `m3-memoria.png` | recibo nativo do Norte |
| `m3-memoria-fim.png` | série anual, avisos e premissas |
| `m4-instalado.png` | app aberto a partir do pacote instalado |

## Estrutura

```
desktop/
  FreteLiquido.sln
  Directory.Build.props              versão do Avalonia/.NET e versão 1.0.0
  instalador/FreteLiquido.iss        instalador Inno Setup (por usuário)
  src/
    FreteLiquido.Core/               catálogo, contrato do simulador e formatação pt-BR
    FreteLiquido.Desktop/
      Api/                           ClienteApi, NorteApi, ReformaApi, ComparadorApi e DTOs
      Modelos/                       Cenario e AplicativoInfo
      Servicos/                      supervisor, argumentos, arquivos, instância única e Job Object
      Infrastructure/                MVVM, comandos assíncronos e paleta em código
      Controles/                     barra bruto/líquido do Comparador
      Temas/                         Cores.axaml (gerado), tipografia e controles
      ViewModels/                    Norte, Horizonte, Comparador, Memória e Principal
      Views/                         MainWindow, splash e quatro telas
      Assets/Fontes/                 Sora + IBM Plex (TTF + licenças OFL)
  tests/FreteLiquido.Core.Tests/     32 testes de regra e formatação
  tests/FreteLiquido.Desktop.Tests/  11 testes de apresentação, arquivo e instância única
  docs/
    adr-001-stack-avalonia.md
    adr-002-ui-nativa.md             decisão: UI nativa sobre os motores locais
    m0-nativo.md                     janela nativa com dados reais
    m1-nativo.md                     tokens, tema escuro e Norte nativa
    m2-nativo.md                     Horizonte e Comparador nativos e assíncronos
    m3-nativo.md                     cenários, JSON, bandeja e recibo do Norte
    m4-nativo.md                     publish autocontido, instalador e pacote portátil
    design-soft-ui.md                sistema anterior (substituído)
  scripts/                           build, publicação, captura e verificação de XAML
```

O build de distribuição fica na raiz: `scripts/build-desktop.ps1` e o atalho
`scripts/build-portatil.ps1`.

## Próximos passos

1. **Assinatura de código** — certificado de produção, assinar EXE e instalador, validar
   no SmartScreen.
2. **Publicação e atualização** — hospedar o instalador assinado, verificar versão e
   oferecer atualização in-app.

## Decisões

A escolha de stack está na [ADR 001](docs/adr-001-stack-avalonia.md) e a migração para UI nativa
na [ADR 002](docs/adr-002-ui-nativa.md). Em resumo: Avalonia sobre os motores publicados pela Receita, sem
WebView2 e sem reescrever as regras fiscais; a UI web continua como referência e fallback.
