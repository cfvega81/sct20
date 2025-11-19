using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ConceptoRetenciones
{
    [XmlElement] public ConceptoRetencion[] Retencion { get; set; }
}
