# Assets

Este diretório só contém arquivos usados pela vitrine.

## Fotografias royalty-free

As três fotografias foram baixadas do Unsplash e servidas localmente. Elas são **ilustrativas**: não
retratam clientes, operações ou resultados da Frete Líquido. O crédito aparece em cada figura, no
rodapé e no README do site.

| Arquivo                 | Autor         | Origem                                                                   | Uso                  |
| ----------------------- | ------------- | ------------------------------------------------------------------------ | -------------------- |
| `photos/containers.jpg` | Barrett Ward  | [Unsplash](https://images.unsplash.com/photo-1494412574643-ff11b0a5c1c3) | Hero — frete         |
| `photos/dashboard.jpg`  | Luke Chesser  | [Unsplash](https://images.unsplash.com/photo-1551288049-bebda4e38f71)    | Hero — software      |
| `photos/warehouse.jpg`  | Adrian Sulyok | [Unsplash](https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d) | Manifesto — operação |

- **Licença:** [Unsplash License](https://unsplash.com/license) — uso gratuito, inclusive comercial,
  sem exigência de atribuição. O crédito é mantido por transparência.
- **Transformação:** redimensionamento para 1280 px de largura (JPEG, qualidade 72–75) e recorte via
  `object-fit` no CSS. O tratamento em preto e branco é aplicado no CSS (`filter: grayscale`), não no
  arquivo original.
- **Variantes responsivas:** cada fotografia ganhou `-480.jpg`, `-640.jpg`, `-720.jpg` e `-960.jpg`,
  redimensionadas com interpolação bicúbica (qualidade 70–78) e servidas por `srcset`/`sizes`. O
  `sizes` acompanha o slot real em celular, tablet, desktop e telas largas; a hero ainda é pré-carregada
  no HTML com `imagesrcset`/`imagesizes` equivalentes.
- **Proveniência:** os identificadores das imagens estão preservados nas URLs acima; não há imagem
  gerada por IA nesta página.

## `public/og.png`

- **Origem:** captura da home em 1440 × 900 px, recorte superior de 1440 × 756 px, redimensionado para
  1200 × 630 px.
- **Marca:** o símbolo genérico do cabeçalho foi substituído pelo logo oficial em 9 de dezembro de 2026.
- **Uso:** `og:image` e cartão de compartilhamento.
- **Data:** 7 de dezembro de 2026 (marca atualizada em 9 de dezembro de 2026).

## `src/assets/desktop/`

Capturas reais do app desktop **Frete Líquido 1.0.0** em tema escuro, com os motores publicados pela Receita
conectados (regime regular, base V0073). Foram geradas em 8 de dezembro de 2026 a partir do build de
`desktop/src/FreteLiquido.Desktop` em execução, em uma janela de 1725 × 1023 px.

| Arquivo          | Tela        | Uso na seção `#desktop`              |
| ---------------- | ----------- | ------------------------------------ |
| `norte.png`      | Norte       | Diferença vs. hoje e painel do cenário |
| `horizonte.png`  | Horizonte   | Transição do crédito de 2026 a 2033  |
| `comparador.png` | Comparador  | Ranking de três transportadoras      |
| `memoria.png`    | Memória     | Recibo do Norte e JSON de auditoria  |

- **Transformação:** nenhuma; os arquivos são servidos como capturados.
- **Legenda na página:** “Tela · captura real da versão 1.0.0”.
- **Reprodutibilidade:** o script `.impeccable/review/boot-capture.ps1` sobe os motores, a interface e
  o app, e captura as quatro abas via UI Automation.

## `src/assets/norte.png`

- **Origem:** `app/docs/capturas/norte-desktop.png` (captura real da interface, 1440 × 1661 px).
- **Transformação:** recorte `(270, 60) → (1440, 960)`, sem retoque, sem troca de cor.
- **Uso:** acervo da captura usada na versão anterior da home; não é carregada na página atual.

## Marca oficial

A marca do Frete Líquido (chama entre colchetes) passou a ser a única identidade visual do site:

| Arquivo                    | Uso                                              |
| -------------------------- | ------------------------------------------------ |
| `public/logo.svg`          | Arquivo oficial, com as cores originais da marca |
| `public/favicon.svg`       | Favicon adaptado aos tokens do site              |
| `public/favicon.ico`       | Fallback compacto de 16, 32 e 48 px em PNG (≈5 KB) |
| `public/apple-touch-icon.png` | Ícone de 180 px para iOS                      |
| `public/icon-192.png`      | Ícone do manifest (Android/PWA)                  |
| `public/icon-512.png`      | Ícone do manifest em alta resolução              |
| `public/site.webmanifest`  | Nome, cores e ícones instaláveis                 |

- **Origem:** arquivos oficiais fornecidos pela marca (`FreteLíquido.svg`, `FreteLíquido.ico` e
  `FreteLíquido.jpeg`, 2048 × 2048 px).
- **No site:** o símbolo é renderizado inline por `src/components/BrandMark.tsx` no cabeçalho e no
  rodapé; o branco usa `currentColor` e a chama usa `var(--magma)`.
- **Favicon:** mantém o desenho oficial, com fundo `#070B11`, tinta `#F3F6FB` e chama `#FF6A2C` para
  coincidir com os tokens da página.
- **OG:** a marca genérica anterior foi substituída pelo símbolo oficial em `public/og.png`.
