using System;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Imports;

public abstract class BaseAttribute
{
	protected readonly XElement xElement;

	public string AttributeName { get; protected set; }

	public BaseAttribute(XElement xElement)
	{
		this.xElement = xElement;
	}

	public virtual Type GetValue<Type>()
	{
		Type val = (Type)Convert.ChangeType(xElement.Attribute(AttributeName)?.Value, typeof(Type));
		return (val != null) ? val : default(Type);
	}
}
