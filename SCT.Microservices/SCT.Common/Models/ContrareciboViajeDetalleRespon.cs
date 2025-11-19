namespace SCT.Common.Models;

public class ContrareciboViajeDetalleResponse
{
	public int ContrareciboViajeId { get; set; }

	public int ContrareciboViajeDetalleId { get; set; }

	public int CamionId { get; set; }

	public string Camion { get; set; }

	public int PermisoId { get; set; }

	public string Permiso { get; set; }

	public string Referencia { get; set; }

	public string Descripcion { get; set; }

	public decimal Cantidad { get; set; }

	public decimal PrecioUnidad { get; set; }

	public decimal Importe { get; set; }
}
