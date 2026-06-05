using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public class ReservasRestClient
    : RestApiClientBase,
      IReservasRestClient
{
    public ReservasRestClient(
        HttpClient httpClient)
        : base(httpClient, "Bus Reservas")
    {
    }

    public Task<RestReserva> CrearReservaAsync(
        CrearReservaInput input,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        var body = new RestCrearReservaRequest
        {
            IdCliente = input.IdCliente,
            IdVuelo = input.IdVuelo,
            ContactoEmail = input.ContactoEmail,
            ContactoTelefono = input.ContactoTelefono,
            Observaciones = input.Observaciones,
            SubtotalReserva = input.SubtotalReserva,
            ValorIva = input.ValorIva,
            TotalReserva = input.TotalReserva,
            Detalles = input.Detalles
                .Select(d => new RestCrearReservaDetalleRequest
                {
                    IdPasajero = d.IdPasajero,
                    IdAsiento = d.IdAsiento,
                    SubtotalLinea = d.SubtotalLinea,
                    ValorIvaLinea = d.ValorIvaLinea,
                    TotalLinea = d.TotalLinea
                })
                .ToList()
        };

        return SendJsonAsync<RestCrearReservaRequest, RestReserva>(
            HttpMethod.Post,
            "api/v1/reservas",
            body,
            bearerToken,
            cancellationToken);
    }

    public Task<RestReserva> GetReservaByIdAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<RestReserva>(
            $"api/v1/reservas/{idReserva}",
            bearerToken,
            cancellationToken);
    }

    public Task<RestReserva> PagarReservaAsync(
        int idReserva,
        PagarReservaInput input,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        var body = new RestPagarReservaRequest
        {
            CargoServicio = input.CargoServicio,
            Equipaje = input.Equipaje
                .Select(e => new RestPagarEquipajeRequest
                {
                    IdDetalle = e.IdDetalle,
                    Tipo = e.Tipo,
                    PesoKg = e.PesoKg,
                    DescripcionEquipaje = e.DescripcionEquipaje
                })
                .ToList()
        };

        return SendJsonAsync<RestPagarReservaRequest, RestReserva>(
            HttpMethod.Patch,
            $"api/v1/reservas/{idReserva}/pagar",
            body,
            bearerToken,
            cancellationToken);
    }

    public Task<List<RestReservaPortal>> GetMisReservasAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<List<RestReservaPortal>>(
            "api/v1/portal/cliente/reservas",
            bearerToken,
            cancellationToken);
    }

    public Task<RestReservaPortal> GetDetalleReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<RestReservaPortal>(
            $"api/v1/portal/cliente/reservas/{idReserva}/detalle",
            bearerToken,
            cancellationToken);
    }

    public Task<List<RestFacturaPortal>> GetMisFacturasAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<List<RestFacturaPortal>>(
            "api/v1/portal/cliente/facturas",
            bearerToken,
            cancellationToken);
    }

    public Task<RestFacturaPortal> GetFacturaPorReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<RestFacturaPortal>(
            $"api/v1/portal/cliente/reservas/{idReserva}/factura",
            bearerToken,
            cancellationToken);
    }

    public Task<List<RestBoletoPortal>> GetMisBoletosAsync(
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<List<RestBoletoPortal>>(
            "api/v1/portal/cliente/boletos",
            bearerToken,
            cancellationToken);
    }

    public async Task<List<RestBoletoPortal>> GetBoletoPorReservaAsync(
        int idReserva,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        var boleto = await GetAsync<RestBoletoPortal>(
            $"api/v1/portal/cliente/reservas/{idReserva}/boleto",
            bearerToken,
            cancellationToken);

        return [boleto];
    }
}
