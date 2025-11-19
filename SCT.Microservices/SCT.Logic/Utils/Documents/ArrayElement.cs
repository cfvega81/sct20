using System.Collections.Generic;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Documents;

public class ArrayElement : BaseElement
{
	public ArrayElement()
		: base("array")
	{
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		string property = "{" + xElement.Attribute("property").Value + "}";
		object[] newData = (object[])GetProperty(property, data);
		BaseElement document = ProcessElement("document");
		object[] array = newData;
		foreach (object item in array)
		{
			document.Execute(xElement, item, dicParameters);
		}
	}
}
