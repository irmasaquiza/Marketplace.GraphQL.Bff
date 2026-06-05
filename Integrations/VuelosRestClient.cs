using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public class VuelosRestClient
    : RestApiClientBase,
      IVuelosRestClient
{
    public VuelosRestClient(
        HttpClient httpClient)
        : base(httpClient, "MS Vuelos")
    {
    }

    public Task<RestVueloBuscarResponse> BuscarVuelosAsync(
        BuscarVuelosInput input,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"origen={Uri.EscapeDataString(input.Origen)}",
            $"destino={Uri.EscapeDataString(input.Destino)}",
            $"fecha={input.Fecha:yyyy-MM-dd}",
            $"page={input.Page}",
            $"limit={input.Limit}"
        };

        if (!string.IsNullOrWhiteSpace(input.Clase))
        {
            query.Add($"clase={Uri.EscapeDataString(input.Clase)}");
        }

        var url = $"api/v1/booking/vuelos/buscar?{string.Join('&', query)}";

        return GetAsync<RestVueloBuscarResponse>(
            url,
            cancellationToken: cancellationToken);
    }

    public Task<RestVueloDetalle> GetVueloDetalleAsync(
        int idVuelo,
        CancellationToken cancellationToken = default)
    {
        return GetAsync<RestVueloDetalle>(
            $"api/v1/booking/vuelos/{idVuelo}",
            cancellationToken: cancellationToken);
    }

    public async Task<List<RestEscalaItem>> GetEscalasAsync(
        int idVuelo,
        CancellationToken cancellationToken = default)
    {
        var response = await GetAsync<RestEscalasResponse>(
            $"api/v1/booking/vuelos/{idVuelo}/escalas",
            cancellationToken: cancellationToken);

        return response.Escalas;
    }

    public async Task<List<RestAsientoItem>> GetAsientosAsync(
        int idVuelo,
        string? clase,
        CancellationToken cancellationToken = default)
    {
        var url = $"api/v1/booking/vuelos/{idVuelo}/asientos?disponible=true";

        if (!string.IsNullOrWhiteSpace(clase))
        {
            url += $"&clase={Uri.EscapeDataString(clase)}";
        }

        var response = await GetAsync<RestAsientosResponse>(
            url,
            cancellationToken: cancellationToken);

        return response.Asientos
            .Where(a => a.Disponible)
            .ToList();
    }

    public async Task<List<RestAeropuertoItem>> BuscarAeropuertosAsync(
        string? nombre,
        int? idPais,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string> { $"limit={limit}" };

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            query.Add($"nombre={Uri.EscapeDataString(nombre)}");
        }

        if (idPais.HasValue)
        {
            query.Add($"idPais={idPais.Value}");
        }

        var url = $"api/v1/booking/aeropuertos?{string.Join('&', query)}";

        return await GetAsync<List<RestAeropuertoItem>>(
            url,
            cancellationToken: cancellationToken);
    }
}
