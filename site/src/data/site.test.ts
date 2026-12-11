import { describe, expect, it } from 'vitest';
import {
  COMPOSITION_ROWS,
  ENGINES,
  HORIZON,
  LINKS,
  TRANSPORTERS,
  decimals,
  money,
  percent
} from './site';

const plain = (value: string) => value.replace(/\s/g, ' ');

describe('dados da vitrine', () => {
  it('formata moeda e percentual em pt-BR', () => {
    expect(plain(money(976.15))).toBe('R$ 976,15');
    expect(decimals(2.3591, 4)).toBe('2,3591');
    expect(percent(0.155)).toBe('15,50%');
  });

  it('mantém os números do aceite de 2027 para R$ 1.000,00', () => {
    const nets = TRANSPORTERS.map(transporter => {
      const credit = Math.round(1000 * transporter.rate * 100) / 100;
      return 1000 - credit;
    });

    expect(nets).toEqual([845, 915, 976.15]);
    expect(TRANSPORTERS.filter(item => item.best)).toHaveLength(1);
    expect(TRANSPORTERS.at(-1)?.alert).toBe(true);
  });

  it('usa a mesma composição nos cartões e nos regimes', () => {
    expect(COMPOSITION_ROWS).toHaveLength(TRANSPORTERS.length);

    COMPOSITION_ROWS.forEach((row, index) => {
      const transporter = TRANSPORTERS[index];
      expect(row.icms + row.cbs + row.ibs).toBeCloseTo(transporter.rate, 6);
    });
  });

  it('mantém o horizonte coerente: líquido = preço − crédito', () => {
    for (const point of HORIZON) {
      expect(point.credit).toBeCloseTo(point.load, 6);
      expect(point.net).toBeCloseTo(1000 * (1 - point.load), 2);
    }
    expect(HORIZON.map(point => point.year)).toEqual([2026, 2027, 2029, 2033]);
  });

  it('mantém a atribuição dos motores com repositório oficial e versão', () => {
    expect(ENGINES).toHaveLength(2);
    expect(ENGINES.map(engine => engine.version)).toEqual(['1.7.2', '1.0.2']);
    expect(LINKS.engineRegular).toMatch(/^https:\/\/github\.com\/ReceitaFederal\//);
    expect(LINKS.engineSimples).toMatch(/^https:\/\/github\.com\/ReceitaFederal\//);
    expect(LINKS.transparency).toContain('TRANSPARENCY.md');
    expect(LINKS.notices).toContain('THIRD_PARTY_NOTICES.md');
  });
});
