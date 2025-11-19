using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class SocioMigrado
{
    public int SocioId { get; set; }

    public int Numero { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string ApellidoMaterno { get; set; } = null!;

    public DateTime FechaAlta { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string NumeroExterior { get; set; } = null!;

    public string NumeroInterior { get; set; } = null!;

    public string Colonia { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public int EstadoId { get; set; }

    public string Rfc { get; set; } = null!;

    public string CodigoPostal { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public DateTime? FechaEntregaCarta { get; set; }

    public string? VerificoEntregaCarta { get; set; }

    public string CorreoElectronico { get; set; } = null!;

    public bool CartaEntregada { get; set; }

    public bool CartaImpresa { get; set; }

    public byte Estatus { get; set; }

    public string? CuentaContable { get; set; }
}
}