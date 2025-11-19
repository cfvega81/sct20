using System;
using System.Text.Json;

namespace SCT.Common.Entities;

public class FECatalog
{
	public int FeCatalogId { get; set; }

	public string Type { get; set; }

	public string SType { get; set; }

	public string Ver { get; set; }

	public JsonDocument Data { get; set; }

	public DateTime CreatedOn { get; set; }

	public DateTime? LastUpdate { get; set; }

	public string TokenCreate { get; set; }

	public string LastTokenUpdate { get; set; }

	public Session Creator { get; set; }

	public Session LastUpdater { get; set; }
}
