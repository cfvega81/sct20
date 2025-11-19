using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class TypeAttribute : BaseAttribute
{
	public TypeAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "type";
	}
}
