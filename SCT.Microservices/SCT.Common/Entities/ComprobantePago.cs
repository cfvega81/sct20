using System;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class ComprobantePago
{
	public int ComprobantePagoId { get; set; }
	public Guid UUID_Comprobante { get; set; }
	public Guid UUID_Pago { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal Importe { get; set; }
	public decimal Descuento { get; set; }
	public decimal Retenciones { get; set; }
	public decimal Traslados { get; set; }
	public decimal Total { get; set; }
    public decimal SaldoNuevo { get; set; }
	public int Parcialidad { get; set; }
	public TimeSpan HoraRegistro { get; set; }
    public int FechaRegistroId { get; set; }
    public int FechaPagoId { get; set; }
    public string Referencia { get; set; }
    public string Token { get; set; }
    public ComprobantePagoEstatus Estatus { get; set; }
	public Comprobante Comprobante { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public DimensionFecha FechaPago { get; set; }
    public Session Sesion { get; set; }
}
