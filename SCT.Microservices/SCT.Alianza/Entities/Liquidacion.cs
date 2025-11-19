using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Liquidacion
{
    public int LiquidacionId { get; set; }

    public string LiquidacionFolio { get; set; } = null!;

    public int FacturaId { get; set; }

    public int? SocioId { get; set; }

    public int ChequeId { get; set; }

    public long FechaGeneracion { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string ApellidoMaterno { get; set; } = null!;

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

    public decimal Total { get; set; }

    public string TotalEnLetra { get; set; } = null!;

    public bool Impresa { get; set; }

    public byte Estatus { get; set; }

}
}