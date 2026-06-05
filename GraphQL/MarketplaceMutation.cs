using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.GraphQL.Types;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations;

namespace Marketplace.GraphQL.Bff.GraphQL;

public class MarketplaceMutation
{
    public async Task<PasajeroDto> RegistrarPasajero(
        RegistrarPasajeroInput input,
        [Service] IClientesRestClient clientesClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var pasajero = await clientesClient.RegistrarPasajeroAsync(
            input,
            token,
            cancellationToken);

        return MarketplaceMapper.ToPasajeroDto(pasajero);
    }

    public async Task<ReservaDto> CrearReserva(
        CrearReservaInput input,
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var reserva = await reservasClient.CrearReservaAsync(
            input,
            token,
            cancellationToken);

        return MarketplaceMapper.ToReservaDto(reserva);
    }

    public async Task<PagoReservaResultDto> PagarReserva(
        int idReserva,
        PagarReservaInput input,
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var reserva = await reservasClient.PagarReservaAsync(
            idReserva,
            input,
            token,
            cancellationToken);

        return MarketplaceMapper.ToPagoReservaResultDto(reserva);
    }

    private static string RequireToken(
        IAuthTokenAccessor tokenAccessor)
    {
        var token = tokenAccessor.GetBearerToken();

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new IntegrationException(
                "Se requiere un token JWT en el header Authorization.",
                statusCode: 401,
                serviceName: "GraphQL BFF");
        }

        return token;
    }
}
