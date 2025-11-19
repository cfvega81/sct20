using System.Text.Json;

namespace SCT.Common;

public class SnakeNamingPolicy : JsonNamingPolicy
{
	public override string ConvertName(string name)
	{
		return (name[0].ToString().ToLower() + name.Substring(1)).Trim('_');
	}
}
