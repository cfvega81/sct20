using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_DoctoRelacionado
    {
        [XmlAttribute] public string IdDocumento { get; set; }
        [XmlAttribute] public string Serie { get; set; }
        [XmlAttribute] public string Folio { get; set; }
        [XmlAttribute] public string MonedaDR { get; set; }
        [XmlAttribute] public string TipoCambioDR { get; set; }
        [XmlAttribute] public string MetodoDePagoDR { get; set; }
        [XmlAttribute] public string NumParcialidad { get; set; }
        [XmlAttribute] public string ImpSaldoAnt { get; set; }
        [XmlAttribute] public string ImpPagado { get; set; }
        [XmlAttribute] public string ImpSaldoInsoluto { get; set; }
    }
}
