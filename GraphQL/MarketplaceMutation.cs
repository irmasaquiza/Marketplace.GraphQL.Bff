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
        [Service] IClientesRestClient clientesClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var inputResuelto = await ResolverPasajerosEnDetallesAsync(
            input,
            clientesClient,
            token,
            cancellationToken);

        var reserva = await reservasClient.CrearReservaAsync(
            inputResuelto,
            token,
            cancellationToken);

        if (reserva.Detalles is null || reserva.Detalles.Count == 0)
        {
            reserva = await reservasClient.GetReservaByIdAsync(
                reserva.IdReserva,
                token,
                cancellationToken);
        }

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

    private static async Task<CrearReservaInput> ResolverPasajerosEnDetallesAsync(
        CrearReservaInput input,
        IClientesRestClient clientesClient,
        string token,
        CancellationToken cancellationToken)
    {
        var detallesResueltos = new List<CrearReservaDetalleInput>();

        foreach (var detalle in input.Detalles)
        {
            if (detalle.IdPasajero > 0)
            {
                detallesResueltos.Add(detalle);
                continue;
            }

            var pasajeroInput = detalle.Pasajero ?? input.Pasajero;
            if (pasajeroInput is null)
            {
                throw new IntegrationException(
                    "Cada detalle requiere idPasajero o datos de pasajero para registrarlo en el bus.",
                    statusCode: 400,
                    serviceName: "GraphQL BFF");
            }

            var pasajero = await clientesClient.RegistrarPasajeroAsync(
                pasajeroInput,
                token,
                cancellationToken);

            detallesResueltos.Add(new CrearReservaDetalleInput
            {
                IdPasajero = pasajero.IdPasajero,
                IdAsiento = detalle.IdAsiento,
                SubtotalLinea = detalle.SubtotalLinea,
                ValorIvaLinea = detalle.ValorIvaLinea,
                TotalLinea = detalle.TotalLinea
            });
        }

        return new CrearReservaInput
        {
            IdCliente = input.IdCliente,
            IdVuelo = input.IdVuelo,
            ContactoEmail = input.ContactoEmail,
            ContactoTelefono = input.ContactoTelefono,
            Observaciones = input.Observaciones,
            SubtotalReserva = input.SubtotalReserva,
            ValorIva = input.ValorIva,
            TotalReserva = input.TotalReserva,
            Pasajero = input.Pasajero,
            Detalles = detallesResueltos
        };
    }

    private static string RequireToken(IAuthTokenAccessor tokenAccessor)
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
