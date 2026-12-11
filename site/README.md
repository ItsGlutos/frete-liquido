# Site do Frete Líquido

Página editorial estática em **React 19 + Vite + TypeScript**, publicada em
<https://frete-liquido.vercel.app/>. A narrativa apresenta a ideia do produto, responde **para que,
como e quando usar**, explica o mecanismo de crédito, demonstra os números do aceite (R$ 1.000,00,
SP → BA, 2027) e detalha as quatro telas do app desktop.

O download do desktop está **reservado**: o botão existe em destaque, mas o instalador ainda não é
distribuído. Ao clicar, a página revela um aviso acessível com o caminho para falar com o time.

## Rodar

Requisitos: Node 22.12+ (o `.nvmrc` fixa a versão do CI).

```bash
cd site
npm ci
npm run dev      # http://127.0.0.1:5173
npm run build    # gera dist/
```

## Estrutura da página

| Seção            | Papel                                                                      |
| ---------------- | -------------------------------------------------------------------------- |
| Hero             | A ideia em uma frase, CTAs, fita de conferência e duas fotos creditadas    |
| `#o-que-e`       | Manifesto: o preço nominal não é o custo; texto que se preenche na rolagem |
| `#para-que-usar` | Três blocos: para que usar, como usar e quando usar                        |
| `#mecanismo`     | Do destaque no CT-e ao crédito por regime, com barras comparativas         |
| `#conta`         | Demonstração editável do aceite, com os líquidos rolando como registrador  |
| `#horizonte`     | Custo líquido de 2026 a 2033, com Δ contra 2026                            |
| `#prova`         | Motores publicados pela Receita, contrato da API e memória de cálculo      |
| `#desktop`       | O que há no app desktop: captura real, quatro telas, limites e roadmap     |
| `#download`      | Download reservado, aviso de indisponibilidade e contato                   |
| `#contato`       | Caminho para falar com o time                                              |

## Qualidade

| Comando                           | O que faz                                                |
| --------------------------------- | -------------------------------------------------------- |
| `npm run typecheck`               | TypeScript em modo estrito, sem emitir                   |
| `npm run lint`                    | ESLint 10 (typescript-eslint + regras de hooks do React) |
| `npm run format` / `format:check` | Prettier (2 espaços, aspas simples, 100 colunas)         |
| `npm run test` / `test:watch`     | Vitest + Testing Library em jsdom                        |
| `npm run coverage`                | Cobertura V8 em `coverage/`                              |
| `npm run check`                   | lint + testes (usado no CI)                              |
| `npm run verify`                  | `check` + build de produção                              |

O CI `.github/workflows/site.yml` roda `npm run check` e `npm run build`; a publicação é feita pela
Vercel. O Prettier está configurado (`npm run format`), mas a formatação do código existente não
bloqueia o CI até ser aplicada como baseline.

Para conferir o build local, rode `npm run build` e sirva `site/dist` com um servidor estático.

## Base e URL

O build usa `base` configurável:

- `VITE_BASE` — caminho público. Padrão: `/`.
- `VITE_SITE_URL` — URL absoluta usada em canonical e Open Graph. Padrão:
  `https://frete-liquido.vercel.app/`.

A publicação é feita pela Vercel a partir do `vercel.json` da raiz; o CI apenas verifica lint, testes e
build em cada push.

### Vercel

Deploy atual: <https://frete-liquido.vercel.app/> (projeto `frete-liquido`).

O site é estático e não precisa de servidor. O `vercel.json` da raiz instala e builda `site/` e publica
`site/dist`; na importação do repositório, basta manter o root na raiz do projeto. Alternativamente,
aponte o **Root Directory** para `site/` e use o preset **Vite**. A base padrão é `/`, então o deploy
funciona sem configuração extra; `VITE_SITE_URL` está definida no projeto para a URL de produção.

## Dados

A folha de conferência calcula no cliente, com as alíquotas publicadas do exemplo:

| Transportadora         | Regime              |            Crédito |   Líquido |
| ---------------------- | ------------------- | -----------------: | --------: |
| Serra Azul Logística   | Regime regular      | R$ 155,00 (15,50%) | R$ 845,00 |
| Via Brasil Transportes | Simples híbrido     |   R$ 85,00 (8,50%) | R$ 915,00 |
| Rota Sul Logística     | Simples/DAS · PGDAS |   R$ 23,85 (2,39%) | R$ 976,15 |

Fonte: `app/README.md` (aceite) e `ARCHITECTURE.md`. A vitrine **não** é apuração fiscal e não substitui
os motores; o cálculo completo roda localmente.

## Imagens

As três fotografias da página são **royalty-free** e usadas sob a [Unsplash License](https://unsplash.com/license):

| Arquivo          | Autor         | Uso na página        |
| ---------------- | ------------- | -------------------- |
| `containers.jpg` | Barrett Ward  | Hero · frete         |
| `dashboard.jpg`  | Luke Chesser  | Hero · software      |
| `warehouse.jpg`  | Adrian Sulyok | Manifesto · operação |

O crédito aparece em cada figura, no rodapé e em [ASSETS.md](ASSETS.md). As imagens são ilustrativas:
não retratam clientes, operações ou resultados da Frete Líquido.

## React Bits

O `Counter` (odômetro dos valores em reais) segue em uso na demonstração. `SplitText` e `Magnet`
permanecem no acervo de `src/components/reactbits/`, sem uso na home atual.

Os tokens de cor, tipografia e espaçamento vêm de `DESIGN.md`; a página não introduz segundo acento,
sombra, gradiente ou glow.

## Verificação

- `impeccable detect --json --changed` — sem achados nos arquivos da home.
- `first-viewport` em 1440 × 900 e 390 × 844: tese e ação primária dentro da primeira dobra.
- Lighthouse: acessibilidade **100**, boas práticas **100**, SEO **100**.
- Sem rolagem horizontal a 390 px; foco visível; alvos de 44 px; `prefers-reduced-motion` respeitado.
- O aviso de download é anunciado por `role="status"` e recebe foco após a ativação.

## Assets

Ver [ASSETS.md](ASSETS.md).
