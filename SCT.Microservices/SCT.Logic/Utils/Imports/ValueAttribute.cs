using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class ValueAttribute : BaseAttribute
{
	public ValueAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "value";
	}
}
