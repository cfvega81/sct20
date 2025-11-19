using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class CamionAttribute : BaseAttribute
{
	public CamionAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "camion";
	}
}
