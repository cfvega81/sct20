using System;

namespace SCT.Common.Entities;

public class ComprobanteCancelado
{
	public Guid UUID { get; set; }
	public int Status { get; set; }
	public string StatusUUID { get; set; }
	public string MotivoCancelacion { get; set; }
	public string Mensaje { get; set; }
	public string Token { get; set; }
	public int AuthorizationId { get; set; }
    public int FechaCancelacionId { get; set; }
	public TimeSpan HoraCancelacion { get; set; }
	public string Motivo { get; set; }
	public Comprobante Comprobante { get; set; }
	public Session Sesion { get; set; }
	public Authorization Autorizacion { get; set; }
	public DimensionFecha FechaCancelacion { get; set; }
}
