using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class EmployeeModel
{
	[Range(1, int.MaxValue, ErrorMessage = "Se debe especificar el código del empleado.")]
	public int EmployeeId { get; set; }

	[Range(1, int.MaxValue, ErrorMessage = "Se debe especificar el código del usuario.")]
	public int UserId { get; set; }

	[Required(ErrorMessage = "Se debe especificar el nombre.")]
	public string Firstname { get; set; }

	[Required(ErrorMessage = "Se debe especificar el apellido paterno.")]
	public string LastnameF { get; set; }

	[Required(ErrorMessage = "Se debe especificar el apellido materno.")]
	public string LastnameM { get; set; }

	[Required(ErrorMessage = "Se debe especificar el teléfono.")]
	[RegularExpression("^\\d{10}$", ErrorMessage = "El teléfono debe ser de 10 digitos")]
	public string Phone { get; set; }

	[Required(ErrorMessage = "Se debe especificar el celular.")]
	[RegularExpression("^\\d{10}$", ErrorMessage = "El celular debe ser de 10 digitos")]
	public string Mobile { get; set; }

	public UserModel User { get; set; }
}
