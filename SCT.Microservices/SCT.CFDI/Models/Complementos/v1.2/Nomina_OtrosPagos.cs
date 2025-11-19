using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_OtrosPagos
    {
        [XmlElement] public Nomina_OtrosPagos_OtroPago[] OtroPago { get; set; }
    }
}
