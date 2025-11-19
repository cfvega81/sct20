using System.Collections.Generic;

namespace SCT.Common.Models.Operations;

public class CalcularContrareciboViajeModel
{
    public decimal SubTotal { get; set; }
    public decimal Descuento { get; set; }
	public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
    public bool CalcularRetencion { get; set; }

    public int[] Detalle { get; set; }

	public List<ImpuestoModel> Retenciones { get; set; } = new List<ImpuestoModel>();
	public List<ImpuestoModel> Traslados { get; set; } = new List<ImpuestoModel>();

}

public class ImpuestoModel
{
    public string Impuesto { get; set; }
    public string TipoImpuesto { get; set; }
    public decimal TasaOCuota { get; set; }
}
