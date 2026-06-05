using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public interface IReservasRestClient
{
    Task<RestReserva> CrearReservaAsync(
        CrearReservaInput input,
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<RestReserva> PagarReservaAsync(
        int idReserva,
        PagarReservaInput input,
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<RestReserva> GetReservaByIdAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<List<RestReservaPortal>> GetMisReservasAsync(
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<RestReservaPortal> GetDetalleReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<List<RestFacturaPortal>> GetMisFacturasAsync(
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<RestFacturaPortal> GetFacturaPorReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<List<RestBoletoPortal>> GetMisBoletosAsync(
        string bearerToken,
        CancellationToken cancellationToken = default);

    Task<List<RestBoletoPortal>> GetBoletoPorReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default);
}
