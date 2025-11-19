using System;

namespace SCT.Common.Models;

public class ContrareciboViajePadreHijoResponse
{
	public int ClienteId { get; set; }
	public string Folio { get; set; }
	public DateTime Fecha { get; set; }
	public int SocioId { get; set; }
	public string SocioRazonSocial { get; set; }
	public string Descripcion { get; set; }
	public int ContrareciboViajeId { get; set; }
	public int ContrareciboViajeDetalleId { get; set; }
	public int CamionId { get; set; }
	public string Camion { get; set; }
	public int PermisoId { get; set; }
	public string Permiso { get; set; }
	public string Referencia { get; set; }
	public string DescripcionViaje { get; set; }

	public decimal Cantidad { get; set; }
	public decimal PrecioUnidad { get; set; }
	public decimal SubTotal { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal ImpuestosRetenidos { get; set; }
	public decimal Total { get; set; }
}
