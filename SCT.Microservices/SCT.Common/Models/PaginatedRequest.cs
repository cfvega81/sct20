using System.Collections.Generic;

namespace SCT.Common.Models;

public class PaginatedRequest
{
	public List<PaginatedColumn> Columns { get; set; }
	public int Draw { get; set; }

    public string Start { get; set; }
    public string Length { get; set; }

    public List<PaginatedOrder> Order { get; set; }
	public PaginatedSearch Search { get; set; }
}
