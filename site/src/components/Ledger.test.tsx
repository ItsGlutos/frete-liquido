import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import Ledger from './Ledger';

const plain = (value: string | null) => (value ?? '').replace(/\s/g, ' ');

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
});
