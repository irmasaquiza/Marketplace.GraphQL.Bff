using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.GraphQL.Types;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations;

namespace Marketplace.GraphQL.Bff.GraphQL;

public class MarketplaceQuery
{
    public async Task<IReadOnlyList<VueloDto>> BuscarVuelos(
        BuscarVuelosInput input,
        [Service] IVuelosRestClient vuelosClient,
        CancellationToken cancellationToken)
    {
        var response = await vuelosClient.BuscarVuelosAsync(
            input,
            cancellationToken);

        return response.Data
            .Select(MarketplaceMapper.ToVueloDto)
            .ToList();
    }

    public async Task<VueloDetalleDto> VueloDetalle(
        int idVuelo,
        [Service] IVuelosRestClient vuelosClient,
        CancellationToken cancellationToken)
    {
        var response = await vuelosClient.GetVueloDetalleAsync(
            idVuelo,
            cancellationToken);

        return MarketplaceMapper.ToVueloDetalleDto(response);
    }

    public async Task<IReadOnlyList<EscalaDto>> EscalasVuelo(
        int idVuelo,
        [Service] IVuelosRestClient vuelosClient,
        CancellationToken cancellationToken)
    {
        var escalas = await vuelosClient.GetEscalasAsync(
            idVuelo,
            cancellationToken);

        return escalas
            .Select(MarketplaceMapper.ToEscalaDto)
            .ToList();
    }

    public async Task<IReadOnlyList<AsientoDto>> AsientosPorVuelo(
        int idVuelo,
        string? clase,
        [Service] IVuelosRestClient vuelosClient,
        CancellationToken cancellationToken)
    {
        var asientos = await vuelosClient.GetAsientosAsync(
            idVuelo,
            clase,
            cancellationToken);

        return asientos
            .Select(MarketplaceMapper.ToAsientoDto)
            .ToList();
    }

    public async Task<IReadOnlyList<AeropuertoDto>> Aeropuertos(
        string? nombre,
        int? idPais,
        int? limit,
        [Service] IVuelosRestClient vuelosClient,
        CancellationToken cancellationToken)
    {
        var effectiveLimit = limit is null or <= 0 ? 50 : limit.Value;

        var aeropuertos = await vuelosClient.BuscarAeropuertosAsync(
            nombre,
            idPais,
            effectiveLimit,
            cancellationToken);

        return aeropuertos
            .Select(MarketplaceMapper.ToAeropuertoDto)
            .ToList();
    }

    public async Task<IReadOnlyList<ReservaClienteDto>> MisReservas(
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var reservas = await reservasClient.GetMisReservasAsync(
            token,
            cancellationToken);

        return reservas
            .Select(MarketplaceMapper.ToReservaClienteDto)
            .ToList();
    }

    public async Task<ReservaDetalleClienteDto> DetalleReserva(
        int idReserva,
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var reserva = await reservasClient.GetDetalleReservaAsync(
            idReserva,
            token,
            cancellationToken);

        return MarketplaceMapper.ToReservaDetalleClienteDto(reserva);
    }

    public async Task<IReadOnlyList<FacturaDto>> MisFacturas(
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var facturas = await reservasClient.GetMisFacturasAsync(
            token,
            cancellationToken);

        return facturas
            .Select(MarketplaceMapper.ToFacturaDto)
            .ToList();
    }

    public async Task<FacturaDto> FacturaPorReserva(
        int idReserva,
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var factura = await reservasClient.GetFacturaPorReservaAsync(
            idReserva,
            token,
            cancellationToken);

        return MarketplaceMapper.ToFacturaDto(factura);
    }

    public async Task<IReadOnlyList<BoletoDto>> MisBoletos(
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var boletos = await reservasClient.GetMisBoletosAsync(
            token,
            cancellationToken);

        return boletos
            .Select(MarketplaceMapper.ToBoletoDto)
            .ToList();
    }

    public async Task<IReadOnlyList<BoletoDto>> BoletoPorReserva(
        int idReserva,
        [Service] IReservasRestClient reservasClient,
        [Service] IAuthTokenAccessor tokenAccessor,
        CancellationToken cancellationToken)
    {
        var token = RequireToken(tokenAccessor);

        var boletos = await reservasClient.GetBoletoPorReservaAsync(
            idReserva,
            token,
            cancellationToken);

        return boletos
            .Select(MarketplaceMapper.ToBoletoDto)
            .ToList();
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
