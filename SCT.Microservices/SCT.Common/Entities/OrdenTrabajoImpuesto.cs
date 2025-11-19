namespace SCT.Common.Entities;

public class OrdenTrabajoImpuesto
{
	public int OrdenTrabajoImpuestoId { get; set; }
	public int OrdenTrabajoId { get; set; }
	public decimal PorcentajeImpuesto { get; set; }
	public string TipoImpuesto { get; set; }
	public OrdenTrabajo OrdenTrabajo { get; set; }
}
