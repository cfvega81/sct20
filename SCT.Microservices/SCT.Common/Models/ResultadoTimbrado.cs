using System;

namespace SCT.Common.Models.CFDI;

public class ResultadoTimbrado
{
	public int Status { get; set; }
	public string StatusUUID { get; set; }
	public string Mensaje { get; set; }
	public Guid UUID { get; set; }
	public string VersionTFD { get; set; }
	public DateTime? FechaTimbrado { get; set; }
	public string SelloSAT { get; set; }
	public string CertificadoSAT { get; set; }
	public string CadenaOriginal { get; set; }
	public byte[] Cfdi { get; set; }
	public byte[] QrCode { get; set; }
    public bool SeTimbro { get; set; }
}
