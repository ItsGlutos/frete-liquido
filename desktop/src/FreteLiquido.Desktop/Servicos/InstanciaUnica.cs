namespace FreteLiquido.Desktop.Servicos;

/// <summary>
/// Uma instância por sessão do Windows. A primeira cria o mutex e o evento de
/// ativação; as seguintes apenas sinalizam o evento e encerram. O evento é
/// criado antes da janela para que um segundo clique não se perca enquanto os
/// motores ainda estão subindo.
/// </summary>
public sealed class InstanciaUnica : IDisposable
{
    private const string Prefixo = "Local\\FreteLiquido.Desktop.";

    private readonly string _nomeEvento;
    private readonly Mutex? _mutex;
    private readonly EventWaitHandle? _evento;
    private readonly bool _possuiMutex;

    private CancellationTokenSource? _cancelamento;
    private Task? _escuta;
    private Action? _aoAtivar;
    private bool _descartado;

    public InstanciaUnica(string? identificador = null)
    {
        var sufixo = string.IsNullOrWhiteSpace(identificador)
            ? "SingleInstance"
            : "SingleInstance." + identificador.Trim();
        _nomeEvento = Prefixo + sufixo + ".Activate";

        try
        {
            _mutex = new Mutex(initiallyOwned: true, Prefixo + sufixo, out var criado);
            EhPrincipal = criado;
            _possuiMutex = criado;
            if (!criado)
            {
                _mutex.Dispose();
                _mutex = null;
            }
        }
        catch (AbandonedMutexException)
        {
            // O processo anterior caiu sem liberar o mutex: esta é a nova principal.
            EhPrincipal = true;
            _possuiMutex = true;
        }
        catch
        {
            // Sem objetos nomeados, o app ainda abre; apenas perde a proteção
            // contra duas instâncias nesta sessão.
            EhPrincipal = true;
            _possuiMutex = false;
        }

        if (!EhPrincipal)
        {
            return;
        }

        try
        {
            _evento = new EventWaitHandle(false, EventResetMode.AutoReset, _nomeEvento, out _);
        }
        catch
        {
            _evento = null;
        }
    }

    public bool EhPrincipal { get; }

    /// <summary>Avisa a instância principal e retorna false se ela não estiver escutando.</summary>
    public bool SinalizarExistente()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        for (var tentativa = 0; tentativa < 30; tentativa++)
        {
            try
            {
                using var evento = EventWaitHandle.OpenExisting(_nomeEvento);
                evento.Set();
                return true;
            }
            catch (WaitHandleCannotBeOpenedException)
            {
                Thread.Sleep(100);
            }
            catch
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// Começa a escutar o pedido de ativação. O callback é chamado em uma thread
    /// de fundo; a camada de interface é quem deve postar no Dispatcher.
    /// </summary>
    public void IniciarEscuta(Action aoAtivar)
    {
        if (!EhPrincipal || _descartado || _evento is null || _escuta is not null)
        {
            return;
        }

        _aoAtivar = aoAtivar;
        _cancelamento = new CancellationTokenSource();
        var token = _cancelamento.Token;
        _escuta = Task.Run(() =>
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (_evento.WaitOne(250))
                    {
                        _aoAtivar?.Invoke();
                    }
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
                catch
                {
                    // Um sinal com problema não pode derrubar o aplicativo.
                }
            }
        });
    }

    public void Dispose()
    {
        if (_descartado)
        {
            return;
        }

        _descartado = true;
        try
        {
            _cancelamento?.Cancel();
            _evento?.Set();
            _escuta?.Wait(1000);
        }
        catch
        {
            // Encerramento não deve mascarar o fechamento do app.
        }

        _cancelamento?.Dispose();
        _evento?.Dispose();

        if (_possuiMutex)
        {
            try
            {
                _mutex?.ReleaseMutex();
            }
            catch
            {
                // O mutex pode ter sido abandonado; o Windows já o libera.
            }
        }

        _mutex?.Dispose();
    }
}
