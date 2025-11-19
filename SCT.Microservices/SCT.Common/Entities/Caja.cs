using System;

namespace SCT.Common.Entities;

public class Caja
{
	public long CajaId { get; set; }

	public int FechaRegistroId { get; set; }

	public TimeSpan HoraRegistro { get; set; }

	public string Token { get; set; }

	public decimal Importe { get; set; }

	public string Concepto { get; set; }

	public DimensionFecha FechaRegistro { get; set; }

	public Session Sesion { get; set; }
}
