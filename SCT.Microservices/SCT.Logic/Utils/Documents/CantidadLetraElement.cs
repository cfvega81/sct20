using System.Collections.Generic;
using System.Xml.Linq;
using SCT.Common;
using SCT.Common.Utils;

namespace SCT.Logic.Utils.Documents;

public class CantidadLetraElement : BaseElement
{
	public CantidadLetraElement()
		: base("cantidad-letra")
	{
	}

	public override void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		string property = "{" + xElement.Attribute("property").Value + "}";
		xElement.Value = GetProperty(property, data).ToString().ToDecimal().Convertir(mayusculas: true);
	}
}
