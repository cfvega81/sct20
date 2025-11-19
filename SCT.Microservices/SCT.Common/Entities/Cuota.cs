using System;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Cuota
{
	public int CuotaId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
	public int PermisoId { get; set; }
	public int SocioId { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
    public string Concepto { get; set; }
	public CuotaTipo TipoCuota { get; set; }
	public decimal Importe { get; set; }
	public CuotaEstatus Estatus { get; set; }
	public string Token { get; set; }

	public Session Sesion { get; set; }
	public Permiso Permiso { get; set; }
	public Socio Socio { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
}
