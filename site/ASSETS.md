# Assets

Este diretório só contém arquivos usados pela vitrine.

## Fotografias royalty-free

As três fotografias foram baixadas do Unsplash e servidas localmente. Elas são **ilustrativas**: não
retratam clientes, operações ou resultados da Frete Líquido. O crédito aparece em cada figura, no
rodapé e no README do site.

| Arquivo                 | Autor         | Origem                                                                   | Uso                  |
| ----------------------- | ------------- | ------------------------------------------------------------------------ | -------------------- |
| `photos/containers.jpg` | Barrett Ward  | [Unsplash](https://images.unsplash.com/photo-1494412574643-ff11b0a5c1c3) | Hero · frete         |
| `photos/dashboard.jpg`  | Luke Chesser  | [Unsplash](https://images.unsplash.com/photo-1551288049-bebda4e38f71)    | Hero · software      |
| `photos/warehouse.jpg`  | Adrian Sulyok | [Unsplash](https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d) | Manifesto · operação |

- **Licença:** [Unsplash License](https://unsplash.com/license) — uso gratuito, inclusive comercial,
  sem exigência de atribuição. O crédito é mantido por transparência.
- **Transformação:** redimensionamento para 1280 px de largura (JPEG, qualidade 72–75) e recorte via
  `object-fit` no CSS. O tratamento em preto e branco é aplicado no CSS (`filter: grayscale`), não no
  arquivo original.
- **Proveniência:** os identificadores das imagens estão preservados nas URLs acima; não há imagem
  gerada por IA nesta página.

## `public/og.png`

- **Origem:** captura da home em 1440 × 900 px, recorte superior de 1440 × 756 px, redimensionado para
  1200 × 630 px.
- **Uso:** `og:image` e cartão de compartilhamento.
- **Data:** 7 de dezembro de 2026.

## `src/assets/desktop/calculadora.png`

- **Origem:** `desktop/docs/preview/app-calculadora.png` (captura real da interface do app desktop).
- **Transformação:** nenhuma; o arquivo é servido como está.
- **Uso:** prova visual na seção `#desktop` da home.
- **Legenda na página:** “Captura real da prévia 0.1 · dados de demonstração”.

## `src/assets/norte.png`

- **Origem:** `app/docs/capturas/norte-desktop.png` (captura real da interface, 1440 × 1661 px).
- **Transformação:** recorte `(270, 60) → (1440, 960)`, sem retoque, sem troca de cor.
- **Uso:** acervo da captura usada na versão anterior da home; não é carregada na página atual.

## `favicon.svg`

- **Origem:** desenhado neste repositório (colchetes e ponto magma), sem dependência externa.
