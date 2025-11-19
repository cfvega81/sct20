using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_DoctoRelacionado_ImpuestosDR
    {
        [XmlElement] public Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR RetencionesDR { get; set; }
        [XmlElement] public Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR TrasladosDR { get; set; }
    }
}
