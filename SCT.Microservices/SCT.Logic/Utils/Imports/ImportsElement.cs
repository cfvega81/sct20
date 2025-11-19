using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class ImportsElement : BaseElement
{
	public ImportsElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "imports";
	}

	public override async Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		XElement xChilds = xElement.Document.Elements(base.ElementName).First();
		foreach (XElement xChild in xChilds.Elements())
		{
			BaseElement element = GetElement(xChild);
			element.SetParameters(parameters);
			await element.GetData(package, jsonw);
		}
	}

	public override Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData(ExcelRange range, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData<T>(T data)
	{
		return Task.CompletedTask;
	}
}
