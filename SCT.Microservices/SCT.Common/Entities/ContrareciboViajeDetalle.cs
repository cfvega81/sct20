using System.Collections.Generic;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class ContrareciboViajeDetalle
{
	public int ContrareciboViajeDetalleId { get; set; }
	public int ContrareciboViajeId { get; set; }
	public int FechaRegistroId { get; set; }
	public int SocioId { get; set; }
	public int ClienteId { get; set; }
	public int CamionId { get; set; }
	public int PermisoId { get; set; }
	public string Referencia { get; set; }
	public string Descripcion { get; set; }
	public decimal Cantidad { get; set; }
	public decimal PrecioUnidad { get; set; }
	public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }
    public Estatus Estatus { get; set; }
	public string Token { get; set; }
	public string Placas { get; set; }
	public string Rfc { get; set; }
    public ContrareciboViaje ContrareciboViaje { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Socio Socio { get; set; }
	public Cliente Cliente { get; set; }
	public Camion Camion { get; set; }
	public Permiso Permiso { get; set; }
	public Session Sesion { get; set; }
	public ICollection<ComprobanteViaje> Comprobantes { get; set; }
}
