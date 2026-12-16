import { LINKS } from '../data/site';

export default function ContactBand() {
  return (
    <section className="contact" id="contato" aria-labelledby="contato-title">
      <div className="shell contact__grid">
        <div>
          <h2 id="contato-title">
            Traga o seu frete. <br />A conta a gente confere.
          </h2>
        </div>
        <div className="contact__copy">
          <p>
            Se você paga frete e quer entender o que a reforma faz com o seu custo — ou quer rodar a
            calculadora com os seus números —, fale com o time.
          </p>
          <div className="contact__actions">
            <a
              className="btn btn--primary btn--lg"
              href={LINKS.linkedin}
              target="_blank"
              rel="noreferrer"
            >
              Falar com o time
              <svg viewBox="0 0 16 16" width="13" height="13" aria-hidden="true">
                <path
                  d="M3 13 13 3M6 3h7v7"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.7"
                  strokeLinecap="square"
                />
              </svg>
            </a>
            <a className="text-link" href={LINKS.repo} target="_blank" rel="noreferrer">
              Ver o repositório
              <span aria-hidden="true">↗</span>
            </a>
          </div>
          <p className="fine">
            Simulação, não apuração fiscal. Os números do exemplo são do aceite do projeto, com
            CBS/IBS apurados pelos motores publicados pela Receita (MIT).{' '}
            <a className="inline-link" href="#transparencia">
              Origem e licenças
            </a>
            .
          </p>
        </div>
      </div>
    </section>
  );
}
