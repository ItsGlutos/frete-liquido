import DownloadButton from './DownloadButton';
import PhotoCredits from './PhotoCredits';
import { PHOTOS } from '../data/photos';
import { TRANSPORTERS, money } from '../data/site';

const TAPE = TRANSPORTERS.map(transporter => ({
  regime: transporter.regime.replace(' · PGDAS', ''),
  credit: money(1000 * transporter.rate),
  rate: transporter.rateLabel,
  net: money(1000 - 1000 * transporter.rate)
}));

export default function EditorialHero() {
  return (
    <section className="edi-hero" id="top">
      <div className="shell">
        <h1 className="edi-hero__title">
          O frete mais barato pode custar mais<span className="edi-hero__dot">.</span>
        </h1>

        <div className="edi-hero__intro">
          <p className="edi-hero__lede">
            O Frete Líquido apura o crédito de CBS/IBS de cada CT-e nos dois{' '}
            <a className="inline-link" href="#transparencia">
              motores publicados pela Receita Federal
            </a>{' '}
            e revela o custo que sobra para quem paga o frete — regime por regime, ano a ano.
          </p>

          <div className="edi-hero__actions">
            <div className="edi-hero__buttons">
              <DownloadButton className="btn btn--primary btn--lg" />
              <a className="btn btn--ghost btn--lg" href="#contato">
                Falar com o time
              </a>
            </div>
            <p className="edi-hero__fine">
              Desktop Windows x64 · disponível em breve
              <br />
              Simulação, não apuração fiscal.
            </p>
          </div>
        </div>

        <div className="edi-hero__media">
          <figure className="edi-photo edi-photo--wide">
            <img
              src={PHOTOS.containers.src}
              srcSet={PHOTOS.containers.srcSet}
              sizes={PHOTOS.containers.sizes}
              alt={PHOTOS.containers.alt}
              width="1280"
              height="853"
              fetchPriority="high"
              decoding="async"
            />
            <figcaption>
              <span>{PHOTOS.containers.tag}</span>
              <span>Foto: {PHOTOS.containers.author} / Unsplash</span>
            </figcaption>
          </figure>

          <figure className="edi-photo edi-photo--portrait">
            <img
              src={PHOTOS.dashboard.src}
              srcSet={PHOTOS.dashboard.srcSet}
              sizes={PHOTOS.dashboard.sizes}
              alt={PHOTOS.dashboard.alt}
              width="1280"
              height="853"
              loading="lazy"
              decoding="async"
            />
            <figcaption>
              <span>{PHOTOS.dashboard.tag}</span>
              <span>Foto: {PHOTOS.dashboard.author} / Unsplash</span>
            </figcaption>
          </figure>

          <div className="edi-tape" role="group" aria-labelledby="tape-title">
            <p className="edi-tape__label" id="tape-title">
              Exemplo · 2027 · R$ 1.000,00
            </p>
            <table className="edi-tape__table">
              <caption className="sr-only">
                Crédito de CBS/IBS e custo líquido por regime em 2027 para um frete de R$ 1.000,00.
              </caption>
              <thead>
                <tr>
                  <th scope="col">Regime</th>
                  <th scope="col">Crédito</th>
                  <th scope="col">Líquido</th>
                </tr>
              </thead>
              <tbody>
                {TAPE.map(row => (
                  <tr key={row.regime}>
                    <th scope="row">{row.regime}</th>
                    <td>
                      {row.credit}
                      <span>{row.rate}</span>
                    </td>
                    <td>{row.net}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            <p className="edi-tape__note">
              SP → BA · Exemplo do aceite do projeto. CBS/IBS apurados pelos{' '}
              <a className="inline-link" href="#transparencia">
                motores publicados pela Receita
              </a>{' '}
              (MIT).
            </p>
          </div>
        </div>

        <PhotoCredits className="edi-hero__credit" />
      </div>
    </section>
  );
}
