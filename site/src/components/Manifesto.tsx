import SectionHead from './SectionHead';
import ScrollFill from './ScrollFill';
import { PHOTOS } from '../data/photos';

const TEXT =
  'O Frete Líquido é um simulador para quem paga o frete. Ele parte do valor que você já conhece, identifica o regime do transportador e usa o destaque de CBS/IBS do CT-e para calcular o crédito que a sua empresa realmente aproveita. O que sobra é o custo líquido — o número que decide a contratação, a renegociação e o caixa.';

export default function Manifesto() {
  return (
    <section className="edi-section manifesto" id="o-que-e" aria-labelledby="manifesto-title">
      <div className="shell manifesto__grid">
        <div className="manifesto__copy">
          <SectionHead
            index="01"
            id="manifesto-title"
            title="O preço nominal não é o custo."
            note="ideia"
          />
          <ScrollFill className="manifesto__text" text={TEXT} />
          <p className="manifesto__note">
            A conta é sempre do pagador: o crédito que volta, o líquido que fica e a memória do
            cálculo.
          </p>
        </div>

        <figure className="edi-photo manifesto__figure">
          <img
            src={PHOTOS.warehouse.src}
            srcSet={PHOTOS.warehouse.srcSet}
            sizes={PHOTOS.warehouse.sizes}
            alt={PHOTOS.warehouse.alt}
            width="1280"
            height="853"
            loading="lazy"
            decoding="async"
          />
          <figcaption>
            <span>{PHOTOS.warehouse.tag}</span>
            <span>Foto: {PHOTOS.warehouse.author} / Unsplash</span>
          </figcaption>
        </figure>
      </div>
    </section>
  );
}
