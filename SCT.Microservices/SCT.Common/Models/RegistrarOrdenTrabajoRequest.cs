namespace SCT.Common.Models;

public class RegistrarOrdenTrabajoRequest
{
	public class RegistrarOrdenTrabajoDetalleRequest
	{
		public int ContrareciboViajeId { get; set; }

		public int ContrareciboViajeDetalleId { get; set; }
	}

	public int ClienteId { get; set; }

	public decimal SubTotal { get; set; }

	public decimal ImpuestosRetenidos { get; set; }

	public decimal ImpuestosTrasladados { get; set; }

	public decimal Total { get; set; }

	public RegistrarOrdenTrabajoDetalleRequest[] Detalle { get; set; }
}
