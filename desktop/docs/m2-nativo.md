# M2 — Horizonte e Comparador nativos (checkpoint)

> **Etapa seguinte:** o M3 foi concluído em 08/12/2026 e está em
> [m3-nativo.md](m3-nativo.md). Este documento registra o retrabalho do Horizonte e do Comparador;
> as referências à Memória síncrona descrevem o estado do M2.

**Data:** 08/12/2026 · **Status:** concluído · **Sucedido por:** M3

## O que foi entregue

O M2 fecha a paridade das duas telas secundárias com o design e troca as chamadas
síncronas por consultas assíncronas de verdade. As duas telas continuam partindo do
cenário da Norte, mas cada uma consulta o seu endpoint e mantém o próprio estado de
carregamento, erro e cancelamento.

1. **Horizonte com duas leituras.** A tela combina `POST /api/reforma` (marcos de
   crédito e efeito no caixa por R$ 100 mil) com `POST /api/norte` (ΔCusto, ΔCaixa,
   ΔCrédito, preço-teto e selo de certeza ano a ano). As duas chamadas saem em paralelo;
   se o norte falhar, os marcos continuam válidos e a série anual é reconstruída a partir
   da reforma, com um aviso explícito.
2. **Comparador com `/api/comparar`.** Três transportadoras no mesmo trecho, com diárias
   e regimes diferentes, preço anual fechado em 253 dias e ano-base 2026 — o mesmo retrato
   do design. O ranking é por custo líquido, o vencedor ganha borda e selo magma, e o
   trilho bruto/líquido mostra o crédito como o vazio entre os dois.
3. **Assíncrono, com debounce e cancelamento.** Cada mudança de cenário espera 280 ms,
   cancela a consulta anterior e só aplica a última resposta. Enquanto a nova conta não
   chega, o resultado anterior continua na tela; uma falha mostra a mensagem do BFF e o
   botão “Tentar de novo”.
4. **Componentes do design.** Herói de crédito, gráfico de barras por marco, tabela de
   caixa, gráfico de diferença ano a ano, tabela de preço-teto/certeza e o trilho do
   comparador agora são componentes nativos, sem WebView2.

![Horizonte nativo](../../docs/redesign/desktop-nativo/m2-horizonte.png)

![Comparador nativo](../../docs/redesign/desktop-nativo/m2-comparador.png)

## Mapa do design para o código

| Peça | ViewModel / modelo | View |
|---|---|---|
| Crédito efetivo e marcos | `HorizonteTela` | `Views/HorizonteView.axaml` |
| ΔCusto/ΔCaixa/ΔCrédito e preço-teto | `HorizonteTela` + `NorteApi` | tabela e barras |
| Consulta da reforma | `Api/ReformaApi.cs` | `HorizonteViewModel` |
| Ranking e trilho bruto/líquido | `ComparadorTela` | `Views/ComparadorView.axaml` |
| Barra com cap magma | `Controles/BarraComparador.cs` | `controles:BarraComparador` |
| Consulta do comparador | `Api/ComparadorApi.cs` | `ComparadorViewModel` |

O Horizonte usa a série de 2026 a 2033; o Comparador usa o ano-base de 2026, como no
design. O rodapé do Comparador deixa o ano e os dias explícitos: “253 dias faturáveis em
2026”.

## Evidências da rodada

| Verificação | Resultado |
|---|---|
| Build da solução | 0 avisos, 0 erros (SDK 8.0.428) |
| Testes do Core | 32/32 |
| Testes de apresentação (Horizonte/Comparador) | 4/4 |
| Verificação estática de XAML | XML válido, recursos resolvidos e 95 tipos mapeados |
| Gerador de tokens | `-Conferir` sem diferenças |
| Horizonte (R$ 1.000, SP → BA, 2027) | crédito 2033 **27,00%** · marcos 16,25% / 15,50% / 16,65% / 27,00% · ΔCusto +R$ 7,50 em 2027 e −R$ 107,50 em 2033 · teto R$ 991,12 |
| Efeito no caixa | 2026 R$ 83.750,00 · 2027 R$ 84.500,00 · 2029 R$ 83.350,00 · 2033 R$ 73.000,00 · insight −R$ 10.750,00 por R$ 100 mil |
| Comparador (2026) | dedicada R$ 741.606,25 (16,25%) · híbrida R$ 829.840,00 (sem crédito) · parceira R$ 834.900,00 (sem crédito) |
| Leitura do comparador | a diária mais barata economiza R$ 55.660,00 no bruto, mas custa R$ 88.233,75 a mais no líquido |
| Troca de ano na Norte (2027 → 2033) | Horizonte e Comparador recebem o novo cenário sem travar a janela; a linha de 2033 fica destacada |
| Link “Ver memória do cenário” | navega para a Memória existente |
| Largura mínima (1240 px) |grade do Horizonte e do Comparador sem scroll horizontal |

Capturas complementares em `docs/redesign/desktop-nativo/`:

- `m2-horizonte.png` — herói, gráfico de diferença e início da tabela;
- `m2-horizonte-meio.png` — tabela ano a ano completa e gráfico de crédito;
- `m2-horizonte-fim.png` — crédito por marco, efeito no caixa, insight e rodapé;
- `m2-comparador.png` — ranking, trilho bruto/líquido e leitura final.

## Decisões e limites

- **Duas chamadas no Horizonte.** `/api/reforma` dá a trajetória do crédito e o caixa por
  R$ 100 mil; `/api/norte` dá a diferença no frete informado, o preço-teto e a certeza. O
  design mostra as duas leituras, então a tela precisa das duas. A falha de uma não apaga
  a outra.
- **Comparador fixo em 2026.** É o retrato “hoje” do design: três diárias de referência
  (R$ 3.500, R$ 3.280 e R$ 3.300), 253 dias e o mesmo trecho da Norte. O ano e os dias
  estão no rodapé para não haver ambiguidade. Cenários editáveis de transportadora ficam
  para o M3.
- **Sem cache.** Cada mudança de cenário refaz as consultas; o debounce e o cancelamento
  evitam chamadas concorrentes, mas não reaproveitam respostas.
- **Memória ainda síncrona.** O recibo usa `POST /api/simular` em `Task.Run`; a migração
  para o recibo nativo do norte é o M3.
- **Nada de empacotamento ainda.** O app roda do build output; publicar autocontido com
  os sidecars e substituir o launcher Edge é o M4.

## Como rodar

```powershell
cd desktop
dotnet build FreteLiquido.sln
dotnet test tests/FreteLiquido.Core.Tests
dotnet test tests/FreteLiquido.Desktop.Tests
dotnet run --project src/FreteLiquido.Desktop
```

Com os serviços de desenvolvimento no ar, o app reaproveita 5180/8080/8082. Para partida
fria em portas alternativas:

```powershell
dotnet run --project src/FreteLiquido.Desktop -- `
  --porta 5198 --motor 18080 --motor-simples 18082
```

## Próximo passo (M3)

O M3 foi concluído em 08/12/2026: cenários salvos/abertos, exportação JSON nativa, recibo do Norte,
bandeja, instância única e atalhos. Ver [m3-nativo.md](m3-nativo.md).

1. ~~Cenários salvos/abertos e exportação JSON nativa.~~
2. ~~Bandeja, instância única e atalhos.~~
3. ~~Memória com o recibo do Norte (composição, premissas e proveniência).~~
4. ~~Ajustes finais de responsividade e estados vazios.~~
