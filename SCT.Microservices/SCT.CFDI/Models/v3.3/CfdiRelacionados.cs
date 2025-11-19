using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class CfdiRelacionados
{
    [XmlAttribute] public string TipoRelacion { get; set; }
    [XmlElement] public CfdiRelacionado[] CfdiRelacionado { get; set; }
}
