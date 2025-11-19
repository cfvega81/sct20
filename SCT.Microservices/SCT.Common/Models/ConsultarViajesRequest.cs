namespace SCT.Common.Models;

public class ConsultarViajesRequest
{
	public int? ClienteId { get; set; }

	public int[] Contrarecibos { get; set; }

	public int[] OrdenesTrabajo { get; set; }

	public ConsultarViajeTipo Tipo { get; set; }
}
