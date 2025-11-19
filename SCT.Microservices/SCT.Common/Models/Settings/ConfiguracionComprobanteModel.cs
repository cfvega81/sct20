using System.Collections.Generic;

namespace SCT.Common.Models.Settings;

public class ConfiguracionComprobanteModel
{
	public string Tipo { get; set; }

	public string ClaveProdServ { get; set; }

	public string ProdServ { get; set; }

    public string ClaveProdServCartaPorte { get; set; }

    public string ProdServCartaPorte { get; set; }
    
    public string ClaveUnidad { get; set; }

	public string Unidad { get; set; }
    public string Liquidacion_TipoContrato { get; set; }
    public string Liquidacion_TipoRegimen { get; set; }
    public string Liquidacion_PeriodicidadPago { get; set; }

    public List<ConfiguracionComprobanteImpuesto> Traslados { get; set; }

	public List<ConfiguracionComprobanteImpuesto> Retenciones { get; set; }

	public ConfiguracionComprobanteModel()
	{
		Traslados = new List<ConfiguracionComprobanteImpuesto>();
		Retenciones = new List<ConfiguracionComprobanteImpuesto>();
	}
}
