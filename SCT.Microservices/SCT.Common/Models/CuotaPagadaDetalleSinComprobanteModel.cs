using System;

namespace SCT.Common.Models;

public class CuotaPagadaDetalleSinComprobanteModel 
{
    public int CuotaId { get; set; }
    public string Folio { get; set; }
    public string Numero { get; set; }
    public string Concepto { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Importe { get; set; }
    public decimal Pagado { get; set; }
    public decimal PorPagar { get; set; }
    public decimal Descuento { get; set; }
    public int FechaId { get; set; }
    public int PermisoId { get; set; }
    public int SocioId { get; set; }
    public Guid IdPago { get; set; }
}
