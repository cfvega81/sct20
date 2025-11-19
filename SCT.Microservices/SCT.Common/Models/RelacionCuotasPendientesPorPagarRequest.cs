using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SCT.Common.Models;

public class RelacionCuotasPendientesPorPagarRequest 
{
    [JsonPropertyName("socio_id")]
    public int? SocioId { get; set; }
    [JsonPropertyName("desde")]
    public DateTime? Desde { get; set; }
    [JsonPropertyName("hasta")]
    public DateTime? Hasta { get; set; }
}
public class RelacionCuotasPendientesPorPagarResponse 
{
    public FnReporteSocioDeudor[] Result { get; set; }
}

public class FnReporteCuotaNoPagadaModel
{
    public string Socio { get; set; }
    public string Camion { get; set; }
    public string Permiso { get; set; }
    public string TipoCuota { get; set; }
    public int Anio { get; set; }
    public string Mes { get; set; }
    public decimal Importe { get; set; }
    public int CuotaId { get; set; }
    public int AlianzaCuotaId { get; set; }
    public int SocioId { get; set; }
    public DateTime Fecha { get; set; }

}

public class FnReporteSocioDeudor
{
    public int Cantidad { get; set; }
    public string Socio { get; set; }
    public string Camion { get; set; }
    public short Anio { get; set; }
    public string Meses { get; set; }
    public decimal Importe { get; set; }
}

public class IngresoPorManejoDeCuentaRequest
{
    [JsonPropertyName("fecha_inicial")]
    public DateTime FechaInicial { get; set; }
    [JsonPropertyName("fecha_final")]
    public DateTime FechaFinal { get; set; }
}
