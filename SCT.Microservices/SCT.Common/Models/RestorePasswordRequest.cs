using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RestorePasswordRequest
{
	[Required(ErrorMessage = "Se debe especificar al empleado que se le reestablecerá la sesión.")]
	public string Email { get; set; }

	[Required(ErrorMessage = "Debe especificar la nueva contraseña.")]
	[RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$ %^&*-]).{8,}$", ErrorMessage = "La contraseña no cumple con los requisitos de seguridad.")]
	public string NewPass { get; set; }

	[Required(ErrorMessage = "Debe confirmar la nueva contraseña.")]
	[RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$ %^&*-]).{8,}$", ErrorMessage = "La contraseña no cumple con los requisitos de seguridad.")]
	public string ValPass { get; set; }
}
