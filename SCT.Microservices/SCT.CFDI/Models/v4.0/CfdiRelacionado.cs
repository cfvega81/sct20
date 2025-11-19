using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class CfdiRelacionado
{
    [XmlAttribute] public string UUID { get; set; }
}
