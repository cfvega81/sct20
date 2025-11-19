using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RegistraCamionModel
{
	[Required(ErrorMessage = "Debe especificar el N° económico")]
	public string Numero { get; set; }

	[Required(ErrorMessage = "Debe especificar las placas del camión")]
	public string Placas { get; set; }

	[Required(ErrorMessage = "Debe especificar la clave vehicular")]
	public string ClaveVehicular { get; set; }

    [Required(ErrorMessage = "Debe especificar el modelo")]
    public string Modelo { get; set; }
}
