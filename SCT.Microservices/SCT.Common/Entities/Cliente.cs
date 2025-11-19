using System;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Cliente
{
	public int ClienteId { get; set; }

	public string RazonSocial { get; set; }

	public string Rfc { get; set; }

	public string CuentaContable { get; set; }

	public string Telefono { get; set; }

	public string Movil { get; set; }

	public string RegimenFiscal { get; set; }

	public string EMail { get; set; }

	public string Atencion { get; set; }

	public string Calle { get; set; }

	public string NoExterior { get; set; }

	public string NoInterior { get; set; }

	public string Cp { get; set; }

	public string Colonia { get; set; }

	public string Ciudad { get; set; }

	public string Estado { get; set; }

	public string Pais { get; set; }

	public Estatus Estatus { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime? LastUpdateOn { get; set; }

	public DateTime? SuspendedOn { get; set; }

	public string TokenCreate { get; set; }

	public string LastTokenUpdate { get; set; }

	public Session Creator { get; set; }

	public Session LastUpdater { get; set; }
}
