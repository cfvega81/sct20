using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class ColumnAttribute : BaseAttribute
{
	public ColumnAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "column";
	}
}
