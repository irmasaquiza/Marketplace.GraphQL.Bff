namespace Marketplace.GraphQL.Bff.Integrations.Models;

public class RestVueloBuscarResponse
{
    public RestVueloBuscarMeta? Meta { get; set; }

    public List<RestVueloItem> Data { get; set; } = [];
}

public class RestVueloBuscarMeta
{
    public int Total { get; set; }

    public int Page { get; set; }

    public int Limit { get; set; }

    public string? Moneda { get; set; }
}

public class RestVueloItem
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public RestAeropuertoCorto? Origen { get; set; }

    public RestAeropuertoCorto? Destino { get; set; }

    public DateTime FechaHoraSalida { get; set; }

    public DateTime FechaHoraLlegada { get; set; }

    public int DuracionMin { get; set; }

    public int NumEscalas { get; set; }

    public string? ClaseSolicitada { get; set; }

    public decimal PrecioBase { get; set; }

    public decimal PrecioTotal { get; set; }

    public int AsientosDisponibles { get; set; }

    public string EstadoVuelo { get; set; } = string.Empty;
}

public class RestAeropuertoCorto
{
    public int IdAeropuerto { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;

    public string Pais { get; set; } = string.Empty;
}

public class RestVueloDetalle
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public RestAeropuertoDetalle? Origen { get; set; }

    public RestAeropuertoDetalle? Destino { get; set; }

    public DateTime FechaHoraSalida { get; set; }

    public DateTime FechaHoraLlegada { get; set; }

    public int DuracionMin { get; set; }

    public decimal PrecioBase { get; set; }

    public int CapacidadTotal { get; set; }

    public string EstadoVuelo { get; set; } = string.Empty;

    public List<RestDisponibilidadClase> DisponibilidadPorClase { get; set; } = [];
}

public class RestAeropuertoDetalle
{
    public int IdAeropuerto { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;
}

public class RestDisponibilidadClase
{
    public string Clase { get; set; } = string.Empty;

    public int AsientosDisponibles { get; set; }

    public decimal PrecioBase { get; set; }
}

public class RestEscalasResponse
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public int NumEscalas { get; set; }

    public List<RestEscalaItem> Escalas { get; set; } = [];
}

public class RestEscalaItem
{
    public int IdEscala { get; set; }

    public int Orden { get; set; }

    public RestAeropuertoEscala? Aeropuerto { get; set; }

    public DateTime FechaHoraLlegada { get; set; }

    public DateTime FechaHoraSalida { get; set; }

    public int DuracionMin { get; set; }

    public string TipoEscala { get; set; } = string.Empty;
}

public class RestAeropuertoEscala
{
    public int IdAeropuerto { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;

    public string Pais { get; set; } = string.Empty;
}

public class RestAsientosResponse
{
    public int IdVuelo { get; set; }

    public string NumeroVuelo { get; set; } = string.Empty;

    public List<RestAsientoItem> Asientos { get; set; } = [];
}

public class RestAsientoItem
{
    public int IdAsiento { get; set; }

    public string NumeroAsiento { get; set; } = string.Empty;

    public string Clase { get; set; } = string.Empty;

    public bool Disponible { get; set; }

    public decimal PrecioExtra { get; set; }

    public string? Posicion { get; set; }
}

public class RestAeropuertoCiudad
{
    public string Nombre { get; set; } = string.Empty;
}

public class RestAeropuertoPais
{
    public string Nombre { get; set; } = string.Empty;
}

public class RestAeropuertoItem
{
    public int IdAeropuerto { get; set; }

    public string CodigoIata { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public RestAeropuertoCiudad? Ciudad { get; set; }

    public RestAeropuertoPais? Pais { get; set; }
}
