using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class KeyAttribute : BaseAttribute
{
	public KeyAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "key";
	}
}
