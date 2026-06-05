using Marketplace.GraphQL.Bff.GraphQL.Inputs;
using Marketplace.GraphQL.Bff.Infrastructure;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.Integrations;

public class ClientesRestClient
    : RestApiClientBase,
      IClientesRestClient
{
    public ClientesRestClient(
        HttpClient httpClient)
        : base(httpClient, "MS Clientes")
    {
    }

    public Task<RestPasajero> RegistrarPasajeroAsync(
        RegistrarPasajeroInput input,
        string bearerToken,
        CancellationToken cancellationToken = default)
    {
        var body = new RestRegistrarPasajeroRequest
        {
            IdCliente = input.IdCliente,
            NombrePasajero = input.NombrePasajero,
            ApellidoPasajero = input.ApellidoPasajero,
            TipoDocumentoPasajero = input.TipoDocumentoPasajero,
            NumeroDocumentoPasajero = input.NumeroDocumentoPasajero,
            FechaNacimientoPasajero = input.FechaNacimientoPasajero,
            IdPaisNacionalidad = input.IdPaisNacionalidad,
            EmailContactoPasajero = input.EmailContactoPasajero,
            TelefonoContactoPasajero = input.TelefonoContactoPasajero,
            GeneroPasajero = input.GeneroPasajero,
            RequiereAsistencia = input.RequiereAsistencia,
            ObservacionesPasajero = input.ObservacionesPasajero
        };

        return SendJsonAsync<RestRegistrarPasajeroRequest, RestPasajero>(
            HttpMethod.Post,
            "api/v1/pasajeros",
            body,
            bearerToken,
            cancellationToken);
    }
}
