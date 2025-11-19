using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class CambiarRFCModel
{
	[Required(ErrorMessage = "Debe especificar el RFC actual")]
	[MinLength(12, ErrorMessage = "El Rfc debe tener al menos 12 caracteres, sin signos")]
	[MaxLength(13, ErrorMessage = "El Rfc no debe tener mas de 13 caracteres, sin signos")]
	public string Rfc { get; set; }

	[Required(ErrorMessage = "Debe especificar el nuevo RFC")]
	[MinLength(12, ErrorMessage = "El Rfc debe tener al menos 12 caracteres, sin signos")]
	[MaxLength(13, ErrorMessage = "El Rfc no debe tener mas de 13 caracteres, sin signos")]
	public string NuevoRfc { get; set; }

	[Required(ErrorMessage = "Debe confirmar el nuevo RFC")]
	[MinLength(12, ErrorMessage = "El Rfc debe tener al menos 12 caracteres, sin signos")]
	[MaxLength(13, ErrorMessage = "El Rfc no debe tener mas de 13 caracteres, sin signos")]
	public string ConfirmarRfc { get; set; }
}
