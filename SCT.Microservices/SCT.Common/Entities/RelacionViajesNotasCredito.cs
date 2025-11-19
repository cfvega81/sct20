using System;

namespace SCT.Common.Entities;

public class RelacionViajesNotasCredito
{
    public int RelacionViajeNotaCreditoId { get; set; }
    public Guid Uuid { get; set; }
    public int NotaCreditoId { get; set; }
    public int ContrareciboViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int SocioId { get; set; }
    public int FechaRegistroId { get; set; }
    public TimeSpan HoraRegistro { get; set; }
    public decimal Importe { get; set; }
    public decimal Aplicado { get; set; }
    public decimal PorAplicar { get; set; }
    public string Token { get; set; }

    public Comprobante Comprobante { get; set; }
    public NotaCredito NotaCredito { get; set; }
    public ContrareciboViaje Viaje { get; set; }
    public ContrareciboViajeDetalle Detalle { get; set; }
    public Socio Socio { get; set; }
    public DimensionFecha FechaRegistro { get; set; }
    public Session CreadoPor { get; set; }
}
