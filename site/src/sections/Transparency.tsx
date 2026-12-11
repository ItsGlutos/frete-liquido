import SectionHead from '../components/SectionHead';
import { ENGINES, LINKS } from '../data/site';

export default function Transparency() {
  return (
    <section
      className="edi-section transp-section"
      id="transparencia"
      aria-labelledby="transparencia-title"
    >
      <div className="shell">
        <SectionHead
          index="07"
          id="transparencia-title"
          title="A conta vem de fora. A origem fica à vista."
          lede="CBS/IBS são apurados por dois motores publicados pela Receita Federal do Brasil, sob licença MIT. O Frete Líquido não recria alíquotas e não é um produto da Receita."
          note="motores MIT · produto independente"
        />

        <div className="transp">
          <div className="transp__engines">
            {ENGINES.map(engine => (
              <article className="transp__engine" key={engine.id}>
                <p className="transp__meta">MIT · versão incorporada {engine.version}</p>
                <h3>{engine.name}</h3>
                <p>{engine.role}</p>
                <div className="transp__links">
                  <a className="text-link" href={engine.href} target="_blank" rel="noreferrer">
                    Repositório oficial <span aria-hidden="true">↗</span>
                  </a>
                  <a
                    className="text-link"
                    href={engine.licenseHref}
                    target="_blank"
                    rel="noreferrer"
                  >
                    Licença MIT <span aria-hidden="true">↗</span>
                  </a>
                </div>
              </article>
            ))}
          </div>

          <div className="transp__note">
            <p>
              O <strong>Frete Líquido</strong> é um produto independente. Não é afiliado, mantido,
              patrocinado ou endossado pela Receita Federal do Brasil ou pelo SERPRO. A menção aos
              motores é nominativa e serve para identificar a origem técnica do cálculo.
            </p>
            <p>
              A licença proprietária do produto não altera os direitos da MIT sobre o código
              herdado. Os avisos completos acompanham o software, inclusive os binários.
            </p>
            <p className="transp__docs">
              <a className="text-link" href={LINKS.transparency} target="_blank" rel="noreferrer">
                Transparência e origem <span aria-hidden="true">↗</span>
              </a>
              <a className="text-link" href={LINKS.notices} target="_blank" rel="noreferrer">
                Avisos de terceiros <span aria-hidden="true">↗</span>
              </a>
              <a className="text-link" href={LINKS.license} target="_blank" rel="noreferrer">
                Licença do produto <span aria-hidden="true">↗</span>
              </a>
            </p>
          </div>
        </div>
      </div>
    </section>
  );
}
