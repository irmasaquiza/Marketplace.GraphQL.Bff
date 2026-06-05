using Marketplace.GraphQL.Bff.GraphQL.Types;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.GraphQL;

public static class MarketplaceMapper
{
    public static VueloDto ToVueloDto(RestVueloItem source)
    {
        return new VueloDto
        {
            IdVuelo = source.IdVuelo,
            NumeroVuelo = MarketplaceMappingHelpers.SafeString(source.NumeroVuelo, $"VUELO-{source.IdVuelo}"),
            CodigoIataOrigen = MarketplaceMappingHelpers.SafeString(source.Origen?.CodigoIata),
            NombreAeropuertoOrigen = MarketplaceMappingHelpers.SafeString(source.Origen?.Nombre),
            CodigoIataDestino = MarketplaceMappingHelpers.SafeString(source.Destino?.CodigoIata),
            NombreAeropuertoDestino = MarketplaceMappingHelpers.SafeString(source.Destino?.Nombre),
            FechaHoraSalida = source.FechaHoraSalida,
            FechaHoraLlegada = source.FechaHoraLlegada,
            DuracionMin = source.DuracionMin,
            NumEscalas = source.NumEscalas,
            PrecioBase = source.PrecioBase,
            PrecioTotal = source.PrecioTotal,
            AsientosDisponibles = source.AsientosDisponibles,
            EstadoVuelo = MarketplaceMappingHelpers.SafeString(source.EstadoVuelo, "PROGRAMADO")
        };
    }

    public static VueloDetalleDto ToVueloDetalleDto(RestVueloDetalle source)
    {
        return new VueloDetalleDto
        {
            IdVuelo = source.IdVuelo,
            NumeroVuelo = MarketplaceMappingHelpers.SafeString(source.NumeroVuelo, $"VUELO-{source.IdVuelo}"),
            CodigoIataOrigen = MarketplaceMappingHelpers.SafeString(source.Origen?.CodigoIata),
            NombreAeropuertoOrigen = MarketplaceMappingHelpers.SafeString(source.Origen?.Nombre),
            CodigoIataDestino = MarketplaceMappingHelpers.SafeString(source.Destino?.CodigoIata),
            NombreAeropuertoDestino = MarketplaceMappingHelpers.SafeString(source.Destino?.Nombre),
            FechaHoraSalida = source.FechaHoraSalida,
            FechaHoraLlegada = source.FechaHoraLlegada,
            DuracionMin = source.DuracionMin,
            PrecioBase = source.PrecioBase,
            CapacidadTotal = source.CapacidadTotal,
            EstadoVuelo = MarketplaceMappingHelpers.SafeString(source.EstadoVuelo, "PROGRAMADO"),
            DisponibilidadPorClase = MarketplaceMappingHelpers.SafeList(source.DisponibilidadPorClase)
                .Select(d => new DisponibilidadClaseDto
                {
                    Clase = MarketplaceMappingHelpers.SafeString(d.Clase, "ECONOMICA"),
                    AsientosDisponibles = d.AsientosDisponibles,
                    PrecioBase = d.PrecioBase
                })
                .ToList()
        };
    }

    public static EscalaDto ToEscalaDto(RestEscalaItem source)
    {
        return new EscalaDto
        {
            IdEscala = source.IdEscala,
            Orden = source.Orden,
            CodigoIata = MarketplaceMappingHelpers.SafeString(source.Aeropuerto?.CodigoIata),
            NombreAeropuerto = MarketplaceMappingHelpers.SafeString(source.Aeropuerto?.Nombre),
            FechaHoraLlegada = source.FechaHoraLlegada,
            FechaHoraSalida = source.FechaHoraSalida,
            DuracionMin = source.DuracionMin,
            TipoEscala = MarketplaceMappingHelpers.SafeString(source.TipoEscala, "ESCALA")
        };
    }

    public static AsientoDto ToAsientoDto(RestAsientoItem source)
    {
        return new AsientoDto
        {
            IdAsiento = source.IdAsiento,
            NumeroAsiento = MarketplaceMappingHelpers.SafeString(source.NumeroAsiento, $"{source.IdAsiento}"),
            Clase = MarketplaceMappingHelpers.SafeString(source.Clase, "ECONOMICA"),
            Disponible = source.Disponible,
            PrecioExtra = source.PrecioExtra,
            Posicion = source.Posicion
        };
    }

    public static AeropuertoDto ToAeropuertoDto(RestAeropuertoItem source)
    {
        return new AeropuertoDto
        {
            IdAeropuerto = source.IdAeropuerto,
            CodigoIata = MarketplaceMappingHelpers.SafeString(source.CodigoIata),
            Nombre = MarketplaceMappingHelpers.SafeString(source.Nombre, "Aeropuerto"),
            Ciudad = source.Ciudad?.Nombre,
            Pais = source.Pais?.Nombre
        };
    }

    public static PasajeroDto ToPasajeroDto(RestPasajero source)
    {
        return new PasajeroDto
        {
            IdPasajero = source.IdPasajero,
            IdCliente = source.IdCliente,
            NombrePasajero = MarketplaceMappingHelpers.SafeString(source.NombrePasajero, "Pasajero"),
            ApellidoPasajero = MarketplaceMappingHelpers.SafeString(source.ApellidoPasajero),
            TipoDocumentoPasajero = MarketplaceMappingHelpers.SafeString(source.TipoDocumentoPasajero, "CEDULA"),
            NumeroDocumentoPasajero = MarketplaceMappingHelpers.SafeString(source.NumeroDocumentoPasajero),
            EmailContactoPasajero = source.EmailContactoPasajero,
            TelefonoContactoPasajero = source.TelefonoContactoPasajero,
            Estado = MarketplaceMappingHelpers.SafeString(source.Estado, "ACTIVO")
        };
    }

    public static ReservaDto ToReservaDto(RestReserva source)
    {
        return new ReservaDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva, $"RES-{source.IdReserva}"),
            IdCliente = source.IdCliente,
            IdVuelo = source.IdVuelo,
            TotalReserva = source.TotalReserva,
            EstadoReserva = MarketplaceMappingHelpers.SafeString(source.EstadoReserva, "PEN"),
            Detalles = MarketplaceMappingHelpers.SafeList(source.Detalles)
                .Select(d => new ReservaDetalleDto
                {
                    IdDetalle = d.IdDetalle,
                    IdPasajero = d.IdPasajero,
                    IdAsiento = d.IdAsiento,
                    TotalLinea = d.TotalLinea
                })
                .ToList()
        };
    }

    public static PagoReservaResultDto ToPagoReservaResultDto(RestReserva source)
    {
        return new PagoReservaResultDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva, $"RES-{source.IdReserva}"),
            EstadoReserva = MarketplaceMappingHelpers.SafeString(source.EstadoReserva, "EMI"),
            TotalReserva = source.TotalReserva,
            Mensaje = "Pago procesado correctamente."
        };
    }

    public static ReservaClienteDto ToReservaClienteDto(RestReservaPortal source)
    {
        return new ReservaClienteDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva, $"RES-{source.IdReserva}"),
            IdVuelo = source.IdVuelo,
            NumeroVuelo = MarketplaceMappingHelpers.SafeString(source.NumeroVuelo, $"VUELO-{source.IdVuelo}"),
            FechaReservaUtc = source.FechaReservaUtc,
            TotalReserva = source.TotalReserva,
            EstadoReserva = MarketplaceMappingHelpers.SafeString(source.EstadoReserva, "PEN")
        };
    }

    public static ReservaDetalleClienteDto ToReservaDetalleClienteDto(RestReservaPortal source)
    {
        return new ReservaDetalleClienteDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva, $"RES-{source.IdReserva}"),
            IdVuelo = source.IdVuelo,
            NumeroVuelo = MarketplaceMappingHelpers.SafeString(source.NumeroVuelo, $"VUELO-{source.IdVuelo}"),
            FechaReservaUtc = source.FechaReservaUtc,
            TotalReserva = source.TotalReserva,
            EstadoReserva = MarketplaceMappingHelpers.SafeString(source.EstadoReserva, "PEN"),
            ContactoEmail = source.ContactoEmail,
            Detalles = MarketplaceMappingHelpers.SafeList(source.Detalles)
                .Select(d => new ReservaDetallePortalDto
                {
                    IdDetalle = d.IdDetalle,
                    IdPasajero = d.IdPasajero,
                    IdAsiento = d.IdAsiento,
                    NumeroAsiento = d.NumeroAsiento,
                    NombrePasajero = d.NombrePasajero
                })
                .ToList()
        };
    }

    public static FacturaDto ToFacturaDto(RestFacturaPortal source)
    {
        return new FacturaDto
        {
            IdFactura = source.IdFactura,
            NumeroFactura = MarketplaceMappingHelpers.SafeString(source.NumeroFactura, $"FAC-{source.IdFactura}"),
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva),
            FechaEmision = source.FechaEmision,
            Subtotal = source.Subtotal,
            ValorIva = source.ValorIva,
            Total = source.Total,
            EstadoFactura = MarketplaceMappingHelpers.SafeString(source.EstadoFactura, "EMITIDA")
        };
    }

    public static BoletoDto ToBoletoDto(RestBoletoPortal source)
    {
        return new BoletoDto
        {
            IdBoleto = source.IdBoleto,
            CodigoBoleto = MarketplaceMappingHelpers.SafeString(source.CodigoBoleto, $"BOL-{source.IdBoleto}"),
            IdVuelo = source.IdVuelo,
            NumeroVuelo = MarketplaceMappingHelpers.SafeString(source.NumeroVuelo, $"VUELO-{source.IdVuelo}"),
            NumeroAsiento = MarketplaceMappingHelpers.SafeString(source.NumeroAsiento),
            Clase = MarketplaceMappingHelpers.SafeString(source.Clase, "ECONOMICA"),
            PrecioFinal = source.PrecioFinal,
            EstadoBoleto = MarketplaceMappingHelpers.SafeString(source.EstadoBoleto, "EMITIDO"),
            CodigoReserva = MarketplaceMappingHelpers.SafeString(source.CodigoReserva)
        };
    }
}
