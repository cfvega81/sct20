using System;

namespace SCT.Common.Models.Pagination;

public class ClientePaginated
{
	public int ClienteId { get; set; }

	public string RazonSocial { get; set; }

	public string Rfc { get; set; }

	public string Telefono { get; set; }

	public string Atencion { get; set; }

	public Estatus Status { get; set; }

	public DateTime CreateOn { get; set; }
}
