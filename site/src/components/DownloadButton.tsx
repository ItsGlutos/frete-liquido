import type { MouseEventHandler } from 'react';
import { useDownload } from '../lib/download-context';

type Props = {
  className?: string;
  label?: string;
  onClick?: MouseEventHandler<HTMLButtonElement>;
};

export default function DownloadButton({
  className = 'btn btn--primary',
  label = 'Download em breve',
  onClick
}: Props) {
  const { requestDownload } = useDownload();

  return (
    <button
      className={className}
      type="button"
      onClick={event => {
        onClick?.(event);
        requestDownload();
      }}
    >
      {label}
      <svg viewBox="0 0 16 16" width="13" height="13" aria-hidden="true">
        <path
          d="M8 2.5v9m0 0 3.5-3.5M8 11.5 4.5 8M2.5 14h11"
          fill="none"
          stroke="currentColor"
          strokeWidth="1.6"
          strokeLinecap="square"
        />
      </svg>
    </button>
  );
}
