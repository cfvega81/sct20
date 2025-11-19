using System;

namespace SCT.Common.Models.Pagination;

public class CajaPaginated
{
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public string Concepto { get; set; }
    public decimal Importe { get; set; }
    public TipoMovimientoCaja Tipo { get; set; }
}
