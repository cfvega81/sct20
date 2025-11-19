using System;

namespace SCT.Common.Entities;

public class Logger
{
	public long LoggerId { get; set; }

	public string Token { get; set; }

	public DateTime LoggedOn { get; set; }

	public int RouteId { get; set; }

	public string Result { get; set; }

	public Route Route { get; set; }
}
