using System;

namespace SCT.Common.Models.Pagination;

public class LiquidacionPaginated
{
    public int LiquidacionId { get; set; }
    public string Folio { get; set; }
    public int SocioId { get; set; }
    public string Socio { get; set; }
    public DateTime Fecha { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Importe { get; set; }
    public Estatus Estatus { get; set; }

}
