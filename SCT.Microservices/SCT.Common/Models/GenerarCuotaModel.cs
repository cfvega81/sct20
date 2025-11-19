using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

public class GenerarCuotaModel
{
	public CuotaAudiencia Audiencia { get; set; }
	public CuotaCardinalidad Cardinalidad { get; set; }
	public CuotaSeleccion Seleccion { get; set; }
	public CuotaDimension Dimension { get; set; }
    [CustomValidation(typeof(GenerarCuotaModel), "ValidacionIds")]
	public int[] Ids { get; set; }
	[Required(ErrorMessage = "Debe especificar el concepto de la cuota")]
	[MinLength(10, ErrorMessage = "El concepto debe tener por lo menos 10 letras")]
	public string Concepto { get; set; }
	[Required(ErrorMessage = "Debe especificar el importe de la cuota")]
	[Range(0.1, 9999999.0, ErrorMessage = "El importe no puede ser menor o igual a 0 (Cero)")]
	public decimal Importe { get; set; }
	public CuotaTipo Tipo { get; set; }
	public CuotaPeriodo Periodo { get; set; }
	[CustomValidation(typeof(GenerarCuotaModel), "ValidacionFechaInicial")]
	public DateTime FechaInicial { get; set; }
	[CustomValidation(typeof(GenerarCuotaModel), "ValidacionFechaFinal")]
	public DateTime? FechaFinal { get; set; }

	public static ValidationResult ValidacionFechaInicial(DateTime value, ValidationContext context)
	{
		if (value < DateTime.Today.AddDays(-7.0))
		{
			return new ValidationResult("La fecha inicial no debe ser anterior a una semana a partir del día de hoy", new string[1] { "FechaInicial" });
		}
		return ValidationResult.Success;
	}
	public static ValidationResult ValidacionFechaFinal(DateTime? value, ValidationContext context)
	{
		GenerarCuotaModel model = context.ObjectInstance as GenerarCuotaModel;
		if (model.Periodo == CuotaPeriodo.Unico)
		{
			return ValidationResult.Success;
		}
		if (!value.HasValue)
		{
			return new ValidationResult("Debe especificar la fecha final", new string[1] { "FechaFinal" });
		}
		if (model.FechaInicial > value.Value)
		{
			return new ValidationResult("La fecha final no puede ser menor a la fecha inicial", new string[1] { "FechaInicial" });
		}
		return ValidationResult.Success;
	}
	public static ValidationResult ValidacionIds(int[] value, ValidationContext context)
	{
		GenerarCuotaModel model = context.ObjectInstance as GenerarCuotaModel;
		if (model.Audiencia == CuotaAudiencia.Socios && model.Cardinalidad == CuotaCardinalidad.Muchos_Socios && model.Seleccion == CuotaSeleccion.Todos)
		{
			return ValidationResult.Success;
		}
		if (model.Audiencia == CuotaAudiencia.Concesiones && model.Ids.Length != 1)
		{
			return new ValidationResult("Debe especificar la concesi�n a la que se aplicará la cuota", new string[1] { "Ids" });
		}
		if (model.Audiencia == CuotaAudiencia.Socios && model.Cardinalidad == CuotaCardinalidad.Un_Socio && model.Ids.Length != 1)
		{
			return new ValidationResult("Debe especificar el socio al que se aplicará la cuota", new string[1] { "Ids" });
		}
		if (model.Audiencia == CuotaAudiencia.Socios && model.Cardinalidad == CuotaCardinalidad.Muchos_Socios && model.Seleccion == CuotaSeleccion.Seleccion && model.Ids.Length < 1)
		{
			return new ValidationResult("Debe especificar los socios a los que se aplicará la cuota", new string[1] { "Ids" });
		}
		return ValidationResult.Success;
	}
}
