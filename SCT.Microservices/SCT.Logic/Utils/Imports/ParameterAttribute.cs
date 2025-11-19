using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class ParameterAttribute : BaseAttribute
{
	public ParameterAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "parameter";
	}
}
