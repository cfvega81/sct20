using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RegistraPermisoModel
{
	[Required(ErrorMessage = "Debe especificar el nÃºmero de concesión.")]
	public string Numero { get; set; }
}
