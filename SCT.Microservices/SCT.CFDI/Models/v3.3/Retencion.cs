using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Retencion
{
    [XmlAttribute] public string Impuesto { get; set; }
    [XmlAttribute] public string Importe { get; set; }
}
