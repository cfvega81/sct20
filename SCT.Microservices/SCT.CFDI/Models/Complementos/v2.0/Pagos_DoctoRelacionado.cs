using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_DoctoRelacionado
    {
        [XmlAttribute] public string IdDocumento { get; set; }
        [XmlAttribute] public string Serie { get; set; }
        [XmlAttribute] public string Folio { get; set; }
        [XmlAttribute] public string MonedaDR { get; set; }
        [XmlAttribute] public string EquivalenciaDR { get; set; }
        [XmlAttribute] public string NumParcialidad { get; set; }
        [XmlAttribute] public string ImpSaldoAnt { get; set; }
        [XmlAttribute] public string ImpPagado { get; set; }
        [XmlAttribute] public string ImpSaldoInsoluto { get; set; }
        [XmlAttribute] public string ObjetoImpDR { get; set; }
        [XmlElement] public Pagos_DoctoRelacionado_ImpuestosDR ImpuestosDR  { get; set; }

    }
}
