using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_OtrosPagos_OtroPago
    {
        [XmlAttribute] public string TipoOtroPago { get; set; }
        [XmlAttribute] public string Clave { get; set; }
        [XmlAttribute] public string Concepto { get; set; }
        [XmlAttribute] public string Importe { get; set; }
        [XmlElement] public Nomina_OtrosPagos_OtroPago_SubsidioAlEmpleo SubsidioAlEmpleo { get; set; }
        [XmlElement] public Nomina_OtrosPagos_OtroPago_CompensacionSaldosAFavor CompensacionSaldosAFavor { get; set; }
    }
}
