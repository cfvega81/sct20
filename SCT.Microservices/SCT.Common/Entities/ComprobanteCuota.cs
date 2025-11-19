using System;
using System.Collections;
using System.Linq;

namespace SCT.Common.Entities;

public class ComprobanteCuota
{
	public int ComprobanteCuotaId { get; set; }
	public Guid UUID { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
	public string Token { get; set; }
	public int CuotaId { get; set; }
	public int SocioId { get; set; }
	public int PermisoId { get; set; }
	public Comprobante Comprobante { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Session Sesion { get; set; }
	public Cuota Cuota { get; set; }
	public Socio Socio { get; set; }
	public Permiso Permiso { get; set; }
}
