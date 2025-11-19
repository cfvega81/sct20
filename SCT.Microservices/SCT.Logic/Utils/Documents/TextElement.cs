using System.Collections.Generic;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Documents;

public class TextElement : BaseElement
{
	public TextElement()
		: base("text")
	{
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		IEnumerable<XNode> nodes = xElement.Nodes();
		foreach (XNode node in nodes)
		{
			if (node is XElement)
			{
				ProcessElement((node as XElement).Name).Execute(node as XElement, data, dicParameters);
			}
			else if (node is XText)
			{
				WriteProperty(node as XText, data);
				WriteParameter(node as XText, dicParameters);
			}
		}
	}
}
