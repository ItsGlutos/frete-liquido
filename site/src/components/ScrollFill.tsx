import { useEffect, useMemo, useRef, useState } from 'react';
import { useReducedMotion } from '../lib/useInView';

type Props = {
  text: string;
  className?: string;
};

/** Preenche o texto palavra a palavra conforme a rolagem; o conteúdo nunca perde contraste AA. */
export default function ScrollFill({ text, className }: Props) {
  const ref = useRef<HTMLParagraphElement>(null);
  const reduced = useReducedMotion();
  const words = useMemo(() => text.split(' '), [text]);
  const [readCount, setReadCount] = useState(0);

  useEffect(() => {
    if (reduced) return;
    const node = ref.current;
    if (!node) return;

    let frame = 0;
    const update = () => {
      const rect = node.getBoundingClientRect();
      const viewport = window.innerHeight;
      const start = viewport * 0.86;
      const end = viewport * 0.18;
      const progress = Math.min(
        1,
        Math.max(0, (start - rect.top) / Math.max(1, start - end + rect.height * 0.45))
      );
      setReadCount(Math.round(progress * words.length));
    };

    const schedule = () => {
      cancelAnimationFrame(frame);
      frame = requestAnimationFrame(update);
    };

    schedule();
    window.addEventListener('scroll', schedule, { passive: true });
    window.addEventListener('resize', schedule);
    return () => {
      cancelAnimationFrame(frame);
      window.removeEventListener('scroll', schedule);
      window.removeEventListener('resize', schedule);
    };
  }, [reduced, words.length]);

  return (
    <p ref={ref} className={`scroll-fill${className ? ` ${className}` : ''}`}>
      {words.map((word, index) => (
        <span
          key={`${word}-${index}`}
          className={reduced || index < readCount ? 'is-read' : undefined}
        >
          {word}
          {index < words.length - 1 ? ' ' : ''}
        </span>
      ))}
    </p>
  );
}
