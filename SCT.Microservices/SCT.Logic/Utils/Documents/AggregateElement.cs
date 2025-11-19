using System.Collections.Generic;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Documents;

public class AggregateElement : BaseElement
{
	public AggregateElement()
		: base("aggregate")
	{
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		string property = "{" + xElement.Attribute("property").Value + "}";
		string array = "{" + xElement.Attribute("array").Value + "}";
		string action = xElement.Attribute("action").Value;
		string format = xElement.Attribute("format").Value;
		decimal value = default(decimal);
        foreach (object item in (object[])GetProperty(array, data))
		{
			decimal itemValue = default(decimal);
			decimal.TryParse(GetProperty(property, item).ToString(), out itemValue);
            switch (action)
            {
                case "sum":
				    value += itemValue;
                    break;
                default:
                    break;
            }
		}
		xElement.Value = value.ToString(format);
	}
}
