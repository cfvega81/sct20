using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class PropertyAttribute : BaseAttribute
{
	public PropertyAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "property";
	}
}
