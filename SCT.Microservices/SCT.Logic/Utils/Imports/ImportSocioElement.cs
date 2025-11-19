using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Logic.Utils.Imports;

public class ImportSocioElement : BaseElement
{
	public ImportSocioElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "import-socio";
	}

	public override async Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		string tab = GetAttribute<TabAttribute>().GetValue<string>();
		int start = GetAttribute<StartAttribute>().GetValue<int>();
		int end = GetAttribute<EndAttribute>().GetValue<int>();
		ExcelWorkbook woorkbook = package.Workbook;
		ExcelWorksheet sheet = woorkbook.Worksheets[tab];
		List<string> rfcs = (from e in (data as ISocioData).GetAll()
			select e.Rfc.ToLower()).ToList();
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
			string json = JsonDocument.Parse((Stream)ms, default(JsonDocumentOptions)).RootElement.GetRawText();
			Socio socio = JsonSerializer.Deserialize<Socio>(json);
			if (!string.IsNullOrWhiteSpace(socio.Rfc) && !rfcs.Contains(socio.Rfc.ToLower()))
			{
				socio.CreatedOn = DateTime.Now;
				socio.TokenCreate = parameters["token"].ToString();
				socio.Estatus = Estatus.Activa;
				await (data as ISocioData).RegisterAsync(socio);
			}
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
