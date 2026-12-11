import SectionHead from './SectionHead';
import capturaNorte from '../assets/desktop/norte.png';
import capturaHorizonte from '../assets/desktop/horizonte.png';
import capturaComparador from '../assets/desktop/comparador.png';
import capturaMemoria from '../assets/desktop/memoria.png';

const SCREENS = [
  {
    step: 'Tela 01 · Norte',
    title: 'Quanto o frete muda, ano a ano.',
    text: 'O cenário atual contra o frete de hoje: delta de custo, caixa e crédito no mesmo painel, com preço-teto e piso para negociar. À direita, valor do frete, regime, B2B ou B2C, rota, mês e ano.',
    image: capturaNorte,
    alt: 'Tela Norte do Frete Líquido desktop em tema escuro: à esquerda, a diferença vs. hoje em 2027 de +R$ 7,50 e os cartões de custo, caixa e crédito; à direita, o cenário com frete de R$ 1.000,00, regime regular, B2B e rota SP para BA.',
    caption: 'Norte · captura real da versão 1.0.0',
    items: [
      'Delta de custo, caixa e crédito lado a lado',
      'Preço-teto e piso prontos para a negociação',
      'Cenário salvo em arquivo e relatório em JSON'
    ]
  },
  {
    step: 'Tela 02 · Horizonte',
    title: 'O crédito muda de patamar.',
    text: 'A transição da LC 214/2025 em barras: 2026 a 2033, com custo, caixa e crédito ano a ano. O crédito efetivo sai de 16,25% para 27,00% no regime pleno.',
    image: capturaHorizonte,
    alt: 'Tela Horizonte do Frete Líquido desktop em tema escuro: crédito efetivo de 27,00% em 2033, barras de diferença de custo de 2026 a 2033 e tabela com custo, caixa, crédito, preço-teto e grau de certeza.',
    caption: 'Horizonte · captura real da versão 1.0.0',
    items: [
      'Crédito efetivo de 16,25% a 27,00% até 2033',
      'Barras de 2026 a 2033 com a tabela completa',
      'Marcos da reforma com grau de certeza'
    ]
  },
  {
    step: 'Tela 03 · Comparador',
    title: 'Três transportadoras. Um ranking.',
    text: 'Regular, híbrido e Simples/DAS no mesmo trecho, ordenados pelo custo líquido. A diferença em reais e em percentual mostra a distância para a melhor proposta.',
    image: capturaComparador,
    alt: 'Tela Comparador do Frete Líquido desktop em tema escuro: ranking de três transportadoras, com a Carreta dedicada em R$ 741.606,25 como melhor líquido, seguida da híbrida em R$ 829.840,00 e da parceira em R$ 834.900,00.',
    caption: 'Comparador · captura real da versão 1.0.0',
    items: [
      'Ranking pelo custo líquido, não pela diária',
      'Delta em R$ e % para o melhor cenário',
      'Mostra quando a diária mais barata custa mais'
    ]
  },
  {
    step: 'Tela 04 · Memória',
    title: 'Cada centavo com origem.',
    text: 'O recibo do Norte: cenário consultado, base de comparação de 2026, composição do crédito, série anual, avisos e premissas. Ao lado, a consulta e a resposta do motor publicado pela Receita em JSON.',
    image: capturaMemoria,
    alt: 'Tela Memória do Frete Líquido desktop em tema escuro: recibo do Norte com valor do frete, rota, competência, regime e base de comparação de 2026; à direita, o JSON com a consulta e a resposta do motor.',
    caption: 'Memória · captura real da versão 1.0.0',
    items: [
      'Recibo legível do cenário consultado',
      'JSON com a consulta e a resposta do motor',
      'Botão de copiar para auditoria e fechamento'
    ]
  }
];

const READY = [
  'Motores publicados pela Receita (MIT): regime regular e Simples Nacional',
  'Base V0073 e serviços empacotados no próprio app',
  'Cenário em arquivo, relatório JSON e bandeja',
  'Atalhos de teclado em todas as abas'
];

const NEXT = [
  'Publicação do instalador e do pacote portátil',
  'Assinatura de código e atualização automática',
  'Exportação em PDF e XLSX',
  'Versão para Linux'
];

export default function DesktopApp() {
  return (
    <section className="edi-section desktop" id="desktop" aria-labelledby="desktop-title">
      <div className="shell">
        <SectionHead
          index="08"
          id="desktop-title"
          title="O desktop inteiro, tela por tela."
          lede="Quatro telas, uma única simulação. Você muda o frete na Norte e o Horizonte, o Comparador e a Memória respondem juntos — com os motores publicados pela Receita (MIT) rodando dentro do app."
          note="desktop · Windows x64 · v1.0.0"
        />

        <div className="desk-screens">
          {SCREENS.map(screen => (
            <article className="desk-row" key={screen.step}>
              <figure className="desk-row__shot">
                <img
                  src={screen.image}
                  alt={screen.alt}
                  loading="lazy"
                  width="1725"
                  height="1023"
                />
                <figcaption>{screen.caption}</figcaption>
              </figure>
              <div className="desk-card">
                <p className="desk-card__step">{screen.step}</p>
                <h3>{screen.title}</h3>
                <p className="desk-card__lede">{screen.text}</p>
                <ul>
                  {screen.items.map(item => (
                    <li key={item}>{item}</li>
                  ))}
                </ul>
              </div>
            </article>
          ))}
        </div>

        <div className="desk-meta">
          <div>
            <p className="desk-meta__label">Pronto nesta versão</p>
            <ul>
              {READY.map(item => (
                <li key={item}>{item}</li>
              ))}
            </ul>
          </div>
          <div>
            <p className="desk-meta__label desk-meta__label--next">No radar</p>
            <ul>
              {NEXT.map(item => (
                <li key={item}>{item}</li>
              ))}
            </ul>
          </div>
        </div>

        <p className="desk-note">
          Os cálculos rodam nos motores publicados pela Receita (MIT), com o cronograma da LC
          214/2025 e a base V0073 empacotados no app — sem servidor externo e sem conexão
          obrigatória. O instalador ainda não está publicado e será distribuído sem assinatura de
          código nesta primeira rodada. Requer Windows 10 ou 11, 64 bits.{' '}
          <a className="text-link" href="#transparencia">
            Origem e licenças
          </a>
          .
        </p>

        <p className="desk-cta">
          <a className="text-link" href="#download">
            Reservar o instalador
            <span aria-hidden="true">↓</span>
          </a>
        </p>
      </div>
    </section>
  );
}
