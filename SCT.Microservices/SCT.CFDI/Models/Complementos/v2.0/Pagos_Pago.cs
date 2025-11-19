using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos_Pago
    {
        [XmlAttribute] public string FechaPago { get; set; }
        [XmlAttribute] public string FormaDePagoP { get; set; }
        [XmlAttribute] public string MonedaP { get; set; }
        [XmlAttribute] public string TipoCambioP { get; set; }
        [XmlAttribute] public string Monto { get; set; }
        [XmlAttribute] public string NumOperacion { get; set; }
        [XmlAttribute] public string RfcEmisorCtaOrd { get; set; }
        [XmlAttribute] public string NomBancoOrdExt { get; set; }
        [XmlAttribute] public string CtaOrdenante { get; set; }
        [XmlAttribute] public string RfcEmisorCtaBen { get; set; }
        [XmlAttribute] public string CtaBeneficiario { get; set; }
        [XmlAttribute] public string TipoCadPago { get; set; }
        [XmlAttribute] public string CertPago { get; set; }
        [XmlAttribute] public string CadPago { get; set; }
        [XmlAttribute] public string SelloPago { get; set; }
        [XmlElement] public Pagos_DoctoRelacionado[] DoctoRelacionado { get; set; }
        [XmlElement] public Pagos_ImpuestosP ImpuestosP { get; set; }

    }
}
