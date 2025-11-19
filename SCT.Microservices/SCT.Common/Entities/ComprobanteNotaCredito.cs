using SCT.Common.Models;
using System;

namespace SCT.Common.Entities;

public class ComprobanteNotaCredito
{
    public int ComprobanteNotaCreditoId { get; set; }
    public Guid UUID_Comprobante { get; set; }
    public Guid UUID_NotaCredito { get; set; }
    public int NotaCreditoId { get; set; }
    public decimal Importe { get; set; }
    public TimeSpan HoraRegistro { get; set; }
    public int FechaPagoId { get; set; }
    public int FechaRegistroId { get; set; }
    public string Token { get; set; }
    public Estatus Estatus { get; set; }

    public Comprobante Comprobante { get; set; }
    public Comprobante ComprobanteNC { get; set; }
    public NotaCredito NotaCredito { get; set; }
    public DimensionFecha FechaPago { get; set; }
    public DimensionFecha FechaRegistro { get; set; }
    public Session Sesion { get; set; }
}
