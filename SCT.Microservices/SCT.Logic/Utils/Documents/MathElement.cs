using System.Collections.Generic;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Documents;

public class MathElement : BaseElement
{
	public MathElement()
		: base("math")
	{
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		string format = xElement.Attribute("format").Value;
		decimal value = default(decimal);
		foreach (XElement item in xElement.Elements("Value"))
		{
			string action = item.Attribute("action").Value ?? "";
			decimal itemValue = GetValue(item, data, dicParameters);
            switch (action)
            {
                case "suma":
                    value += itemValue;
                    break;
                case "resta":
                    value -= itemValue;
                    break;
                default:
                    value = itemValue;
                    break;
            }
		}
		xElement.Value = value.ToString(format);
	}
}
