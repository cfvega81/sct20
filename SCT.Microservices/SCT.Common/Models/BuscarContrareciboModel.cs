using System;

namespace SCT.Common.Models;

public class BuscarContrareciboModel
{
	public string ClienteRazonSocial { get; set; }
	public string ClienteRfc { get; set; }
	public int ClienteId { get; set; }
	public string SocioRazonSocial { get; set; }
	public string SocioRfc { get; set; }
	public int SocioId { get; set; }
	public int ContrareciboViajeId { get; set; }
	public int Folio { get; set; }
	public string Serie { get; set; }
	public int ContrareciboViajeDetalleId { get; set; }
	public string Referencia { get; set; }
	public string CamionNumero { get; set; }
	public int CamionId { get; set; }
	public int FechaId { get; set; }
	public DateTime Fecha { get; set; }
}

public class BuscarContrarecibo2Model : BuscarContrareciboModel
{
    public Estatus EstatusContrarecibo { get; set; }
    public Estatus EstatusViaje { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }  
}
