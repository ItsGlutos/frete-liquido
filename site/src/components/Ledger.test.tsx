import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import Ledger from './Ledger';
import { parseDraft } from '../lib/money-input';

const plain = (value: string | null) => (value ?? '').replace(/\s/g, ' ');

describe('parseDraft', () => {
  it('interpreta vírgula e ponto como separador decimal', () => {
    expect(parseDraft('1.000,50')).toBe(1000.5);
    expect(parseDraft('1000,50')).toBe(1000.5);
    expect(parseDraft('1000.50')).toBe(1000.5);
    expect(parseDraft('1,000.50')).toBe(1000.5);
  });

  it('interpreta o ponto de milhar sozinho', () => {
    expect(parseDraft('1.000')).toBe(1000);
    expect(parseDraft('10.000')).toBe(10000);
    expect(parseDraft('1.000.000')).toBe(1000000);
  });

  it('recusa entrada vazia, inválida ou ambígua', () => {
    expect(parseDraft('')).toBeNaN();
    expect(parseDraft('abc')).toBeNaN();
    expect(parseDraft('1.000.50')).toBeNaN();
  });
});

describe('Ledger', () => {
  it('mostra as três transportadoras do aceite', () => {
    render(<Ledger />);

    expect(screen.getByText('Serra Azul Logística')).toBeInTheDocument();
    expect(screen.getByText('Via Brasil Transportes')).toBeInTheDocument();
    expect(screen.getByText('Rota Sul Logística')).toBeInTheDocument();
    expect(screen.getByText(/\[ menor líquido \]/)).toBeInTheDocument();
  });

  it('recalcula o crédito ao trocar a base do frete', async () => {
    const user = userEvent.setup();
    render(<Ledger />);

    expect(plain(screen.getByText('R$ 155,00').textContent)).toBe('R$ 155,00');
    expect(plain(screen.getByText('R$ 23,85').textContent)).toBe('R$ 23,85');

    await user.click(screen.getByRole('button', { name: /base de R\$\s10\.000,00/ }));

    expect(plain(screen.getByText('R$ 1.550,00').textContent)).toBe('R$ 1.550,00');
    expect(plain(screen.getByText('R$ 238,51').textContent)).toBe('R$ 238,51');
  });

  it(
    'aceita ponto decimal sem multiplicar a base',
    async () => {
      const user = userEvent.setup();
      render(<Ledger />);

      const input = screen.getByLabelText(/Base do frete/i);
      await user.clear(input);
      await user.type(input, '1000.50');
      await user.tab();

      expect(plain(screen.getByText('R$ 845,42').textContent)).toBe('R$ 845,42');
    },
    15000
  );

  it(
    'sinaliza formato inválido e mantém a base anterior',
    async () => {
      const user = userEvent.setup();
      render(<Ledger />);

      const input = screen.getByLabelText(/Base do frete/i);
      await user.clear(input);
      await user.type(input, '1.000.50');
      await user.tab();

      expect(input).toHaveAttribute('aria-invalid', 'true');
      expect(screen.getByText(/Formato não reconhecido/)).toBeInTheDocument();
      expect(plain(screen.getByText('R$ 845,00').textContent)).toBe('R$ 845,00');
    },
    15000
  );

  it(
    'limpa o erro ao escolher um preset',
    async () => {
      const user = userEvent.setup();
      render(<Ledger />);

      const input = screen.getByLabelText(/Base do frete/i);
      await user.clear(input);
      await user.type(input, '1.000.50');
      await user.tab();

      expect(input).toHaveAttribute('aria-invalid', 'true');

      await user.click(screen.getByRole('button', { name: /base de R\$\s66\.500,00/ }));

      expect(input).toHaveAttribute('aria-invalid', 'false');
      expect(input).toHaveValue('66.500,00');
      expect(screen.queryByText(/Formato não reconhecido/)).not.toBeInTheDocument();
    },
    20000
  );

  it('anuncia o novo intervalo ao confirmar a base', async () => {
    const user = userEvent.setup();
    render(<Ledger />);

    await user.click(screen.getByRole('button', { name: /base de R\$\s10\.000,00/ }));

    const status = screen.getByText(/Base de R\$\s10\.000,00/);
    expect(status).toHaveTextContent(/Custo líquido entre R\$\s8\.450,00 e R\$\s9\.761,49/);
  });
});
