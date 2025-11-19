using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_Totales
    {
        [XmlAttribute] public string TotalRetencionesIVA { get; set; }
        [XmlAttribute] public string TotalRetencionesISR { get; set; }
        [XmlAttribute] public string TotalRetencionesIEPS { get; set; }
        [XmlAttribute] public string TotalTrasladosBaseIVA16 { get; set; }
        [XmlAttribute] public string TotalTrasladosImpuestoIVA16 { get; set; }
        [XmlAttribute] public string TotalTrasladosBaseIVA8 { get; set; }
        [XmlAttribute] public string TotalTrasladosImpuestoIVA8 { get; set; }
        [XmlAttribute] public string TotalTrasladosBaseIVA0 { get; set; }
        [XmlAttribute] public string TotalTrasladosImpuestoIVA0 { get; set; }
        [XmlAttribute] public string TotalTrasladosBaseIVAExcento { get; set; }
        [XmlAttribute] public string MontoTotalPagos { get; set; }
    }
}
