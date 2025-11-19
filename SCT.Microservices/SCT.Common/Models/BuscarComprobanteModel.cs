using System;

namespace SCT.Common.Models;

public class BuscarComprobanteModel
{
	public Guid Uuid { get; set; }
	public string Folio { get; set; }
	public string Serie { get; set; }
	public int Id { get; set; }
	public string RazonSocial { get; set; }
    public ComprobanteEstatus Estatus { get; set; }
    public ComprobantePagoEstatus EstatusPago { get; set; }
	public string MetodoPago { get; set; }
    public string FormaPago { get; set; }
    public string Notas { get; set; }
    public DateTime Fecha { get; set; }
    public DateTime FechaTimbrado { get; set; }
    public string TipoComprobante { get; set; }
    public string Version { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
    public decimal Pagado { get; set; }
    public decimal PorPagar { get; set; }
}
