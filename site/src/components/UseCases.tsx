import SectionHead from './SectionHead';

const CASES = [
  {
    label: 'Para que usar',
    title: 'Para decidir sobre o que sobra.',
    text: 'O preço nominal não mostra o crédito que a sua empresa aproveita. O Frete Líquido mostra o custo real antes de você assinar.',
    items: [
      'Comparar transportadoras no mesmo trecho',
      'Definir o preço-teto de uma renovação',
      'Provisionar o caixa do mês',
      'Levar a memória para o fechamento'
    ]
  },
  {
    label: 'Como usar',
    title: 'Cinco dados. Uma resposta rastreável.',
    text: 'Você informa o cenário; o app escolhe o motor publicado pela Receita e devolve o destaque, o crédito e o líquido com a memória de cada passo.',
    items: [
      'Informe frete, rota, regime, ano e operação',
      'O app escolhe o motor publicado pela Receita',
      'Leia crédito, líquido e recomendação',
      'Salve o cenário e reabra depois'
    ]
  },
  {
    label: 'Quando usar',
    title: 'A cada mudança de fase da reforma.',
    text: 'A conta muda em 2026, 2027, 2029 e 2033. Usar o ano errado é o mesmo que comparar preços de anos diferentes.',
    items: [
      'Antes de contratar ou renovar',
      'No fechamento mensal do CT-e',
      'Na virada de 2026 para 2027',
      'A cada novo ano da transição'
    ]
  }
];

export default function UseCases() {
  return (
    <section className="edi-section usecases" id="para-que-usar" aria-labelledby="usecases-title">
      <div className="shell">
        <SectionHead
          index="02"
          id="usecases-title"
          title="Para que, como e quando usar."
          lede="Três perguntas cercam toda contratação de frete. O Frete Líquido responde as três com o mesmo número: o custo depois do crédito."
          note="na prática"
        />

        <div className="use-list">
          {CASES.map(item => (
            <article className="use-row" key={item.label}>
              <p className="use-row__label">{item.label}</p>
              <div className="use-row__main">
                <h3>{item.title}</h3>
                <p>{item.text}</p>
              </div>
              <ul className="use-row__list">
                {item.items.map(entry => (
                  <li key={entry}>{entry}</li>
                ))}
              </ul>
            </article>
          ))}
        </div>

        <p className="usecases__cta">
          <a className="text-link" href="#conta">
            Testar com os números do aceite
            <span aria-hidden="true">↓</span>
          </a>
        </p>
      </div>
    </section>
  );
}
