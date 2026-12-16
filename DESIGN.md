---
name: Frete Líquido
description: Calculadora de custo líquido de frete sob a reforma tributária.
colors:
  ground: "#070B11"
  shell: "#090E15"
  panel: "#0C131D"
  panel-raised: "#101927"
  ink: "#F3F6FB"
  ink-soft: "#DDE5F0"
  silver: "#BCC8D8"
  muted: "#8C9AAD"
  hairline: "#1B2634"
  hairline-soft: "#141D29"
  field-rule: "#2A3748"
  control-rule: "#5B6B80"
  rule-strong: "#26303F"
  track: "#151E2B"
  magma: "#FF6A2C"
typography:
  display:
    fontFamily: "IBM Plex Mono, monospace"
    fontSize: "66px"
    fontWeight: 400
    lineHeight: 0.95
    letterSpacing: "-0.05em"
  headline:
    fontFamily: "Sora, sans-serif"
    fontSize: "40px"
    fontWeight: 600
    lineHeight: 1.04
    letterSpacing: "-0.045em"
  title:
    fontFamily: "Sora, sans-serif"
    fontSize: "18px"
    fontWeight: 600
    lineHeight: 1.25
    letterSpacing: "-0.025em"
  body:
    fontFamily: "IBM Plex Sans, system-ui, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: 1.55
  body-small:
    fontFamily: "IBM Plex Sans, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 400
    lineHeight: 1.5
  label:
    fontFamily: "IBM Plex Mono, monospace"
    fontSize: "11px"
    fontWeight: 500
    lineHeight: 1.3
    letterSpacing: "0.12em"
  field-label:
    fontFamily: "IBM Plex Sans, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 500
    lineHeight: 1.3
  numeric:
    fontFamily: "IBM Plex Mono, monospace"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: 1.2
    letterSpacing: "-0.02em"
    fontFeature: "tnum"
rounded:
  xs: "8px"
  sm: "10px"
  md: "14px"
  lg: "18px"
  pill: "999px"
spacing:
  xs: "4px"
  sm: "8px"
  md: "12px"
  lg: "16px"
  xl: "20px"
  2xl: "25px"
  3xl: "32px"
components:
  app-header:
    backgroundColor: "{colors.ground}"
    textColor: "{colors.ink}"
    height: "68px"
    padding: "0 40px"
  nav-active:
    backgroundColor: "transparent"
    textColor: "{colors.ink}"
    typography: "{typography.body}"
    height: "44px"
    padding: "0 13px"
  scenario-chip:
    backgroundColor: "{colors.shell}"
    textColor: "{colors.ink-soft}"
    rounded: "{rounded.sm}"
    padding: "5px 10px"
  cta:
    backgroundColor: "{colors.magma}"
    textColor: "#180C06"
    typography: "{typography.body}"
    rounded: "{rounded.xs}"
    height: "50px"
    padding: "0 16px"
  ghost:
    backgroundColor: "{colors.shell}"
    textColor: "{colors.ink-soft}"
    rounded: "{rounded.xs}"
    height: "40px"
    padding: "0 14px"
  panel:
    backgroundColor: "{colors.panel}"
    textColor: "{colors.ink}"
    rounded: "{rounded.md}"
    padding: "24px"
  field:
    backgroundColor: "transparent"
    textColor: "{colors.ink}"
    rounded: "0"
    height: "46px"
    padding: "0"
  best-chip:
    backgroundColor: "transparent"
    textColor: "{colors.magma}"
    rounded: "{rounded.pill}"
    padding: "3px 7px"
  receipt-line:
    backgroundColor: "transparent"
    textColor: "{colors.ink}"
    height: "43px"
    padding: "11px 0"
---

# Design System: Frete Líquido

> **Nota de estado (08/12/2026).** A interface foi reimplementada em tema escuro com destaque magma. A camada final é [app/public/tema-escuro.css](app/public/tema-escuro.css), carregada depois de `styles.css`; ela substitui a casca antiga, os cards e a tipografia sem tocar no motor de cálculo. Os tokens vêm de [design/tokens.json](design/tokens.json) e também geram o XAML do app desktop nativo (M1), de modo que web e Avalonia compartilham a mesma paleta e tipografia. O piso funcional é 11 px, o alvo mínimo é 44 px e a auditoria em 320–1440 px não encontrou texto abaixo do piso, alvo menor que 24 px nem scroll horizontal.

## Overview

**Creative North Star: "O livro-caixa do frete"**

Frete Líquido é um instrumento de conferência, não um dashboard de vaidade. A tela se organiza como uma folha de conferência: um número grande que responde à pergunta do mês, uma barra que separa bruto de líquido, e uma memória que abre cada tributo até o valor final. O grafite segura a leitura; a prata desenha a estrutura; o magma aparece só onde há decisão ou crédito.

A densidade é alta, mas a hierarquia é curta: **resultado, composição, cenário**. O usuário deve ler o líquido em um segundo, o crédito em três, e a conta inteira quando quiser. O sistema usa **tom, fio de 1 px e tipografia** para separar planos; os painéis são folhas do livro-caixa, não cards decorativos. A única forma suave é a pílula do selo "Melhor líquido"; o resto é retângulo, barra e linha.

O tom é editorial e operacional ao mesmo tempo — Sora dá voz aos títulos, IBM Plex Sans carrega o texto, IBM Plex Mono mede o dinheiro. A interface fala português do Brasil, com "competência", "crédito", "líquido" e "regime" no centro, sem jargão decorativo.

**Key Characteristics:**
- Duotone de 60% grafite, 30% prata e 10% magma; um único acento.
- Casca horizontal: marca, quatro páginas, cenário e motores no mesmo cabeçalho.
- Painéis de 14 px de raio separados por fio de 1 px, sem sombra e sem gradiente.
- Números em mono tabular, sempre com o mesmo número de casas.
- Navegação em quatro páginas: Norte, Horizonte, Comparador, Memória.
- No celular, o formulário vem primeiro e o CTA cabe na primeira tela.
- Alvos de 44 px e piso funcional de 11 px.

## Colors

A paleta é um duotone frio com um acento quente. O grafite é o papel; a prata é a tinta estrutural; o magma é a decisão.

### Primary
- **Magma** (`#FF6A2C`): crédito, CTA primário, estado ativo, foco e a variação final do Horizonte. É a única cor saturada da interface.
- **Magma Soft** (`rgba(255,106,44,.10)`): fundo de foco, hover e estados de erro; nunca preenche um painel inteiro.

### Neutral
- **Ground** (`#070B11`): fundo da página e do cabeçalho.
- **Shell** (`#090F17`): fundo de chips, barras e painéis rebaixados.
- **Panel** (`#0C131D`): superfície padrão de cards, formulário, gráfico e recibo.
- **Panel Raised** (`#101927`): linha vencedora do Comparador e passo total da memória.
- **Ink** (`#F3F6FB`): texto primário e valores.
- **Ink Soft** (`#DDE5F0`): texto secundário de alta ênfase e valores de tabela.
- **Silver** (`#BCC8D8`): corpo de apoio, barras de líquido, texto de insight.
- **Muted** (`#8C9AAD`): rótulos, metadados, eixos e notas. Contraste de 6,5:1 sobre o ground.
- **Hairline** (`#1B2634`): divisória padrão entre seções e borda de painel.
- **Hairline Soft** (`#141D29`): divisória interna de listas e tabelas.
- **Field Rule** (`#2A3748`): sublinhado decorativo de input/select em repouso.
- **Control Rule** (`#5B6B80`): contorno de botões, links, presets e campos interativos; mantém 3,56:1 sobre shell e 3,62:1 sobre ground.
- **Rule Strong** (`#26303F`): cabeçalho de tabela e base do gráfico.
- **Track** (`#151E2B`): trilho vazio de barras e segmentos.

### Named Rules

**The 10% Magma Rule.** O magma ocupa no máximo 10% de qualquer tela. Ele marca o que o usuário deve decidir ou ler primeiro; quando aparece em tudo, deixa de significar.

**The Hairline Rule.** Separe planos com um fio de 1 px (`#1B2634` ou `#141D29`). Não use sombra, gradiente ou glow para criar hierarquia.

**The No-Second-Accent Rule.** Não existe azul, verde ou violeta de estado. Sucesso, atenção e crédito usam magma; erro usa magma com opacidade reduzida. A leitura de estado vem do texto, não de uma nova cor.

## Typography

**Display Font:** Sora (fallback sans-serif)  
**Body Font:** IBM Plex Sans (fallback system-ui)  
**Label / Mono Font:** IBM Plex Mono (fallback monospace)

**Character:** Sora é geométrica e um pouco editorial; Plex Sans é neutra e legível; Plex Mono mede. A combinação parece uma ficha de tesouraria, não uma landing page.

### Hierarchy
- **Display** (400, 66 px / 0.95, tracking −0.05em, mono): valor do custo líquido. No Horizonte, 68 px.
- **Headline** (600, 40 px / 1.04, tracking −0.045em): título da página, um por tela. No celular, 30 px.
- **Title** (600, 18 px / 1.25, tracking −0.025em): título de bloco (gráfico, formulário, tabela, recibo).
- **Body** (400, 14 px / 1.55): introdução da página e texto de apoio; máximo de 54–65ch.
- **Body Small** (400, 12 px / 1.5): metadados, notas e linhas de tabela.
- **Field label** (500, 12 px / 1.3, sentence case, sans): rótulos de formulário; não são uppercase.
- **Label** (500, 11 px, tracking 0.12em, uppercase, mono): navegação numérica, metadados de seção, status e eixos.
- **Numeric** (400, 11–28 px, tabular): todos os valores monetários e percentuais.

### Named Rules

**The Tabular Rule.** Todo valor em reais ou percentual usa IBM Plex Mono com `font-variant-numeric: tabular-nums`. Números não dançam entre linhas; a vírgula alinha.

**The 11px Floor Rule.** Texto funcional — rótulo, navegação, status, eixo, célula, chip — nunca desce de 11 px. O piso está implementado e foi verificado em 320, 390, 768, 1024 e 1440 px.

**The One Display Rule.** Sora só aparece em headline e title. Texto corrido, labels e números nunca usam Sora.

## Layout

A casca é horizontal: cabeçalho fixo de **68 px**, com marca, navegação de quatro páginas, chip de cenário, status dos motores e "Exportar". O conteúdo tem largura máxima de **1240 px**, gutter de **40 px** e ritmo de 20–25 px entre blocos; dentro de um painel, 14–24 px.

A Calculadora usa uma grade de duas colunas: resultado flexível + formulário de **320–360 px**, com 20 px de intervalo. O formulário é sticky a 90 px no desktop e rola internamente se passar da altura da janela. O Horizonte usa herói + série + gráfico de marcos + tabela. O Comparador usa três colunas (220 px / flex / 160 px). A Memória usa recibo + premissas em 1,15fr / 0,85fr.

Breakpoints: **1280 px** (chip de cenário sai), **1180 px** (base do motor sai), **1000 px** (cabeçalho em duas linhas; calculadora em uma coluna; formulário primeiro), **640 px** (gutters 18 px, display 46 px, gráfico 224 px) e **360 px** (barras de 12 px). A página nunca deve produzir scroll horizontal; tabelas largas são a exceção e precisam de uma versão empilhada no celular.

No celular, o formulário vem antes do resultado: o usuário escolhe o cenário, calcula e só então lê o número. O CTA fica dentro da primeira tela em 390 × 844.

Cada página tem um `h1` e recebe foco ao navegar. A URL guarda a página (`#calculadora`, `#horizonte`, `#comparador`, `#memoria`).

## Elevation & Depth

**Não há sombras projetadas.** A profundidade vem de quatro tons de grafite (ground → shell → panel → panel-raised), de fios de 1 px e de um realce interno de 1 px no topo dos painéis (`inset 0 1px 0 rgba(255,255,255,.035)`). O único `box-shadow` é esse realce; ele funciona como luz rasante, não como elevação.

**The Flat-Ledger Rule.** Superfícies são planas em repouso. Estado se comunica por tom, fio, peso ou posição — nunca por elevação. Se um elemento precisa "saltar", ele ganha contraste, não sombra.

## Shapes

O sistema usa cantos de **18 px** no herói, **14 px** nos painéis, **10 px** em chips e **8 px** em botões, inputs e segmentados. Barras, trilhos e células são retos (2–3 px). A pílula (`999px`) é reservada ao selo "Melhor líquido" e ao status "salvo". Inputs não têm caixa: são uma linha de 1 px sob o valor. O gráfico usa barras de 3 px de raio; o recibo usa linhas pontilhadas apenas no total.

**The Square-Data Rule.** Dados são retangulares. Barras, trilhos e tabelas não ganham cantos arredondados; o arredondamento é uma assinatura de controle, não de conteúdo.

## Components

### Header
- **Shape:** faixa de 68 px, fundo ground, fio inferior `#1B2634`, sticky no topo.
- **Brand:** Sora 22 px/600, ponto magma.
- **Navigation:** item de 44 px, 13,5 px/500, número mono 11 px. Ativo com texto branco, número magma e fio inferior de 2 px; sem pílula e sem faixa lateral.
- **Scenario chip:** nome do cenário em 11,5 px e rota/competência em 9,5→11 px mono; é um link para editar o cenário.
- **Engine chip:** ponto verde de 6 px, versões em mono 10→11 px e base; o texto nomeia o estado mesmo sem cor.
- **Exportar:** ghost de 40 px, borda `#2A3748`.

### Buttons
- **Shape:** retângulo de 8 px; CTA com 50 px de altura e largura total do formulário.
- **Primary:** fundo magma, texto `#180C06`, 14 px/600, padding 0 16 px. É a única ação sólida da tela.
- **Hover / Focus:** `background: #FF834E` no hover; foco com anel de 2 px em `#F3F6FB` e offset 2 px.
- **Ghost:** fundo shell, borda de 1 px `#2A3748`, 40 px de altura, 12 px/500. Usado em "Exportar" e "Copiar JSON".
- **Text action:** sublinhado de 1 px, 11 px, área de toque de 44 px. "Salvar", "Novo", "Excluir", "Editar cenário".

### Inputs / Fields
- **Style:** sem caixa; label em IBM Plex Sans 12 px/500, sentence case; valor mono de 15 px; linha inferior de 1 px `#2A3748`; 46 px de altura. Metadados do formulário usam 11 px.
- **Focus:** a linha vira magma; o anel de foco global permanece.
- **Error:** texto magma de 12 px, `aria-invalid` e `aria-describedby` no campo.
- **Select:** mesma linha, seta desenhada em SVG com `currentColor`; opções em `#101927`.

### Segmented Control
- **Style:** trilho `#080D13`, borda `#2A3748`, 8 px; cada opção 36 px; selecionada com fundo magma e texto `#180C06`.
- **State:** o radio real fica visualmente oculto, mas focável; `:has(input:checked)` desenha a seleção.

### Panel
- **Style:** fundo `#0C131D`, borda `#1B2634`, raio 14 px, padding 24 px, realce interno de 1 px.
- **Use:** gráfico, formulário, série, tabela, comparador, recibo e premissas. Um painel não contém outro painel decorativo; dentro dele, a separação é fio.

### Data Bar
- **Style:** trilho de 10 px em `#151E2B` com borda de 1 px `#2A3748`; preenchimento prata para o líquido e magma para o crédito; 2 px de raio.
- **Behavior:** a largura do trilho representa o bruto; o preenchimento representa o líquido. O vazio entre os dois é o crédito. No Comparador, a linha vencedora ganha um cap de 2 px magma.

### Receipt
- **Style:** linhas de 11 px de padding, fio `#141D29`; total separado por linha `#2A3748`; valor total em mono 30 px.
- **Behavior:** o recibo muda por regime — ICMS/PIS no regular, CBS/IBS no Simples, crédito estimado no MEI — e sempre nomeia a fase de teste de 2026.

### Best Chip
- **Style:** pílula de 999 px, borda magma a 38%, texto magma 10→11 px/500, uppercase, tracking 0.09em.
- **Use:** apenas no primeiro colocado do Comparador; nunca como decoração de seção.

### Provenance
- **Style:** `details` fechado por padrão, summary de 48 px, fio superior, título mono 11 px e sinal "+" magma que gira 45° ao abrir.
- **Behavior:** mantém a transparência de lei/referência/premissa sem empurrar o gráfico para baixo; o conteúdo usa três colunas (rótulo, selo, nota) e vira duas no celular.

## Do's and Don'ts

### Do:
- **Do** manter a proporção 60/30/10: grafite domina, prata estrutura, magma decide.
- **Do** usar mono tabular para todo valor e alinhar a vírgula.
- **Do** separar blocos com fio de 1 px e espaço; painel é folha de conferência, não decoração.
- **Do** garantir 44 px de área de toque em qualquer ação, inclusive links de texto.
- **Do** manter o piso de 11 px em texto funcional e testar a 390 px e 320 px.
- **Do** mostrar o crédito como partes (ICMS, PIS/COFINS, CBS/IBS) e nomear quando é estimativa.
- **Do** manter o formulário antes do resultado no celular, para que a primeira tela permita calcular.
- **Do** usar `aria-current`, `aria-invalid`, `aria-describedby` e foco visível.
- **Do** deixar o painel de proveniência fechado por padrão; abrir é uma decisão, não uma parede de texto.

### Don't:
- **Don't** usar kicker/eyebrow acima de um `h1`; o título carrega o contexto.
- **Don't** usar faixa lateral colorida em item ativo, card ou callout.
- **Don't** introduzir uma segunda cor de acento, gradiente, glow ou blur.
- **Don't** arredondar dados (barras, tabelas, trilhos) nem aninhar cards.
- **Don't** usar Sora em corpo, label ou número; mono não é texto corrido.
- **Don't** esconder o insight ou a composição no mobile em vez de refluí-los.
- **Don't** deixar o resultado grande obsoleto depois de uma edição sem sinalizar.
- **Don't** grafar hex fora dos tokens; componentes usam `var(--…)`.
- **Don't** deixar o formulário depois do gráfico no celular: o CTA precisa estar na primeira tela.

## Camada editorial do site (2026)

A home do site usa o mesmo sistema de tokens em uma composição de campanha, não em uma grade de cards:

- **Marca oficial.** O símbolo do Frete Líquido — a chama em magma entre os dois colchetes — é o único ícone de marca. Ele aparece no cabeçalho e no rodapé e é a base do favicon, do ícone de toque e do manifest. Não existe segundo símbolo genérico.
- **Índice na linha do título.** O número da seção (`01`–`06`) fica na coluna esquerda do `h2`, em IBM Plex Mono magma, alinhado ao topo do título — nunca como kicker acima dele.
- **Fita de conferência.** O exemplo de 2027 aparece como uma tabela estreita em `--shell`, com linhas de 1 px, valores em mono tabular e a nota "Exemplo" visível.
- **Fotografia documental.** Imagens royalty-free do Unsplash em preto e branco (`filter: grayscale`), recortes retangulares, legenda com autor e licença em 11 px. As imagens são ilustrativas e sempre creditadas.
- **Texto que se preenche.** O manifesto usa palavras em `--muted` que passam a `--ink` conforme a rolagem. A versão não preenchida mantém contraste AA (6,5:1) e o efeito é desligado em `prefers-reduced-motion`.
- **Ritmo.** Seções alternam título grande, tabela, prosa e silêncio; o fio de 1 px e o espaço fazem a separação. O magma fica nos índices, no CTA, nos links ativos e no foco.
- **Download reservado.** O botão magma existe em três pontos; ao ser ativado, rola até a seção `#download`, revela um aviso `role="status"` e move o foco para ele. Não há download real nesta fase.
- **Piso de texto.** Apoio, legendas e notas usam 12 px; rótulos funcionais (nav, tabela, metadados) seguem em 11 px, conforme o piso existente.
- **Monitores largos e ultrawide.** O shell mantém 1200 px até 1699 px; em 1700–2399 px cresce para até 1400 px e, a partir de 2400 px, para até 1600 px, com gutters proporcionais e conteúdo centralizado.
- **Refluxo intermediário.** Entre 701 e 980 px as seções e as capturas do desktop passam a uma coluna; abaixo de 700 px o hero reduz o respiro entre texto e ações, e a fita do exemplo mantém a tabela dentro do cartão. O menu suspenso tem altura máxima do viewport e rolagem interna em telas baixas.

Nenhum token novo de cor ou tipografia foi introduzido; a camada usa apenas `var(--…)` e as famílias já definidas.
