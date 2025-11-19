using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class CfdiRelacionados
{
    [XmlAttribute] public string TipoRelacion { get; set; }
    [XmlElement] public CfdiRelacionado[] CfdiRelacionado { get; set; }
}
