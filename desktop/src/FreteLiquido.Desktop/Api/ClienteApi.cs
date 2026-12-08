using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FreteLiquido.Desktop.Api;

/// <summary>Erro devolvido pelo BFF no envelope {erro, campo, detalhe}.</summary>
public sealed class ApiException : Exception
{
    public ApiException(string mensagem, string? campo, string? detalhe, HttpStatusCode? status = null)
        : base(mensagem)
    {
        Campo = campo;
        Detalhe = detalhe;
        Status = status;
    }

    public string? Campo { get; }
    public string? Detalhe { get; }
    public HttpStatusCode? Status { get; }
}

/// <summary>
/// Cliente HTTP do BFF local. As telas nativas usam os métodos assíncronos com
/// cancelamento; os síncronos ficam para integrações e para o adaptador legado
/// do simulador.
/// </summary>
public sealed class ClienteApi : IDisposable
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
    };

    public ClienteApi(string urlBase)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(urlBase.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(90),
        };
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public string UrlBase => _http.BaseAddress?.ToString().TrimEnd('/') ?? string.Empty;

    public SaudeResposta ObterSaude() => Obter<SaudeResposta>("api/saude");

    public SimulacaoResposta Simular(object corpo) => Postar<SimulacaoResposta>("api/simular", corpo);

    public ReformaResposta Reforma(object corpo) => Postar<ReformaResposta>("api/reforma", corpo);

    public ComparacaoResposta Comparar(object corpo) => Postar<ComparacaoResposta>("api/comparar", corpo);

    public T Obter<T>(string caminho) => Enviar<T>(HttpMethod.Get, caminho, null);

    public T Postar<T>(string caminho, object corpo) => Enviar<T>(HttpMethod.Post, caminho, corpo);

    public Task<T> ObterAsync<T>(string caminho, CancellationToken token) =>
        EnviarAsync<T>(HttpMethod.Get, caminho, null, token);

    public Task<T> PostarAsync<T>(string caminho, object corpo, CancellationToken token) =>
        EnviarAsync<T>(HttpMethod.Post, caminho, corpo, token);

    private async Task<T> EnviarAsync<T>(HttpMethod metodo, string caminho, object? corpo, CancellationToken token)
    {
        using var requisicao = new HttpRequestMessage(metodo, caminho.TrimStart('/'));
        if (corpo is not null)
        {
            var json = JsonSerializer.Serialize(corpo, _json);
            requisicao.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var resposta = await _http
            .SendAsync(requisicao, HttpCompletionOption.ResponseContentRead, token)
            .ConfigureAwait(false);
        var texto = await resposta.Content.ReadAsStringAsync(token).ConfigureAwait(false);

        if (!resposta.IsSuccessStatusCode)
        {
            throw CriarErro(resposta.StatusCode, texto);
        }

        var dados = JsonSerializer.Deserialize<T>(texto, _json);
        if (dados is null)
        {
            throw new ApiException("A resposta do serviço veio vazia.", null, null, resposta.StatusCode);
        }

        return dados;
    }

    private T Enviar<T>(HttpMethod metodo, string caminho, object? corpo)
    {
        using var requisicao = new HttpRequestMessage(metodo, caminho.TrimStart('/'));
        if (corpo is not null)
        {
            var json = JsonSerializer.Serialize(corpo, _json);
            requisicao.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var resposta = _http.Send(requisicao, HttpCompletionOption.ResponseContentRead);
        var texto = resposta.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        if (!resposta.IsSuccessStatusCode)
        {
            throw CriarErro(resposta.StatusCode, texto);
        }

        var dados = JsonSerializer.Deserialize<T>(texto, _json);
        if (dados is null)
        {
            throw new ApiException("A resposta do serviço veio vazia.", null, null, resposta.StatusCode);
        }

        return dados;
    }

    private static ApiException CriarErro(HttpStatusCode status, string texto)
    {
        try
        {
            using var documento = JsonDocument.Parse(texto);
            var raiz = documento.RootElement;
            var erro = Ler(raiz, "erro");
            var campo = Ler(raiz, "campo");
            var detalhe = Ler(raiz, "detalhe");
            if (!string.IsNullOrWhiteSpace(erro))
            {
                return new ApiException(erro!, campo, detalhe, status);
            }
        }
        catch (JsonException)
        {
            // resposta sem JSON: cai no texto genérico abaixo
        }

        var resumo = texto.Length > 300 ? texto[..300] : texto;
        return new ApiException($"O serviço respondeu {(int)status}. {resumo}".Trim(), null, null, status);
    }

    private static string? Ler(JsonElement raiz, string nome) =>
        raiz.TryGetProperty(nome, out var valor) && valor.ValueKind == JsonValueKind.String
            ? valor.GetString()
            : null;

    public void Dispose() => _http.Dispose();
}
