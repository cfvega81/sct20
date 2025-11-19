using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using SCT.Common.Models.Validations;

namespace SCT.Common.Models.Settings;

public class ContableModel
{
	public bool CobrarAdministrativa { get; set; }

	[Required(ErrorMessage = "Se debe especificar la cantidad por cuota administrativa.")]
	[Range(0.1, 99999.0, ErrorMessage = "La cantidad por manejo de cuenta debe ser mayor o igual a $ 0.10")]
	public decimal Administrativa { get; set; }

	public bool CobrarManejoCuenta { get; set; }

	[Required(ErrorMessage = "Se debe especificar el % por cuota por manejo de cuenta.")]
	[Range(0.1, 100.0, ErrorMessage = "El % por viaje debe estar entre 0.1% y 100%.")]
	public decimal ManejoCuenta { get; set; }

	public bool CobrarNuevoIngreso { get; set; }

	[Required(ErrorMessage = "Se debe especificar la cuota por nuevo ingreso.")]
	[Range(0.1, 99999.0, ErrorMessage = "La cantidad por nuevo ingreso debe ser mayor o igual a $ 0.10")]
	public decimal NuevoIngreso { get; set; }

	[Required(ErrorMessage = "Se debe especificar la cuota ordinaria.")]
	[Range(0.1, 99999.0, ErrorMessage = "La cantidad por cuota ordinaria debe ser mayor o igual a $ 0.10")]
	public decimal Ordinaria { get; set; }

	[Required(ErrorMessage = "Se debe especificar el d√≠a para generaciÛn de cuota ordinaria.")]
	[Range(1, 31, ErrorMessage = "El d√≠a para la generaciÛn de la cuenta ordinaria debe estar entre 1 y 31 d√≠as.")]
	[MenorQue("DiaProntoPago", ErrorMessage = "El d√≠a para generaciÛn de cuota ordinaria debe ser menor que el d√≠a l√≠mite para la aplicaciÛn del descuento de ordinaria")]
	[MenorQue("DiaCastigo", ErrorMessage = "El d√≠a para generaciÛn de cuota ordinaria debe ser menor que el d√≠a para la generaciÛn de cuota de castigo")]
	public int DiaOrdinaria { get; set; }

	public bool AplicarCuotaCastigo { get; set; }

	[Required(ErrorMessage = "Se debe especificar la cuota de castigo por atraso.")]
	[Range(0.1, 99999.0, ErrorMessage = "La cantidad de castigo por atraso debe ser mayor o igual a $ 0.10")]
	public decimal Castigo { get; set; }

	[Required(ErrorMessage = "Se debe especificar el d√≠a a partir del cual se generar√° la cuota de castigo.")]
	[Range(1, 31, ErrorMessage = "El d√≠a para la generaciÛn de cuota de castigo debe estar entre 1 y 31 d√≠as.")]
	[MayorQue("DiaProntoPago", ErrorMessage = "El d√≠a para la generaciÛn de cuota de castigo debe ser mayor que el d√≠a l√≠mite para la aplicaciÛn del descuento de ordinaria")]
	[MayorQue("DiaOrdinaria", ErrorMessage = "El d√≠a para la generaciÛn de cuota de castigo debe ser mayor que el d√≠a para generaciÛn de cuota ordinaria")]
	public int DiaCastigo { get; set; }

	public bool AplicarDescuentoProntoPago { get; set; }

	[Required(ErrorMessage = "Se debe especificar el % de descuento por pronto pago.")]
	[Range(0.1, 100.0, ErrorMessage = "El % de descuento por pronto pago debe estar entre 0.1% y 100%.")]
	public decimal DescuentoProntoPago { get; set; }

	[Required(ErrorMessage = "Se debe especificar el d√≠a l√≠mite para la aplicaciÛn del descuento de ordinaria.")]
	[Range(1, 31, ErrorMessage = "El d√≠a para la aplicaciÛn del descuento de ordinaria debe estar entre 1 y 31 d√≠as.")]
	[MayorQue("DiaOrdinaria", ErrorMessage = "El d√≠a l√≠mite para la aplicaciÛn del descuento de ordinaria debe ser mayor que el d√≠a para generaciÛn de cuota ordinaria")]
	[MenorQue("DiaCastigo", ErrorMessage = "El d√≠a l√≠mite para la aplicaciÛn del descuento de ordinaria debe ser menor que el d√≠a para la generaciÛn de cuota de castigo")]
	public int DiaProntoPago { get; set; }

	[Required(ErrorMessage = "Se debe especificar la serie para las facturas de viaje.")]
    public string serieViaje { get; set; }

    [Required(ErrorMessage = "Se debe especificar la serie para las facturas de viaje de la migraciÛn.")]
    public string serieViajeMigracion { get; set; }

    [Required(ErrorMessage = "Se debe especificar la serie para las facturas de viaje.")]
    public string seriePagoViaje { get; set; }
    
    [Required(ErrorMessage = "Se debe especificar la serie para las facturas de cuota.")]
	public string serieCuota { get; set; }

	[Required(ErrorMessage = "Se debe especificar la serie para las facturas normales.")]
	public string serieNormal { get; set; }

	[Required(ErrorMessage = "Se debe especificar la serie para las facturas de cuotas ordinarias.")]
	public string SerieOrdinaria { get; set; }

	[Required(ErrorMessage = "Se debe especificar la serie para las facturas de cuotas de castigo.")]
	public string SerieCastigo { get; set; }

	[Required(ErrorMessage = "Se debe especificar la serie para las facturas de cuotas extraordinarias.")]
	public string SerieExtraordinaria { get; set; }

    [Required(ErrorMessage = "Se debe especificar la serie para los comprobantes de notas de crÈdito.")]
    public string SerieNotaCredito { get; set; }

    [Required(ErrorMessage = "Se debe especificar la serie para los comprobantes de liquidaciÛn.")]
    public string SerieLiquidacion { get; set; }

    [Required(ErrorMessage = "Se debe especificar la versiÛn para la generaciÛn de comprobantes electrÛnicos.")]
	public string VersionComprobante { get; set; }
    [Required(ErrorMessage = "Se debe especificar la versiÛn para la generaciÛn de comprobantes electrÛnicos con carta porte.")]
    public string VersionCartaPorte { get; set; }
    [Required(ErrorMessage = "Se debe especificar la cantidad de digitos para el tipo Importe de CFDI.")]
    [JsonPropertyName("importe")]
    public int Importe { get; set; }
    [Required(ErrorMessage = "Se debe especificar la cantidad de digitos para el tipo ImporteMXN de CFDI.")]
    [JsonPropertyName("importeMXN")]
    public int ImporteMXN { get; set; }
}
