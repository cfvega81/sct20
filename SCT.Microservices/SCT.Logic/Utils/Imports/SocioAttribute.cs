using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class SocioAttribute : BaseAttribute
{
	public SocioAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "socio";
	}
}
