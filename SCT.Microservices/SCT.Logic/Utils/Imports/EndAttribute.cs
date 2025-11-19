using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class EndAttribute : BaseAttribute
{
	public EndAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "end";
	}
}
