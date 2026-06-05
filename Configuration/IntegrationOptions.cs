namespace Marketplace.GraphQL.Bff.Configuration;

public class IntegrationOptions
{
    public const string SectionName = "Integrations";

    public ServiceEndpointOptions Vuelos { get; set; } = new();

    public ServiceEndpointOptions Clientes { get; set; } = new();

    public ServiceEndpointOptions Reservas { get; set; } = new();
}

public class ServiceEndpointOptions
{
    public string BaseUrl { get; set; } = string.Empty;

    public int RequestTimeoutSeconds { get; set; } = 60;
}
