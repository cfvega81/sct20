using System.Collections;

namespace SCT.Common.Models;

public class BuscarComprobanteResponseEqualityComparer : IEqualityComparer
{
	public new bool Equals(object x, object y)
	{
		return x.Equals(y);
	}

	public int GetHashCode(object obj)
	{
		return obj.GetHashCode();
	}
}
