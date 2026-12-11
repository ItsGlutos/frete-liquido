# Política de Segurança

## Escopo

Esta política cobre o **Frete Líquido** — aplicação web local, app desktop, site, API de frete e
scripts de build deste repositório.

Os dois motores de cálculo são herdados da Receita Federal e têm processo próprio. Se a falha for
do motor publicado pela Receita, relate também no upstream:

- [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular)
- [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional)

Questões de atribuição, licença ou origem seguem [TRANSPARENCY.md](TRANSPARENCY.md).

## Como reportar

**Não abra issue pública para vulnerabilidades.** Envie um e-mail para
<gustavinpinhero123@gmail.com> com:

- descrição da falha e impacto estimado;
- componente ou endpoint afetado;
- passos de reprodução e versão do app;
- sugestão de correção, se houver.

Você receberá uma confirmação de recebimento. A correção e a divulgação coordenada serão combinadas
com você antes de qualquer publicação.

## Versões com suporte

Apenas a versão mais recente do Frete Líquido recebe correções de segurança. Versões antigas podem
ser avaliadas caso a caso.

## Fora do escopo

- Infraestrutura da Receita Federal, do SERPRO ou de terceiros.
- Dados reais de contribuintes.
- Vulnerabilidades em dependências externas: reporte ao mantenedor da dependência e, se afetar o
  Frete Líquido, nos avise também.
