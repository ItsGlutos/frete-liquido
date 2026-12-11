# Frete Líquido

**Simulador do custo líquido do frete para quem paga o frete.** O produto calcula quanto sobra
depois do crédito de CBS/IBS, ano a ano da reforma, e mantém a memória de cálculo de cada passo.

> **Transparência e origem.** A CBS/IBS não é recalculada pelo Frete Líquido: ela vem de dois
> motores publicados pela Receita Federal do Brasil — [Calculadora RTC — Regime
> Regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) (MIT, versão
> incorporada 1.7.2) e [Calculadora RTC — Simples
> Nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional) (MIT, versão
> incorporada 1.0.2). O Frete Líquido é um produto independente, **sem vínculo, patrocínio ou
> endosso** da Receita Federal ou do SERPRO. Links, versões e obrigações de licença estão em
> [TRANSPARENCY.md](TRANSPARENCY.md) e [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Motor do regime regular (código herdado)

O motor do regime regular, derivado da calculadora oficial, expõe uma API REST que realiza o
cálculo da CBS, do IBS e do Imposto Seletivo (Reforma Tributária do Consumo — LC 214/2025) nas
operações do regime geral, consulta as tabelas oficiais usadas no cálculo e gera e valida os grupos
de tributação dos documentos fiscais eletrônicos.

---

## Público-Alvo

- Empresas de tecnologia
- Desenvolvedores
- Contribuintes em geral

---

## Funcionalidades

Todos os caminhos começam com `http://localhost:8080/api/calculadora`. A lista completa, com esquemas e exemplos, está no Swagger (`http://localhost:8080/api/swagger-ui.html`).

| Funcionalidade | Endpoint |
|---|---|
| Cálculo de tributos (a operação inteira falha no primeiro erro) | `POST /regime-geral` |
| Cálculo com observabilidade (erros por item, sem interromper os demais) | `POST /observabilidade/regime-geral` |
| Descrição de um código de erro da observabilidade | `GET /observabilidade/erros?codigo=REG-011` |
| Base de cálculo unificada da NF-e/NFC-e | `POST /base-calculo/base-calculo-unificada` |
| Base de cálculo unificada da NFS-e | `POST /base-calculo/base-calculo-unificada-nfse` |
| Geração do XML a partir do resultado do cálculo | `POST /xml/generate?tipo=nfe` |
| Validação de XML (grupo ou nota) contra o XSD | `POST /xml/validate?tipo=nfe&subtipo=grupo` |
| CST e classificações tributárias (cClassTrib) | `GET /dados-abertos/situacoes-tributarias/cbs-ibs`, `GET /dados-abertos/classificacoes-tributarias/...` |
| Fundamentações legais | `GET /dados-abertos/fundamentacoes-legais` |
| NCM e NBS | `GET /dados-abertos/ncm`, `GET /dados-abertos/nbs` |
| Alíquotas de referência (União, UF e município) | `GET /dados-abertos/aliquota-uniao`, `/aliquota-uf`, `/aliquota-municipio` |

Exemplos de utilização da API estão em [docs/exemplos.md](docs/exemplos.md).

### Dois motores publicados pela Receita Federal

Este projeto reúne as duas calculadoras publicadas pela Receita para a reforma do consumo, ambas
sob licença MIT:

| Motor | Repositório oficial | Versão incorporada | Porta | Papel |
|---|---|---|---|---|
| Regime regular | [`calculadora-rtc-regime-regular`](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) | `1.7.2` | `8080` | CBS/IBS das operações do regime regular |
| Simples Nacional | [`calculadora-rtc-simples-nacional`](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional) | `1.0.2` | `8082` | CBS/IBS do Simples (CT-e, NF-e, NFS-e) |

O Frete Líquido é independente e não é endossado pela Receita Federal. A origem, a versão e o status
de sincronização de cada motor estão em [TRANSPARENCY.md](TRANSPARENCY.md).

O código do Simples está em `simples-nacional/`, incorporado ao projeto como *subtree* do repositório oficial. Os
dois motores são aplicações Spring Boot independentes, leem o **mesmo SQLite** (`calculadora/db/calculadora-pro.db`)
e compartilham o schema criado pelo Flyway (a base já contém as tabelas do Simples a partir da `V0071`).

```powershell
# compilar os dois motores (uma vez)
.\mvnw.cmd -DskipTests package
.\mvnw.cmd -f simples-nacional\pom.xml -DskipTests package

# subir motores + interface
.\run.ps1
```

O app escolhe o motor pelo perfil do transportador: regime regular e Simples híbrido usam a `8080`; Simples/DAS
com alíquotas do PGDAS usa a `8082`.

### Simulador de frete

Além dos endpoints de cálculo, este projeto inclui um simulador da carga tributária do **transporte de
cargas** ao longo da transição da reforma (2025 a 2034), com interface visual simples em três abas:

1. **Projeção anual** — valor do frete **diário, quinzenal ou mensal**, contando apenas **dias úteis**
   (segunda a sexta), com comparativo ano a ano ("hoje pagamos isso, amanhã pagamos aquilo"), notas
   por etapa e a **tabela oficial de ICMS interestadual** (Resolução do Senado nº 22/1989).
2. **CT-e de hoje** — o pagamento de um CT-e real de novembro de 2026: composição do documento,
   tributos embutidos, retenções por tipo de transportador, créditos da pagadora e o que muda em
   2027, 2029 e 2033, incluindo o **split payment**.
3. **Produto & contrato** — 31 lacunas para transformar o simulador em produto de contas a pagar e as
   **12 cláusulas** do anexo tributário do contrato de transporte, com download em markdown.

- Interface: `http://localhost:8080/api/frete`
- API: `GET /api/calculadora/frete/parametros`, `POST /api/calculadora/frete/projecao`,
  `GET /api/calculadora/frete/cte/exemplo`, `POST /api/calculadora/frete/cte/pagamento`,
  `GET /api/calculadora/frete/produto`, `GET /api/calculadora/frete/produto/anexo`,
  `POST /api/calculadora/frete/credito`
- Documentação do modelo, premissas e cronograma: [docs/frete.md](docs/frete.md)
- Diagnóstico de produto e anexo contratual: [docs/produto.md](docs/produto.md)

O IBS e a CBS de cada ano são apurados pela própria calculadora do regime regular (item de CT-e,
cClassTrib `000001`); ICMS, PIS, COFINS e ISS são compostos conforme o cronograma de extinção.

O endpoint de crédito fecha a conta pelo lado de quem **paga** o frete: devolve o CBS/IBS destacado no
CT-e como crédito apropriável e o custo líquido (frete − crédito), com a memória de cálculo do motor.

### App web: Frete Líquido (custo líquido do pagador)

Interface web local, sem build step, para quem **paga** o frete acompanhar o custo líquido ao longo da
reforma. A interface foi reorganizada em **quatro páginas**:

- **Norte** — a página inicial responde "o que muda no meu frete contra hoje": o delta de custo do ano
  escolhido contra o baseline de 2026, os cartões de custo, caixa e crédito, a recomendação com prazo
  ("pague até", "renegocie", "provisione caixa") e o preço-teto. Cada número traz um selo de certeza —
  **Lei**, **Referência** ou **Premissa** — e um bloco lista a fonte do custo, crédito, retenções, split e
  preço-teto;
- **Horizonte** — o crédito efetivo em quatro marcos (2026, 2027, 2029 e 2033), o líquido por R$ 100 mil, a
  variação contra 2026 e a série de 2026 a 2033 com ΔCusto, ΔCaixa, ΔCrédito e preço-teto;
- **Comparador** — três transportadoras no mesmo trecho, ranking por custo líquido, barra bruto/líquido e a
  leitura de por que a diária mais barata pode custar mais depois do crédito;
- **Memória** — recibo do mês, premissas, memória do motor e resposta bruta; exportação do cenário em JSON;
- **cenários salvos** — carregar, salvar, atualizar e excluir cenários; a diária vira faturamento mensal pelo
  calendário de dias úteis, com os mesmos motores publicados pela Receita;
- **premissas** — diária, base de dias, competência, regime do transportador, tipo de transportador
  (TDE/TAC/Simples/MEI), operação B2B/B2C, rota, regime da pagadora, proporção de operações tributadas e
  alíquotas do PGDAS.

O **Simples/DAS** usa as alíquotas efetivas do PGDAS quando informadas (motor do Simples, CT-e `tpDoc 57`,
`CRT 1`, atividade `05`); sem elas, vale a faixa setorial estimada. O **Simples híbrido** credita só o CBS/IBS
do regime regular — ICMS e PIS/COFINS ficam no DAS. O **regime regular** credita ICMS, PIS/COFINS e, a partir
de 2027, CBS/IBS. Em B2C o crédito é zero.

A interface anterior (página única, linha do tempo 2025–2033, horizonte do pagador e edição completa dos
perfis) está preservada em `/legado/index.html`.

A interface atual está em **tema escuro com destaque magma**. A camada final é
[`app/public/tema-escuro.css`](app/public/tema-escuro.css), carregada depois de `styles.css`: ela substitui a
casca antiga (sidebar) por um cabeçalho horizontal, organiza resultado e formulário em duas colunas, põe o
formulário antes do resultado no celular e mantém o piso funcional de 11 px e os alvos de 44 px. A auditoria em
320–1440 px não encontrou texto abaixo do piso, alvo menor que 24 px nem scroll horizontal. O sistema visual e os
tokens estão em [DESIGN.md](DESIGN.md); o histórico da auditoria anterior está em
[docs/auditoria-design.md](docs/auditoria-design.md).

O fechamento da rodada do norte (30/11/2026), com os achados de produto e as pendências, está em
[docs/auditoria-produto/2026-11-30-relatorio.md](docs/auditoria-produto/2026-11-30-relatorio.md).

Cada simulação chama o motor do regime escolhido: `POST /api/calculadora/regime-geral` (8080) ou
`POST /api/calculadora/observabilidade/simples-nacional/nao-assistido` (8082). A carga e os percentuais de
ICMS/PIS/COFINS vêm da projeção do frete do motor de CBS/IBS (`POST /api/calculadora/frete/projecao`, 8080) —
o app não recria o cronograma. Nenhuma alíquota de CBS/IBS é recalculada na aplicação: o destaque do motor é
o teto do crédito; apenas o Simples/DAS sem PGDAS e o autônomo/MEI usam faixa estimada.

```powershell
.\mvnw.cmd -DskipTests package
.\mvnw.cmd -f simples-nacional\pom.xml -DskipTests package
.\run.ps1
```

Interface local: `http://127.0.0.1:5180` · site do projeto:
<https://frete-liquido.vercel.app/>

### Distribuição do desktop (Windows x64)

O app nativo é distribuído com os motores publicados pela Receita e os runtimes na mesma pasta. O
build publica o executável Avalonia autocontido, copia os sidecars, gera o instalador
por usuário e, opcionalmente, um ZIP portátil:

```powershell
# na raiz, com os JARs já compilados
.\scripts\build-desktop.ps1

# só o pacote portátil, ou pacote + ZIP
.\scripts\build-desktop.ps1 -SemInstalador
.\scripts\build-portatil.ps1 -Zip
```

O resultado fica em `artefatos\FreteLiquido\` (~363 MB) e o instalador em
`artefatos\instalador\FreteLiquido-1.0.0-instalador.exe` (~247 MB). A instalação é por
usuário em `%LOCALAPPDATA%\Programs\FreteLiquido`, sem UAC, com atalho no menu Iniciar,
atalho opcional na área de trabalho e desinstalador em Aplicativos.

| Conteúdo | Papel |
|---|---|
| `FreteLiquido.exe` | app Avalonia single-file, .NET 8 autocontido |
| `app/` | BFF Node, interface de referência e referências de diária |
| `motores/` | os dois JARs oficiais (regime regular e Simples) |
| `runtime/` | JRE enxuto gerado por `jlink` |
| `node/` | `node.exe` portátil |
| `calculadora/db/` | base tributária somente leitura |
| `LEIA-ME.txt`, `versao.txt`, `logs/` | instruções, versões e diagnóstico |

Não é preciso instalar .NET, Java ou Node. O app escuta só em `127.0.0.1`, reaproveita
serviços saudáveis e usa Job Object para não deixar processo órfão. O instalador desta
rodada **não está assinado** (não há certificado de código na máquina de build); o
SmartScreen vai avisar. O caminho de assinatura está em
[desktop/docs/m4-nativo.md](desktop/docs/m4-nativo.md#assinatura).

O site é uma página editorial em **React 19 + Vite** (`site/`), publicada na Vercel a partir do
`vercel.json` da raiz. A narrativa apresenta a ideia, responde **para que, como e quando usar**, explica
o mecanismo e demonstra o exemplo de 2027 no cliente (R$ 1.000,00, SP → BA): crédito e líquido das três
transportadoras. O instalador do desktop está pronto para distribuição (ainda sem
assinatura de código); a publicação do download no site fica para a próxima rodada. O
cálculo completo continua nos motores locais.

As três fotografias são royalty-free (Unsplash License): Barrett Ward, Luke Chesser e Adrian Sulyok.
O crédito aparece na página, no rodapé e em [site/ASSETS.md](site/ASSETS.md); as imagens são
ilustrativas e não retratam clientes ou operações reais.

```bash
cd site
npm ci
npm run dev
```

Detalhes e API em [app/README.md](app/README.md) · arquitetura em [ARCHITECTURE.md](ARCHITECTURE.md) · sistema visual em [DESIGN.md](DESIGN.md) · auditoria e correções propostas em [docs/auditoria-design.md](docs/auditoria-design.md).

Capturas da interface atual (novembro/2027 no Norte; 1440 px no desktop e 390 px no celular):

![Norte: diferença vs. hoje](docs/redesign/depois/norte-desktop.png)

No **Norte**, novembro/2027 contra a baseline de 2026: custo de R$ 55.693,75 para R$ 56.192,50 (+R$ 498,75/mês),
crédito de 15,50% e recomendação de renegociar até R$ 65.909,76 (R$ 3.468,93/dia) até 31/12/2026.

![Norte no celular](docs/redesign/depois/norte-mobile.png)

![Horizonte: o crédito muda de patamar](docs/redesign/depois/horizonte-desktop.png)

![Comparador de transportadoras](docs/redesign/depois/comparador-desktop.png)

![Memória de cálculo](docs/redesign/depois/memoria-desktop.png)

### App desktop: Frete Líquido (nativo, .NET + Avalonia)

> **Status (08/12/2026): M4 concluído.** A janela é Avalonia nativa, abre com o tema escuro/magma
> dos tokens, sobe os motores publicados pela Receita e cobre Norte, Horizonte, Comparador e Memória. O M3 trouxe
> cenários salvos/abertos, exportação JSON, recibo nativo do Norte, bandeja, instância única e
> atalhos. O M4 publica o executável autocontido com os sidecars, gera o instalador por usuário e
> aposenta o launcher do Edge. A decisão está na [ADR 002](desktop/docs/adr-002-ui-nativa.md), com
> os checkpoints [M0](desktop/docs/m0-nativo.md), [M1](desktop/docs/m1-nativo.md),
> [M2](desktop/docs/m2-nativo.md), [M3](desktop/docs/m3-nativo.md) e
> [M4](desktop/docs/m4-nativo.md).

A consolidação em software instalável começou pela interface: o **Norte** (diferença vs. hoje) é a
tela principal, e o horizonte 2025–2033, o comparador e a memória de cálculo ficam em abas
secundárias. O projeto está em [desktop/](desktop/README.md).

![Norte nativo com toolbar de arquivo](docs/redesign/desktop-nativo/m3-norte.png)

- **.NET 8 + Avalonia 11** (XAML/C#), sem navegador embutido e sem WebView2;
- **tema escuro/magma** gerado de [`design/tokens.json`](design/tokens.json) para CSS e XAML;
- **fontes empacotadas** (Sora, IBM Plex Sans e IBM Plex Mono), sem depender de rede ou fontes do sistema;
- **Norte nativo** com `/api/norte`: delta mensal/anual, composição do crédito, recomendação,
  preço-teto/piso e série mensal;
- **Horizonte nativo** com `/api/reforma` + `/api/norte`: crédito por marco, efeito no caixa por
  R$ 100 mil, ΔCusto/ΔCaixa/ΔCrédito, preço-teto e selo de certeza;
- **Comparador nativo** com `/api/comparar`: três transportadoras, ranking por custo líquido e
  trilho bruto/líquido com o crédito como vazio;
- **Memória nativa** com o recibo do Norte: composição do crédito, diferenças, preço-teto, série
  anual, avisos, premissas e JSON de auditoria;
- **arquivos e sessão** — cenário `frete-liquido.cenario` (versão 1), relatório
  `frete-liquido.relatorio` (versão 1), bandeja, instância única e atalhos;
- **distribuição** — executável single-file .NET 8 autocontido, Node portátil, JRE
  gerado por `jlink`, JARs e banco; instalador Inno Setup por usuário, atalho no menu
  Iniciar, atalho opcional na área de trabalho e desinstalador;
- **comandos assíncronos** com debounce de 280 ms, cancelamento da consulta anterior e estado de erro
  com “Tentar de novo” — o resultado antigo fica marcado como desatualizado;
- **motores publicados pela Receita**: partida fria sobe BFF Node e os dois Java em `127.0.0.1`, com Job Object para
  não deixar processo órfão;
- **testes**: 43/43 no desktop (32 no Core + 11 de apresentação, arquivo e instância única) e
  95/95 no app web; build sem avisos no SDK 8.

```powershell
cd desktop
dotnet build FreteLiquido.sln
dotnet test FreteLiquido.sln

# com os serviços de desenvolvimento no ar (reaproveita)
dotnet run --project src/FreteLiquido.Desktop

# partida fria em portas alternativas (sobe os sidecars)
dotnet run --project src/FreteLiquido.Desktop -- --porta 5198 --motor 18080 --motor-simples 18082
```

Para gerar o pacote e o instalador:

```powershell
.\scripts\build-desktop.ps1
```

O instalador sai em `artefatos\instalador\FreteLiquido-1.0.0-instalador.exe`. A
instalação é por usuário, sem elevação; sem certificado, o binário não é assinado e o
SmartScreen avisa.

O tema dos dois apps nasce do mesmo `design/tokens.json`:

```powershell
.\scripts\gerar-tokens.ps1            # regenera tokens.css e Temas/Cores.axaml
.\scripts\gerar-tokens.ps1 -Conferir  # falha se os gerados estiverem desatualizados
```

O pacote portátil de `artefatos\FreteLiquido\` e o instalador já usam o app nativo:
o executável abre a janela Avalonia, sobe os sidecars e permanece na bandeja. O
launcher que abria o Edge foi removido. A assinatura de código e a publicação do
download ficam para a próxima rodada.

![App instalado, tela Norte](docs/redesign/desktop-nativo/m4-instalado.png)

![Horizonte nativo: crédito por marco e efeito no caixa](docs/redesign/desktop-nativo/m2-horizonte-fim.png)

---

## Requisitos

### Requisitos do Sistema

- **Java**: versão 25
- **Maven**: não precisa ser instalado; o Maven Wrapper (`mvnw` / `mvnw.cmd`) baixa a versão necessária na primeira execução (requer internet)
- **Git**: para clonar o repositório
- **Sistema Operacional**: Windows, macOS ou Linux

### Dependências Principais

O projeto utiliza as seguintes tecnologias:

- **Spring Boot 4.1.2**: Framework principal da aplicação web
- **SQLite**: Banco de dados embarcado
- **Flyway**: Migração e versionamento do banco de dados
- **Springdoc OpenAPI 3.2.0**: Documentação interativa da API (especificação OpenAPI 3.1)

---

## Instruções de Instalação

### 1. Pré-requisitos

Certifique-se de ter instalado o Java 25 ou superior e verifique as versões:

```bash
# Verificar versão do Java
java -version
```

### 2. Clonar o Repositório

```bash
git clone https://github.com/ItsGlutos/frete-liquido.git
cd frete-liquido
```

### 3. Gerar o Banco de Dados (obrigatório)

O perfil `offline` lê o banco `./calculadora/db/calculadora-pro.db`, definido por `application.db.filename` em `application-offline.yml`. O caminho é relativo à raiz do projeto e o banco é aberto em modo somente leitura.

> **Atenção:** a aplicação só funciona se o banco estiver gerado. Sem ele, o perfil offline não inicia.

Execute a partir da raiz do projeto.

**Linux/macOS:**

```bash
mkdir -p ./calculadora/db
./mvnw flyway:migrate -Dflyway.configFiles=./flyway/flyway-pro.conf --batch-mode --errors
```

**Windows:**

```bat
mkdir calculadora\db
mvnw.cmd flyway:migrate -Dflyway.configFiles=flyway\flyway-pro.conf --batch-mode --errors
```

Confirme que o arquivo foi criado com `ls -lah ./calculadora/db/calculadora-pro.db` (Linux/macOS) ou `dir calculadora\db\calculadora-pro.db` (Windows).

### 4. Compilar e Executar os Testes

Os testes exigem o banco gerado no passo 3, pois a maioria são testes de integração com o perfil `testes`.

Executar todos os testes com relatório de cobertura (JaCoCo):

**Linux/macOS:**

```bash
./mvnw clean test jacoco:report
```

**Windows:**

```bat
mvnw.cmd clean test jacoco:report
```

O relatório de cobertura fica em `target/site/jacoco/index.html`.

### 5. Executar a Aplicação com perfil Offline (spring-boot:run)

**Linux/macOS:**

```bash
./mvnw spring-boot:run -Dspring-boot.run.profiles=offline
```

**Windows:**

```bat
mvnw.cmd spring-boot:run "-Dspring-boot.run.profiles=offline"
```

A aplicação estará disponível em `http://localhost:8080/api`.

### 6. Gerar o JAR e Executar com java -jar (perfil offline)

**Linux/macOS:**

```bash
./mvnw clean package
java -Dspring.profiles.active=offline -jar target/api-regime-geral.jar
```

**Windows:**

```bat
mvnw.cmd clean package
java "-Dspring.profiles.active=offline" -jar target\api-regime-geral.jar
```

Execute o JAR a partir da raiz do projeto, para que `./calculadora/db` seja encontrado.

---

## Referências

- [Code of conduct](https://www.contributor-covenant.org)
- [Licença proprietária](LICENSE)
- [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/)
- [Semantic Versioning](https://semver.org/lang/pt-BR/)

## Licença

O **Frete Líquido** é um produto proprietário. O código original deste repositório — aplicação web, app
desktop, API de frete, documentação e design — é distribuído sob a licença descrita em [LICENSE](LICENSE):
todos os direitos reservados, sem concessão de uso, cópia, modificação, distribuição ou exploração comercial
sem autorização prévia e por escrito.

Os dois motores publicados pela Receita Federal incorporados ao projeto continuam sob a licença **MIT** e
mantêm seus avisos de copyright. A versão incorporada é 1.7.2 (regime regular) e 1.0.2 (Simples
Nacional). Os créditos, o texto integral e o status de sincronização estão em
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) e [TRANSPARENCY.md](TRANSPARENCY.md); o subtree do
Simples mantém o arquivo [simples-nacional/LICENSE](simples-nacional/LICENSE).

O Frete Líquido é independente e não é afiliado, mantido, patrocinado ou endossado pela Receita
Federal do Brasil ou pelo SERPRO.

Para licenciamento comercial, entre em contato: <gustavinpinhero123@gmail.com>.
