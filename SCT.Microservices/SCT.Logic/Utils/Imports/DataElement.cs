using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class DataElement : BaseElement
{
    public DataElement(XElement xElement, IData data)
        : base(xElement, data)
    {
        base.ElementName = "data";
    }

    public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
    {
        return Task.CompletedTask;
    }

    public override Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
    {
        return Task.CompletedTask;
    }

    public override Task GetData(ExcelRange range, Utf8JsonWriter jsonw)
    {
        initDicTypes();
        PropertyAttribute propertyAtt = GetAttribute<PropertyAttribute>();
        ColumnAttribute columnAtt = GetAttribute<ColumnAttribute>();
        TypeAttribute typeAtt = GetAttribute<TypeAttribute>();
        string property = propertyAtt.GetValue<string>();
        string column = columnAtt.GetValue<string>();
        string type = typeAtt.GetValue<string>();
        jsonw.WritePropertyName(property);
        ExcelRange cell = range[$"{column}{range.Start.Row}"];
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
            case "rich":
                {
                    string valSt = cell.RichText.Text ?? string.Empty;
                    jsonw.WriteStringValue(valSt);
                    break;
                }
            default:
                {
                    string valSt = cell.Text.Trim('{').Trim('}') ?? string.Empty;
                    jsonw.WriteStringValue(valSt);
                    break;
                }

        }
        return Task.CompletedTask;
    }

    public override Task GetData<T>(T data)
    {
        return Task.CompletedTask;
    }
}
