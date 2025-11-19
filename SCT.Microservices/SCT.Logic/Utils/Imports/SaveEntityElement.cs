using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class SaveEntityElement : BaseElement
{
	public SaveEntityElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "save-entity";
	}

	public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override async Task GetData(ExcelRange range, Utf8JsonWriter jsonw)
	{
		foreach (XElement xChild in xElement.Elements())
		{
			BaseElement element = GetElement(xChild);
			element.SetParameters(parameters);
			await element.GetData(range, jsonw);
		}
	}

	public override Task GetData<T>(T data)
	{
		return Task.CompletedTask;
	}
}
