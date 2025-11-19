namespace SCT.Common.Models;

public class ConsultarViajeResponse
{
	public int TotalRegistros { get; set; }

	public decimal SubTotal { get; set; }

	public decimal ImpuestosTrasladados { get; set; }

	public decimal ImpuestosRetenidos { get; set; }

	public decimal Total { get; set; }
}
public class ConsultarViajeResponse<T> : ConsultarViajeResponse where T : class
{
	public T[] Datos { get; set; }
}
