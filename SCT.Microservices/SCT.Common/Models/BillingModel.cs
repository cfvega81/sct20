using System.Collections.Generic;

namespace SCT.Common.Models;

public class BillingModel
{
	public List<string> Labels { get; set; }

	public List<BillingDatasetModel> Datasets { get; set; }
}
