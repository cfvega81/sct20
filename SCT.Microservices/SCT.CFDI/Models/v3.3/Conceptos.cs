using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Conceptos
{
    [XmlElement] public Concepto[] Concepto { get; set; }
}
