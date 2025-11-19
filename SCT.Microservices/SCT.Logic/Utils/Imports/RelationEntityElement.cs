using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class RelationEntityElement : BaseElement
{
	public RelationEntityElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "relation-entity";
	}

	public override async Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		if (!parameters.ContainsKey("baseElement-startAttribute-value"))
		{
			parameters.Add("baseElement-startAttribute-value", null);
		}
		if (!parameters.ContainsKey("baseElement-endAttribute-value"))
		{
			parameters.Add("baseElement-endAttribute-value", null);
		}
		string tab = GetAttribute<TabAttribute>().GetValue<string>();
		parameters["baseElement-startAttribute-value"] = GetAttribute<StartAttribute>().GetValue<int>();
		parameters["baseElement-endAttribute-value"] = GetAttribute<EndAttribute>().GetValue<int>();
		ExcelWorkbook woorkbook = package.Workbook;
		ExcelWorksheet sheet = woorkbook.Worksheets[tab];
		foreach (XElement xChild in xElement.Elements())
		{
			BaseElement element = GetElement(xChild);
			element.SetParameters(parameters);
			await element.GetData(sheet, null);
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
