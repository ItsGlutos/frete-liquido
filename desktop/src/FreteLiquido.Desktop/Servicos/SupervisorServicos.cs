using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FreteLiquido.Desktop.Api;

namespace FreteLiquido.Desktop.Servicos;

public sealed class SupervisorException : Exception
{
    public SupervisorException(string mensagem) : base(mensagem) { }
}

/// <summary>Serviços prontos para uso; descarta e encerra o que o app iniciou.</summary>
public sealed class ServicosProntos : IDisposable
{
    public string UrlApi { get; init; } = string.Empty;
    public int Porta { get; init; }
    public int PortaMotor { get; init; }
    public int PortaSimples { get; init; }
    public string? VersaoMotor { get; init; }
    public string? BaseDados { get; init; }
    public string? VersaoSimples { get; init; }
    public bool Reutilizou { get; init; }
    internal ColetorProcessos Coletor { get; init; } = new();

    public void Dispose() => Coletor.Encerrar();
}

/// <summary>
/// Sobe (ou reaproveita) o BFF Node e os dois motores Java e só devolve quando
/// a interface responde saudável. Portas livres, logs e Job Object de limpeza.
/// </summary>
public static class SupervisorServicos
{
    private static readonly TimeSpan EsperaMotor = TimeSpan.FromSeconds(150);
    private static readonly TimeSpan EsperaApp = TimeSpan.FromSeconds(90);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
    };

    public static async Task<ServicosProntos> PrepararAsync(
        Argumentos argumentos,
        IProgress<string>? progresso,
        CancellationToken cancelamento)
    {
        var raiz = LocalizadorRaiz.Encontrar();
        var coletor = new ColetorProcessos();
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        try
        {
            progresso?.Report("Conferindo os serviços…");

            var porta = argumentos.Porta;
            if (PortaAberta(porta))
            {
                if (AppSaudavel(porta, http))
                {
                    return await MontarAsync(porta, argumentos.Motor, argumentos.MotorSimples, http, coletor, true, cancelamento);
                }

                porta = PortaLivre(porta + 1);
            }

            if (argumentos.SemServicos)
            {
                throw new SupervisorException(
                    $"A interface não está no ar em 127.0.0.1:{argumentos.Porta}. " +
                    "Inicie os serviços ou remova --sem-servicos.");
            }

            var caminhos = Caminhos.Descobrir(raiz);

            var motor = argumentos.Motor;
            var iniciarMotor = true;
            if (PortaAberta(motor))
            {
                if (MotorRegularSaudavel(motor, http))
                {
                    iniciarMotor = false;
                }
                else
                {
                    motor = PortaLivre(motor + 1);
                }
            }

            var simples = argumentos.MotorSimples;
            var iniciarSimples = true;
            if (PortaAberta(simples))
            {
                if (MotorSimplesSaudavel(simples, http))
                {
                    iniciarSimples = false;
                }
                else
                {
                    simples = PortaLivre(simples + 1);
                }
            }

            var gerenciaMotor = PortaLivre(19101);
            var gerenciaSimples = PortaLivre(gerenciaMotor + 1);

            if (iniciarMotor)
            {
                progresso?.Report("Iniciando o motor do regime regular…");
                IniciarMotor(caminhos, motor, gerenciaMotor, caminhos.JarRegular, "motor-regular.log", coletor);
            }
            else
            {
                progresso?.Report("Motor regular já estava no ar.");
            }

            if (iniciarSimples)
            {
                progresso?.Report("Iniciando o motor do Simples Nacional…");
                IniciarMotor(caminhos, simples, gerenciaSimples, caminhos.JarSimples, "motor-simples.log", coletor);
            }
            else
            {
                progresso?.Report("Motor do Simples já estava no ar.");
            }

            if (iniciarMotor)
            {
                await AguardarAsync(
                    "Aguardando o motor regular",
                    () => MotorRegularSaudavel(motor, http),
                    EsperaMotor,
                    progresso,
                    cancelamento);
            }

            if (iniciarSimples)
            {
                await AguardarAsync(
                    "Aguardando o motor do Simples",
                    () => MotorSimplesSaudavel(simples, http),
                    EsperaMotor,
                    progresso,
                    cancelamento);
            }

            progresso?.Report("Abrindo a interface…");
            IniciarNode(caminhos, porta, motor, simples, coletor);
            await AguardarAsync(
                "Aguardando a interface",
                () => AppSaudavel(porta, http),
                EsperaApp,
                progresso,
                cancelamento);

            return await MontarAsync(porta, motor, simples, http, coletor, false, cancelamento);
        }
        catch
        {
            coletor.Encerrar();
            throw;
        }
    }

    private static async Task<ServicosProntos> MontarAsync(
        int porta,
        int motor,
        int simples,
        HttpClient http,
        ColetorProcessos coletor,
        bool reutilizou,
        CancellationToken cancelamento)
    {
        var saude = await LerSaudeAsync(porta, http, cancelamento);
        if (saude is null || !saude.Ok || saude.MotorSimples?.Online != true)
        {
            throw new SupervisorException("A interface respondeu, mas os motores não estão prontos.");
        }

        return new ServicosProntos
        {
            UrlApi = $"http://127.0.0.1:{porta}",
            Porta = porta,
            PortaMotor = motor,
            PortaSimples = simples,
            VersaoMotor = saude.Motor?.Versao,
            BaseDados = saude.Motor?.BaseDados,
            VersaoSimples = saude.MotorSimples?.Versao,
            Reutilizou = reutilizou,
            Coletor = coletor,
        };
    }

    private static async Task<SaudeResposta?> LerSaudeAsync(int porta, HttpClient http, CancellationToken cancelamento)
    {
        try
        {
            var texto = await http.GetStringAsync($"http://127.0.0.1:{porta}/api/saude", cancelamento);
            return JsonSerializer.Deserialize<SaudeResposta>(texto, Json);
        }
        catch
        {
            return null;
        }
    }

    private static void IniciarMotor(
        Caminhos caminhos,
        int porta,
        int gerencia,
        string jar,
        string arquivoLog,
        ColetorProcessos coletor)
    {
        var ambiente = new Dictionary<string, string>
        {
            ["SERVER_PORT"] = porta.ToString(),
            ["SERVER_ADDRESS"] = "127.0.0.1",
            ["MANAGEMENT_SERVER_PORT"] = gerencia.ToString(),
            ["MANAGEMENT_SERVER_ADDRESS"] = "127.0.0.1",
        };

        Iniciar(
            caminhos.Java,
            $"-Xms64m -Xmx512m -Dspring.profiles.active=offline -jar \"{jar}\"",
            caminhos.Raiz,
            ambiente,
            Path.Combine(caminhos.Raiz, "logs", arquivoLog),
            coletor);
    }

    private static void IniciarNode(
        Caminhos caminhos,
        int porta,
        int motor,
        int simples,
        ColetorProcessos coletor)
    {
        var ambiente = new Dictionary<string, string>
        {
            ["PORT"] = porta.ToString(),
            ["HOST"] = "127.0.0.1",
            ["MOTOR_URL"] = $"http://127.0.0.1:{motor}",
            ["MOTOR_SIMPLES_URL"] = $"http://127.0.0.1:{simples}",
            ["NODE_OPTIONS"] = string.Empty,
        };

        Iniciar(
            caminhos.Node,
            $"\"{caminhos.ServerJs}\"",
            caminhos.Raiz,
            ambiente,
            Path.Combine(caminhos.Raiz, "logs", "app.log"),
            coletor);
    }

    private static Process Iniciar(
        string arquivo,
        string argumentos,
        string diretorio,
        IReadOnlyDictionary<string, string> ambiente,
        string caminhoLog,
        ColetorProcessos coletor)
    {
        var informacao = new ProcessStartInfo
        {
            FileName = arquivo,
            Arguments = argumentos,
            WorkingDirectory = diretorio,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        foreach (var par in ambiente)
        {
            informacao.Environment[par.Key] = par.Value;
        }

        var log = ColetorProcessos.AbrirLog(caminhoLog);
        var processo = new Process { StartInfo = informacao };
        processo.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                lock (log) { log.WriteLine(e.Data); }
            }
        };
        processo.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                lock (log) { log.WriteLine(e.Data); }
            }
        };

        try
        {
            processo.Start();
            processo.BeginOutputReadLine();
            processo.BeginErrorReadLine();
        }
        catch (Exception ex)
        {
            log.Dispose();
            throw new SupervisorException($"Não foi possível iniciar {Path.GetFileName(arquivo)}: {ex.Message}");
        }

        coletor.Adicionar(processo, log);
        return processo;
    }

    private static async Task AguardarAsync(
        string etapa,
        Func<bool> pronto,
        TimeSpan limite,
        IProgress<string>? progresso,
        CancellationToken cancelamento)
    {
        var relogio = Stopwatch.StartNew();
        var ultimoSegundo = -1;

        while (relogio.Elapsed < limite)
        {
            cancelamento.ThrowIfCancellationRequested();
            if (pronto())
            {
                return;
            }

            var segundo = (int)relogio.Elapsed.TotalSeconds;
            if (segundo != ultimoSegundo)
            {
                progresso?.Report($"{etapa}… {segundo}s");
                ultimoSegundo = segundo;
            }

            await Task.Delay(400, cancelamento);
        }

        throw new SupervisorException($"{etapa} não respondeu em {limite.TotalSeconds:0}s. Veja a pasta logs.");
    }

    internal static bool AppSaudavel(int porta, HttpClient http)
    {
        try
        {
            var texto = http.GetStringAsync($"http://127.0.0.1:{porta}/api/saude").GetAwaiter().GetResult();
            return texto.Replace(" ", string.Empty).Contains("\"ok\":true", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }

    private static bool MotorRegularSaudavel(int porta, HttpClient http) =>
        RespondeOk(http, $"http://127.0.0.1:{porta}/api/calculadora/frete/parametros");

    private static bool MotorSimplesSaudavel(int porta, HttpClient http) =>
        RespondeOk(http, $"http://127.0.0.1:{porta}/api/versao");

    private static bool RespondeOk(HttpClient http, string url)
    {
        try
        {
            using var resposta = http.GetAsync(url).GetAwaiter().GetResult();
            return resposta.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    internal static bool PortaAberta(int porta)
    {
        var cliente = new TcpClient();
        try
        {
            var conexao = cliente.BeginConnect("127.0.0.1", porta, null, null);
            var abriu = conexao.AsyncWaitHandle.WaitOne(250);
            if (abriu)
            {
                cliente.EndConnect(conexao);
            }

            return abriu;
        }
        catch
        {
            return false;
        }
        finally
        {
            cliente.Close();
        }
    }

    internal static int PortaLivre(int inicio)
    {
        for (var porta = inicio; porta < inicio + 60; porta++)
        {
            if (!PortaAberta(porta))
            {
                return porta;
            }
        }

        throw new SupervisorException($"Não encontrei porta livre a partir de {inicio}.");
    }

    private sealed record Caminhos(
        string Raiz,
        string Java,
        string Node,
        string ServerJs,
        string JarRegular,
        string JarSimples,
        string Banco)
    {
        public static Caminhos Descobrir(string raiz)
        {
            var java = PrimeiroArquivo(
                Path.Combine(raiz, "runtime", "bin", "java.exe"),
                Environment.GetEnvironmentVariable("JAVA_HOME") is { Length: > 0 } javaHome
                    ? Path.Combine(javaHome, "bin", "java.exe")
                    : null,
                "java");

            var node = PrimeiroArquivo(
                Path.Combine(raiz, "node", "node.exe"),
                "node");

            var server = Path.Combine(raiz, "app", "server.js");
            var jarRegular = PrimeiroArquivo(
                Path.Combine(raiz, "motores", "api-regime-geral.jar"),
                Path.Combine(raiz, "target", "api-regime-geral.jar"));
            var jarSimples = PrimeiroArquivo(
                Path.Combine(raiz, "motores", "api-simples-nacional.jar"),
                Path.Combine(raiz, "simples-nacional", "target", "api-simples-nacional.jar"));
            var banco = Path.Combine(raiz, "calculadora", "db", "calculadora-pro.db");

            foreach (var arquivo in new[] { server, banco })
            {
                if (!File.Exists(arquivo))
                {
                    throw new SupervisorException($"Arquivo obrigatório ausente: {arquivo}.");
                }
            }

            return new Caminhos(raiz, java, node, server, jarRegular, jarSimples, banco);
        }

        private static string PrimeiroArquivo(params string?[] candidatos)
        {
            foreach (var candidato in candidatos)
            {
                if (string.IsNullOrWhiteSpace(candidato))
                {
                    continue;
                }

                if (candidato.Contains(Path.DirectorySeparatorChar) || candidato.Contains('/'))
                {
                    if (File.Exists(candidato))
                    {
                        return candidato;
                    }

                    continue;
                }

                return candidato;
            }

            throw new SupervisorException("Não encontrei Java, Node ou os JARs do projeto. Rode o build e tente de novo.");
        }
    }
}

internal static class LocalizadorRaiz
{
    public static string Encontrar()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null)
        {
            if (File.Exists(Path.Combine(pasta.FullName, "app", "server.js")))
            {
                return pasta.FullName;
            }

            pasta = pasta.Parent;
        }

        return AppContext.BaseDirectory;
    }
}
