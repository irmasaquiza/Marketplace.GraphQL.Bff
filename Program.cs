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
    options => options.Vuelos.BaseUrl,
    "vuelos");

RegisterHttpClient<IClientesRestClient, ClientesRestClient>(
    builder,
    options => options.Clientes.BaseUrl,
    "clientes");

RegisterHttpClient<IReservasRestClient, ReservasRestClient>(
    builder,
    options => options.Reservas.BaseUrl,
    "reservas");

builder.Services.AddScoped<IAuthTokenAccessor, HttpAuthTokenAccessor>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<MarketplaceQuery>()
    .AddMutationType<MarketplaceMutation>()
    .AddErrorFilter<GraphQLErrorFilter>();

var app = builder.Build();

app.UseCors("MarketplaceCors");

app.MapGet("/", () => Results.Redirect("/graphql"));

app.MapGraphQL();

app.Run();

static void RegisterHttpClient<TInterface, TImplementation>(
    WebApplicationBuilder builder,
    Func<IntegrationOptions, string> baseUrlSelector,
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

        var baseUrl = baseUrlSelector(options);

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException(
                $"Integrations:{clientName}:BaseUrl no está configurada.");
        }

        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(60);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
    })
    .ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
}
