namespace SCT.Common.Models;

public class PaginatedColumn
{
	public string Data { get; set; }

	public string Name { get; set; }

	public bool Orderable { get; set; }

	public PaginatedSearch Search { get; set; }

	public bool Searchable { get; set; }
}
