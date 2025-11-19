namespace SCT.Common.Models;

public class DatosComprobante
{
	public string Moneda { get; set; }
	public string FormaPago { get; set; }
	public string Cuenta { get; set; }
	public string MetodoPago { get; set; }
	public string UsoCFDI { get; set; }
    public string CondicionesDePago { get; set; }
    public string Notas { get; set; }
}
