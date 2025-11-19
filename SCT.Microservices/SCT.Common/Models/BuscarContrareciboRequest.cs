using System;

namespace SCT.Common.Models;

public class BuscarContrareciboRequest
{
	public int? ClienteId { get; set; }
    public int? SocioId { get; set; }
	public int? Boleta { get; set; }
	public int? Folio { get; set; }
	public string Camion { get; set; }
	public string Pedido { get; set; }
	public DateTime? FechaDesde { get; set; }
	public DateTime? FechaHasta { get; set; }
}

public class ObtenerOptions
{
    public bool TraerHijosInactivos { get; set; }
}

public class BuscarContrareciboV2Request
{
    public int? SocioId { get; set; }
    public int? Folio { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public TipoBusqueda Tipo { get; set; }
    public ViajeEstatus Estatus { get; set; }
        
}

public enum TipoBusqueda
{
    Folio = 1,
    Socio = 2
}

public enum ViajeEstatus
{
    Todos = 0,
    Generada = 1,
    Cancelada = 2
}
