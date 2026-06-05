using Marketplace.GraphQL.Bff.GraphQL.Types;
using Marketplace.GraphQL.Bff.Integrations.Models;

namespace Marketplace.GraphQL.Bff.GraphQL;

public static class MarketplaceMapper
{
    public static VueloDto ToVueloDto(
        RestVueloItem source)
    {
        return new VueloDto
        {
            IdVuelo = source.IdVuelo,
            NumeroVuelo = source.NumeroVuelo,
            CodigoIataOrigen = source.Origen?.CodigoIata ?? string.Empty,
            NombreAeropuertoOrigen = source.Origen?.Nombre ?? string.Empty,
            CodigoIataDestino = source.Destino?.CodigoIata ?? string.Empty,
            NombreAeropuertoDestino = source.Destino?.Nombre ?? string.Empty,
            FechaHoraSalida = source.FechaHoraSalida,
            FechaHoraLlegada = source.FechaHoraLlegada,
            DuracionMin = source.DuracionMin,
            NumEscalas = source.NumEscalas,
            PrecioBase = source.PrecioBase,
            PrecioTotal = source.PrecioTotal,
            AsientosDisponibles = source.AsientosDisponibles,
            EstadoVuelo = source.EstadoVuelo
        };
    }

    public static VueloDetalleDto ToVueloDetalleDto(
        RestVueloDetalle source)
    {
        return new VueloDetalleDto
        {
            IdVuelo = source.IdVuelo,
            NumeroVuelo = source.NumeroVuelo,
            CodigoIataOrigen = source.Origen?.CodigoIata ?? string.Empty,
            NombreAeropuertoOrigen = source.Origen?.Nombre ?? string.Empty,
            CodigoIataDestino = source.Destino?.CodigoIata ?? string.Empty,
            NombreAeropuertoDestino = source.Destino?.Nombre ?? string.Empty,
            FechaHoraSalida = source.FechaHoraSalida,
            FechaHoraLlegada = source.FechaHoraLlegada,
            DuracionMin = source.DuracionMin,
            PrecioBase = source.PrecioBase,
            CapacidadTotal = source.CapacidadTotal,
            EstadoVuelo = source.EstadoVuelo,
            DisponibilidadPorClase = source.DisponibilidadPorClase
                .Select(d => new DisponibilidadClaseDto
                {
                    Clase = d.Clase,
                    AsientosDisponibles = d.AsientosDisponibles,
                    PrecioBase = d.PrecioBase
                })
                .ToList()
        };
    }

    public static EscalaDto ToEscalaDto(
        RestEscalaItem source)
    {
        return new EscalaDto
        {
            IdEscala = source.IdEscala,
            Orden = source.Orden,
            CodigoIata = source.Aeropuerto?.CodigoIata ?? string.Empty,
            NombreAeropuerto = source.Aeropuerto?.Nombre ?? string.Empty,
            FechaHoraLlegada = source.FechaHoraLlegada,
            FechaHoraSalida = source.FechaHoraSalida,
            DuracionMin = source.DuracionMin,
            TipoEscala = source.TipoEscala
        };
    }

    public static AsientoDto ToAsientoDto(
        RestAsientoItem source)
    {
        return new AsientoDto
        {
            IdAsiento = source.IdAsiento,
            NumeroAsiento = source.NumeroAsiento,
            Clase = source.Clase,
            Disponible = source.Disponible,
            PrecioExtra = source.PrecioExtra,
            Posicion = source.Posicion
        };
    }

    public static PasajeroDto ToPasajeroDto(
        RestPasajero source)
    {
        return new PasajeroDto
        {
            IdPasajero = source.IdPasajero,
            IdCliente = source.IdCliente,
            NombrePasajero = source.NombrePasajero,
            ApellidoPasajero = source.ApellidoPasajero,
            TipoDocumentoPasajero = source.TipoDocumentoPasajero,
            NumeroDocumentoPasajero = source.NumeroDocumentoPasajero,
            EmailContactoPasajero = source.EmailContactoPasajero,
            TelefonoContactoPasajero = source.TelefonoContactoPasajero,
            Estado = source.Estado
        };
    }

    public static ReservaDto ToReservaDto(
        RestReserva source)
    {
        return new ReservaDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = source.CodigoReserva,
            IdCliente = source.IdCliente,
            IdVuelo = source.IdVuelo,
            TotalReserva = source.TotalReserva,
            EstadoReserva = source.EstadoReserva,
            Detalles = source.Detalles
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

    public static PagoReservaResultDto ToPagoReservaResultDto(
        RestReserva source)
    {
        return new PagoReservaResultDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = source.CodigoReserva,
            EstadoReserva = source.EstadoReserva,
            TotalReserva = source.TotalReserva
        };
    }

    public static ReservaClienteDto ToReservaClienteDto(
        RestReservaPortal source)
    {
        return new ReservaClienteDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = source.CodigoReserva,
            IdVuelo = source.IdVuelo,
            NumeroVuelo = source.NumeroVuelo,
            FechaReservaUtc = source.FechaReservaUtc,
            TotalReserva = source.TotalReserva,
            EstadoReserva = source.EstadoReserva
        };
    }

    public static ReservaDetalleClienteDto ToReservaDetalleClienteDto(
        RestReservaPortal source)
    {
        return new ReservaDetalleClienteDto
        {
            IdReserva = source.IdReserva,
            CodigoReserva = source.CodigoReserva,
            IdVuelo = source.IdVuelo,
            NumeroVuelo = source.NumeroVuelo,
            FechaReservaUtc = source.FechaReservaUtc,
            TotalReserva = source.TotalReserva,
            EstadoReserva = source.EstadoReserva,
            ContactoEmail = source.ContactoEmail,
            Detalles = source.Detalles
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

    public static FacturaDto ToFacturaDto(
        RestFacturaPortal source)
    {
        return new FacturaDto
        {
            IdFactura = source.IdFactura,
            NumeroFactura = source.NumeroFactura,
            CodigoReserva = source.CodigoReserva,
            FechaEmision = source.FechaEmision,
            Subtotal = source.Subtotal,
            ValorIva = source.ValorIva,
            Total = source.Total,
            EstadoFactura = source.EstadoFactura
        };
    }

    public static BoletoDto ToBoletoDto(
        RestBoletoPortal source)
    {
        return new BoletoDto
        {
            IdBoleto = source.IdBoleto,
            CodigoBoleto = source.CodigoBoleto,
            IdVuelo = source.IdVuelo,
            NumeroVuelo = source.NumeroVuelo,
            NumeroAsiento = source.NumeroAsiento,
            Clase = source.Clase,
            PrecioFinal = source.PrecioFinal,
            EstadoBoleto = source.EstadoBoleto,
            CodigoReserva = source.CodigoReserva
        };
    }
}
