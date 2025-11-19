using System;
using System.Collections.Generic;

namespace SCT.Common.Entities;

public class ReciboCuota
{
    public int ReciboCuotaId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
    public int FechaPagoId { get; set; }
    public TimeSpan HoraPago { get; set; }
    public Guid IdPago { get; set; }
    public decimal Importe { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public CuotaPagadaEstatus Estatus { get; set; }
    public string Token { get; set; }

    public ICollection<CuotaPagada> CuotasPagadas { get; set; }
    public DimensionFecha FechaPago { get; set; }
    public Session Sesion { get; set; }
}
