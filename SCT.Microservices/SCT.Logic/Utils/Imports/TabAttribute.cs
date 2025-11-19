using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class TabAttribute : BaseAttribute
{
	public TabAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "tab";
	}
}
