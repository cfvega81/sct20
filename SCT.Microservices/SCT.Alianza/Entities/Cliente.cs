using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Cliente
{
    public int ClienteId { get; set; }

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

    public string CorreoElectronico { get; set; } = null!;

    public byte Estatus { get; set; }

    public string? CuentaContable { get; set; }

}
}