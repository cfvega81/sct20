using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class JoinAttribute : BaseAttribute
{
	public JoinAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "join";
	}
}
