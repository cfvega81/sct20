using System;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public class NowAttribute : BaseAttribute
{
	public NowAttribute(XElement xElement)
		: base(xElement)
	{
		base.AttributeName = "now";
	}

	public override Type GetValue<Type>()
	{
		Type val = (Type)Convert.ChangeType(DateTime.Now, typeof(Type));
		return (val != null) ? val : default(Type);
	}
}
