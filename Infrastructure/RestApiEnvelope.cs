using System.Text.Json.Serialization;

namespace Marketplace.GraphQL.Bff.Infrastructure;

public class RestApiEnvelope<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("errors")]
    public IReadOnlyList<string>? Errors { get; set; }
}
