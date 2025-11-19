using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class PreDeleteAttribute : BaseAttribute
{
	public PreDeleteAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "pre-delete";
	}
}
