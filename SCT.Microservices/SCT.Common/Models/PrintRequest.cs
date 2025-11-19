namespace SCT.Common.Models;

public class PrintRequest
{
	public PrintAction Action { get; set; }

	public PrintItemRequest[] Items { get; set; }
}
