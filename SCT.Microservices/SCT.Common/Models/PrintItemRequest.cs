namespace SCT.Common.Models;

public class PrintItemRequest
{
	public PrintDocumentType DocumentType { get; set; }

	public dynamic[] DocumentId { get; set; }
}
