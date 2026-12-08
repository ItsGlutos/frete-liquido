# Tema escuro com destaque magma — implementação

**Data:** 08/12/2026  
**Escopo:** interface web em `app/public/` (Norte, Horizonte, Comparador e Memória)  
**Camada final:** [`app/public/tema-escuro.css`](../../app/public/tema-escuro.css), carregada depois de `styles.css`

## O que mudou

1. **Casca horizontal.** A sidebar de 272 px deu lugar a um cabeçalho fixo de 68 px com marca, navegação das
   quatro páginas, chip do cenário, estado dos motores e "Exportar". O item ativo usa fio inferior magma, sem
   pílula e sem faixa lateral.
2. **Painéis de conferência.** Resultado, formulário, gráfico, série, tabela, comparador, recibo e premissas
   passaram a folhas de 14 px de raio com fio de 1 px, fundo `#0C131D` e realce interno de 1 px. Sem sombra
   projetada, sem gradiente, sem glow.
3. **Hierarquia do Norte.** O resultado e o formulário ficam lado a lado no desktop; o formulário é sticky e
   mantém o CTA na primeira tela. No celular o formulário vem antes do resultado e o CTA fica em ~758 px
   (viewport de 844 px).
4. **Laranja como decisão.** O magma marca CTA, crédito, item ativo, foco, mês corrente e a linha vencedora do
   comparador. O resto é grafite e prata.
5. **Leitura.** Piso funcional de 11 px em todos os textos; rótulos de formulário em sentence case 12 px;
   números em IBM Plex Mono tabular; tabelas e chips também em 11 px.
6. **Proveniência sob demanda.** O bloco "O que é lei, referência e premissa" virou um `details` fechado, com
   summary de 48 px, em vez de empurrar o gráfico para baixo.
7. **Comparador e Horizonte.** O Comparador virou três cartões com trilho de bruto/líquido e cap magma no
   vencedor. No Horizonte, a série anual cabe em 390 px e a tabela de 620 px é substituída pelas quatro linhas de
   marco no celular.

## Capturas

| Norte | Horizonte |
|---|---|
| ![Norte desktop](depois/norte-desktop.png) | ![Horizonte desktop](depois/horizonte-desktop.png) |
| ![Norte mobile](depois/norte-mobile.png) | ![Horizonte mobile](depois/horizonte-mobile.png) |

| Comparador | Memória |
|---|---|
| ![Comparador desktop](depois/comparador-desktop.png) | ![Memória desktop](depois/memoria-desktop.png) |
| ![Comparador mobile](depois/comparador-mobile.png) | ![Memória mobile](depois/memoria-mobile.png) |

## Verificação

Medições no Edge headless via CDP, em 320, 390, 768, 1024 e 1440 px, nas quatro páginas:

| Verificação | Resultado |
|---|---|
| Texto funcional abaixo de 11 px | **0** |
| Alvos visíveis abaixo de 24 px | **0** |
| Scroll horizontal de página | **0** (320–1440 px) |
| Erros de console | **0** |
| IDs duplicados | **0** |
| CTA do Norte em 390 × 844 | topo **~758 px**, base **~806 px** |
| Formulário no celular | topo **258 px**; herói em **928 px** |
| Testes do app | **95/95** (`npm test` em `app/`) |

Reproduzir:

```powershell
.\run.ps1
# interface: http://127.0.0.1:5180
```

## Arquivos

- `app/public/tema-escuro.css` — tokens, casca, painéis, tipografia e responsivo (camada final).
- `app/public/index.html` — novo cabeçalho, formulário antes do resultado no DOM, `details` de proveniência.
- `app/public/app.js` — chip de cenário com uma linha, `aria-label` do editar cenário, referências opcionais aos
  elementos da casca antiga.
- `DESIGN.md` — sistema visual atualizado (tokens, tipografia, layout, componentes, regras).
- `docs/redesign/depois/` — capturas desta rodada.

## Limites conhecidos

- `styles.css` e `estilo-base.css` continuam no repositório como camada legada; `tokens.css` (gerado)
  define as variáveis e `tema-escuro.css` vence a cascata. Novos componentes devem nascer em
  `tema-escuro.css` ou substituir a camada antiga por completo.
- O app desktop em Avalonia usa os mesmos tokens desde o M1: tema escuro, fontes empacotadas e a
  Norte nativa. O M2 levou o desenho para Horizonte e Comparador; o M3 fechou a Memória com o
  recibo do Norte, cenários salvos/abertos, exportação JSON, bandeja, instância única e atalhos.
  O M4 publicou o executável autocontido, os sidecars e o instalador por usuário. Ver
  [desktop/docs/m3-nativo.md](../../desktop/docs/m3-nativo.md) e
  [desktop/docs/m4-nativo.md](../../desktop/docs/m4-nativo.md).
- O tempo de cálculo continua dependendo dos motores oficiais; a interface mostra o estado "calculando" e o
  resultado anterior fica sinalizado como obsoleto.
