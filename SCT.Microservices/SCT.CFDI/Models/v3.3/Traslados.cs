using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Traslados
{
    [XmlElement] public Traslado[] Traslado { get; set; }
}
