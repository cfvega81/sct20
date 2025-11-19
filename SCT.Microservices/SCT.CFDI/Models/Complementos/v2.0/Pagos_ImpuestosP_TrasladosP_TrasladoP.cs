using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_ImpuestosP_TrasladosP_TrasladoP
    {
        [XmlAttribute] public string BaseP { get; set; }
        [XmlAttribute] public string ImpuestoP { get; set; }
        [XmlAttribute] public string TipoFactorP { get; set; }
        [XmlAttribute] public string TasaOCuotaP { get; set; }
        [XmlAttribute] public string ImporteP { get; set; }
    }
}
