using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Logic.Utils.Imports;

public class ImportFeElement : BaseElement
{
	public ImportFeElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "import-fe";
	}

	public override async Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		string tab = GetAttribute<TabAttribute>().GetValue<string>();
		int start = GetAttribute<StartAttribute>().GetValue<int>();
		int end = GetAttribute<EndAttribute>().GetValue<int>();
		string type = GetAttribute<TypeAttribute>().GetValue<string>();
		string ver = GetAttribute<VerAttribute>().GetValue<string>();
		string stype = GetAttribute<StypeAttribute>().GetValue<string>();
		bool predelete = GetAttribute<PreDeleteAttribute>().GetValue<bool>();
		ExcelWorkbook woorkbook = package.Workbook;
		ExcelWorksheet sheet = woorkbook.Worksheets[tab];
		if (predelete)
		{
			await (data as IFEData).DeleteDataAsync(type, ver, stype);
		}
		for (int i = start; i < end + 1; i++)
		{
			using MemoryStream ms = new MemoryStream();
			using (Utf8JsonWriter jw = new Utf8JsonWriter((Stream)ms, default(JsonWriterOptions)))
			{
				jw.WriteStartObject();
				foreach (XElement xChild in xElement.Elements())
				{
					await GetElement(xChild).GetData(sheet.Cells[$"A{i}:ZZ{i}"], jw);
				}
				jw.WriteEndObject();
			}
			ms.Position = 0L;
			JsonDocument json = JsonDocument.Parse((Stream)ms, default(JsonDocumentOptions));
			(data as IFEData).AddDataAsync(new FECatalog
			{
				Type = type,
				SType = stype,
				Ver = ver,
				Data = json,
				CreatedOn = DateTime.Now,
				TokenCreate = parameters["token"].ToString()
			});
		}
		await (data as IFEData).SaveDataAsync();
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
