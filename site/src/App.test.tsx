import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import App from './App';

describe('página editorial', () => {
  it('apresenta a ideia, o download reservado e os créditos das fotos', () => {
    render(<App />);

    expect(
      screen.getByRole('heading', { level: 1, name: /O frete mais barato pode custar mais/ })
    ).toBeInTheDocument();
    expect(screen.getAllByRole('button', { name: /Download em breve/ }).length).toBeGreaterThan(0);
    expect(screen.getAllByText(/Fotografias royalty-free/i).length).toBeGreaterThan(0);
    expect(
      screen.getByRole('heading', { name: /Para que, como e quando usar/ })
    ).toBeInTheDocument();
    expect(
      screen.getByRole('heading', { name: /O desktop inteiro, tela por tela/ })
    ).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: /Cada centavo com origem/ })).toBeInTheDocument();
  });

  it('expõe a origem e a licença dos motores na seção de transparência', () => {
    render(<App />);

    expect(
      screen.getByRole('heading', { name: /A conta vem de fora\. A origem fica à vista\./ })
    ).toBeInTheDocument();
    const repoLinks = screen.getAllByRole('link', { name: /Repositório oficial/i });
    expect(repoLinks.map(link => link.getAttribute('href'))).toEqual([
      'https://github.com/ReceitaFederal/calculadora-rtc-regime-regular',
      'https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional'
    ]);
    expect(screen.getAllByText(/sem vínculo ou endosso/i).length).toBeGreaterThan(0);
  });

  it('torna os blocos de contrato regiões roláveis pelo teclado', () => {
    render(<App />);

    const request = screen.getByRole('region', { name: 'Requisição' });
    const response = screen.getByRole('region', { name: 'Resposta · recorte' });
    expect(request.tagName).toBe('PRE');
    expect(request).toHaveAttribute('tabindex', '0');
    expect(response.tagName).toBe('PRE');
    expect(response).toHaveAttribute('tabindex', '0');
  });

  it('explica o aviso de download em vez de entregar um botão morto', async () => {
    const user = userEvent.setup();
    render(<App />);

    const buttons = screen.getAllByRole('button', { name: /Download em breve/ });
    await user.click(buttons[buttons.length - 1]);

    const status = await screen.findByRole('status');
    expect(status).toHaveTextContent(/ainda não está disponível/i);
    expect(status).toHaveTextContent(/fale com o time para ser avisado/i);
  });

  it('abre o menu móvel com os links e o download', async () => {
    const user = userEvent.setup();
    render(<App />);

    const menuButton = screen.getByRole('button', { name: 'Abrir menu' });
    await user.click(menuButton);

    expect(menuButton).toHaveAttribute('aria-expanded', 'true');
    const drawer = document.getElementById('menu-principal');
    expect(drawer).not.toBeNull();
    expect(within(drawer!).getByRole('link', { name: 'O que é' })).toHaveAttribute(
      'href',
      '#o-que-e'
    );
    expect(within(drawer!).getByRole('button', { name: /Download em breve/ })).toBeInTheDocument();
  });
});
