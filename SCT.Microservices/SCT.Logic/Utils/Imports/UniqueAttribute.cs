using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class UniqueAttribute : BaseAttribute
{
	public UniqueAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "unique";
	}
}
