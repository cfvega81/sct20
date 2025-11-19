using System.Text.Json.Serialization;

namespace SCT.Common.Models;

public class ObtenerViajesPorNCResponse
{
    public int NotaCreditoId { get; set; }
    public int ContrareciboViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int SocioId { get; set; }
    public string RazonSocial { get; set; }
    public string Folio { get; set; }
    public string Detalle { get; set; }
    public string Referencia { get; set; }
    public decimal Importe { get; set; }
    public decimal Total { get; set; }
    [JsonPropertyName("montoNC")]
    public decimal MontoNC { get; set; }

}
