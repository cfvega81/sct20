using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Retencion
{
    [XmlAttribute] public string Impuesto { get; set; }
    [XmlAttribute] public string Importe { get; set; }
}
