# Surface: site / home

**Mode:** Persuade
**Target:** `site/` — página única publicada no GitHub Pages (e estática em qualquer host).
**Status:** redesign da home dentro do mundo visual estabelecido em `DESIGN.md`.

## Visitor, job and action

Quem paga frete (contas a pagar, logística, fiscal) chega cético: já viu promessa de "economia de
tributos". Precisa entender, na primeira tela, o que é o Frete Líquido, por que o preço nominal não é o
custo e o que fazer com isso. A ação primária é **Download em breve** (reservado; o desktop ainda não
está disponível, e o clique revela um aviso com caminho para o contato). Ação secundária: falar com o
time. A página não tem download funcional nesta rodada.

## Proof and content

- Aceite do projeto: R$ 1.000,00, SP → BA, 2027 — crédito de R$ 155,00 (regular), R$ 85,00 (híbrido) e
  R$ 23,85 (Simples/DAS); líquido de R$ 845,00, R$ 915,00 e R$ 976,15.
- Composição do crédito: ICMS 7,00%, CBS 8,40%, IBS 0,10% no regime regular; o híbrido perde o ICMS.
- Horizonte do regime regular por R$ 1.000,00: 837,50 (2025/2026), 845,00 (2027), 833,50 (2029),
  730,00 (2033).
- Motores oficiais da Receita (regular 8080, Simples 8082), LC 214/2025, MIT.
- Capturas reais em `app/docs/capturas/`; não há clientes, depoimentos, preços ou SLA.
- Fotografias royalty-free do Unsplash (Barrett Ward, Luke Chesser e Adrian Sulyok), com crédito
  visível na página e em `site/ASSETS.md`.

## Constraints

- Tema escuro de `DESIGN.md`: grafite, prata, magma; Sora + IBM Plex Sans + IBM Plex Mono; fio de 1 px;
  sem sombra, gradiente, glow ou segundo acento; dados retangulares; magma em até 10% da tela.
- WCAG AA: contraste 4,5:1 em texto, foco visível, alvos de 44 px, menu móvel acessível, status de
  download anunciado, `prefers-reduced-motion`, 390 px sem rolagem horizontal.
- Sem backend: a demonstração e os números do aceite são calculados no cliente.
- Não inventar clientes, preços, prazos ou disponibilidade do download.
- Imagens sempre creditadas e com licença declarada.

## Direction contract

THESIS: Uma edição editorial de página de campanha, não uma landing de cards: tipografia em escala de
revista, fotografia documental em preto e branco e uma fita de conferência com os três líquidos. O
visitante entende a ideia antes de ver o produto e vê a conta antes de qualquer promessa.

OWN-WORLD: Grafite `#070B11` como papel, fios de 1 px como pauta, prata `#C3CDDB` como tinta
estrutural e magma `#FF6A2C` só onde há decisão. Sora em display, IBM Plex Sans em corpo, IBM Plex Mono
tabular em rótulos e números. Fotografia em escala de cinza, recortes retangulares, nenhum card
arredondado, nenhuma sombra.

STORY: O visitante entende que o Frete Líquido é um simulador para quem paga o frete; aprende para que,
como e quando usar; vê o mecanismo do CT-e ao líquido; confia porque CBS/IBS vêm dos dois motores
oficiais; encontra a prova no exemplo de R$ 1.000,00; e deixa o contato — ou clica no download reservado
e entende que o desktop está a caminho.

FIRST VIEWPORT: Header fixo de 64 px com marca, âncoras e botão magma "Download em breve". H1 em Sora
(~clamp 48–96 px) em duas a três linhas, "O frete mais barato pode custar mais." Lede de 52 ch à
esquerda; CTAs "Download em breve" e "Falar com o time" na mesma faixa. Abaixo, uma faixa com duas
fotografias em preto e branco (contêineres e dashboard) e a fita sólida de conferência com o exemplo de
2027: regular R$ 845,00, híbrido R$ 915,00, Simples/DAS R$ 976,15. Crédito das fotos logo abaixo da
faixa.

FORM: Composição editorial em uma página, com seções numeradas no eixo do título; segundo a referência
indicada pelo usuário, filtrada pela identidade Frete Líquido. seed: none (pinned) — "se baseie nesse
site" + "trabalhar com a identidade que já temos".

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict,
DESIGN.md, and every shipping raster carrying its provenance.
