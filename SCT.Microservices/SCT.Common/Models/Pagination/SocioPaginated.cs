using System;

namespace SCT.Common.Models.Pagination;

public class SocioPaginated
{
	public int SocioId { get; set; }

	public string RazonSocial { get; set; }

	public string Rfc { get; set; }

	public string Telefono { get; set; }

	public Estatus Estatus { get; set; }

	public DateTime CreatedOn { get; set; }

	public int NumPermisos { get; set; }

	public int NumCamiones { get; set; }
}
