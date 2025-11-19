using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Receptor
{
	[XmlAttribute]	public string Rfc { get; set; }
	[XmlAttribute]	public string Nombre { get; set; }
   	[XmlAttribute]	public string DomicilioFiscalReceptor { get; set; }
	[XmlAttribute]	public string ResidenciaFiscal { get; set; }
	[XmlAttribute]	public string NumRegIdTrib { get; set; }
	[XmlAttribute]	public string RegimenFiscalReceptor { get; set; }
    [XmlAttribute]	public string UsoCFDI { get; set; }
}
