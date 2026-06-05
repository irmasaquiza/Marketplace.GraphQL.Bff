using Marketplace.GraphQL.Bff.Configuration;
using Marketplace.GraphQL.Bff.GraphQL;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.Configure<IntegrationOptions>(
    builder.Configuration.GetSection(IntegrationOptions.SectionName));

var corsOptions = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>() ?? new CorsOptions();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MarketplaceCors", policy =>
    {
        if (corsOptions.AllowedOrigins.Length > 0)
        {
            policy
                .WithOrigins(corsOptions.AllowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

RegisterHttpClient<IVuelosRestClient, VuelosRestClient>(
    builder,
    options => options.Vuelos,
    "vuelos");

RegisterHttpClient<IClientesRestClient, ClientesRestClient>(
    builder,
    options => options.Clientes,
    "clientes");

RegisterHttpClient<IReservasRestClient, ReservasRestClient>(
    builder,
    options => options.Reservas,
    "reservas");

builder.Services.AddScoped<IAuthTokenAccessor, HttpAuthTokenAccessor>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<MarketplaceQuery>()
    .AddMutationType<MarketplaceMutation>()
    .AddErrorFilter<GraphQLErrorFilter>()
    .ModifyRequestOptions(options =>
    {
        options.ExecutionTimeout = TimeSpan.FromSeconds(120);
    });

var app = builder.Build();

app.UseCors("MarketplaceCors");

app.MapGet("/", () => Results.Redirect("/graphql"));

app.MapGraphQL();

app.Run();

static void RegisterHttpClient<TInterface, TImplementation>(
    WebApplicationBuilder builder,
    Func<IntegrationOptions, ServiceEndpointOptions> endpointSelector,
    string clientName)
    where TInterface : class
    where TImplementation : class, TInterface
{
    builder.Services.AddHttpClient<TInterface, TImplementation>(client =>
    {
        var options = builder.Configuration
            .GetSection(IntegrationOptions.SectionName)
            .Get<IntegrationOptions>()
            ?? new IntegrationOptions();

        var endpoint = endpointSelector(options);

        if (string.IsNullOrWhiteSpace(endpoint.BaseUrl))
        {
            throw new InvalidOperationException(
                $"Integrations:{clientName}:BaseUrl no está configurada.");
        }

        var timeoutSeconds = endpoint.RequestTimeoutSeconds > 0
            ? endpoint.RequestTimeoutSeconds
            : 60;

        client.BaseAddress = new Uri(endpoint.BaseUrl.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    })
    .ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
}
