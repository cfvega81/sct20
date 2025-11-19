namespace SCT.Common.Models;

public class CajaRequest
{
    public string Concepto { get; set; }
    public decimal Importe { get; set; }
    public TipoMovimientoCaja Tipo { get; set; }
}
