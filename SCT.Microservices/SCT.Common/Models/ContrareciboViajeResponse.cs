using System;

namespace SCT.Common.Models;

public class ContrareciboViajeResponse
{
	public int ClienteId { get; set; }

	public string Folio { get; set; }

	public DateTime Fecha { get; set; }

	public int SocioId { get; set; }

	public string SocioRazonSocial { get; set; }

	public string Descripcion { get; set; }

	public decimal Cantidad { get; set; }

	public decimal PrecioUnidad { get; set; }

	public decimal SubTotal { get; set; }

	public decimal ImpuestosTrasladados { get; set; }

	public decimal ImpuestosRetenidos { get; set; }

	public decimal Total { get; set; }

	public int ContrareciboViajeId { get; set; }
}
