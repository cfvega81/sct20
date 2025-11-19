namespace SCT.Common.Models;

public class RegistrarContraReciboViajeResponse
{
	public int Folio { get; set; }

	public string Serie { get; set; }

	public decimal Cantidad { get; set; }

	public decimal SubTotal { get; set; }

	public decimal ImpuestosRetenidos { get; set; }

	public decimal ImpuestosTrasladados { get; set; }

	public decimal Total { get; set; }
}
