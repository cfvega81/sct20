using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_ImpuestosP_RetencionesP_RetencionP
    {
        [XmlAttribute] public string ImpuestoP { get; set; }
        [XmlAttribute] public string ImporteP { get; set; }
    }
}
