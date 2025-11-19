using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class CuentaPredial
{
    [XmlAttribute] public string Numero { get; set; }
}
