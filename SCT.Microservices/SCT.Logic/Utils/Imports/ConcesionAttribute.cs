using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class ConcesionAttribute : BaseAttribute
{
	public ConcesionAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "concesion";
	}
}
