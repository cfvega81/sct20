using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class CfdiRelacionado
{
    [XmlAttribute] public string UUID { get; set; }
}
