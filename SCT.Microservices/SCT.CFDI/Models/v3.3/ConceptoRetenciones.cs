using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class ConceptoRetenciones
{
    [XmlElement] public ConceptoRetencion[] Retencion { get; set; }
}
