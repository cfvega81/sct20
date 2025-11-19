namespace SCT.Common.Models;

public class GenerarFacturaResponse
{
	public string[] Folios { get; set; }

	public GenerarFacturaResponse()
	{
		Folios = new string[0];
	}
}
