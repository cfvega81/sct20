using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SCT.Logic.Utils.Documents;

public abstract class BaseElement : IDisposable
{
	protected readonly string element;

	private static Dictionary<string, BaseElement> dicElements;

	public BaseElement(string element)
	{
		this.element = element;
		dicElements = dicElements ?? new Dictionary<string, BaseElement>();
	}

	protected void AddElement(string name, BaseElement element)
	{
		if (!dicElements.ContainsKey(name))
		{
			dicElements.Add(name, element);
		}
	}

	protected BaseElement ProcessElement(XName name)
	{
		if (name == null)
		{
			return null;
		}
		if (dicElements.ContainsKey(name.LocalName))
		{
			return dicElements[name.LocalName];
		}
		IEnumerable<Type> q = from t in GetType().Assembly.GetTypes()
			where typeof(BaseElement).IsAssignableFrom(t) && !t.IsAbstract && t.Name.ToLower() == name.LocalName.Replace("-", "") + "element"
			select t;
		if (!q.Any())
		{
			return null;
		}
		BaseElement element = (BaseElement)Activator.CreateInstance(q.First());
		dicElements.Add(name.LocalName, element);
		return element;
	}

	protected object GetProperty(string path, object data)
	{
		string regex = "{(([a-z0-9_]+)(\\.)?)+(:{1}.+)?}";
		MatchCollection matches = Regex.Matches(path, regex, RegexOptions.IgnoreCase);
		object value = data;
		foreach (Match match in matches)
		{
			foreach (Capture capture in match.Groups[2].Captures)
			{
				value = value.GetType().GetProperty(capture.Value)!.GetValue(value) ?? string.Empty;
			}
		}
		return value;
	}

	protected decimal GetValue(XElement xElement, object data, Dictionary<string, object> dicParameters)
	{
		XNode node = xElement.Nodes().First();
		decimal value = default(decimal);
		BaseElement element = ProcessElement((node as XElement)?.Name);
		if (element != null)
		{
			element.Execute(node as XElement, data, dicParameters);
			decimal.TryParse((node as XElement).Value, out value);
		}
		else if (node is XText)
		{
			WriteProperty(node as XText, data);
			WriteParameter(node as XText, dicParameters);
			decimal.TryParse((node as XText).Value, out value);
		}
		return value;
	}

	protected void WriteProperty(XText xText, object data)
	{
		if (xText == null)
		{
			return;
		}
		string text = xText.Value;
		if (text.Contains("{this}"))
		{
			text = (xText.Value = data.ToString());
			return;
		}
		string regex = "{(([a-z0-9_]+)(\\.)?)+(:{1}.+)?}";
		MatchCollection matches = Regex.Matches(text, regex, RegexOptions.IgnoreCase);
		List<object> values = new List<object>();
		int i = 0;
		foreach (Match match in matches)
		{
			string key = match.Value;
			string prop = key.Split(':')[0].Trim('{').Trim('}');
			key = key.Replace(prop, i.ToString());
			object value = data;
			foreach (Capture capture in match.Groups[2].Captures)
			{
				value = value.GetType().GetProperty(capture.Value)!.GetValue(value) ?? string.Empty;
			}
			values.Add(value);
			text = text.Replace(match.Value, key);
			i++;
		}
		text = (xText.Value = string.Format(text, values.ToArray()));
	}

	protected void WriteParameter(XText xText, Dictionary<string, object> dicParameters)
	{
		if (xText == null)
		{
			return;
		}
		string text = xText.Value;
		MatchCollection matches = Regex.Matches(text, "\\[(@[a-zA-Z_0-9]+){1}(:{1}.+){0,1}\\]");
		List<object> values = new List<object>();
		int i = 0;
		foreach (Match match in matches)
		{
			string key = match.Value.Replace('[', '{').Replace("@", "").Replace(']', '}');
			string prop = key.Split(':')[0].Trim('{').Trim('}');
			key = key.Replace(prop, i.ToString());
			object value = dicParameters[prop];
			text = text.Replace(match.Value, key);
			values.Add(value);
			i++;
		}
		text = (xText.Value = string.Format(text, values.ToArray()));
	}

	public abstract void Execute(XElement xElement, object data, Dictionary<string, object> dicParameters);

	public void Dispose()
	{
		while (dicElements.Any())
		{
			string key = dicElements.Keys.First();
			BaseElement value = dicElements[key];
			dicElements.Remove(key);
			value.Dispose();
			value = null;
		}
	}
}
