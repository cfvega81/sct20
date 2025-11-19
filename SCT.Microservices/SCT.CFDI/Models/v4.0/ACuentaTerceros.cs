using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ACuentaTerceros
{
    [XmlAttribute] public string RfcACuentaTerceros { get; set; }
    [XmlAttribute] public string NombreACuentaTerceros { get; set; }
    [XmlAttribute] public string RegimenFiscalACuentaTerceros { get; set; }
    [XmlAttribute] public string DomicilioFiscalACuentaTerceros { get; set; }
}
