namespace SCT.Common.Entities;

public class ContrareciboViajeImpuesto
{
	public int ContrareciboViajeImpuestoId { get; set; }
	public int ContrareciboViajeId { get; set; }
	public decimal TasaOCuota { get; set; }
	public string Impuesto { get; set; }
	public string TipoImpuesto { get; set; }
    public ContrareciboViaje ContrareciboViaje { get; set; }
}
