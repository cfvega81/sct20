using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaElectronicaCanceladum
{
    public int Id { get; set; }

    public int FacturaElectronicaId { get; set; }

    public int? FacturaId { get; set; }

    public string Uuid { get; set; } = null!;

    public string Cfdi { get; set; } = null!;

    public string FechaEmision { get; set; } = null!;

    public string Leyenda { get; set; } = null!;

    public string SelloCfd { get; set; } = null!;

    public string NumeroSat { get; set; } = null!;

    public string SelloSat { get; set; } = null!;

    public string CadenaOriginal { get; set; } = null!;

    public string CadenaOriginalTimbre { get; set; } = null!;

    public byte[] CodigoQr { get; set; } = null!;

    public bool ComprobanteEnviado { get; set; }

    public string NumeroCfd { get; set; } = null!;

    public string RegimenFiscal { get; set; } = null!;

    public string FormaPago { get; set; } = null!;

    public string TipoComprobante { get; set; } = null!;

    public string MetodoPago { get; set; } = null!;

    public string CuentaPago { get; set; } = null!;

    public string Moneda { get; set; } = null!;

    public string TipoCambio { get; set; } = null!;

    public int? NotaCreditoId { get; set; }

    public string CondicionesDePago { get; set; } = null!;

    public int? RelacionadoId { get; set; }

    public string? TipoRelacion { get; set; }
}
}