using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class StartAttribute : BaseAttribute
{
	public StartAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "start";
	}
}
