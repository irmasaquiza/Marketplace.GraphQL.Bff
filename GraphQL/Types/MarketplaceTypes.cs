namespace Marketplace.GraphQL.Bff.GraphQL.Types;

public class VueloDto
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public string CodigoIataOrigen { get; set; } = string.Empty;

    public string NombreAeropuertoOrigen { get; set; } = string.Empty;

    public string CodigoIataDestino { get; set; } = string.Empty;

    public string NombreAeropuertoDestino { get; set; } = string.Empty;

    public DateTime FechaHoraSalida { get; set; }

    public DateTime FechaHoraLlegada { get; set; }

    public int DuracionMin { get; set; }

    public int NumEscalas { get; set; }

    public decimal PrecioBase { get; set; }

    public decimal PrecioTotal { get; set; }

    public int AsientosDisponibles { get; set; }

    public string EstadoVuelo { get; set; } = string.Empty;
}

public class VueloDetalleDto
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public string CodigoIataOrigen { get; set; } = string.Empty;

    public string NombreAeropuertoOrigen { get; set; } = string.Empty;

    public string CodigoIataDestino { get; set; } = string.Empty;

    public string NombreAeropuertoDestino { get; set; } = string.Empty;

    public DateTime FechaHoraSalida { get; set; }

    public DateTime FechaHoraLlegada { get; set; }

    public int DuracionMin { get; set; }

    public decimal PrecioBase { get; set; }

    public int CapacidadTotal { get; set; }

    public string EstadoVuelo { get; set; } = string.Empty;

    public List<DisponibilidadClaseDto> DisponibilidadPorClase { get; set; } = [];
}

public class DisponibilidadClaseDto
{
    public string Clase { get; set; } = string.Empty;

    public int AsientosDisponibles { get; set; }

    public decimal PrecioBase { get; set; }
}

public class EscalaDto
{
    public int IdEscala { get; set; }

    public int Orden { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string NombreAeropuerto { get; set; } = string.Empty;

    public DateTime FechaHoraLlegada { get; set; }

    public DateTime FechaHoraSalida { get; set; }

    public int DuracionMin { get; set; }

    public string TipoEscala { get; set; } = string.Empty;
}

public class AeropuertoDto
{
    public int IdAeropuerto { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Ciudad { get; set; }

    public string? Pais { get; set; }
}

public class AsientoDto
{
    public int IdAsiento { get; set; }

    public string NumeroAsiento { get; set; } = string.Empty;

    public string Clase { get; set; } = string.Empty;

    public bool Disponible { get; set; }

    public decimal PrecioExtra { get; set; }

    public string? Posicion { get; set; }
}

public class PasajeroDto
{
    public int IdPasajero { get; set; }

    public int? IdCliente { get; set; }

    public string NombrePasajero { get; set; } = string.Empty;

    public string ApellidoPasajero { get; set; } = string.Empty;

    public string TipoDocumentoPasajero { get; set; } = string.Empty;

    public string NumeroDocumentoPasajero { get; set; } = string.Empty;

    public string? EmailContactoPasajero { get; set; }

    public string? TelefonoContactoPasajero { get; set; }

    public string Estado { get; set; } = string.Empty;
}

public class ReservaDto
{
    public int IdReserva { get; set; }

    public string CodigoReserva { get; set; } = string.Empty;

    public int IdCliente { get; set; }

    public int IdVuelo { get; set; }

    public decimal TotalReserva { get; set; }

    public string EstadoReserva { get; set; } = string.Empty;

    public List<ReservaDetalleDto> Detalles { get; set; } = [];
}

public class ReservaDetalleDto
{
    public int IdDetalle { get; set; }

    public int IdPasajero { get; set; }

    public int IdAsiento { get; set; }

    public decimal TotalLinea { get; set; }
}

public class ReservaClienteDto
{
    public int IdReserva { get; set; }

    public string CodigoReserva { get; set; } = string.Empty;

    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public DateTime FechaReservaUtc { get; set; }

    public decimal TotalReserva { get; set; }

    public string EstadoReserva { get; set; } = string.Empty;
}

public class ReservaDetalleClienteDto
    : ReservaClienteDto
{
    public string? ContactoEmail { get; set; }

    public List<ReservaDetallePortalDto> Detalles { get; set; } = [];
}

public class ReservaDetallePortalDto
{
    public int IdDetalle { get; set; }

    public int IdPasajero { get; set; }

    public int IdAsiento { get; set; }

    public string? NumeroAsiento { get; set; }

    public string? NombrePasajero { get; set; }
}

public class FacturaDto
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

public class BoletoDto
{
    public int IdBoleto { get; set; }

    public string CodigoBoleto { get; set; } = string.Empty;

    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public string NumeroAsiento { get; set; } = string.Empty;

    public string Clase { get; set; } = string.Empty;

    public decimal PrecioFinal { get; set; }

    public string EstadoBoleto { get; set; } = string.Empty;

    public string CodigoReserva { get; set; } = string.Empty;
}

public class PagoReservaResultDto
{
    public int IdReserva { get; set; }

    public string CodigoReserva { get; set; } = string.Empty;

    public string EstadoReserva { get; set; } = string.Empty;

    public decimal TotalReserva { get; set; }

    public string Mensaje { get; set; } = "Pago procesado correctamente.";
}
