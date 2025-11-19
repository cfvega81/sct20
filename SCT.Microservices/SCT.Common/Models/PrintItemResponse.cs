namespace SCT.Common.Models;

public class PrintItemResponse
{
	public object DocumentId { get; set; }

	public PrintDocumentType DocumentType { get; set; }

	public string ContentType { get; set; }

	public string Name { get; set; }

	public byte[] Buffer { get; set; }
}
