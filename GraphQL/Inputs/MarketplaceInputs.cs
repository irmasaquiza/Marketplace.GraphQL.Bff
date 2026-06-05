namespace Marketplace.GraphQL.Bff.GraphQL.Inputs;

public class BuscarVuelosInput
{
    public string Origen { get; set; } = string.Empty;

    public string Destino { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public string? Clase { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 20;
}

public class RegistrarPasajeroInput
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

public class CrearReservaInput
{
    public int? IdCliente { get; set; }

    public int IdVuelo { get; set; }

    public string? ContactoEmail { get; set; }

    public string? ContactoTelefono { get; set; }

    public string? Observaciones { get; set; }

    public decimal SubtotalReserva { get; set; }

    public decimal ValorIva { get; set; }

    public decimal TotalReserva { get; set; }

    /// <summary>
    /// Datos del pasajero a registrar en el bus si aún no existe idPasajero.
    /// </summary>
    public RegistrarPasajeroInput? Pasajero { get; set; }

    public List<CrearReservaDetalleInput> Detalles { get; set; } = [];
}

public class CrearReservaDetalleInput
{
    public int IdPasajero { get; set; }

    public RegistrarPasajeroInput? Pasajero { get; set; }

    public int IdAsiento { get; set; }

    public decimal SubtotalLinea { get; set; }

    public decimal ValorIvaLinea { get; set; }

    public decimal TotalLinea { get; set; }
}

public class PagarReservaInput
{
    public decimal CargoServicio { get; set; }

    public List<PagarReservaEquipajeInput> Equipaje { get; set; } = [];
}

public class PagarReservaEquipajeInput
{
    public int IdDetalle { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public decimal PesoKg { get; set; }

    public string? DescripcionEquipaje { get; set; }
}
