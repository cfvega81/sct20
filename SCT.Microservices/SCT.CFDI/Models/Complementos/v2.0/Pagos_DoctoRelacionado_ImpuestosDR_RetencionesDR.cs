using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR
    {
        [XmlElement] public Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR_RetencionDR[] RetencionDR { get; set; }
    }
}
