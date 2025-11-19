using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Deducciones_Deduccion
    {
        [XmlAttribute] public string TipoDeduccion { get; set; }
        [XmlAttribute] public string Clave { get; set; }
        [XmlAttribute] public string Concepto { get; set; }
        [XmlAttribute] public string Importe { get; set; }
    }
}
