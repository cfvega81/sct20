using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Settings;

public class SettingModel
{
	[Required(ErrorMessage = "Debe especificar el nombre de la configuración")]
	public string Name { get; set; }

	public dynamic Data { get; set; }
}
