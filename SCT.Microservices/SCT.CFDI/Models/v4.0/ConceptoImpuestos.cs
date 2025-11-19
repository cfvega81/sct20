using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ConceptoImpuestos
{
    [XmlElement] public ConceptoTraslados Traslados { get; set; }
    [XmlElement] public ConceptoRetenciones Retenciones { get; set; }
}
