using System.Collections.Generic;

namespace SCT.Common.Models;

public class BillingDatasetModel
{
	public string Label { get; set; }

	public List<decimal> Data { get; set; }
}
