using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Emisor
{
    [XmlAttribute] public string Rfc { get; set; }
    [XmlAttribute] public string Nombre { get; set; }
    [XmlAttribute] public string RegimenFiscal { get; set; }
}
