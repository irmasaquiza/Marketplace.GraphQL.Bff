using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public interface IClientesRestClient
{
    Task<RestPasajero> RegistrarPasajeroAsync(
        RegistrarPasajeroInput input,
        string bearerToken,
        CancellationToken cancellationToken = default);
}
