import Ledger from './Ledger';
import SectionHead from './SectionHead';

export default function Demo() {
  return (
    <section className="edi-section demo" id="demonstracao" aria-labelledby="demo-title">
      <div className="shell">
        <SectionHead
          index="04"
          id="demo-title"
          title="Troque a base. Veja o líquido."
          lede="O exemplo do aceite usa R$ 1.000,00, SP → BA, 2027. Digite outro valor: os três líquidos se movem juntos, como um registrador de tarifa."
          note="demonstração"
        />
      </div>
      <div className="shell">
        <Ledger />
      </div>
    </section>
  );
}
