using System;

namespace SCT.Common.Entities;

public class CuotaPagada
{
	public int CuotaPagadaId { get; set; }
	public int ReciboCuotaId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
    public int CuotaId { get; set; }
    public decimal Importe { get; set; }
	public decimal Descuento { get; set; }
	public decimal Total { get; set; }
	public CuotaPagadaEstatus Estatus { get; set; }
    public int? AuthorizationId { get; set; }
    public long? CajaId { get; set; }


    public ReciboCuota ReciboCuota { get; set; }
    public Cuota Cuota { get; set; }
	public Authorization Autorizacion { get; set; }
	public Caja Caja { get; set; }
}
