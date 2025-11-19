using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ConceptoTraslados
{
    [XmlElement] public ConceptoTraslado[] Traslado { get; set; }
}
