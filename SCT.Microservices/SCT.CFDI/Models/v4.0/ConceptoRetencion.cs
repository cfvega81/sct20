using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ConceptoRetencion
{
    [XmlAttribute] public string Base { get; set; }
    [XmlAttribute] public string Impuesto { get; set; }
    [XmlAttribute] public string TipoFactor { get; set; }
    [XmlAttribute] public string TasaOCuota { get; set; }
    [XmlAttribute] public string Importe { get; set; }
}
