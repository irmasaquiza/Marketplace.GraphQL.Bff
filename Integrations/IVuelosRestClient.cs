using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public interface IVuelosRestClient
{
    Task<RestVueloBuscarResponse> BuscarVuelosAsync(
        BuscarVuelosInput input,
        CancellationToken cancellationToken = default);

    Task<RestVueloDetalle> GetVueloDetalleAsync(
        int idVuelo,
        CancellationToken cancellationToken = default);

    Task<List<RestEscalaItem>> GetEscalasAsync(
        int idVuelo,
        CancellationToken cancellationToken = default);

    Task<List<RestAsientoItem>> GetAsientosAsync(
        int idVuelo,
        string? clase,
        CancellationToken cancellationToken = default);

    Task<List<RestAeropuertoItem>> BuscarAeropuertosAsync(
        string? nombre,
        int? idPais,
        int limit,
        CancellationToken cancellationToken = default);
}
