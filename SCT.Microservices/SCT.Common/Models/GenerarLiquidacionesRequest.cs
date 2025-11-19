using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SCT.Common.Models;

public class GenerarLiquidacionesRequest
{
    public DateTime? FechaPagoComprobante { get; set; }
    public Socio Socio { get; set; }
    public Cliente Cliente { get; set; }
    public string FolioComprobante { get; set; }
    public string FolioPago { get; set; }
}

public class BusquedaLiquidacionesRequest : GenerarLiquidacionesRequest
{

}

public class GenerarLiquidacionesResponse
{
    public GenerarLiquidacionesResponse()
    {
        Errores = new List<string>();
    }

    public int Cantidad { get; set; }
    public List<string> Errores { get; set; }
}

public class CancelarLiquidacionRequest
{
    public int LiquidacionId { get; set; }
    public MotivoCancelacionModel Motivo { get; set; }
}

public class GenerarChequePolizaLiquidacionRequest
{
    [Required(ErrorMessage = "Debe especificar el banco.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar el banco.")]
    public int? BancoId { get; set; }

    [Required(ErrorMessage = "Debe definir la cuenta del banco.")]
    public string Cuenta { get; set; }
    
    [Required(ErrorMessage = "Debe definir el n° de cheque del banco.")]
    public string NoCheque { get; set; }

    [Required(ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    public int? LiquidacionId { get; set; }

    [Required(ErrorMessage = "Debe definir la fecha de generación.")]
    [CustomValidation(typeof(GenerarChequePolizaLiquidacionRequest), "ValidacionFechaGeneracion")]
    public DateTime? FechaGeneracion { get; set; }

    public static ValidationResult ValidacionFechaGeneracion(DateTime? value, ValidationContext context)
    {
        if (value.HasValue && value < new DateTime(2022, 1, 1))
        {
            return new ValidationResult("La fecha de generación no debe ser anterior al 1 de enero del 2022", new string[1] { "FechaGeneracion" });
        }
        return ValidationResult.Success;
    }
}

public class GenerarTransferenciaPolizaLiquidacionRequest
{
    [Required(ErrorMessage = "Debe especificar el banco.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar el banco.")]
    public int? BancoId { get; set; }

    [Required(ErrorMessage = "Debe definir la cuenta del banco.")]
    public string Cuenta { get; set; }

    [Required(ErrorMessage = "Debe definir la referencia de transferencia.")]
    public string Referencia { get; set; }

    [Required(ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    public int? LiquidacionId { get; set; }

    [Required(ErrorMessage = "Debe definir la fecha de generación.")]
    [CustomValidation(typeof(GenerarTransferenciaPolizaLiquidacionRequest), "ValidacionFechaGeneracion")]
    public DateTime? FechaGeneracion { get; set; }

    public static ValidationResult ValidacionFechaGeneracion(DateTime? value, ValidationContext context)
    {
        if (value.HasValue && value < new DateTime(2022, 1, 1))
        {
            return new ValidationResult("La fecha de generación no debe ser anterior al 1 de enero del 2022", new string[1] { "FechaGeneracion" });
        }
        return ValidationResult.Success;
    }
}

public class EntregarPagoLiquidacionRequest
{
    [Required(ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe especificar la liquidacion a pagar.")]
    public int? LiquidacionId { get; set; }

    [Required(ErrorMessage = "Debe definir la fecha de entrega.")]
    [CustomValidation(typeof(EntregarPagoLiquidacionRequest), "ValidacionFechaEntrega")]
    public DateTime? FechaEntrega { get; set; }

    public static ValidationResult ValidacionFechaEntrega(DateTime? value, ValidationContext context)
    {
        if (value.HasValue && value < new DateTime(2022, 1, 1))
        {
            return new ValidationResult("La fecha de entrega no debe ser anterior al 1 de enero del 2022", new string[1] { "FechaEntrega" });
        }
        return ValidationResult.Success;
    }
}

public class RegistrarViajesNCRequest
{
    [JsonPropertyName("notaCreditoId")] public int NotaCreditoId { get; set; }
    [JsonPropertyName("detalle")] public RelacioNCViaje[] Detalle { get; set; }
}

public class RelacioNCViaje : ObtenerViajesPorNCResponse
{
    public decimal MontoNC { get; set; }
}

public class RegistrarViajesNCResponse
{

}
