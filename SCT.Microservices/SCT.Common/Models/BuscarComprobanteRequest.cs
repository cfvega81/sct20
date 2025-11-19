using System;
using System.Text.Json.Serialization;

namespace SCT.Common.Models;

public class BuscarComprobanteRequest
{
	public int? Folio { get; set; }

	public int? ClienteId { get; set; }

	public int? SocioId { get; set; }
    public bool? PorPagar { get; set; }
    public bool ComprobantesSinViaje { get; set; }
    public DateTime? FechaDesde { get; set; }

	public DateTime? FechaHasta { get; set; }

	public BuscarComprobanteEstatus Estatus { get; set; }

	public BuscarComprobanteTipo TipoComprobante { get; set; }

	public BuscarComprobanteTipoBusqueda TipoBusqueda { get; set; }
}

public class BuscarNCRequest
{
    [JsonPropertyName("folioNC")] public string FolioNotaCredito { get; set; }
    [JsonPropertyName("folioFac")] public string FolioFactura { get; set; }
    [JsonPropertyName("razonSoc")] public string RazonSocial { get; set; }
}
