# M0 — janela nativa com dados reais (checkpoint)

**Data:** 08/12/2026 · **Status:** concluído · **Próxima etapa:** [M1](m1-nativo.md) (concluído)

## O que foi entregue

A janela do Frete Líquido deixou de ser o Edge em modo aplicativo. O app agora é uma
janela Avalonia que:

- sobe (ou reaproveita) o BFF Node e os dois motores Java, sempre em `127.0.0.1`;
- espera os motores ficarem saudáveis antes de abrir a tela principal;
- chama `POST /api/simular`, `POST /api/reforma` e `POST /api/comparar` e exibe os
  valores reais no lugar do simulador de demonstração;
- encerra os processos-filho ao fechar a janela e mantém um Job Object do Windows
  para o caso de crash — nenhum Java/Node fica órfão.

![Janela nativa com os motores oficiais](../../docs/redesign/desktop-nativo/m0-nativo.png)

## Evidências da rodada

| Verificação | Resultado |
|---|---|
| Build da solução | 0 avisos, 0 erros (SDK 8.0.428) |
| Testes do Core | 32/32 |
| Valores de referência (R$ 1.000, SP → BA, 2027) | R$ 845,00 · crédito R$ 155,00 (15,50%) · 2026 R$ 837,50 · 2033 R$ 730,00 · +0,90% |
| Partida fria em portas alternativas (5198/18080/18082) | janela pronta em ~94 s, com progresso no splash |
| Fechamento | portas 5198/18080/18082 liberadas; nenhum processo novo de Java/Node |
| Navegador | nenhum `msedge` ou WebView2 iniciado pelo app |
| Reaproveitamento | com os serviços de desenvolvimento no ar, a janela abre em poucos segundos |

## Como rodar

```powershell
# com os serviços de desenvolvimento no ar (reaproveita)
.\desktop\src\FreteLiquido.Desktop\bin\Debug\net8.0\FreteLiquido.exe

# partida fria em portas alternativas (sobe os sidecars)
.\desktop\src\FreteLiquido.Desktop\bin\Debug\net8.0\FreteLiquido.exe `
  --porta 5198 --motor 18080 --motor-simples 18082

# usar serviços já no ar, sem subir nada
.\...\FreteLiquido.exe --sem-servicos
```

Logs em `logs\app.log`, `logs\motor-regular.log` e `logs\motor-simples.log`.

## Limites conhecidos (por design, nesta etapa)

- As chamadas ainda são síncronas: a primeira tela espera o `/api/simular` e o
  `/api/reforma`; o debounce/cancelamento entra no M1.
- O tema continua o claro “Soft UI”; os tokens escuros e a tipografia Sora/IBM Plex
  entram no M1.
- A Norte ainda é a tela antiga (sem recomendação/preço-teto nativos); os dados já são
  reais.
- Comparador e Horizonte usam os dados reais, mas o layout novo e os recursos de
  desktop (bandeja, cenários, exportação) ficam para M2/M3.
- O empacotamento portátil ainda é o do launcher Edge; o app nativo entra no M4.

## Próximo passo (M1 — concluído)

O M1 entregou os itens abaixo; o registro está em [m1-nativo.md](m1-nativo.md).

1. `design/tokens.json` + gerador para CSS e XAML.
2. Fontes empacotadas e tema escuro/magma no Avalonia.
3. Norte nativa com `/api/norte`: delta, cartões, recomendação, preço-teto e procedência.
4. Comandos assíncronos com debounce, cancelamento e estados de erro.
