using System.Collections.Generic;
using System.Threading.Tasks;
using OfficeOpenXml;
using SCT.Common.Contracts;

namespace SCT.Logic.Utils.Imports;

public abstract class BaseLayoutImport
{
	protected readonly string fileName;

	protected readonly IData data;

	protected readonly Dictionary<string, object> parameters;

	public BaseLayoutImport(string fileName, IData data)
	{
		this.fileName = fileName;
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

	public abstract Task ProcessData(ExcelPackage package);
}
