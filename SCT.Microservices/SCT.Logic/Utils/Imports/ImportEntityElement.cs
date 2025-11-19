using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class ImportEntityElement : BaseElement
{
	public ImportEntityElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "import-entity";
	}

	public override async Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		if (!parameters.ContainsKey("baseElement-tableAttribute-value"))
		{
			parameters.Add("baseElement-tableAttribute-value", null);
		}
		if (!parameters.ContainsKey("baseElement-startAttribute-value"))
		{
			parameters.Add("baseElement-startAttribute-value", null);
		}
		if (!parameters.ContainsKey("baseElement-endAttribute-value"))
		{
			parameters.Add("baseElement-endAttribute-value", null);
		}
		string tab = GetAttribute<TabAttribute>().GetValue<string>();
		parameters["baseElement-tableAttribute-value"] = GetAttribute<TableAttribute>().GetValue<string>();
		parameters["baseElement-startAttribute-value"] = GetAttribute<StartAttribute>().GetValue<int>();
		parameters["baseElement-endAttribute-value"] = GetAttribute<EndAttribute>().GetValue<int>();
		ExcelWorkbook woorkbook = package.Workbook;
		ExcelWorksheet sheet = woorkbook.Worksheets[tab];
		using MemoryStream ms = new MemoryStream();
		using Utf8JsonWriter jw = new Utf8JsonWriter((Stream)ms, default(JsonWriterOptions));
		foreach (XElement xChild in xElement.Elements())
		{
			BaseElement element = GetElement(xChild);
			element.SetParameters(parameters);
			await element.GetData(sheet, jw);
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
