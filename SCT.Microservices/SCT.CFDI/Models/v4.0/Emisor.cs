using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Emisor
{
    [XmlAttribute] public string Rfc { get; set; }
    [XmlAttribute] public string Nombre { get; set; }
    [XmlAttribute] public string RegimenFiscal { get; set; }
    [XmlAttribute] public string FactAtrAdquiriente { get; set; }
}
