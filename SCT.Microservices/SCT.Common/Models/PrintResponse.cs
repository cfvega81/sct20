namespace SCT.Common.Models;

public class PrintResponse
{
	public PrintAction Action { get; set; }

	public PrintItemResponse[] Items { get; set; }
}
