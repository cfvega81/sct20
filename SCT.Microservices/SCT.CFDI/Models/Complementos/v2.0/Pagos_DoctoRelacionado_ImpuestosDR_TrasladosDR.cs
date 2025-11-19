using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR
    {
        [XmlElement] public Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR_TrasladoDR[] TrasladoDR { get; set; }
    }
}
