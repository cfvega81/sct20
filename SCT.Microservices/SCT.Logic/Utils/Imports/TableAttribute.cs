using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class TableAttribute : BaseAttribute
{
	public TableAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "table";
	}
}
