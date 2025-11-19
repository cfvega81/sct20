using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_ImpuestosP_TrasladosP
    {
        [XmlElement] public Pagos_ImpuestosP_TrasladosP_TrasladoP[] TrasladoP { get; set; }
    }
}
