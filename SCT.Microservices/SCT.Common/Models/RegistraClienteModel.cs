using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RegistraClienteModel
{
	[Required(ErrorMessage = "Debe especificar el razón social")]
	public string RazonSocial { get; set; }

	[Required(ErrorMessage = "Debe especificar el R.F.C.")]
	[MinLength(12, ErrorMessage = "El Rfc debe tener al menos 12 caracteres, sin signos")]
	[MaxLength(13, ErrorMessage = "El Rfc no debe tener mas de 13 caracteres, sin signos")]
	public string Rfc { get; set; }

	[Required(ErrorMessage = "Debe especificar la cuenta contable")]
	public string CuentaContable { get; set; }

	[Required(ErrorMessage = "Debe especificar el telefono")]
	public string Telefono { get; set; }

	[Required(ErrorMessage = "Debe especificar el celular")]
	public string Movil { get; set; }

	[Required(ErrorMessage = "Debe especificar el régimen fiscal")]
	public string RegimenFiscal { get; set; }

	[Required(ErrorMessage = "Debe especificar el correo electrónico")]
	public string EMail { get; set; }

	[Required(ErrorMessage = "Debe especificar la atención")]
	public string Atencion { get; set; }

	[Required(ErrorMessage = "Debe especificar la calle")]
	public string Calle { get; set; }

	[Required(ErrorMessage = "Debe especificar el n° exterior")]
	public string NoExterior { get; set; }

	public string NoInterior { get; set; }

	[Required(ErrorMessage = "Debe especificar el código postal")]
	public string Cp { get; set; }

	[Required(ErrorMessage = "Debe especificar la colonia")]
	public string Colonia { get; set; }

	[Required(ErrorMessage = "Debe especificar la ciudad")]
	public string Ciudad { get; set; }

	[Required(ErrorMessage = "Debe especificar el estado")]
	public string Estado { get; set; }

	[Required(ErrorMessage = "Debe especificar el paÃ­s")]
	public string Pais { get; set; }
}
