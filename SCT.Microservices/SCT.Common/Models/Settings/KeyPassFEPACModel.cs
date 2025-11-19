namespace SCT.Common.Models.Settings;

public class KeyPassFEPACModel
{
	public string User { get; set; }
	public string Pass { get; set; }
	public string Url { get; set; }
	public string UrlUtil { get; set; }
	public string UrlCancel { get; set; }
    public AmbienteEnum Ambiente { get; set; }
	public ProveedorEnum Proveedor { get; set; }
}
