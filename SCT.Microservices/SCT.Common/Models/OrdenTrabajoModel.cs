using System;

namespace SCT.Common.Models;

public class OrdenTrabajoModel
{
	public int ClienteId { get; set; }
	public string RazonSocial { get; set; }
	public string Rfc { get; set; }
	public int Folio { get; set; }
	public int Id { get; set; }
	public string Serie { get; set; }
	public int FechaRegistroId { get; set; }
	public DateTime Fecha { get; set; }
	public decimal SubTotal { get; set; }
	public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
}
