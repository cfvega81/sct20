using System;

namespace SCT.Common.Models.Pagination;

public class LoggerPaginated
{
	public string Token { get; set; }

	public string Email { get; set; }

	public DateTime LoggedOn { get; set; }

	public string Category { get; set; }

	public string Action { get; set; }

	public string Description { get; set; }
}
