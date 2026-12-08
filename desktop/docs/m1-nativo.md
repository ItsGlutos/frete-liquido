# M1 — tema escuro, tokens e Norte nativa (checkpoint)

**Data:** 08/12/2026 · **Status:** concluído · **Sucessor:** [M2 — Horizonte e Comparador](m2-nativo.md)

> **Atualização:** este checkpoint descreve o M1. O M2 migrou Horizonte e Comparador para
> chamadas assíncronas com `/api/reforma`, `/api/norte` e `/api/comparar`; os limites de telas
> secundárias abaixo valem apenas para o estado do M1.

## O que foi entregue

O M1 tirou o app do layout claro provisório e o alinhou ao sistema visual do produto:

1. **Tokens com fonte única.** [`design/tokens.json`](../../design/tokens.json) descreve cores,
   tipografia, raios, espaços e layout. `scripts/gerar-tokens.ps1` gera
   [`app/public/tokens.css`](../../app/public/tokens.css) e
   [`Temas/Cores.axaml`](../../desktop/src/FreteLiquido.Desktop/Temas/Cores.axaml). O modo
   `-Conferir` falha quando os gerados saem de sincronia.
2. **Fontes empacotadas.** Sora (títulos), IBM Plex Sans (texto) e IBM Plex Mono (rótulos e
   números) vivem em `Assets/Fontes`, com as licenças OFL. A interface não depende de Google Fonts,
   de rede ou de fontes instaladas.
3. **Tema escuro/magma.** `Cores.axaml`, `Tipografia.axaml` e `Controles.axaml` foram reescritos
   para o duotone grafite/prata com um único acento quente: painéis planos de 14–18 px, fio de
   1 px, sem sombra, CTA magma e foco visível.
4. **Norte nativa com `/api/norte`.** O herói mostra a **diferença vs. hoje** (mensal e anual),
   seguido de bruto, crédito por tributo (ICMS, PIS/COFINS e CBS/IBS), custo/caixa/crédito do mês,
   recomendação do motor, **preço-teto**, piso, gap e a série mensal em barras.
5. **Assíncrono com debounce e cancelamento.** Cada edição agenda uma consulta em 280 ms; a
   anterior é cancelada por `CancellationToken`. Só a última resposta entra na tela. Enquanto a
   nova conta não chega, o resultado antigo continua visível com o selo “resultado anterior”.
   Falhas mostram a mensagem do BFF e um botão “Tentar de novo”.
6. **Proveniência sob demanda.** Um `Expander` fechado por padrão guarda os avisos do motor, as
   premissas e a versão/base usadas na conta, sem empurrar o gráfico para baixo.

![Norte nativo com o tema escuro](../../docs/redesign/desktop-nativo/m1-nativo.png)

## Mapa do design para o código

| Token / regra | Web | Desktop |
|---|---|---|
| Cores e tipografia | `tokens.css` | `Temas/Cores.axaml` (gerado) |
| Escala e classes | `tema-escuro.css` | `Temas/Tipografia.axaml` |
| Botões, painéis, chips, barras | `tema-escuro.css` | `Temas/Controles.axaml` |
| Cabeçalho e navegação | `index.html` | `Views/MainWindow.axaml` |
| Norte | `app.js` + `#calculadora` | `Views/CalculadoraView.axaml` + `NorteTela.cs` |
| Fontes | Google Fonts | `Assets/Fontes` + `avares://` |

O cabeçalho segue o desenho: 68 px, marca Sora com o ponto magma, quatro páginas numeradas
(`01 Norte`–`04 Memória`), fio inferior no item ativo, chip de cenário e estado dos motores.

## Evidências da rodada

| Verificação | Resultado |
|---|---|
| Build da solução | 0 avisos, 0 erros (SDK 8.0.428) |
| Testes do Core | 32/32 |
| Gerador de tokens | `-Conferir` sem diferenças |
| Valores de referência (R$ 1.000, SP → BA, 2027) | +R$ 7,50/mês (+0,90%) · hoje R$ 837,50 · cenário R$ 845,00 · crédito R$ 155,00 (15,50%) · teto R$ 991,12 |
| Recomendação do motor | RENEGOCIAR até R$ 991,12 (R$ 45,05/dia) até 31/12/2026 |
| Edição para R$ 2.000 | +R$ 15,00/mês · bruto R$ 2.000,00 · teto R$ 1.982,25 · atualização sem bloquear a janela |
| Regime Simples | −R$ 20,00/mês · crédito R$ 20,00 (2,00%) · teto R$ 1.020,41 · piso indisponível sem DAS/insumos |
| Valor inválido | erro de campo e selo “resultado anterior”; o último resultado continua na tela |
| Navegador | nenhum `msedge`/WebView2; a janela é Avalonia |
| Partida fria em portas alternativas (5198/18080/18082) | janela principal sobe com os sidecars; portas liberadas ao fechar |
| Largura mínima (1240 px) | cabeçalho e grade de duas colunas sem scroll horizontal |
| Fontes | carregadas de `avares://FreteLiquido/Assets/Fontes`; a app funciona sem rede externa |

Capturas complementares em `docs/redesign/desktop-nativo/`:

- `m1-nativo-rolado2.png` — gráfico mensal, faixa de negociação e CTA;
- `m1-horizonte.png` — Horizonte no tema escuro;
- `m1-comparador.png` — Comparador com a linha vencedora em magma;
- `m1-memoria.png` — Memória com o JSON indentado;
- `m1-simples.png` — Norte no Simples Nacional;
- `m1-nativo-2000.png` — Norte com R$ 2.000,00 (edição assíncrona);
- `m1-erro-validacao.png` — estado de validação;
- `m1-partida-fria.png` — janela aberta pelos sidecars em portas alternativas;
- `m1-janela-minima.png` — layout na largura mínima de 1240 px.

## Como rodar

```powershell
cd desktop
dotnet build FreteLiquido.sln
dotnet test tests/FreteLiquido.Core.Tests
dotnet run --project src/FreteLiquido.Desktop
```

Com os serviços no ar, o app reaproveita 5180/8080/8082. Para partida fria:

```powershell
dotnet run --project src/FreteLiquido.Desktop -- `
  --porta 5198 --motor 18080 --motor-simples 18082
```

Gerar/verificar o tema:

```powershell
.\scripts\gerar-tokens.ps1
.\scripts\gerar-tokens.ps1 -Conferir
```

## Decisões e limites

- **`/api/norte` é a fonte da Norte.** O `baseline` vai em `modo: INFORMADO` com o valor do frete,
  `anoAlvo` e `anoMensal` iguais à competência escolhida e cenário `TRAVADO` com crédito cheio.
  Isso devolve delta mensal/anual, composição do crédito, recomendação e break-even em uma chamada.
- **Ainda não há cache.** Editar o valor dispara uma nova rodada; o debounce e o cancelamento
  evitam chamadas concorrentes, mas não reaproveitam respostas anteriores.
- **As telas secundárias continuam síncronas.** Horizonte, Comparador e Memória usam
  `ISimuladorFrete` (`/api/simular`, `/api/reforma` e `/api/comparar`) em `Task.Run` para não
  travar a interface, mas sem debounce próprio. A paridade e o carregamento assíncrono são o M2.
- **O formulário não é sticky.** A página inteira rola; o CTA fica no fim da coluna. O
  comportamento do design (formulário fixo a 90 px) é ajuste do M2, junto com a responsividade.
- **Nada de empacotamento ainda.** O app roda do build output e o launcher portátil continua sendo
  o do Edge; publicar autocontido com os sidecars é o M4.
- **Versão do motor na partida fria.** O BFF nem sempre preenche `versao` em `/api/saude` quando os
  Java acabaram de subir; o cabeçalho mostra `motor regular · base V0073` até a versão aparecer. O
  app não bloqueia a abertura esperando por isso.

## Próximo passo (M2)

> **Concluído:** Horizonte e Comparador foram migrados no [M2](m2-nativo.md); a Memória
> ficou para o M3.

1. Horizonte e Comparador com os componentes de painel, barra e tabela do design.
2. `/api/reforma` e `/api/comparar` em comandos assíncronos com debounce e cancelamento.
3. Memória com recibo do Norte (composição, premissas e proveniência).
4. Responsividade do formulário e do gráfico em 1240 px e no mínimo da janela.
