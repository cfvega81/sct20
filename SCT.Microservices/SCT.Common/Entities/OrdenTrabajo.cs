using System;
using System.Collections.Generic;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class OrdenTrabajo
{
	public int OrdenTrabajoId { get; set; }
	public int Folio { get; set; }
	public string Serie { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
	public int ClienteId { get; set; }
	public decimal SubTotal { get; set; }
	public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
	public Estatus Estatus { get; set; }
	public string Token { get; set; }
	public ICollection<OrdenTrabajoDetalle> Detalle { get; set; }
	public List<OrdenTrabajoImpuesto> Impuestos { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Cliente Cliente { get; set; }
	public Session Sesion { get; set; }
}
