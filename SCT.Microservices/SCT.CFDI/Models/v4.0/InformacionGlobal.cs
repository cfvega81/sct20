using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class InformacionGlobal
{
    [XmlAttribute] public string Periodicidad { get; set; }
    [XmlAttribute] public string Meses { get; set; }
    [XmlAttribute(AttributeName = "Año")] public string Año { get; set; }
}
