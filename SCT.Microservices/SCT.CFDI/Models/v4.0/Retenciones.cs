using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Retenciones
{
    [XmlElement] public Retencion[] Retencion { get; set; }
}
