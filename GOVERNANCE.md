# Governança do Frete Líquido

## 1. Escopo

Este documento rege o repositório e o produto **Frete Líquido**. Ele não rege os dois motores de
cálculo herdados da Receita Federal do Brasil, que têm governança própria nos repositórios oficiais:

- [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular)
- [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional)

A origem, a versão incorporada e as obrigações de licença estão em
[TRANSPARENCY.md](TRANSPARENCY.md).

## 2. Papéis

| Perfil | Responsabilidade |
|---|---|
| **Titular e mantenedor** | Decisões de produto, arquitetura, licenciamento, releases e segurança do Frete Líquido. |
| **Colaborador autorizado** | Alterações de código sob contrato ou autorização escrita; segue o `CONTRIBUTING.md`. |
| **Leitor** | Leitura do código, abertura de issues e relato responsável de segurança. |

O mantenedor do produto está identificado em [MAINTAINERS.md](MAINTAINERS.md).

## 3. Versionamento e releases

O produto segue **Semantic Versioning** (`MAJOR.MINOR.PATCH`) e registra as mudanças em
[CHANGELOG.md](CHANGELOG.md). Cada release:

1. atualiza a versão do produto e o changelog;
2. roda os testes de unidade, o build do site, do app e do desktop;
3. preserva `LICENSE`, `THIRD_PARTY_NOTICES.md` e os avisos da MIT;
4. atualiza [TRANSPARENCY.md](TRANSPARENCY.md) quando a versão de um motor mudar.

## 4. Decisões

- **Rotina** — correções, textos, design e melhorias sem impacto de contrato: decisão do mantenedor,
  com registro no changelog.
- **Arquitetura ou contrato** — mudanças de API, banco, distribuição ou licenciamento: registro em
  ADR em `docs/` ou `desktop/docs/`, revisão do mantenedor e atualização do changelog.
- **Motores publicados pela Receita** — atualizações são importadas do upstream; correções de regra tributária não
  são reimplementadas localmente. A sincronização é registrada em [TRANSPARENCY.md](TRANSPARENCY.md).

## 5. Transparência

Toda menção pública aos motores deve apontar para o repositório oficial correspondente e para
[TRANSPARENCY.md](TRANSPARENCY.md). É proibido remover avisos de copyright, sugerir endosso da
Receita Federal ou apresentar o Frete Líquido como produto oficial. O fork no GitHub é mantido como
prova de origem.

## 6. Canais

- **Issues** — relatos de bug e sugestões sobre o Frete Líquido.
- **Segurança** — siga [SECURITY.md](SECURITY.md); não abra issue pública.
- **Contato** — <gustavinpinhero123@gmail.com>.
