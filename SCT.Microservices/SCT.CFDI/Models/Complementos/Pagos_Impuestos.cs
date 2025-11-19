using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_Impuestos
    {
        [XmlAttribute] public string TotalImpuestosRetenidos { get; set; }
        [XmlAttribute] public string TotalImpuestosTrasladados { get; set; }
        [XmlElement] public Pagos_Impuestos_Retenciones Retenciones { get; set; }
        [XmlElement] public Pagos_Impuestos_Traslados Traslados { get; set; }

    }
}
