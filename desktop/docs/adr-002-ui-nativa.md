# ADR 002 — UI nativa em Avalonia sobre os motores existentes

**Status:** aceita · **Data:** 08/12/2026
**Substitui:** a recomendação de casca WebView2 de `docs/decisao-2026-12-08.md`
**Relacionada:** ADR 001 (stack Avalonia, mantida)

## Contexto

O pacote portátil funcionava, mas abria a interface em uma janela do Edge em modo
aplicativo. A direção de produto pediu “tudo desktop”: janela e interface nativas, sem
navegador. Ao mesmo tempo, os dois motores oficiais são Java e o BFF Node concentra a
regra de crédito, o Norte e os cenários; reescrever essa camada em C# custaria meses e
perderia os 95 testes do app.

O app Avalonia já existia com as quatro telas, navegação, MVVM e modelos que espelham
o payload de `/api/simular`. Faltava integrar, redesenhar e empacotar.

## Decisão

Transformar o Avalonia na interface desktop oficial, mantendo BFF e motores como
serviço local oculto:

- janela nativa, sem Edge, sem WebView2 e sem URL visível;
- `ClienteApi` + `SimuladorApi` consomem `/api/norte`, `/api/simular`, `/api/reforma`,
  `/api/comparar` e `/api/perfis`;
- supervisor próprio sobe/reaproveita os sidecars, escolhe portas livres, grava logs e
  usa Job Object para não deixar processos órfãos;
- a UI web continua como referência de design e fallback de navegador durante a
  migração;
- o design passa a ter uma fonte única (`design/tokens.json`) consumida por CSS e XAML.

## Alternativas

| Alternativa | Por que não |
|---|---|
| Casca WebView2 | resolveria a janela, mas continuaria web por dentro; não atende ao pedido e seria descartada depois |
| Reescrever tudo em .NET | 4–6 meses, duplicaria a regra tributária e os testes; risco desproporcional |
| Manter só o portátil com Edge | é o estado que motivou a decisão |

## Consequências

**Positivas**

- Experiência realmente desktop sem duplicar a regra tributária.
- Um único cálculo (motores oficiais) para web e desktop.
- Caminho natural para Linux e para recursos nativos (arquivo, impressão, bandeja).

**Negativas / custos**

- 7–9 semanas para paridade completa (4–5 com duas pessoas).
- Node e Java continuam na pasta; o usuário não os vê, mas eles existem.
- Durante a migração, web e desktop coexistem; features novas na web ficam congeladas,
  exceto correções tributárias.
- O build local exige SDK 8 (instalado sem admin nesta máquina; CI já configura).

## Critérios de reversão

Se o M0/M1 não entregar a experiência esperada, a casca WebView2 continua sendo o
plano B de 10–15 dias. O portátil com Edge permanece funcional até o M4.
