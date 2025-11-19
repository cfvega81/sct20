using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class CuentaPredial
{
    [XmlAttribute] public string Numero { get; set; }
}
