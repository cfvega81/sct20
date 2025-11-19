using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public abstract class BaseElement
{
	public const string KEY_TABLE = "baseElement-tableAttribute-value";

	public const string KEY_START = "baseElement-startAttribute-value";

	public const string KEY_END = "baseElement-endAttribute-value";

	public const string KEY_TOKEN = "token";

	public const string KEY_TOKEN_AUTH = "token-auth";

	protected readonly XElement xElement;

	protected readonly IData data;

	private Dictionary<string, Type> dicTypes;

	protected readonly Dictionary<string, object> parameters;

	public string ElementName { get; protected set; }

	public BaseElement(XElement xElement, IData data)
	{
		this.xElement = xElement;
		this.data = data;
		parameters = new Dictionary<string, object>();
	}

	public void SetParameter(string name, object value)
	{
		if (!parameters.ContainsKey(name))
		{
			parameters.Add(name, null);
		}
		parameters[name] = value;
	}

	public void SetParameters(Dictionary<string, object> _parameters)
	{
		foreach (KeyValuePair<string, object> kvp in _parameters)
		{
			if (!parameters.ContainsKey(kvp.Key))
			{
				parameters.Add(kvp.Key, null);
			}
			parameters[kvp.Key] = kvp.Value;
		}
	}

	private BaseElement createInstance(Type type, XElement xElement = null)
	{
		return (BaseElement)Activator.CreateInstance(type, xElement ?? this.xElement, data);
	}

	public void initDicTypes()
	{
		IEnumerable<KeyValuePair<string, Type>> keyValues = from e in GetType().Assembly.GetTypes()
			where !e.IsAbstract && typeof(BaseElement).IsAssignableFrom(e)
			select new KeyValuePair<string, Type>(createInstance(e).ElementName, e);
		dicTypes = new Dictionary<string, Type>(keyValues);
	}

	public TAttribute GetAttribute<TAttribute>() where TAttribute : BaseAttribute
	{
		return (TAttribute)Activator.CreateInstance(typeof(TAttribute), xElement);
	}

	public IList<TElement> GetElements<TElement>() where TElement : BaseElement
	{
		return (from e in xElement.Elements()
			where e.Name == ElementName
			select (TElement)Activator.CreateInstance(typeof(TElement), e, data)).ToList();
	}

	public BaseElement GetElement(XElement xElement)
	{
		return createInstance(dicTypes[xElement.Name.LocalName], xElement);
	}

	public abstract Task GetData(ExcelPackage package, Utf8JsonWriter jsonw);

	public abstract Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw);

	public abstract Task GetData(ExcelRange range, Utf8JsonWriter jsonw);

	public abstract Task GetData<T>(T data);
}
