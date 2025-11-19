using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class DataValueElement : BaseElement
{
    public DataValueElement(XElement xElement, IData data)
        : base(xElement, data)
    {
        base.ElementName = "data-value";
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
        TypeAttribute typeAtt = GetAttribute<TypeAttribute>();
        NowAttribute nowAtt = GetAttribute<NowAttribute>();
        ParameterAttribute parameterAtt = GetAttribute<ParameterAttribute>();
        ValueAttribute valueAtt = GetAttribute<ValueAttribute>();
        string property = propertyAtt.GetValue<string>();
        string type = typeAtt.GetValue<string>();
        object value = null;
        jsonw.WritePropertyName(property);
        if (xElement.Attribute(XName.Get(valueAtt.AttributeName)) != null)
        {
            value = valueAtt.GetValue<string>();
        }
        else if (xElement.Attribute(XName.Get(nowAtt.AttributeName)) != null)
        {
            value = nowAtt.GetValue<DateTime>();
        }
        else if (xElement.Attribute(XName.Get(parameterAtt.AttributeName)) != null)
        {
            string key = parameterAtt.GetValue<string>();
            if (!parameters.ContainsKey(key))
            {
                return Task.CompletedTask;
            }
            value = parameters[key];
        }
        switch (type)
        {
            case "int":
                int.TryParse(value.ToString(), out var valInt);
                jsonw.WriteNumberValue(valInt);
                break;
            case "decimal":
                decimal.TryParse(value.ToString(), out var valDec);
                jsonw.WriteNumberValue(valDec);
                break;
            case "DateTime":
                DateTime.TryParse(value.ToString(), out var valDt);
                jsonw.WriteStringValue(valDt);
                break;
            default:
                jsonw.WriteStringValue(value.ToString() ?? string.Empty);
                break;
        }
        return Task.CompletedTask;
    }

    public override Task GetData<T>(T data)
    {
        return Task.CompletedTask;
    }
}
