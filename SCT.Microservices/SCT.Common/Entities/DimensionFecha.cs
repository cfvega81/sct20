using System;

namespace SCT.Common.Entities;

public class DimensionFecha
{
	public int DimensionFechaId { get; set; }
	public DateTime Fecha { get; set; }
	public short Anio { get; set; }
	public short Mes { get; set; }
	public short Dia { get; set; }
	public short Semana { get; set; }
	public short SemanaDia { get; set; }
	public short Bimestre { get; set; }
	public short Trimestre { get; set; }
	public short Cuatrimestre { get; set; }
	public short Semestre { get; set; }
	public string MesNombre { get; set; }
	public string DiaNombre { get; set; }
}
