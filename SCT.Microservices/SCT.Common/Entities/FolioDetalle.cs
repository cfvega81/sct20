using System;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class FolioDetalle
{
	public string Serie { get; set; }

	public int Folio { get; set; }

	public FolioEstatus Estatus { get; set; }

	public string Descripcion { get; set; }

	public TimeSpan HoraRegistro { get; set; }

	public int FechaRegistroId { get; set; }

	public string Token { get; set; }
    public string Notas { get; set; }

    public DimensionFecha FechaRegistro { get; set; }

	public Session Sesion { get; set; }
}
