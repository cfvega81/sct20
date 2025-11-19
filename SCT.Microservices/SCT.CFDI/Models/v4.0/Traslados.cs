using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Traslados
{
    [XmlElement] public Traslado[] Traslado { get; set; }
}
