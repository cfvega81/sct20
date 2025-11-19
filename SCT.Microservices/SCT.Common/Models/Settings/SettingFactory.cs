using System;
using System.Linq;
using System.Globalization;
using System.Text.Json;

namespace SCT.Common.Models.Settings;

public static class SettingFactory
{
    public static object GetModel(string name, dynamic value)
    {
        string normalizedName = name.Replace("_", " ").Replace("-", " ");
        normalizedName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(normalizedName);
        var gi = 99;
        var ss = normalizedName.Split(' ').Where((e, i) =>
        {
            var b = !int.TryParse(e, out int d);
            if (!b) { gi = i; }
            if (b && gi < 99) { b = false; }
            return b;
        }).ToArray();
        normalizedName = ss.Length > 1 ? ss.Aggregate((a, b) => $"{a} {b}") : ss[0];
        normalizedName = normalizedName.Replace(" ", "");
        string typeName = "SCT.Common.Models.Settings." + normalizedName + "Model";
        dynamic json = JsonSerializer.Serialize(value);
        Type type = typeof(SettingFactory).Assembly.GetType(typeName);
        return JsonSerializer.Deserialize(json, type, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}
