import SectionHead from './SectionHead';
import capturaCalculadora from '../assets/desktop/calculadora.png';

const SCREENS = [
  {
    step: 'Tela 01',
    title: 'O líquido em destaque.',
    text: 'Valor do frete, regime, modalidade, B2B ou B2C, crédito da pagadora, rota e ano. O custo líquido aparece com a barra do crédito e o trio 2026 → ano escolhido → 2033.',
    items: [
      'Recalcula a cada alteração, sem etapa extra',
      'Separa o que volta como crédito do que fica no custo',
      'Sinaliza quando o custo sobe mesmo com crédito maior'
    ]
  },
  {
    step: 'Tela 02',
    title: 'Três transportadoras. Um ranking.',
    text: 'Regular, híbrido e Simples/DAS na mesma mesa, ordenados pelo custo líquido. A diferença em reais mostra a distância para a melhor proposta.',
    items: [
      'Ranking por líquido, não por preço de tabela',
      'Delta em R$ para o melhor cenário',
      'Usa exatamente o cálculo da calculadora'
    ]
  },
  {
    step: 'Tela 03',
    title: 'O preço de 2033, hoje.',
    text: '2025 a 2033 em barras, com dois cenários de repasse: contrato congelado ou repasse integral. Alterne entre custo líquido, crédito e carga.',
    items: [
      'Ano a ano, com as viradas da transição',
      'Mostra quando o regime escolhido deixa de valer a pena',
      'Tabela completa para levar à diretoria'
    ]
  },
  {
    step: 'Tela 04',
    title: 'Cada centavo com origem.',
    text: 'Linhas do cálculo, premissas, avisos e a resposta bruta em JSON. Copie e cole no fechamento, na auditoria ou na conversa com o contador.',
    items: [
      'Premissas separadas dos números',
      'Avisos claros quando falta um dado',
      'JSON com botão de copiar'
    ]
  }
];

const READY = [
  'Quatro telas em uma janela nativa',
  'A mesma simulação em todas as telas',
  'Teclado e leitor de tela em todos os controles',
  'Executável único, sem instalar .NET'
];

const NEXT = [
  'Histórico de simulações em SQLite',
  'Exportação em PDF e XLSX',
  'Instalador assinado e atualização automática',
  'Versão para Linux'
];

export default function DesktopApp() {
  return (
    <section className="edi-section desktop" id="desktop" aria-labelledby="desktop-title">
      <div className="shell">
        <SectionHead
          index="07"
          id="desktop-title"
          title="O desktop inteiro, tela por tela."
          lede="Quatro telas, uma única simulação. Você muda o frete na calculadora e o comparador, o horizonte e a memória respondem juntos — sem reabrir planilha, sem repetir dado."
          note="desktop · Windows x64"
        />

        <figure className="desk-shot">
          <img
            src={capturaCalculadora}
            alt="Tela da calculadora do Frete Líquido desktop: à esquerda, os dados do frete; à direita, o custo líquido de R$ 845,00 em 2027, o crédito de 15,50% e a projeção até 2033."
            loading="lazy"
            width="1880"
            height="1118"
          />
          <figcaption>Captura real da prévia 0.1 · dados de demonstração</figcaption>
        </figure>

        <div className="desk-screens">
          {SCREENS.map(screen => (
            <article className="desk-card" key={screen.step}>
              <p className="desk-card__step">{screen.step}</p>
              <h3>{screen.title}</h3>
              <p className="desk-card__lede">{screen.text}</p>
              <ul>
                {screen.items.map(item => (
                  <li key={item}>{item}</li>
                ))}
              </ul>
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
          A prévia roda com dados de demonstração: o cronograma da LC 214/2025 e as regras de
          crédito são reproduzidos no próprio app. A conexão com os motores oficiais é a próxima
          etapa. Requer Windows 10 ou 11, 64 bits.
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
