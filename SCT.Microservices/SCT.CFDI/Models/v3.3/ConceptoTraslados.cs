using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class ConceptoTraslados
{
    [XmlElement] public ConceptoTraslado[] Traslado { get; set; }
}
