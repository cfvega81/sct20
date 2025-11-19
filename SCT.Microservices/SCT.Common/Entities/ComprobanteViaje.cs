using System;

namespace SCT.Common.Entities;

public class ComprobanteViaje
{
	public int ComprobanteViajeId { get; set; }
	public Guid UUID { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
	public string Token { get; set; }
	public int ContrareciboViajeId { get; set; }
	public int ContrareciboViajeDetalleId { get; set; }
	public int ClienteId { get; set; }
	public int SocioId { get; set; }
	public int PermisoId { get; set; }
	public int CamionId { get; set; }
    public string Placas { get; set; }
    public string Rfc { get; set; }
    public Comprobante Comprobante { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Session Sesion { get; set; }
	public ContrareciboViaje ContrareciboViaje { get; set; }
	public ContrareciboViajeDetalle ContrareciboViajeDetalle { get; set; }
	public Cliente Cliente { get; set; }
	public Socio Socio { get; set; }
	public Permiso Permiso { get; set; }
	public Camion Camion { get; set; }

    public override string ToString()
    {
        return $"{SocioId} - {CamionId} - {Rfc} - {Placas}";
    }
}
