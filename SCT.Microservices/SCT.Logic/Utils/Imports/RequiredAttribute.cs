using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class RequiredAttribute : BaseAttribute
{
	public RequiredAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "required";
	}
}
