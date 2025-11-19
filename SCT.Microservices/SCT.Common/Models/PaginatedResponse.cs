namespace SCT.Common.Models;

public class PaginatedResponse<T>
{
	public int Draw { get; set; }

	public int RecordsTotal { get; set; }

	public int RecordsFiltered { get; set; }

	public T[] Data { get; set; }

	public bool More { get; set; }
}
