using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class StypeAttribute : BaseAttribute
{
	public StypeAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "stype";
	}
}
