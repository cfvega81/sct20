using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class NotaCredito
{
    public int NotaCreditoId { get; set; }

    public string Folio { get; set; } = null!;

    public int? ClienteId { get; set; }

    public byte Estatus { get; set; }

    public DateTime Fecha { get; set; }

    public decimal SubTotal { get; set; }

    public decimal Total { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal PorcentajeIva { get; set; }

    public decimal PorcentajeRetencion { get; set; }

    public bool TieneRetencion { get; set; }

    public string? Notas { get; set; }

    public string TotalEnLetra { get; set; } = null!;

    public bool Impresa { get; set; }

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

    public string MetodoDePago { get; set; } = null!;

}
}