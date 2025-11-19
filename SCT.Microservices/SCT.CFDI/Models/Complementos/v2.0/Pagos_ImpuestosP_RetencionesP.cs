using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_ImpuestosP_RetencionesP
    {
        [XmlElement] public Pagos_ImpuestosP_RetencionesP_RetencionP[] RetencionP { get; set; }
    }
}
