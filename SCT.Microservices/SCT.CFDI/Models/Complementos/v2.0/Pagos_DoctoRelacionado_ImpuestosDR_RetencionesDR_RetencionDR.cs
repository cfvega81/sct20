using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR_RetencionDR
    {
        [XmlAttribute] public string BaseDR { get; set; }
        [XmlAttribute] public string ImpuestoDR { get; set; }
        [XmlAttribute] public string TipoFactorDR { get; set; }
        [XmlAttribute] public string TasaOCuotaDR { get; set; }
        [XmlAttribute] public string ImporteDR { get; set; }
    }
}
