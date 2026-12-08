import { useEffect, useRef } from 'react';
import DownloadButton from './DownloadButton';
import { useDownload } from '../lib/download-context';

export default function DownloadBand() {
  const { requestId } = useDownload();
  const noticeRef = useRef<HTMLParagraphElement>(null);

  useEffect(() => {
    if (!requestId) return;

    const target = document.getElementById('download');
    const reduce =
      typeof window !== 'undefined' &&
      (window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false);

    target?.scrollIntoView({ behavior: reduce ? 'auto' : 'smooth', block: 'start' });
    const timer = window.setTimeout(
      () => noticeRef.current?.focus({ preventScroll: true }),
      reduce ? 0 : 420
    );

    return () => window.clearTimeout(timer);
  }, [requestId]);

  return (
    <section className="download" id="download" aria-labelledby="download-title">
      <div className="shell download__grid">
        <div className="download__copy">
          <h2 id="download-title">
            O desktop está <br />a caminho.
          </h2>
          <p>
            O Frete Líquido desktop está em preparação para Windows x64. Enquanto o instalador não
            chega, rode a demonstração acima ou fale com o time para acompanhar a próxima versão.
          </p>
        </div>

        <div className="download__actions">
          <DownloadButton className="btn btn--primary btn--lg" />
          <a className="text-link" href="#contato">
            Falar com o time
            <span aria-hidden="true">→</span>
          </a>
          <p
            className={`download__notice${requestId ? ' is-visible' : ''}`}
            ref={noticeRef}
            role="status"
            aria-live="polite"
            tabIndex={-1}
          >
            {requestId ? (
              <>
                O download ainda não está disponível. O instalador para Windows x64 está em
                preparação; <a href="#contato">fale com o time para ser avisado</a>.
              </>
            ) : null}
          </p>
        </div>
      </div>
    </section>
  );
}
