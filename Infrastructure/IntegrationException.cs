namespace Marketplace.GraphQL.Bff.Infrastructure;

public class IntegrationException
    : Exception
{
    public IntegrationException(
        string message,
        int? statusCode = null,
        string? serviceName = null)
        : base(message)
    {
        StatusCode = statusCode;
        ServiceName = serviceName;
    }

    public int? StatusCode { get; }

    public string? ServiceName { get; }
}
