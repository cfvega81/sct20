using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class RelationElement : BaseElement
{
	public RelationElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "relation";
	}

	public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		PropertyAttribute propertyAtt = GetAttribute<PropertyAttribute>();
		ColumnAttribute columnAtt = GetAttribute<ColumnAttribute>();
		TypeAttribute typeAtt = GetAttribute<TypeAttribute>();
		string property = propertyAtt.GetValue<string>();
		string column = columnAtt.GetValue<string>();
		string type = typeAtt.GetValue<string>();
		int start = (int)parameters["baseElement-startAttribute-value"];
		int end = (int)parameters["baseElement-endAttribute-value"];
		jsonw.WriteStartArray();
		for (int i = start; i < end + 1; i++)
		{
			ExcelRange cell = worksheet.Cells[$"{column}{i}"];
			if (!string.IsNullOrWhiteSpace(cell.Value?.ToString()))
			{
				jsonw.WriteStartObject();
				jsonw.WritePropertyName(property);
				switch (type)
				{
				case "int":
				{
					int.TryParse(cell.Value?.ToString(), out var valInt);
					jsonw.WriteNumberValue(valInt);
					break;
				}
				case "decimal":
				{
					decimal.TryParse(cell.Value?.ToString(), out var valDec);
					jsonw.WriteNumberValue(valDec);
					break;
				}
				case "DateTime":
				{
					DateTime.TryParse(cell.Value?.ToString(), out var valDt);
					jsonw.WriteStringValue(valDt);
					break;
				}
				default:
					jsonw.WriteStringValue(cell.Value?.ToString() ?? string.Empty);
					break;
				}
				jsonw.WriteEndObject();
			}
		}
		jsonw.WriteEndArray();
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
