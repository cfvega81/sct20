using System;

namespace SCT.Common.Entities;

public class CuotaCancelada
{
	public int CuotaId { get; set; }
	public string Token { get; set; }
    public int AuthorizationId { get; set; }
    public int FechaCancelacionId { get; set; }
	public TimeSpan HoraCancelacion { get; set; }
	public string Motivo { get; set; }
	public Cuota Cuota { get; set; }
	public Session Sesion { get; set; }
	public Authorization Autorizacion { get; set; }
	public DimensionFecha FechaCancelacion { get; set; }
}
