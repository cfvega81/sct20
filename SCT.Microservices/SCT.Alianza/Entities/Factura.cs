using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Factura
{
    public int FacturaId { get; set; }

    public string FolioFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public int? ClienteId { get; set; }

    public int? SocioId { get; set; }

    public decimal PorcentajeIva { get; set; }

    public bool TieneRetencion { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public decimal PorcentajeAlianza { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal Total { get; set; }

    public string TotalEnLetra { get; set; } = null!;

    public bool Impresa { get; set; }

    public bool FacturaPagada { get; set; }

    public decimal TotalPagado { get; set; }

    public decimal TotalRestante { get; set; }

    public DateTime? FechaUltimoPago { get; set; }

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

    public byte Tipo { get; set; }

    public byte Estatus { get; set; }

    public string? Notas { get; set; }

}
}