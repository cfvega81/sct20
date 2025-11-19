using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class VerAttribute : BaseAttribute
{
	public VerAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "ver";
	}
}
