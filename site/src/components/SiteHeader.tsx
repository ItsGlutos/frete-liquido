import { useEffect, useRef, useState } from 'react';
import DownloadButton from './DownloadButton';

const NAV = [
  { href: '#o-que-e', label: 'O que é' },
  { href: '#para-que-usar', label: 'Para que usar' },
  { href: '#mecanismo', label: 'Como funciona' },
  { href: '#prova', label: 'Prova' },
  { href: '#desktop', label: 'Desktop' },
  { href: '#contato', label: 'Contato' }
];

export default function SiteHeader() {
  const [open, setOpen] = useState(false);
  const buttonRef = useRef<HTMLButtonElement>(null);

  useEffect(() => {
    if (!open) return;

    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setOpen(false);
        buttonRef.current?.focus();
      }
    };

    document.addEventListener('keydown', onKeyDown);
    return () => document.removeEventListener('keydown', onKeyDown);
  }, [open]);

  const close = () => setOpen(false);

  return (
    <header className="site-head">
      <div className="shell site-head__inner">
        <a className="brand" href="#top" aria-label="Frete Líquido, início">
          <svg
            className="brand__mark"
            viewBox="0 0 32 32"
            width="22"
            height="22"
            aria-hidden="true"
          >
            <path
              d="M13 7H8v18h5M19 7h5v18h-5"
              fill="none"
              stroke="currentColor"
              strokeWidth="2.2"
              strokeLinecap="square"
            />
            <circle cx="16" cy="16" r="2.3" className="brand__mark-dot" />
          </svg>
          <span className="brand__name">
            Frete Líquido<span className="brand__dot">.</span>
          </span>
        </a>

        <nav className="site-head__nav" aria-label="Seções da página">
          {NAV.map(item => (
            <a key={item.href} href={item.href}>
              {item.label}
            </a>
          ))}
        </nav>

        <DownloadButton className="btn btn--primary site-head__cta" />

        <button
          className="site-head__menu"
          type="button"
          ref={buttonRef}
          aria-expanded={open}
          aria-controls="menu-principal"
          onClick={() => setOpen(value => !value)}
        >
          <span className="sr-only">{open ? 'Fechar menu' : 'Abrir menu'}</span>
          <svg viewBox="0 0 18 18" width="18" height="18" aria-hidden="true">
            {open ? (
              <path
                d="M3 3l12 12M15 3 3 15"
                fill="none"
                stroke="currentColor"
                strokeWidth="1.6"
                strokeLinecap="square"
              />
            ) : (
              <path
                d="M2 5h14M2 9h14M2 13h14"
                fill="none"
                stroke="currentColor"
                strokeWidth="1.6"
                strokeLinecap="square"
              />
            )}
          </svg>
        </button>
      </div>

      <nav
        id="menu-principal"
        className="site-head__drawer"
        aria-label="Menu principal"
        hidden={!open}
      >
        <div className="shell">
          {NAV.map(item => (
            <a key={item.href} className="site-head__drawer-link" href={item.href} onClick={close}>
              {item.label}
            </a>
          ))}
          <DownloadButton className="btn btn--primary site-head__drawer-cta" onClick={close} />
        </div>
      </nav>
    </header>
  );
}
