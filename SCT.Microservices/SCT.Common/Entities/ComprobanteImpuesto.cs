using System;

namespace SCT.Common.Entities;

public class ComprobanteImpuesto
{
    public int ComprobanteImpuestoId { get; set; }
    public Guid UUID { get; set; }
    public decimal TasaOCuota { get; set; }
    public string Impuesto { get; set; }
    public string TipoImpuesto { get; set; }
    public Comprobante Comprobante { get; set; }
}
