import BrandMark from './BrandMark';
import PhotoCredits from './PhotoCredits';
import { LINKS } from '../data/site';

const SITE_LINKS = [
  { href: '#o-que-e', label: 'O que é' },
  { href: '#para-que-usar', label: 'Para que usar' },
  { href: '#mecanismo', label: 'Como funciona' },
  { href: '#prova', label: 'Prova' },
  { href: '#transparencia', label: 'Transparência' },
  { href: '#download', label: 'Download' },
  { href: '#contato', label: 'Contato' }
];

export default function SiteFooter() {
  return (
    <footer className="site-foot">
      <div className="shell">
        <div className="site-foot__grid">
          <div className="site-foot__brand">
            <div className="site-foot__lockup">
              <BrandMark className="site-foot__mark" />
              <p className="site-foot__name">
                Frete Líquido<span className="brand__dot">.</span>
              </p>
            </div>
            <p className="site-foot__desc">
              O custo do frete depois do crédito de CBS/IBS. CBS/IBS apurados pelos{' '}
              <a href={LINKS.engineRegular} target="_blank" rel="noreferrer">
                motores publicados pela Receita Federal
              </a>{' '}
              (MIT). Produto independente, sem vínculo ou endosso da Receita.
            </p>
            <a className="site-foot__contact" href="#contato">
              Falar com o time <span aria-hidden="true">→</span>
            </a>
          </div>

          <nav className="site-foot__col" aria-label="Seções do site">
            <p className="site-foot__title">Navegar</p>
            {SITE_LINKS.map(item => (
              <a key={item.href} href={item.href}>
                {item.label}
              </a>
            ))}
          </nav>

          <nav className="site-foot__col" aria-label="Projeto e motores">
            <p className="site-foot__title">Projeto</p>
            <a href={LINKS.repo} target="_blank" rel="noreferrer">
              Repositório <span aria-hidden="true">↗</span>
            </a>
            <a href={LINKS.docs} target="_blank" rel="noreferrer">
              Documentação <span aria-hidden="true">↗</span>
            </a>
            <a href={LINKS.engineRegular} target="_blank" rel="noreferrer">
              Motor regular <span aria-hidden="true">↗</span>
            </a>
            <a href={LINKS.engineSimples} target="_blank" rel="noreferrer">
              Motor do Simples <span aria-hidden="true">↗</span>
            </a>
            <a href={LINKS.transparency} target="_blank" rel="noreferrer">
              Transparência e origem <span aria-hidden="true">↗</span>
            </a>
            <a href={LINKS.license} target="_blank" rel="noreferrer">
              Licença proprietária <span aria-hidden="true">↗</span>
            </a>
          </nav>
        </div>

        <div className="site-foot__credits">
          <PhotoCredits />
        </div>

        <div className="site-foot__base">
          <span>© 2026 Frete Líquido</span>
          <span>Simulação, não apuração fiscal.</span>
          <span>Imagens royalty-free · Unsplash</span>
        </div>
      </div>
    </footer>
  );
}
