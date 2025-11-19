namespace SCT.Common.Entities;

public class OrdenTrabajoDetalle
{
	public int OrdenTrabajoDetalleId { get; set; }
	public int OrdenTrabajoId { get; set; }
	public int ContrareciboViajeId { get; set; }
	public int ContrareciboViajeDetalleId { get; set; }
	public OrdenTrabajo OrdenTrabajo { get; set; }
	public ContrareciboViaje ContrareciboViaje { get; set; }
	public ContrareciboViajeDetalle ContrareciboViajeDetalle { get; set; }
}
