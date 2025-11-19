using System;

namespace SCT.Common.Entities;

public class CuotaRevision
{
	public int CuotaId { get; set; }

	public int FechaRegistroId { get; set; }

	public TimeSpan HoraRegistro { get; set; }

	public string Token { get; set; }

	public Cuota Cuota { get; set; }

	public DimensionFecha FechaRegistro { get; set; }

	public Session Sesion { get; set; }
}
