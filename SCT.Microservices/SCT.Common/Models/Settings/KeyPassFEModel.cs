using System;

namespace SCT.Common.Models.Settings;

public class KeyPassFEModel
{
	public string CerPath { get; set; }

	public string KeyPath { get; set; }

	public string PfxPath { get; set; }

	public string KeyPass { get; set; }

	public string Token { get; set; }

	public string TokenAuth { get; set; }

	public DateTime Fecha { get; set; }

	public AmbienteEnum Ambiente { get; set; }

	public ProveedorEnum Proveedor { get; set; }

	public KeyPassFEPACModel[] Pacs { get; set; }
}
