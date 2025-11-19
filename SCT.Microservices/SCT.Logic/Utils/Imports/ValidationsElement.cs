using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SCT.Common;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public class ValidationsElement : BaseElement
{
	public ValidationsElement(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "validations";
	}

	public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override async Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		object table = parameters["baseElement-tableAttribute-value"];
		FieldInfo field = jsonw.GetType().GetField("_memory", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
		Memory<byte> ms = (Memory<byte>)field.GetValue(jsonw);
		string json = Encoding.UTF8.GetString(ms.ToArray()).Replace("\0", "");
		Type tEntity = typeof(Constants).Assembly.GetType($"SCT.Common.Entities.{table}");
		Type tEntityArray = tEntity.MakeArrayType();
		Type tList = typeof(List<>).MakeGenericType(tEntity);
		object list = Activator.CreateInstance(tList);
		tList.GetMethod("AddRange")!.Invoke(list, new object[1] { JsonSerializer.Deserialize(json, tEntityArray) });
		MethodInfo mProcessAttribute = GetType().GetMethod("processAttribute", BindingFlags.Instance | BindingFlags.NonPublic)!.MakeGenericMethod(tEntity);
		typeof(Task<>).MakeGenericType(tEntity);
		foreach (XElement xChild in xElement.Elements())
		{
			BaseElement element = GetElement(xChild);
			element.SetParameters(parameters);
			list = mProcessAttribute.Invoke(this, new object[2] { element, list });
		}
		MethodInfo method = data.GetType().GetMethod("RegisterManyAsync")!.MakeGenericMethod(tEntity);
		Task result = (Task)method.Invoke(data, new object[1] { list });
		await result;
	}

	public override Task GetData(ExcelRange range, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData<T>(T data)
	{
		return Task.CompletedTask;
	}

	private List<T> processAttribute<T>(BaseElement element, List<T> collection) where T : class
	{
		if (collection.Any())
		{
			Type tEntity = typeof(T);
			collection = isRequired(element, collection);
			Task<List<T>> res = isUnique(element, collection);
			res.Wait();
			collection = res.Result;
		}
		return collection;
	}

	private List<T> isRequired<T>(BaseElement element, List<T> collection) where T : class
	{
		if (!collection.Any())
		{
			return collection;
		}
		RequiredAttribute required = element.GetAttribute<RequiredAttribute>();
		if (required == null)
		{
			return collection;
		}
		PropertyAttribute propertyAtt = element.GetAttribute<PropertyAttribute>();
		TypeAttribute typeAtt = element.GetAttribute<TypeAttribute>();
		string property = propertyAtt.GetValue<string>();
		PropertyInfo propInfo = collection.FirstOrDefault().GetType().GetProperty(property);
		string type = typeAtt.GetValue<string>();
		int valInt;
		decimal valDec;
		DateTime valDt;
		Func<object, bool> validate = delegate(object value)
		{
			if (1 == 0)
			{
			}
			bool result = type switch
			{
				"int" => int.TryParse(value.ToString(), out valInt), 
				"decimal" => decimal.TryParse(value.ToString(), out valDec), 
				"DateTime" => DateTime.TryParse(value.ToString(), out valDt), 
				"string" => !string.IsNullOrWhiteSpace(value?.ToString()), 
				_ => false, 
			};
			if (1 == 0)
			{
			}
			return result;
		};
		IEnumerable<T> x = collection.Where((T v) => validate(propInfo.GetValue(v)));
		return x.ToList();
	}

	private async Task<List<T>> isUnique<T>(BaseElement element, List<T> collection) where T : class
	{
		if (!collection.Any())
		{
			return collection;
		}
		UniqueAttribute unique = element.GetAttribute<UniqueAttribute>();
		if (unique == null)
		{
			return collection;
		}
		string property = element.GetAttribute<PropertyAttribute>().GetValue<string>();
		PropertyInfo propInfo = collection.FirstOrDefault().GetType().GetProperty(property);
		object[] keys = collection.Select((T v) => propInfo.GetValue(v)).ToArray();
		Type tEntity = typeof(T);
		Type tRule = GetType().Assembly.GetType("SCT.Logic.Utils.Imports." + tEntity.Name + "Rules");
		IQueryable<string> query = from m in Queryable.Select(selector: (Activator.CreateInstance(tRule) as IRules<T>).ForUnique, source: data.Query<T>())
			where keys.Contains(m)
			select m;
		List<string> bdKeys = await query.ToListAsync();
		return collection.Where((T m) => !bdKeys.Contains(propInfo.GetValue(m))).ToList();
	}
}
