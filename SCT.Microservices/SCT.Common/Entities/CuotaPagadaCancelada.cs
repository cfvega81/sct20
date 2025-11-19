using System;

namespace SCT.Common.Entities;

public class CuotaPagadaCancelada
{
    public int CuotaPagadaId { get; set; }
    public int CuotaId { get; set; }
    public int FechaCancelacionId { get; set; }
    public TimeSpan HoraCancelacion { get; set; }
    public decimal Importe { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public string Token { get; set; }
    public int? DescuentoAuthorizationId { get; set; }
    public int AuthorizationId { get; set; }
    public string Motivo { get; set; }
    public long? CajaId { get; set; }
    public CuotaPagada CuotaPagada { get; set; }
    public Cuota Cuota { get; set; }
    public DimensionFecha FechaCancelacion { get; set; }
    public Session Sesion { get; set; }
    public Authorization DescuentoAutorizacion { get; set; }
    public Authorization Autorizacion { get; set; }
    public Caja Caja { get; set; }
}
