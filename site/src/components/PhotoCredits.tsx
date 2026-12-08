import { PHOTO_CREDITS } from '../data/photos';

type Props = {
  className?: string;
};

export default function PhotoCredits({ className }: Props) {
  return (
    <p className={`photo-credit${className ? ` ${className}` : ''}`}>
      Fotografias royalty-free (
      <a href="https://unsplash.com/license" target="_blank" rel="noreferrer">
        Unsplash License
      </a>
      ):{' '}
      {PHOTO_CREDITS.map((photo, index) => (
        <span key={photo.author}>
          {index > 0 ? ', ' : ''}
          <a href={photo.profile} target="_blank" rel="noreferrer">
            {photo.author}
          </a>
        </span>
      ))}
      . Imagens ilustrativas, sem relação com clientes ou operações reais.
    </p>
  );
}
