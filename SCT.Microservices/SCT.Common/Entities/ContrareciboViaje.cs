using System;
using System.Collections.Generic;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class ContrareciboViaje
{
	public int ContrareciboViajeId { get; set; }
	public int Folio { get; set; }
	public string Serie { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
	public int SocioId { get; set; }
	public int ClienteId { get; set; }
	public string Descripcion { get; set; }
	public decimal Cantidad { get; set; }
	public decimal PrecioUnidad { get; set; }
	public decimal SubTotal { get; set; }
	public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
	public Estatus Estatus { get; set; }
	public string Token { get; set; }
	public ICollection<ContrareciboViajeDetalle> Detalle { get; set; }
	public List<ContrareciboViajeImpuesto> Impuestos { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Socio Socio { get; set; }
	public Cliente Cliente { get; set; }
	public Session Sesion { get; set; }
}
