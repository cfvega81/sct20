using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Settings;

public class GeneralesModel
{
	[Required(ErrorMessage = "Se debe especificar la razon social.")]
	public string RazonSocial { get; set; }
	[Required(ErrorMessage = "Se debe especificar el R.F.C.")]
	public string Rfc { get; set; }
	[Required(ErrorMessage = "Se debe especificar la calle.")]
	public string Calle { get; set; }
	[Required(ErrorMessage = "Se debe especificar el correo electrónico.")]
	public string Email { get; set; }
	[Required(ErrorMessage = "Se debe especificar el número exterior.")]
	public string NumeroExterior { get; set; }
	[Required(ErrorMessage = "Se debe especificar el código postal.")]
	public string CodigoPostal { get; set; }
	[Required(ErrorMessage = "Se debe especificar el telefono.")]
	public string Telefono { get; set; }
	[Required(ErrorMessage = "Se debe especificar la colonia.")]
	public string Colonia { get; set; }
	[Required(ErrorMessage = "Se debe especificar la ciudad.")]
	public string Ciudad { get; set; }
    [Required(ErrorMessage = "Se debe especificar el estado.")]
	public string Estado { get; set; }
	[Required(ErrorMessage = "Se debe especificar el paÃ­s.")]
	public string Pais { get; set; }
	[Required(ErrorMessage = "Se debe especificar el regimen fiscal.")]
	public string RegimenFiscal { get; set; }

    public string NumeroInterior { get; set; }
}
