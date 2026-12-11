# Roadmap — Frete Líquido

**Última atualização:** 10/12/2026.

Este roadmap cobre o **Frete Líquido**. O planejamento dos motores publicados pela Receita
pertence à Receita
Federal e está nos repositórios do upstream:
[regime regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) e
[Simples Nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional).

## Pronto

- Norte, Horizonte, Comparador e Memória no app web e no desktop nativo.
- Dois motores locais: regime regular na `8080` e Simples Nacional na `8082`.
- Cenários salvos, exportação de relatório, bandeja, instância única e atalhos.
- Instalador Windows x64 por usuário e pacote portátil.
- Site editorial publicado na Vercel.
- Transparência de origem: [TRANSPARENCY.md](TRANSPARENCY.md), links nos três produtos e tela
  “Sobre e licenças” no desktop.

## Pendências conhecidas

- **Atualizar o motor do regime regular de 1.7.2 para 1.7.3** e registrar a nova versão em
  [TRANSPARENCY.md](TRANSPARENCY.md) e no [CHANGELOG.md](CHANGELOG.md).
- **Assinar o instalador** com certificado de código; hoje o SmartScreen avisa.
- **Publicar o download no site** de forma estável, com hash e notas da versão.
- **Manter o fork público** como prova de origem; a desvinculação não está no roadmap.
- **Revisar a licença comercial** antes de abrir contrato com clientes ou parceiros.

## Direção

O produto caminha para um **standalone operacional**: distribuição própria, documentação própria,
licenciamento próprio e atualização dos motores por importação controlada do upstream. A
independência é técnica e comercial; ela não apaga a origem MIT nem o crédito à Receita Federal.

## Fora do escopo

- Reimplementar alíquotas ou regras tributárias fora dos motores publicados pela Receita.
- Remover avisos de licença, links de origem ou o aviso de independência.
- Se apresentar como produto da Receita Federal ou do SERPRO.
