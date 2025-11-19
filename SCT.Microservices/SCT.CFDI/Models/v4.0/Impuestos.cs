using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Impuestos
{
    [XmlAttribute] public string TotalImpuestosRetenidos { get; set; }
    [XmlAttribute] public string TotalImpuestosTrasladados { get; set; }

    [XmlElement] public Retenciones Retenciones { get; set; }
    [XmlElement] public Traslados Traslados { get; set; }
}
