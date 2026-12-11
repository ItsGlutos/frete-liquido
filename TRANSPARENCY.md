# Transparência e origem

O **Frete Líquido** é um produto independente de simulação do custo líquido do frete. Ele **não
recria alíquotas de CBS/IBS**: toda a apuração vem de dois motores publicados pela Receita Federal
do Brasil (RFB), incorporados ao projeto sob a licença **MIT**.

Este documento existe para que qualquer pessoa — cliente, auditor, desenvolvedor ou órgão público —
consiga identificar o que é original do Frete Líquido, o que vem dos motores publicados pela Receita e onde estão
os avisos de licença.

## Motores incorporados

| Motor | Versão incorporada | Repositório oficial | Licença | Onde está no projeto |
|---|---|---|---|---|
| Calculadora RTC — Regime Regular | `1.7.2` | <https://github.com/ReceitaFederal/calculadora-rtc-regime-regular> | MIT | código derivado na raiz (`src/`, `flyway/`, `pom.xml`) |
| Calculadora RTC — Simples Nacional | `1.0.2` | <https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional> | MIT | subtree em [`simples-nacional/`](simples-nacional/) |

Os dois motores são aplicações Spring Boot independentes: o regime regular escuta em `8080` e o
Simples Nacional em `8082`. Eles leem o mesmo SQLite (`calculadora/db/calculadora-pro.db`) e mantêm
o schema criado pelo Flyway.

**Status de sincronização (verificado em 10/12/2026):** a versão incorporada do regime regular é a
`1.7.2`; o upstream já publicou a `1.7.3`. A atualização é uma pendência conhecida e está registrada
em [ROADMAP.md](ROADMAP.md). O Frete Líquido não se apresenta como a versão mais recente do motor.

## O que é proprietário e o que é MIT

- **Proprietário** — a aplicação Frete Líquido, o app desktop, a API de frete, a vitrine, o design,
  a documentação do produto e os componentes originais descritos em [LICENSE](LICENSE).
- **MIT** — os dois motores herdados, inclusive o código do Simples mantido em
  [`simples-nacional/`](simples-nacional/) e o texto integral em
  [`simples-nacional/LICENSE`](simples-nacional/LICENSE).
- **Terceiros** — bibliotecas, fontes e ferramentas listadas em
  [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

A licença proprietária do Frete Líquido **não revoga, reduz ou recondiciona** os direitos concedidos
pela MIT sobre os motores. Quem recebe o software também recebe os avisos de copyright e a permissão
MIT, em cópia ou em porção substancial, inclusive nos binários distribuídos.

## Independência

O Frete Líquido **não é um produto da Receita Federal do Brasil nem do SERPRO**, não é mantido por
esses órgãos e não é endossado, patrocinado ou homologado por eles. Os nomes dos motores e dos
repositórios são usados apenas para identificar a origem técnica do cálculo, em sentido nominativo.

O repositório mantém o vínculo de fork com o repositório oficial no GitHub de forma deliberada: ele
é parte da prova de origem. A desvinculação do fork, se algum dia ocorrer, não altera as obrigações
da MIT nem o histórico de commits.

## Onde a transparência aparece

- **Site** — seção “Transparência”, rodapé e cartões dos motores, todos apontando para os
  repositórios oficiais e para este documento.
- **App web** — rodapé global, página `/transparencia.html`, resposta da API (`motor.repositorio` e
  `motor.licenca`) e painel de memória.
- **Desktop** — diálogo “Sobre e licenças”, menu da bandeja e arquivos `LICENSE` e
  `THIRD_PARTY_NOTICES.md` na pasta de instalação.
- **Repositório** — este arquivo, [README.md](README.md), [PRODUCT.md](PRODUCT.md),
  [ARCHITECTURE.md](ARCHITECTURE.md) e os avisos de terceiros.

## Como verificar

```bash
# O histórico mostra os commits herdados e os commits do produto
git log --oneline

# O subtree do Simples mantém a licença original
cat simples-nacional/LICENSE

# A versão do motor do regime regular está no pom
grep -n "<version>1.7" pom.xml
```

O repositório oficial e o fork continuam públicos. Dúvidas sobre atribuição, licença ou origem podem
ser enviadas para <gustavinpinhero123@gmail.com>.

## Política de atualização

Ao importar uma nova versão de qualquer motor:

1. registrar a versão e a data em [CHANGELOG.md](CHANGELOG.md);
2. atualizar a tabela deste documento e a versão citada em [LICENSE](LICENSE);
3. preservar `LICENSE`, avisos de copyright e o texto da MIT;
4. revisar [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) se houver nova dependência;
5. rodar os testes que verificam a presença dos links e avisos.

Para conferir o upstream sem alterar o produto, use um remote somente-leitura:

```bash
git remote add upstream https://github.com/ReceitaFederal/calculadora-rtc-regime-regular.git
git fetch upstream --tags
git log --oneline upstream/main -5
```

O subtree do Simples é atualizado à parte, a partir de
`https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional`. A importação nunca remove os
avisos de licença; ela é registrada no changelog e neste documento.
