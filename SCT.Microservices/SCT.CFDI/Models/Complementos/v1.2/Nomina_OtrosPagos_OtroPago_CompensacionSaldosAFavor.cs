using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_OtrosPagos_OtroPago_CompensacionSaldosAFavor
    {
        [XmlAttribute] public string SaldoAFavor { get; set; }
        [XmlAttribute] public string Año { get; set; }
        [XmlAttribute] public string RemanenteSalFav { get; set; }
    }
}
