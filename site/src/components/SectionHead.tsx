type Props = {
  index: string;
  title: string;
  lede?: string;
  note?: string;
  id?: string;
};

export default function SectionHead({ index, title, lede, note, id }: Props) {
  return (
    <header className="edi-head">
      <h2 className="edi-title" id={id}>
        <span className="edi-index" aria-hidden="true">
          {index}
        </span>
        <span>{title}</span>
      </h2>
      {note ? <p className="edi-note">{note}</p> : null}
      {lede ? <p className="edi-lede">{lede}</p> : null}
    </header>
  );
}
