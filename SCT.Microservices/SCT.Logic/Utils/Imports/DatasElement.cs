using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class DatasElement : BaseElement
{
	public DatasElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "datas";
	}

	public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override async Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		int start = (int)parameters["baseElement-startAttribute-value"];
		int end = (int)parameters["baseElement-endAttribute-value"];
		jsonw.WriteStartArray();
		for (int i = start; i < end + 1; i++)
		{
			jsonw.WriteStartObject();
			foreach (XElement xChild in xElement.Elements())
			{
				BaseElement element = GetElement(xChild);
				element.SetParameters(parameters);
				await element.GetData(worksheet.Cells[$"A{i}:ZZ{i}"], jsonw);
			}
			jsonw.WriteEndObject();
		}
		jsonw.WriteEndArray();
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
