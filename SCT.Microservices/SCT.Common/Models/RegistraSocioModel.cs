using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class RegistraSocioModel
{
	[Required(ErrorMessage = "Debe especificar el nombre")]
	public string Nombre { get; set; }

	[Required(ErrorMessage = "Debe especificar el apellido paterno")]
	public string APaterno { get; set; }

	public string AMaterno { get; set; }

	public string RazonSocial { get; set; }

	[Required(ErrorMessage = "Debe especificar el R.F.C.")]
	public string Rfc { get; set; }
    
    [Required(ErrorMessage = "Debe especificar el CURP.")]
    public string Curp { get; set; }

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

	[Required(ErrorMessage = "Debe especificar la fecha de nacimiento")]
	[CustomValidation(typeof(RegistraSocioModel), "ValidacionRangoFechas")]
	public DateTime FechaNacimiento { get; set; }

	public static ValidationResult ValidacionRangoFechas(DateTime value, ValidationContext context)
	{
		DateTime minFecha = new DateTime(1900, 1, 1);
		DateTime maxFecha = DateTime.Today.AddYears(-18);
		if (value < minFecha || value > maxFecha)
		{
			return new ValidationResult("La fecha de nacimiento no es valida", new string[1] { "FechaNacimiento" });
		}
		return ValidationResult.Success;
	}
}
