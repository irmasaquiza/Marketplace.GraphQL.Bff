using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Marketplace.GraphQL.Bff.Infrastructure;

public abstract class RestApiClientBase
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly string _serviceName;

    protected RestApiClientBase(
        HttpClient httpClient,
        string serviceName)
    {
        _httpClient = httpClient;
        _serviceName = serviceName;
    }

    protected async Task<TResponse> GetAsync<TResponse>(
        string relativeUrl,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, relativeUrl);
        ApplyAuthorization(request, bearerToken);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        return await ReadResponseAsync<TResponse>(
            response,
            cancellationToken);
    }

    protected async Task<TResponse> SendJsonAsync<TRequest, TResponse>(
        HttpMethod method,
        string relativeUrl,
        TRequest? body,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(method, relativeUrl);
        ApplyAuthorization(request, bearerToken);

        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");
        }

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        return await ReadResponseAsync<TResponse>(
            response,
            cancellationToken);
    }

    private static void ApplyAuthorization(
        HttpRequestMessage request,
        string? bearerToken)
    {
        if (!string.IsNullOrWhiteSpace(bearerToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", bearerToken);
        }
    }

    private async Task<TResponse> ReadResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var message = TryExtractMessage(content)
                ?? $"Error HTTP {(int)response.StatusCode} al consumir {_serviceName}.";

            throw new IntegrationException(
                message,
                (int)response.StatusCode,
                _serviceName);
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new IntegrationException(
                $"Respuesta vacía desde {_serviceName}.",
                (int)response.StatusCode,
                _serviceName);
        }

        var envelope = JsonSerializer.Deserialize<RestApiEnvelope<TResponse>>(
            content,
            JsonOptions);

        if (envelope is null)
        {
            throw new IntegrationException(
                $"No se pudo interpretar la respuesta de {_serviceName}.",
                serviceName: _serviceName);
        }

        if (!envelope.Success || envelope.Data is null)
        {
            var message = envelope.Message
                ?? envelope.Errors?.FirstOrDefault()
                ?? $"La operación en {_serviceName} no fue exitosa.";

            throw new IntegrationException(
                message,
                (int)response.StatusCode,
                _serviceName);
        }

        return envelope.Data;
    }

    private static string? TryExtractMessage(
        string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);

            if (document.RootElement.TryGetProperty("message", out var message))
            {
                return message.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }
}
