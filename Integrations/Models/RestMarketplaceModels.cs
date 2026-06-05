using System.Text.Json.Serialization;

namespace Marketplace.GraphQL.Bff.Integrations.Models;

public class RestPasajero
{
    [JsonPropertyName("idPasajero")]
    public int IdPasajero { get; set; }

    public int? IdCliente { get; set; }

    public string NombrePasajero { get; set; } = string.Empty;

    public string ApellidoPasajero { get; set; } = string.Empty;

    public string TipoDocumentoPasajero { get; set; } = string.Empty;

    public string NumeroDocumentoPasajero { get; set; } = string.Empty;

    public DateTime? FechaNacimientoPasajero { get; set; }

    public int? IdPaisNacionalidad { get; set; }

    public string? EmailContactoPasajero { get; set; }

    public string? TelefonoContactoPasajero { get; set; }

    public string? GeneroPasajero { get; set; }

    public bool RequiereAsistencia { get; set; }

    public string? ObservacionesPasajero { get; set; }

    public string Estado { get; set; } = string.Empty;
}

public class RestReserva
{
    [JsonPropertyName("idReserva")]
    public int IdReserva { get; set; }

    [JsonPropertyName("guidReserva")]
    public Guid GuidReserva { get; set; }

    [JsonPropertyName("codigoReserva")]
    public string CodigoReserva { get; set; } = string.Empty;

    [JsonPropertyName("idCliente")]
    public int IdCliente { get; set; }

    [JsonPropertyName("idVuelo")]
    public int IdVuelo { get; set; }

    [JsonPropertyName("fechaReservaUtc")]
    public DateTime FechaReservaUtc { get; set; }

    [JsonPropertyName("subtotalReserva")]
    public decimal SubtotalReserva { get; set; }

    [JsonPropertyName("valorIva")]
    public decimal ValorIva { get; set; }

    [JsonPropertyName("totalReserva")]
    public decimal TotalReserva { get; set; }

    [JsonPropertyName("estadoReserva")]
    public string EstadoReserva { get; set; } = string.Empty;

    public string? ContactoEmail { get; set; }

    public string? ContactoTelefono { get; set; }

    public string? Observaciones { get; set; }

    [JsonPropertyName("detalles")]
    public List<RestReservaDetalle> Detalles { get; set; } = [];
}

public class RestReservaDetalle
{
    [JsonPropertyName("idDetalle")]
    public int IdDetalle { get; set; }

    [JsonPropertyName("idPasajero")]
    public int IdPasajero { get; set; }

    [JsonPropertyName("idAsiento")]
    public int IdAsiento { get; set; }

    [JsonPropertyName("subtotalLinea")]
    public decimal SubtotalLinea { get; set; }

    [JsonPropertyName("valorIvaLinea")]
    public decimal ValorIvaLinea { get; set; }

    [JsonPropertyName("totalLinea")]
    public decimal TotalLinea { get; set; }
}

public class RestReservaPortal
{
    public int IdReserva { get; set; }

    public string CodigoReserva { get; set; } = string.Empty;

    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public DateTime FechaReservaUtc { get; set; }

    public decimal TotalReserva { get; set; }

    public string EstadoReserva { get; set; } = string.Empty;

    public string? ContactoEmail { get; set; }

    public List<RestReservaDetallePortal> Detalles { get; set; } = [];
}

public class RestReservaDetallePortal
{
    public int IdDetalle { get; set; }

    public int IdPasajero { get; set; }

    public int IdAsiento { get; set; }

    public string? NumeroAsiento { get; set; }

    public string? NombrePasajero { get; set; }
}

public class RestFacturaPortal
{
    public int IdFactura { get; set; }

    public string NumeroFactura { get; set; } = string.Empty;

    public string CodigoReserva { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; }

    public decimal Subtotal { get; set; }

    public decimal ValorIva { get; set; }

    public decimal Total { get; set; }

    public string EstadoFactura { get; set; } = string.Empty;
}

public class RestBoletoPortal
{
    public int IdBoleto { get; set; }

    public string CodigoBoleto { get; set; } = string.Empty;

    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public string NumeroAsiento { get; set; } = string.Empty;

    public string Clase { get; set; } = string.Empty;

    public decimal PrecioFinal { get; set; }

    public string EstadoBoleto { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; }

    public string CodigoReserva { get; set; } = string.Empty;
}

public class RestCrearReservaRequest
{
    public int? IdCliente { get; set; }

    public int IdVuelo { get; set; }

    public string? ContactoEmail { get; set; }

    public string? ContactoTelefono { get; set; }

    public string? Observaciones { get; set; }

    public decimal SubtotalReserva { get; set; }

    public decimal ValorIva { get; set; }

    public decimal TotalReserva { get; set; }

    public List<RestCrearReservaDetalleRequest> Detalles { get; set; } = [];
}

public class RestCrearReservaDetalleRequest
{
    public int IdPasajero { get; set; }

    public int IdAsiento { get; set; }

    public decimal SubtotalLinea { get; set; }

    public decimal ValorIvaLinea { get; set; }

    public decimal TotalLinea { get; set; }
}

public class RestPagarReservaRequest
{
    public decimal CargoServicio { get; set; }

    public List<RestPagarEquipajeRequest> Equipaje { get; set; } = [];
}

public class RestPagarEquipajeRequest
{
    public int IdDetalle { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public decimal PesoKg { get; set; }

    public string? DescripcionEquipaje { get; set; }
}

public class RestRegistrarPasajeroRequest
{
    public int? IdCliente { get; set; }

    public string NombrePasajero { get; set; } = string.Empty;

    public string ApellidoPasajero { get; set; } = string.Empty;

    public string TipoDocumentoPasajero { get; set; } = string.Empty;

    public string NumeroDocumentoPasajero { get; set; } = string.Empty;

    public DateTime? FechaNacimientoPasajero { get; set; }

    public int? IdPaisNacionalidad { get; set; }

    public string? EmailContactoPasajero { get; set; }

    public string? TelefonoContactoPasajero { get; set; }

    public string? GeneroPasajero { get; set; }

    public bool RequiereAsistencia { get; set; }

    public string? ObservacionesPasajero { get; set; }
}
