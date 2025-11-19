using System;
using System.Net.NetworkInformation;

namespace SCT.Common.Models.Pagination;

public class ComprobanteModel
{
	public Guid Uuid { get; set; }
	public string Folio { get; set; }
	public string Serie { get; set; }
	public string RazonSocial { get; set; }
	public DateTime Fecha { get; set; }
	public string Atencion { get; set; }
	public string Telefono { get; set; }
	public ComprobanteEstatus Estatus { get; set; }
	public ComprobantePagoModelEstatus EstatusPago { get; set; }
	public decimal Total { get; set; }
    public int IdReceptor { get; set; }
}

public class ComprobanteNewModel
{
    public Guid Uuid { get; set; }
    public string Folio { get; set; }
    public string Serie { get; set; }
    public string RazonSocial { get; set; }
    public DateTime Fecha { get; set; }
    public string Atencion { get; set; }
    public string Telefono { get; set; }
    public ComprobanteEstatus Estatus { get; set; }
    public ComprobantePagoModelEstatus EstatusPago { get; set; }
    public decimal Total { get; set; }
    public int IdReceptor { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
}

public class ComprobantesPorte
{
    public Guid uuid {get; set; }
    public string folio {get; set;}
    public string serie {get; set;}
    public int id {get; set;}
    public string razon_social {get; set;}
    public DateTimeOffset fecha {get; set;}
    public string atencion {get; set;}
    public string telefono {get; set;}
    public ComprobanteEstatus estatus {get; set;}
    public ComprobantePagoEstatus estatus_pago {get; set;}
    public decimal total {get; set;}
    public int cliente_id { get; set; }
}
