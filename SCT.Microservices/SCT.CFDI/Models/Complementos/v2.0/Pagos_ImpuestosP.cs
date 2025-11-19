using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_ImpuestosP
    {
        [XmlElement] public Pagos_ImpuestosP_RetencionesP RetencionesP { get; set; }
        [XmlElement] public Pagos_ImpuestosP_TrasladosP TrasladosP { get; set; }

    }
}
