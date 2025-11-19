using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class SetPasswordRequest
{
	[Required(ErrorMessage = "Debe especificar la nueva contraseña.")]
	public string NewPass { get; set; }

	[Required(ErrorMessage = "Debe confirmar la nueva contraseña.")]
	public string ValPass { get; set; }
}
