using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace SCT.Logic.Utils.Generadores;

public class EmptyConfigurationProvider : IConfigurationProvider
{
	public class EmptyChangeToken : IChangeToken, IDisposable
	{
		public bool HasChanged => false;

		public bool ActiveChangeCallbacks => false;

		public void Dispose()
		{
		}

		public IDisposable RegisterChangeCallback(Action<object> callback, object state)
		{
			return this;
		}
	}

	private static ConfigurationRoot instance;

	private Dictionary<string, string> dic;

	public static ConfigurationRoot Instance
	{
		get
		{
			if (instance == null)
			{
				IList<IConfigurationProvider> list = new List<IConfigurationProvider>();
				list.Add(new EmptyConfigurationProvider());
				instance = new ConfigurationRoot(list);
			}
			return instance;
		}
	}

	public EmptyConfigurationProvider()
	{
		dic = new Dictionary<string, string>();
		dic.Add("ConnectionStrings:SCTContext", "Server=127.0.0.1;Port=5432;Database=myDataBase;Integrated Security=true;");
	}

	public IEnumerable<string> GetChildKeys(IEnumerable<string> earlierKeys, string parentPath)
	{
		return dic.Values.ToArray();
	}

	public IChangeToken GetReloadToken()
	{
		return new EmptyChangeToken();
	}

	public void Load()
	{
	}

	public void Set(string key, string value)
	{
		if (!dic.ContainsKey(key))
		{
			dic.Add(key, "");
		}
		dic[key] = value;
	}

	public bool TryGet(string key, out string value)
	{
		if (dic.ContainsKey(key))
		{
			value = dic[key];
			return true;
		}
		value = string.Empty;
		return false;
	}
}
