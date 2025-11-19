namespace SCT.Common.Models.Settings;

public class ConfiguracionComprobanteImpuesto
{
	public string Impuesto { get; set; }

	public string ClaveImpuesto { get; set; }

	public decimal TasaOCuota { get; set; }

	public TipoImpuesto Tipo { get; set; }
}
