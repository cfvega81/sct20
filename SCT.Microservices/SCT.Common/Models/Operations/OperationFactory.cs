using System;
using System.Text.Json;

namespace SCT.Common.Models.Operations;

public static class OperationFactory
{
	public static object GetModel(string name, dynamic value)
	{
		string typeName = "SCT.Common.Models.Operations." + name + "Model";
		dynamic json = JsonSerializer.Serialize(value);
		Type type = typeof(OperationFactory).Assembly.GetType(typeName);
		return JsonSerializer.Deserialize(json, type, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
	}
}
