using System;
using System.Collections.Generic;
using System.Text.Json;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Comprobante
{
	public Guid UUID { get; set; }
	public int Status { get; set; }
	public string Mensaje { get; set; }
	public string VersionTFD { get; set; }
	public string Version { get; set; }
	public DateTime? FechaTimbrado { get; set; }
	public string SelloSAT { get; set; }
	public string CertificadoSAT { get; set; }
	public string CadenaOriginal { get; set; }
	public byte[] Cfdi { get; set; }
    public JsonDocument CartaPorte { get; set; }
    public byte[] QrCode { get; set; }
	public string Folio { get; set; }
	public string Serie { get; set; }
	public string TipoComprobante { get; set; }
	public string MetodoPago { get; set; }
	public string FormaPago { get; set; }
    public decimal Descuento { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
	public decimal ImpuestosTrasladados { get; set; }
	public decimal Total { get; set; }
    public ComprobanteEstatus Estatus { get; set; }
	public int FechaRegistroId { get; set; }
	public TimeSpan HoraRegistro { get; set; }
	public string Token { get; set; }
    public string Notas { get; set; }
    public string ReceptorRfc { get; set; }

    public dynamic ComprobanteCfdi { get; set; }
	public DimensionFecha FechaRegistro { get; set; }
	public Session Sesion { get; set; }
    public List<ComprobanteImpuesto> Impuestos { get; set; }
}
