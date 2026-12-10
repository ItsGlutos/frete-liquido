type BrandMarkProps = {
  className?: string;
};

export default function BrandMark({ className }: BrandMarkProps) {
  return (
    <svg
      className={`brand__mark${className ? ` ${className}` : ''}`}
      viewBox="0 0 512 512"
      width="30"
      height="30"
      aria-hidden="true"
      focusable="false"
    >
      <rect className="brand__mark-bg" width="512" height="512" />

      <path className="brand__mark-ink" d="M 92 165 H 42 V 353 H 92 V 329 H 68 V 189 H 92 Z" />

      <path
        className="brand__mark-flame"
        d="M 212 97 C 238 147, 284 223, 284 281 A 72 72 0 0 1 140 281 C 140 223, 186 147, 212 97 Z"
      />

      <path className="brand__mark-ink" d="M 332 165 H 382 V 353 H 332 V 329 H 356 V 189 H 332 Z" />

      <path
        className="brand__mark-line"
        d="M 382 201 H 422 L 434 261 H 460 V 344 H 440"
        fill="none"
        stroke="currentColor"
        strokeWidth="18"
        strokeLinecap="square"
        strokeLinejoin="miter"
      />

      <path
        className="brand__mark-line"
        d="M 52 377 A 28 28 0 0 0 108 377"
        fill="none"
        stroke="currentColor"
        strokeWidth="20"
        strokeLinecap="butt"
      />

      <path
        className="brand__mark-line"
        d="M 316 377 A 28 28 0 0 0 372 377"
        fill="none"
        stroke="currentColor"
        strokeWidth="20"
        strokeLinecap="butt"
      />
    </svg>
  );
}
