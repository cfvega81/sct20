using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Retenciones
{
    [XmlElement] public Retencion[] Retencion { get; set; }
}
